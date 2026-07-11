using RestaurantPOS.Domain.Enums;

namespace RestaurantPOS.Domain.Entities;

/// <summary>
/// System user — cashier, waiter, manager, or admin.
/// Passwords are NEVER stored as plaintext. Only BCrypt hashes are persisted.
/// </summary>
public class User : BaseEntity
{
    public string FullName      { get; set; } = string.Empty;
    public string Username      { get; set; } = string.Empty;
    public string PasswordHash  { get; set; } = string.Empty;  // BCrypt hash
    public string? Pin          { get; set; }                   // 4-digit PIN for quick unlock
    public string? Phone        { get; set; }
    public string? Email        { get; set; }
    public UserRole Role        { get; set; }
    public bool IsActive        { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public string? ProfileImagePath { get; set; }

    // Navigation
    public virtual ICollection<Order> Orders { get; set; } = [];
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = [];
}

/// <summary>
/// Food / beverage category (e.g., BBQ, Pizza, Beverages).
/// Menu items belong to exactly one category.
/// </summary>
public class Category : BaseEntity
{
    public string Name         { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconPath    { get; set; }   // Path to category icon/emoji
    public string? ColorHex   { get; set; }    // Hex color for UI card (e.g., "#FF5722")
    public int DisplayOrder    { get; set; } = 0;
    public bool IsActive       { get; set; } = true;

    // Navigation
    public virtual ICollection<MenuItem> MenuItems { get; set; } = [];
}

/// <summary>
/// A single item on the menu (food, beverage, combo, etc.)
/// 
/// WHY separate PurchasePrice and SalePrice?
/// - PurchasePrice drives cost-of-goods and profit reports
/// - SalePrice is what the customer pays
/// - Profit = (SalePrice - PurchasePrice) × QuantitySold
/// </summary>
public class MenuItem : BaseEntity
{
    public string Code          { get; set; } = string.Empty;   // Short alphanumeric code (e.g., "BRG001")
    public string Name          { get; set; } = string.Empty;
    public string? Description  { get; set; }
    public Guid CategoryId      { get; set; }
    public decimal PurchasePrice { get; set; }                  // Cost price (for profit calculations)
    public decimal SalePrice    { get; set; }                   // Customer-facing price
    public decimal GstPercent   { get; set; } = 0;             // Item-level GST (overrides setting if set)
    public decimal ServiceChargePercent { get; set; } = 0;
    public string? KitchenPrinterName { get; set; }            // Which kitchen printer for KOT
    public string? ImagePath    { get; set; }
    public bool IsActive        { get; set; } = true;
    public string? Barcode      { get; set; }
    public int PreparationTimeMinutes { get; set; } = 0;
    public ItemAvailability Availability { get; set; } = ItemAvailability.Available;
    public bool IsFavorite      { get; set; } = false;         // Pinned to "Favorites" row on POS screen
    public int DisplayOrder     { get; set; } = 0;

    // Navigation
    public virtual Category? Category { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = [];
}

/// <summary>
/// Physical restaurant table.
/// </summary>
public class RestaurantTable : BaseEntity
{
    public string TableNumber   { get; set; } = string.Empty;  // e.g., "T01", "VIP-1"
    public int Capacity         { get; set; }                   // Max seated guests
    public TableStatus Status   { get; set; } = TableStatus.Available;
    public string? Section      { get; set; }                   // e.g., "Indoor", "Outdoor", "VIP"
    public string? Notes        { get; set; }

    // Navigation
    public virtual ICollection<Order> Orders { get; set; } = [];
}

/// <summary>
/// The central billing / order entity.
/// One order = one bill = one receipt.
/// 
/// WHY store pre-calculated totals on the Order?
/// Snapshots the pricing at time of sale. If menu prices change later,
/// historical orders still show the correct amounts paid. Reports are
/// calculated from stored totals, not re-derived.
/// </summary>
public class Order : BaseEntity
{
    public string OrderNumber   { get; set; } = string.Empty;  // Human-readable: "ORD-20240706-0001"
    public OrderType OrderType  { get; set; }
    public OrderStatus Status   { get; set; } = OrderStatus.Pending;

