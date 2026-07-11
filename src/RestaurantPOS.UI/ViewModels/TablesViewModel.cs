using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Application.Interfaces.Repositories;
using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Domain.Entities;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Shared.Constants;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantPOS.UI.ViewModels;

/// <summary>
/// Controls the floor map of the restaurant, showing tables and handling selection.
/// </summary>
public partial class TablesViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<RestaurantTable> _tables = [];
    [ObservableProperty] private string? _selectedSection;
    [ObservableProperty] private ObservableCollection<string> _sections = [];

    public TablesViewModel(
        INavigationService navigation,
        IUnitOfWork unitOfWork,
        IDialogService dialogService)
    {
        _navigation = navigation;
        _unitOfWork = unitOfWork;
        _dialogService = dialogService;
        PageTitle = "Tables Floor Map";
    }

    public override async Task LoadAsync()
    {
        await ExecuteAsync(async () =>
        {
            var dbTables = await _unitOfWork.Tables.GetAllAsync();
            
            Tables = new ObservableCollection<RestaurantTable>(dbTables.OrderBy(t => t.TableNumber));
            
            // Extract distinct sections for filtering
            var distinctSections = dbTables
                .Select(t => t.Section ?? "General")
                .Distinct()
                .OrderBy(s => s)
                .ToList();
                
            Sections = new ObservableCollection<string>(distinctSections);
            SelectedSection = null; // Default to Show All
        }, "Failed to load tables");
    }

    [RelayCommand]
    private void FilterBySection(string? section)
    {
        SelectedSection = section;
    }

    public ObservableCollection<RestaurantTable> FilteredTables
    {
        get
        {
            if (string.IsNullOrEmpty(SelectedSection))
                return Tables;
                
            return new ObservableCollection<RestaurantTable>(
                Tables.Where(t => (t.Section ?? "General") == SelectedSection)
            );
        }
    }

    partial void OnSelectedSectionChanged(string? value)
    {
        OnPropertyChanged(nameof(FilteredTables));
    }

    [RelayCommand]
    private async Task SelectTable(RestaurantTable table)
    {
        if (table == null) return;

        if (table.Status == TableStatus.Cleaning)
        {
            var clear = await _dialogService.ShowConfirmationAsync(
                "Table Under Cleaning", 
                $"Table {table.TableNumber} is currently being cleaned. Mark as Available?");
            if (clear)
            {
                table.Status = TableStatus.Available;
                _unitOfWork.Tables.Update(table);
                await _unitOfWork.SaveChangesAsync();
                await LoadAsync();
            }
            return;
        }

        // Navigate to Billing and pass the Table ID to start or resume order
        _navigation.NavigateTo(AppConstants.Routes.Billing, table.Id);
    }
}
