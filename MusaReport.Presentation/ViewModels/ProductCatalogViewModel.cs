using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Presentation.Models;
using MusaReport.Presentation.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels;

public partial class ProductCatalogViewModel : ObservableObject
{
    private readonly ProductCatalogService _service;
    private readonly ExternalOwnerService _externalOwners;
    private readonly INavigationService _nav;
    private List<ProductCatalog> _allProducts = new();
    private Guid? _editingId;
    public ObservableCollection<ProductCatalog> Products { get; } = new();
    public ObservableCollection<ExternalOwner> ExternalOwners { get; } = new();

    public IReadOnlyList<Option<OwnerType>> OwnerTypeOptions { get; } =
    new List<Option<OwnerType>>
    {
        new(OwnerType.Local, "Local"),
        new(OwnerType.External, "Externo")
    };

    [ObservableProperty] private Option<OwnerType>? selectedOwnerTypeOption;
    [ObservableProperty] private ExternalOwner? selectedExternalOwner;

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string? description;
    [ObservableProperty] private string priceText = "0";

    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private ProductCatalog? selected;
    [ObservableProperty] private string searchText = string.Empty;

    [ObservableProperty] private bool isDetailsOpen;
    [ObservableProperty] private bool isEditing;

    [ObservableProperty] private string newOwnerName = "";
    [ObservableProperty] private string? newOwnerPhone;
    [ObservableProperty] private string? newOwnerEmail;
    [ObservableProperty] private string newOwnerCommissionText = "100";

    public bool IsFormReadOnly => IsDetailsOpen && !IsEditing;
    public bool IsExternal => SelectedOwnerTypeOption?.Value == OwnerType.External;

    public Visibility ShowAddButtonVisibility => (!IsDetailsOpen && !IsEditing)
        ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ShowExitButtonVisibility => (IsDetailsOpen && !IsEditing)
        ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ShowSaveButtonVisibility => (IsDetailsOpen && IsEditing)
        ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ShowCancelEditButtonVisibility => (IsDetailsOpen && IsEditing)
        ? Visibility.Visible : Visibility.Collapsed;

    public bool CanAdd =>
        !string.IsNullOrWhiteSpace(Name) &&
        TryParsePrice(out var p) &&
        p > 0 &&
        (
            SelectedOwnerTypeOption?.Value == OwnerType.Local ||
            (SelectedOwnerTypeOption?.Value == OwnerType.External && SelectedExternalOwner != null)
        );

    public bool CanSave => CanAdd;

    public ProductCatalogViewModel(ProductCatalogService service,
    ExternalOwnerService externalOwners, INavigationService nav)
    {
        _service = service;
        _externalOwners = externalOwners;
        _nav = nav;

        SelectedOwnerTypeOption = OwnerTypeOptions.First(x => x.Value == OwnerType.Local);
    }

    partial void OnNameChanged(string value)
    {
        OnPropertyChanged(nameof(CanAdd));
        OnPropertyChanged(nameof(CanSave));
    }
    partial void OnSelectedOwnerTypeOptionChanged(Option<OwnerType>? value)
    {
        OnPropertyChanged(nameof(IsExternal));

        if (value?.Value == OwnerType.Local)
            SelectedExternalOwner = null;

        OnPropertyChanged(nameof(CanAdd));
    }