    // Table / Waiter (DineIn only)
    public Guid? TableId        { get; set; }
    public Guid? WaiterId       { get; set; }   // FK → User
    public int GuestCount       { get; set; } = 1;

    // Customer (TakeAway / Delivery)
    public Guid? CustomerId     { get; set; }
    public string? CustomerName { get; set; }   // Quick entry without customer record
    public string? CustomerPhone { get; set; }
    public string? DeliveryAddress { get; set; }
    public Guid? RiderId        { get; set; }   // FK → User (for delivery)

    // Cashier / Billing
    public Guid CashierId       { get; set; }   // FK → User (who processed the bill)

    // Financial snapshot (computed at time of checkout)
    public decimal SubTotal         { get; set; }   // Sum of all item totals
    public decimal DiscountAmount   { get; set; }   // Calculated discount in Rs.
    public decimal GstAmount        { get; set; }   // Calculated GST in Rs.
    public decimal ServiceCharge    { get; set; }   // Calculated service charge in Rs.
    public decimal DeliveryCharge   { get; set; }   // For delivery orders
    public decimal RoundOff         { get; set; }   // +/- rounding cents
    public decimal GrandTotal       { get; set; }   // Final payable amount

    // Discount details
    public DiscountType DiscountType { get; set; } = DiscountType.Percentage;
    public decimal DiscountValue     { get; set; }  // % or Rs. amount

    // Timestamps
    public DateTime? PaidAt     { get; set; }
    public DateTime? KotPrintedAt { get; set; }
    public string? Notes        { get; set; }
    public string? KitchenNotes { get; set; }

    // Navigation
    public virtual RestaurantTable? Table  { get; set; }
    public virtual User? Waiter            { get; set; }
    public virtual User? Cashier           { get; set; }
    public virtual Customer? Customer      { get; set; }
    public virtual ICollection<OrderItem> Items { get; set; } = [];
    public virtual ICollection<Payment> Payments { get; set; } = [];
}

/// <summary>
/// A single line item within an order.
/// </summary>
public class OrderItem : BaseEntity
{
    public Guid OrderId         { get; set; }
    public Guid MenuItemId      { get; set; }
    public string ItemName      { get; set; } = string.Empty;   // Snapshot of name at time of sale
    public decimal UnitPrice    { get; set; }                   // Snapshot of price at time of sale
    public int Quantity         { get; set; } = 1;
    public decimal Discount     { get; set; } = 0;
    public decimal GstPercent   { get; set; } = 0;
    public decimal LineTotal    { get; set; }                   // (UnitPrice × Qty) - Discount + GST
    public string? SpecialInstructions { get; set; }           // e.g., "No onion, extra spicy"
    public bool SentToKitchen   { get; set; } = false;
    public DateTime? SentAt     { get; set; }

    // Navigation
    public virtual Order? Order          { get; set; }
    public virtual MenuItem? MenuItem    { get; set; }
    public virtual ICollection<OrderItemModifier> Modifiers { get; set; } = [];
}

/// <summary>
/// Item modifiers (add-ons / customizations): Extra Cheese, No Onion, Large, Spicy, etc.
/// </summary>
public class OrderItemModifier : BaseEntity
{
    public Guid OrderItemId     { get; set; }
    public string Name          { get; set; } = string.Empty;   // e.g., "Extra Cheese"
    public decimal ExtraPrice   { get; set; } = 0;

