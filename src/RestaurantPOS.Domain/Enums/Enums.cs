namespace RestaurantPOS.Domain.Enums;

/// <summary>
/// System user roles — controls permission gates throughout the application.
/// Integer values are stored in the DB as discriminators.
/// </summary>
public enum UserRole
{
    Admin   = 1,   // Full system access including settings and user management
    Manager = 2,   // All operations + reports, cannot manage users
    Cashier = 3,   // Billing, orders, receipts only
    Waiter  = 4    // Table orders and KOT printing only
}

/// <summary>
/// How the order is fulfilled.
/// Determines which workflow the billing engine follows.
/// </summary>
public enum OrderType
{
    DineIn  = 1,   // Table assigned, served in restaurant
    TakeAway = 2,  // Counter pickup, no table
    Delivery = 3   // Dispatched to customer address
}

/// <summary>
/// Lifecycle of an order from creation to completion.
/// WHY finite state machine: prevents invalid transitions (e.g., Paid → Preparing).
/// </summary>
public enum OrderStatus
{
    Pending    = 1,   // Created, not yet confirmed
    Confirmed  = 2,   // Sent to kitchen (KOT printed)
    Preparing  = 3,   // Kitchen is cooking
    Ready      = 4,   // Ready for pickup or serving
    Served     = 5,   // Delivered to table
    Paid       = 6,   // Payment complete, receipt printed
    Cancelled  = 7,   // Voided (requires manager authorization if items in kitchen)
    OnHold     = 8    // Bill placed on hold (e.g., waiting for customer)
}

/// <summary>
/// Physical state of a restaurant table.
/// Drives the table map color-coding on the floor plan view.
/// </summary>
public enum TableStatus
{
    Available = 1,   // Green — can accept new dine-in order
    Occupied  = 2,   // Red — has active order
    Reserved  = 3,   // Yellow — advance booking
    Cleaning  = 4    // Blue — being cleaned after order completion
}

/// <summary>
/// Payment methods accepted at the POS.
/// Multiple methods can be used for a single bill (split payment).
/// </summary>
public enum PaymentMethod
{
    Cash        = 1,
    Card        = 2,   // Debit / Credit card (POS terminal)
    JazzCash    = 3,   // Mobile wallet
    EasyPaisa   = 4,   // Mobile wallet
    BankTransfer = 5   // Direct bank transfer (corporate accounts)
}

/// <summary>
/// How a discount is applied to an order.
/// </summary>
public enum DiscountType
{
    Percentage = 1,   // e.g., 10% off total
    Fixed      = 2    // e.g., Rs. 100 off
}

/// <summary>
/// Delivery order lifecycle.
/// </summary>
public enum DeliveryStatus
{
    Pending    = 1,   // Order placed, rider not yet assigned
    Assigned   = 2,   // Rider assigned
    PickedUp   = 3,   // Rider collected from restaurant
    Delivered  = 4,   // Customer received
    Failed     = 5,   // Delivery attempt failed
    Returned   = 6    // Returned to restaurant
}

/// <summary>
/// Inventory transaction direction.
/// </summary>
public enum StockMovementType
{
    StockIn     = 1,   // Purchase / receive goods
    StockOut    = 2,   // Manual withdrawal
    Consumption = 3,   // Auto-deducted by order (recipe-based)
    Wastage     = 4,   // Spoilage / breakage
    Adjustment  = 5    // Manual correction
}

/// <summary>
/// Menu item availability states.
/// </summary>
public enum ItemAvailability
{
    Available     = 1,
    OutOfStock    = 2,
    Discontinued  = 3
}

/// <summary>
/// Receipt / thermal printer paper size.
/// Determines character width for formatting.
/// </summary>
public enum PaperSize
{
    Width58mm = 58,
    Width80mm = 80
}

/// <summary>
/// Shift period for employee scheduling.
/// </summary>
public enum ShiftType
{
    Morning   = 1,   // 08:00–16:00
    Afternoon = 2,   // 14:00–22:00
    Night     = 3    // 20:00–04:00
    // Custom shifts are stored as strings in Employee.ShiftNotes
}