    partial void OnPriceTextChanged(string value)
    {
        OnPropertyChanged(nameof(CanAdd));
        OnPropertyChanged(nameof(CanSave));
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    partial void OnIsDetailsOpenChanged(bool value)
    {
        OnPropertyChanged(nameof(IsFormReadOnly));
        OnPropertyChanged(nameof(ShowAddButtonVisibility));
        OnPropertyChanged(nameof(ShowExitButtonVisibility));
        OnPropertyChanged(nameof(ShowSaveButtonVisibility));
        OnPropertyChanged(nameof(ShowCancelEditButtonVisibility));
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsFormReadOnly));
        OnPropertyChanged(nameof(ShowAddButtonVisibility));
        OnPropertyChanged(nameof(ShowExitButtonVisibility));
        OnPropertyChanged(nameof(ShowSaveButtonVisibility));
        OnPropertyChanged(nameof(ShowCancelEditButtonVisibility));
    }

    partial void OnSelectedExternalOwnerChanged(ExternalOwner? value)
    {
        OnPropertyChanged(nameof(CommissionText));
        OnPropertyChanged(nameof(CanAdd));
        OnPropertyChanged(nameof(CanSave));
    }

    [RelayCommand]
    public async Task OpenNewExternalOwnerDialog()
    {
        if (App.MainWindow.Content is not FrameworkElement root)
            return;

        var dialog = (ContentDialog)root.FindName("NewOwnerDialog");

        if (dialog is null)
            return;

        var result = await dialog.ShowAsync();

        if (result == ContentDialogResult.Primary)
        {
            await CreateExternalOwnerAsync();
        }
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        _allProducts = (await _service.GetAllAsync()).ToList();
        var owners = (await _externalOwners.GetAllAsync()).ToList();

        ExternalOwners.Clear();
        foreach (var o in owners)
            ExternalOwners.Add(o);
        ApplyFilter();

        OnPropertyChanged(nameof(CanAdd));
    }

    private void ApplyFilter()
    {
        var q = (SearchText ?? "").Trim();

        IEnumerable<ProductCatalog> query = _allProducts;

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(x =>
                x.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                (x.Description ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        query = query.OrderBy(x => x.Name);

        Products.Clear();
        foreach (var item in query)
            Products.Add(item);
    }

    [RelayCommand]
    public async Task AddAsync()
    {
        ErrorMessage = null;

        if (!CanAdd)
        {
            ErrorMessage = "Nombre y precio válido son obligatorios.";
            return;
        }

        if (!TryParsePrice(out var price))
        {
            ErrorMessage = "Precio inválido.";
            return;
        }

        try
        {
            await _service.AddAsync(Name, Description, price,
            SelectedOwnerTypeOption?.Value ?? OwnerType.Local,
            SelectedExternalOwner?.Id);

            ClearForm();
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public Task OpenDetailsAsync(ProductCatalog? item)
    {
        if (item is null) return Task.CompletedTask;

        Selected = item;
        LoadFromEntity(item);

        _editingId = null;
        IsEditing = false;
        IsDetailsOpen = true;
        ErrorMessage = null;

        return Task.CompletedTask;
    }

    [RelayCommand]
    public void GoToExternalOwners()
    {
        _nav.NavigateTo("externalOwners");
    }

    [RelayCommand]
    public Task StartEditAsync(ProductCatalog? item)
    {
        if (item is null) return Task.CompletedTask;

        Selected = item;
        LoadFromEntity(item);

        _editingId = item.Id;
        IsDetailsOpen = true;
        IsEditing = true;
        ErrorMessage = null;

        return Task.CompletedTask;
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (!IsEditing || _editingId is null) return;

        if (!TryParsePrice(out var price))
        {
            ErrorMessage = "Precio inválido.";
            return;
        }

        try
        {
            await _service.UpdateAsync(_editingId.Value, Name, Description, price,
            SelectedOwnerTypeOption?.Value ?? OwnerType.Local,
            SelectedExternalOwner?.Id);

            await LoadAsync();

            var refreshed = _allProducts.FirstOrDefault(x => x.Id == _editingId);
            if (refreshed is not null)
                Selected = refreshed;

            IsEditing = false;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public async Task DeleteItemAsync(ProductCatalog? item)
    {
        if (item is null) return;

        await _service.DeleteAsync(item.Id);
        await LoadAsync();

        if (Selected?.Id == item.Id)
            ExitDetails();
    }

    [RelayCommand]
    public void ExitDetails()
    {
        Selected = null;
        _editingId = null;
        IsEditing = false;
        IsDetailsOpen = false;
        ErrorMessage = null;
        ClearForm();
    }

    [RelayCommand]
    public async Task CancelEditAsync()
    {
        if (Selected is null)
        {
            ExitDetails();
            return;
        }

        await OpenDetailsAsync(Selected);
    }

    public async Task CreateExternalOwnerAsync()
    {
        if (!decimal.TryParse(NewOwnerCommissionText, out var commission))
        {
            ErrorMessage = "Comisión inválida.";
            return;
        }

        try
        {
            await _externalOwners.AddAsync(
                NewOwnerName,
                NewOwnerPhone,
                NewOwnerEmail,
                commission
            );

            // recargar lista
            var owners = (await _externalOwners.GetAllAsync()).ToList();

            ExternalOwners.Clear();
            foreach (var o in owners)
                ExternalOwners.Add(o);

            // limpiar
            NewOwnerName = "";
            NewOwnerPhone = null;
            NewOwnerEmail = null;
            NewOwnerCommissionText = "100";

            var newOwner = owners.LastOrDefault();

            if (newOwner != null)
            {
                SelectedExternalOwner = newOwner;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
    private void LoadFromEntity(ProductCatalog p)
    {
        Name = p.Name ?? "";
        Description = p.Description;
        PriceText = p.Price.ToString("0.##", CultureInfo.InvariantCulture);
        SelectedOwnerTypeOption = OwnerTypeOptions.First(x => x.Value == p.OwnerType);
        SelectedExternalOwner = ExternalOwners.FirstOrDefault(x => x.Id == p.OwnerId);

    }

    public string CommissionText =>
        SelectedExternalOwner is null
            ? ""
            : $"{SelectedExternalOwner.CommissionRate:N0}%";

    private void ClearForm()
    {
        Name = "";
        Description = null;
        PriceText = "0";

        SelectedOwnerTypeOption = OwnerTypeOptions.First(x => x.Value == OwnerType.Local);
        SelectedExternalOwner = null;
    }

    private bool TryParsePrice(out decimal price)
    {
        price = 0;
        var raw = (PriceText ?? "").Trim().Replace(",", ".");
        return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out price);
    }
}