    // Navigation
    public virtual OrderItem? OrderItem { get; set; }
}

/// <summary>
/// A single payment transaction against an order.
/// Supports split payments (multiple records per order).
/// </summary>
public class Payment : BaseEntity
{
    public Guid OrderId         { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount       { get; set; }
    public string? Reference    { get; set; }   // Card approval code, mobile wallet txn ID
    public DateTime PaidAt      { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual Order? Order { get; set; }
}

/// <summary>
/// Customer profile for loyalty, history, and delivery address management.
/// </summary>
public class Customer : BaseEntity
{
    public string Name          { get; set; } = string.Empty;
    public string? Phone        { get; set; }
    public string? Email        { get; set; }
    public string? Address      { get; set; }
    public string? GstNumber    { get; set; }   // NTN for corporate customers
    public int LoyaltyPoints    { get; set; } = 0;
    public DateTime? DateOfBirth { get; set; }
    public string? Notes        { get; set; }

    // Navigation
    public virtual ICollection<Order> Orders { get; set; } = [];
}

/// <summary>
/// Inventory ingredient / raw material.
/// </summary>
public class Ingredient : BaseEntity
{
    public string Name          { get; set; } = string.Empty;
    public string Unit           { get; set; } = string.Empty;  // kg, litre, piece, etc.
    public decimal CurrentStock { get; set; } = 0;
    public decimal LowStockThreshold { get; set; } = 10;
    public Guid? SupplierId     { get; set; }

    public bool IsLowStock => CurrentStock <= LowStockThreshold;

    // Navigation
    public virtual Supplier? Supplier { get; set; }
    public virtual ICollection<StockMovement> StockMovements { get; set; } = [];
    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = [];
}

/// <summary>
/// Recipe — links a MenuItem to the Ingredients it consumes.
/// When an item is ordered, its ingredients are auto-deducted from stock.
/// </summary>
public class RecipeIngredient : BaseEntity
{
    public Guid MenuItemId      { get; set; }
    public Guid IngredientId    { get; set; }
    public decimal Quantity     { get; set; }   // How much of the ingredient per 1 serving

    // Navigation
    public virtual MenuItem? MenuItem    { get; set; }
    public virtual Ingredient? Ingredient { get; set; }
}

/// <summary>
/// Records every stock movement (in / out / adjustment / wastage).
/// Immutable — never updated, only new records added.
/// Enables full audit trail and stock reconstruction.
/// </summary>
public class StockMovement : BaseEntity
{
    public Guid IngredientId        { get; set; }
    public StockMovementType Type   { get; set; }
    public decimal Quantity         { get; set; }      // Positive = in, Negative = out
    public decimal CostPerUnit      { get; set; }
    public string? Notes            { get; set; }
    public Guid? OrderId            { get; set; }      // Link to order if consumption
    public Guid RecordedByUserId    { get; set; }

    // Navigation
    public virtual Ingredient? Ingredient { get; set; }
}

/// <summary>
/// Supplier for ingredients / inventory.
/// </summary>
public class Supplier : BaseEntity
{
    public string Name          { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone        { get; set; }
    public string? Email        { get; set; }
    public string? Address      { get; set; }
    public string? NTN          { get; set; }   // National Tax Number

    // Navigation
    public virtual ICollection<Ingredient> Ingredients { get; set; } = [];
}

/// <summary>
/// Employee attendance record (clock-in / clock-out).
/// </summary>
public class AttendanceRecord : BaseEntity
{
    public Guid UserId          { get; set; }
    public DateTime ClockIn     { get; set; }
    public DateTime? ClockOut   { get; set; }
    public ShiftType Shift      { get; set; }
    public string? Notes        { get; set; }

    // Navigation
    public virtual User? User { get; set; }
}

/// <summary>
/// Application-wide settings (stored in DB so they persist across machines/reinstalls).
/// Single row: Id = well-known Guid.
/// </summary>
public class AppSettings : BaseEntity
{
    public string RestaurantName    { get; set; } = "My Restaurant";
    public string? Address          { get; set; }
    public string? Phone            { get; set; }
    public string? Email            { get; set; }
    public string? Website          { get; set; }
    public string? GstNumber        { get; set; }   // STRN / NTN
    public string? LogoPath         { get; set; }
    public decimal DefaultGstPercent { get; set; } = 16;
    public decimal DefaultServiceChargePercent { get; set; } = 5;
    public bool IsTaxInclusive      { get; set; } = false;  // GST included in price or added on top
    public string? ReceiptFooterMessage { get; set; }
    public string? KitchenPrinterName { get; set; }
    public PaperSize DefaultPaperSize { get; set; } = PaperSize.Width80mm;
    public string ThemeMode          { get; set; } = "Dark";  // "Dark" | "Light"
    public string Currency           { get; set; } = "PKR";
    public string CurrencySymbol     { get; set; } = "Rs.";
}
