using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Application.Interfaces.Repositories;
using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Domain.Entities;
using RestaurantPOS.Domain.Enums;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantPOS.UI.ViewModels;

/// <summary>
/// Handles inventory stock display and adjustment logging.
/// </summary>
public partial class InventoryViewModel : BaseViewModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<Ingredient> _ingredients = [];
    [ObservableProperty] private Ingredient? _selectedIngredient;

    // Adjustment form fields
    [ObservableProperty] private bool _isAdjustmentOpen;
    [ObservableProperty] private decimal _adjustQuantity;
    [ObservableProperty] private StockMovementType _movementType = StockMovementType.StockIn;
    [ObservableProperty] private string _adjustNotes = string.Empty;

    public InventoryViewModel(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IDialogService dialogService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _dialogService = dialogService;
        PageTitle = "Inventory Management";
    }

    public override async Task LoadAsync()
    {
        await ExecuteAsync(async () =>
        {
            var dbIngredients = await _unitOfWork.Ingredients.GetAllAsync();
            Ingredients = new ObservableCollection<Ingredient>(dbIngredients.OrderBy(i => i.Name));
        }, "Failed to load inventory");
    }

    [RelayCommand]
    private void OpenAdjustment(Ingredient? ingredient)
    {
        if (ingredient == null) return;
        SelectedIngredient = ingredient;
        AdjustQuantity = 0;
        MovementType = StockMovementType.StockIn;
        AdjustNotes = string.Empty;
        IsAdjustmentOpen = true;
    }

    [RelayCommand]
    private void CloseAdjustment()
    {
        IsAdjustmentOpen = false;
    }

    [RelayCommand]
    private async Task SubmitAdjustmentAsync()
    {
        if (SelectedIngredient == null) return;

        if (AdjustQuantity <= 0)
        {
            _dialogService.ShowError("Invalid Quantity", "Adjustment quantity must be greater than zero.");
            return;
        }

        await ExecuteAsync(async () =>
        {
            decimal QtyChange = AdjustQuantity;

            // If stock out, wastage, or negative adjustment, flip sign
            if (MovementType == StockMovementType.StockOut || 
                MovementType == StockMovementType.Wastage)
            {
                QtyChange = -AdjustQuantity;
            }

            // Update ingredient stock
            SelectedIngredient.CurrentStock += QtyChange;
            _unitOfWork.Ingredients.Update(SelectedIngredient);

            // Log movement
            var movement = new StockMovement
            {
                IngredientId = SelectedIngredient.Id,
                Type = MovementType,
                Quantity = QtyChange,
                Notes = string.IsNullOrWhiteSpace(AdjustNotes) ? $"Manual stock adjustment: {MovementType}" : AdjustNotes,
                RecordedByUserId = _currentUserService.UserId,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.StockMovements.AddAsync(movement);

            await _unitOfWork.SaveChangesAsync();

            IsAdjustmentOpen = false;
            _dialogService.ShowSnackbar("Stock adjusted successfully.");
            await LoadAsync();
        }, "Failed to adjust stock");
    }
}
