using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Application.Interfaces.Repositories;
using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Domain.Entities;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Shared.Constants;
using RestaurantPOS.UI.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantPOS.UI.ViewModels;

/// <summary>
/// Core POS Billing engine ViewModel.
/// Implements IParameterReceiver to load table-specific orders.
/// </summary>
public partial class BillingViewModel : BaseViewModel, IParameterReceiver
{
    private readonly INavigationService _navigation;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDialogService _dialogService;

    private Guid _tableId;

    [ObservableProperty] private Order _currentOrder = new();
    [ObservableProperty] private RestaurantTable? _currentTable;
    [ObservableProperty] private ObservableCollection<OrderItem> _orderItems = [];
    [ObservableProperty] private ObservableCollection<Category> _categories = [];
    [ObservableProperty] private ObservableCollection<MenuItem> _allMenuItems = [];
    [ObservableProperty] private ObservableCollection<MenuItem> _filteredMenuItems = [];
    [ObservableProperty] private Category? _selectedCategory;
    [ObservableProperty] private string _searchQuery = string.Empty;

    // Waiter Selection
    [ObservableProperty] private ObservableCollection<User> _waiters = [];
    [ObservableProperty] private User? _selectedWaiter;

    // Totals
    [ObservableProperty] private decimal _subTotal;
    [ObservableProperty] private decimal _discountAmount;
    [ObservableProperty] private decimal _gstAmount;
    [ObservableProperty] private decimal _serviceCharge;
    [ObservableProperty] private decimal _grandTotal;

    // Discount Config
    [ObservableProperty] private DiscountType _discountType = DiscountType.Percentage;
    [ObservableProperty] private decimal _discountValue;

    // Checkout Modal
    [ObservableProperty] private bool _isCheckoutDialogOpen;
    [ObservableProperty] private PaymentMethod _selectedPaymentMethod = PaymentMethod.Cash;
    [ObservableProperty] private decimal _cashReceived;
    [ObservableProperty] private decimal _changeDue;

    public BillingViewModel(
        INavigationService navigation,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IDialogService dialogService)
    {
        _navigation = navigation;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _dialogService = dialogService;
        PageTitle = "Billing / Order Builder";
    }

    public void ReceiveParameter(object parameter)
    {
        if (parameter is Guid tableId)
        {
            _tableId = tableId;
        }
    }

