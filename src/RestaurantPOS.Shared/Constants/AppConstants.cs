namespace RestaurantPOS.Shared.Constants;

/// <summary>
/// All application-wide constants in one place.
/// WHY: Magic strings scattered across the codebase are a maintenance nightmare.
/// Single source of truth for roles, settings keys, navigation routes, and limits.
/// </summary>
public static class AppConstants
{
    // =========================================================================
    // Application Info
    // =========================================================================
    public const string AppName        = "RestaurantPOS";
    public const string AppVersion     = "1.0.0";
    public const string AppCompany     = "Your Company Name";
    public const string SupportEmail   = "support@restaurantpos.com";

    // =========================================================================
    // User Roles
    // =========================================================================
    public static class Roles
    {
        public const string Admin    = "Admin";
        public const string Manager  = "Manager";
        public const string Cashier  = "Cashier";
        public const string Waiter   = "Waiter";
    }

    // =========================================================================
    // Navigation Routes (used by NavigationService)
    // =========================================================================
    public static class Routes
    {
        public const string Login      = "Login";
        public const string Dashboard  = "Dashboard";
        public const string Categories = "Categories";
        public const string Menu       = "Menu";
        public const string Tables     = "Tables";
        public const string DineIn     = "DineIn";
        public const string TakeAway   = "TakeAway";
        public const string Delivery   = "Delivery";
        public const string Billing    = "Billing";
        public const string KOT        = "KOT";
        public const string Inventory  = "Inventory";
        public const string Reports    = "Reports";
        public const string Customers  = "Customers";
        public const string Employees  = "Employees";
        public const string Settings   = "Settings";
    }

    // =========================================================================
    // Database / Configuration Keys
    // =========================================================================
    public static class ConfigKeys
    {
        public const string ConnectionString = "DefaultConnection";
        public const string LogFilePath      = "Logging:FilePath";
        public const string ThemeMode        = "UI:ThemeMode";
    }

    // =========================================================================
    // Business Rules
    // =========================================================================
    public static class BusinessRules
    {
        public const int MaxMenuItems          = 200;
        public const int MaxTableCapacity      = 20;
        public const int MaxDiscountPercent    = 100;
        public const int DefaultGstPercent     = 16;   // PKR GST standard
        public const int DefaultServiceCharge  = 5;    // %
        public const int LowStockThreshold     = 10;   // units
        public const int LoyaltyPointsPerRupee = 1;
        public const int MaxItemNameLength     = 100;
        public const int MaxDescriptionLength  = 500;
    }

    // =========================================================================
    // Printing
    // =========================================================================
    public static class Printing
    {
        public const int ReceiptWidth58mm = 32;  // chars per line
        public const int ReceiptWidth80mm = 48;  // chars per line
        public const string KOTHeader     = "*** KITCHEN ORDER TICKET ***";
        public const string ReceiptFooter = "Thank you for dining with us!";
    }

    // =========================================================================
    // Date / Time Formats
    // =========================================================================
    public static class DateFormats
    {
        public const string Display   = "dd MMM yyyy";
        public const string DateTime  = "dd MMM yyyy hh:mm tt";
        public const string Receipt   = "dd/MM/yyyy HH:mm:ss";
        public const string Report    = "MMMM yyyy";
        public const string Timestamp = "yyyyMMddHHmmss";
    }
}