    public override async Task LoadAsync()
    {
        await ExecuteAsync(async () =>
        {
            // 1. Fetch Categories & Menu Items
            var dbCategories = await _unitOfWork.Categories.FindAsync(c => c.IsActive);
            Categories = new ObservableCollection<Category>(dbCategories.OrderBy(c => c.DisplayOrder));

            var dbMenuItems = await _unitOfWork.MenuItems.FindAsync(m => m.IsActive);
            AllMenuItems = new ObservableCollection<MenuItem>(dbMenuItems.OrderBy(m => m.DisplayOrder));
            FilteredMenuItems = new ObservableCollection<MenuItem>(AllMenuItems);

            // 2. Fetch Waiters for selection
            var dbWaiters = await _unitOfWork.Users.FindAsync(u => u.Role == UserRole.Waiter && u.IsActive);
            Waiters = new ObservableCollection<User>(dbWaiters);

            // 3. Fetch Table Details
            CurrentTable = await _unitOfWork.Tables.GetByIdAsync(_tableId);

            if (CurrentTable == null)
            {
                _dialogService.ShowError("Error", "Invalid table selection.");
                _navigation.GoBack();
                return;
            }

            // 4. Check for active occupied order
            var activeOrders = await _unitOfWork.Orders.FindAsync(o => 
                o.TableId == _tableId && 
                o.Status != OrderStatus.Paid && 
                o.Status != OrderStatus.Cancelled);

            var activeOrder = activeOrders.FirstOrDefault();

            if (activeOrder != null)
            {
                CurrentOrder = activeOrder;
                
                // Fetch existing items for this order
                var dbItems = await _unitOfWork.OrderItems.FindAsync(oi => oi.OrderId == CurrentOrder.Id);
                OrderItems = new ObservableCollection<OrderItem>(dbItems);
                
                // Set saved discount details
                DiscountType = CurrentOrder.DiscountType;
                DiscountValue = CurrentOrder.DiscountValue;
                
                // Resolve Waiter
                if (CurrentOrder.WaiterId.HasValue)
                {
                    SelectedWaiter = Waiters.FirstOrDefault(w => w.Id == CurrentOrder.WaiterId.Value);
                }
            }
            else
            {
                // Create new order structure
                CurrentOrder = new Order
                {
                    OrderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}",
                    OrderType = OrderType.DineIn,
                    Status = OrderStatus.Pending,
                    TableId = _tableId,
                    CashierId = _currentUserService.UserId,
                    GuestCount = 1,
                    CreatedAt = DateTime.UtcNow
                };
                OrderItems = [];
                DiscountType = DiscountType.Percentage;
                DiscountValue = 0;
                SelectedWaiter = Waiters.FirstOrDefault();
            }

            CalculateTotals();
        }, "Failed to load billing screen");
    }

    [RelayCommand]
    private void SelectCategory(Category? category)
    {
        SelectedCategory = category;
        ApplyFilters();
    }

    partial void OnSearchQueryChanged(string value)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var query = AllMenuItems.AsEnumerable();

        if (SelectedCategory != null)
        {
            query = query.Where(m => m.CategoryId == SelectedCategory.Id);
        }

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            query = query.Where(m => 
                m.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                m.Code.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
        }

        FilteredMenuItems = new ObservableCollection<MenuItem>(query);
    }

    [RelayCommand]
    private void AddItem(MenuItem menuItem)
    {
        if (menuItem == null) return;

        var existingItem = OrderItems.FirstOrDefault(oi => oi.MenuItemId == menuItem.Id);

        if (existingItem != null)
        {
            existingItem.Quantity++;
            existingItem.LineTotal = (existingItem.UnitPrice * existingItem.Quantity) - existingItem.Discount;
            // Force collection notification
            var index = OrderItems.IndexOf(existingItem);
            OrderItems[index] = existingItem;
        }
        else
        {
            var newItem = new OrderItem
            {
                OrderId = CurrentOrder.Id,
                MenuItemId = menuItem.Id,
                ItemName = menuItem.Name,
                UnitPrice = menuItem.SalePrice,
                Quantity = 1,
                GstPercent = menuItem.GstPercent > 0 ? menuItem.GstPercent : 16, // fallback to standard GST
                LineTotal = menuItem.SalePrice,
                CreatedAt = DateTime.UtcNow
            };
            OrderItems.Add(newItem);
        }

        CalculateTotals();
    }

    [RelayCommand]
    private void RemoveItem(OrderItem orderItem)
    {
        if (orderItem == null) return;

        if (orderItem.Quantity > 1)
        {
            orderItem.Quantity--;
            orderItem.LineTotal = (orderItem.UnitPrice * orderItem.Quantity) - orderItem.Discount;
            var index = OrderItems.IndexOf(orderItem);
            OrderItems[index] = orderItem;
        }
        else
        {
            OrderItems.Remove(orderItem);
        }

        CalculateTotals();
    }

    [RelayCommand]
    private void DeleteItem(OrderItem orderItem)
    {
        if (orderItem != null)
        {
            OrderItems.Remove(orderItem);
            CalculateTotals();
        }
    }

    partial void OnDiscountTypeChanged(DiscountType value) => CalculateTotals();
    partial void OnDiscountValueChanged(decimal value) => CalculateTotals();

    private void CalculateTotals()
    {
        SubTotal = OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);

        // Apply Discount
        if (DiscountType == DiscountType.Percentage)
        {
            DiscountAmount = SubTotal * (DiscountValue / 100);
        }
        else
        {
            DiscountAmount = Math.Min(DiscountValue, SubTotal);
        }

        var taxableAmount = Math.Max(0, SubTotal - DiscountAmount);

        // Apply 16% standard GST and 5% service charge
        GstAmount = taxableAmount * 0.16m;
        ServiceCharge = taxableAmount * 0.05m;

        GrandTotal = Math.Round(taxableAmount + GstAmount + ServiceCharge);
    }

    [RelayCommand]
    private async Task SaveOrderAsync()
    {
        await ExecuteAsync(async () =>
        {
            await SaveOrderToDatabaseAsync(OrderStatus.Pending);
            _dialogService.ShowSnackbar("Order saved successfully.");
            _navigation.NavigateTo(AppConstants.Routes.Tables);
        }, "Failed to save order");
    }

    [RelayCommand]
    private async Task PrintKOTAsync()
    {
        await ExecuteAsync(async () =>
        {
            // Mark all items as sent to kitchen
            foreach (var item in OrderItems)
            {
                if (!item.SentToKitchen)
                {
                    item.SentToKitchen = true;
                    item.SentAt = DateTime.UtcNow;
                }
            }

            await SaveOrderToDatabaseAsync(OrderStatus.Confirmed);

            // Update Table to Occupied since order is confirmed in kitchen
            if (CurrentTable != null)
            {
                CurrentTable.Status = TableStatus.Occupied;
                _unitOfWork.Tables.Update(CurrentTable);
            }

            await _unitOfWork.SaveChangesAsync();

            _dialogService.ShowSnackbar("KOT printed and sent to kitchen.");
        }, "Failed to print KOT");
    }

    [RelayCommand]
    private void OpenCheckout()
    {
        if (!OrderItems.Any())
        {
            _dialogService.ShowError("Empty Order", "Cannot checkout an empty order.");
            return;
        }

        CashReceived = GrandTotal; // Default to exact amount
        IsCheckoutDialogOpen = true;
        CalculateChange();
    }

    [RelayCommand]
    private void CloseCheckout()
    {
        IsCheckoutDialogOpen = false;
    }

    partial void OnCashReceivedChanged(decimal value) => CalculateChange();

    private void CalculateChange()
    {
        ChangeDue = Math.Max(0, CashReceived - GrandTotal);
    }

    [RelayCommand]
    private async Task SubmitPaymentAsync()
    {
        if (SelectedPaymentMethod == PaymentMethod.Cash && CashReceived < GrandTotal)
        {
            _dialogService.ShowError("Insufficient Cash", "Amount received is less than the Grand Total.");
            return;
        }

        await ExecuteAsync(async () =>
        {
            // 1. Save and complete the Order
            CurrentOrder.PaidAt = DateTime.UtcNow;
            await SaveOrderToDatabaseAsync(OrderStatus.Paid);

            // 2. Add Payment record
            var payment = new Payment
            {
                OrderId = CurrentOrder.Id,
                Method = SelectedPaymentMethod,
                Amount = GrandTotal,
                PaidAt = DateTime.UtcNow,
                Reference = SelectedPaymentMethod != PaymentMethod.Cash ? $"REF-{DateTime.Now.Ticks % 1000000}" : null
            };
            await _unitOfWork.Payments.AddAsync(payment);

            // 3. Update Table Status to Cleaning (or Available)
            if (CurrentTable != null)
            {
                CurrentTable.Status = TableStatus.Cleaning;
                _unitOfWork.Tables.Update(CurrentTable);
            }

            // 4. Deduct Inventory Stock based on recipe consumption
            await DeductInventoryAsync();

            await _unitOfWork.SaveChangesAsync();

            IsCheckoutDialogOpen = false;
            _dialogService.ShowSnackbar("Payment completed! Receipt printed.");
            _navigation.NavigateTo(AppConstants.Routes.Tables);
        }, "Failed to process payment");
    }

    private async Task SaveOrderToDatabaseAsync(OrderStatus status)
    {
        CurrentOrder.Status = status;
        CurrentOrder.WaiterId = SelectedWaiter?.Id;
        CurrentOrder.SubTotal = SubTotal;
        CurrentOrder.DiscountType = DiscountType;
        CurrentOrder.DiscountValue = DiscountValue;
        CurrentOrder.DiscountAmount = DiscountAmount;
        CurrentOrder.GstAmount = GstAmount;
        CurrentOrder.ServiceCharge = ServiceCharge;
        CurrentOrder.GrandTotal = GrandTotal;
        CurrentOrder.UpdatedAt = DateTime.UtcNow;

        // Check if order exists in DB
        var exists = await _unitOfWork.Orders.ExistsAsync(o => o.Id == CurrentOrder.Id);

        if (exists)
        {
            _unitOfWork.Orders.Update(CurrentOrder);
            
            // Delete existing items in database and re-insert new ones
            var existingItems = await _unitOfWork.OrderItems.FindAsync(oi => oi.OrderId == CurrentOrder.Id);
            _unitOfWork.OrderItems.RemoveRange(existingItems);
            await _unitOfWork.SaveChangesAsync(); // atomic flush
        }
        else
        {
            await _unitOfWork.Orders.AddAsync(CurrentOrder);
        }

        // Add order items
        await _unitOfWork.OrderItems.AddRangeAsync(OrderItems);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task DeductInventoryAsync()
    {
        foreach (var item in OrderItems)
        {
            // Fetch recipe ingredients for this menu item
            var recipes = await _unitOfWork.RecipeIngredients.FindAsync(ri => ri.MenuItemId == item.MenuItemId);

            foreach (var recipe in recipes)
            {
                var ingredient = await _unitOfWork.Ingredients.GetByIdAsync(recipe.IngredientId);
                if (ingredient != null)
                {
                    decimal deduction = recipe.Quantity * item.Quantity;
                    ingredient.CurrentStock -= deduction;
                    _unitOfWork.Ingredients.Update(ingredient);

                    // Add stock movement log
                    var movement = new StockMovement
                    {
                        IngredientId = ingredient.Id,
                        Type = StockMovementType.Consumption,
                        Quantity = -deduction,
                        Notes = $"Consumed by Order {CurrentOrder.OrderNumber}",
                        OrderId = CurrentOrder.Id,
                        RecordedByUserId = _currentUserService.UserId,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.StockMovements.AddAsync(movement);
                }
            }
        }
    }
}
