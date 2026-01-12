using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels;

public partial class ServicesViewModel : ObservableObject
{
    private readonly ServiceCatalogService _service;

    private List<ServiceCatalog> _all = new();
    private Guid? _editingId;

    public ObservableCollection<ServiceCatalog> Services { get; } = new();

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string? description;
    [ObservableProperty] private string? category;

    [ObservableProperty] private string durationHoursText = "0";
    [ObservableProperty] private string durationMinutesPartText = "30";

    [ObservableProperty] private string priceText = "0";

    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private ServiceCatalog? selected;
    [ObservableProperty] private string searchText = string.Empty;

    [ObservableProperty] private bool isDetailsOpen;
    [ObservableProperty] private bool isEditing;

    public bool IsFormReadOnly => IsDetailsOpen && !IsEditing;

    public Visibility ShowAddButtonVisibility => (!IsDetailsOpen && !IsEditing) ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ShowExitButtonVisibility => (IsDetailsOpen && !IsEditing) ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ShowSaveButtonVisibility => (IsDetailsOpen && IsEditing) ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ShowCancelEditButtonVisibility => (IsDetailsOpen && IsEditing) ? Visibility.Visible : Visibility.Collapsed;

    public bool CanAdd => ValidateInputs(out _);
    public bool CanSave => CanAdd;

    public ServicesViewModel(ServiceCatalogService service)
    {
        _service = service;
    }

    partial void OnNameChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnDurationHoursTextChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnDurationMinutesPartTextChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnPriceTextChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }

    partial void OnSearchTextChanged(string value) => ApplyFilterAndSort();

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

    [RelayCommand]
    public async Task LoadAsync()
    {
        _all = (await _service.GetAllAsync()).ToList();
        ApplyFilterAndSort();
    }

    private void ApplyFilterAndSort()
    {
        var q = (SearchText ?? "").Trim();

        IEnumerable<ServiceCatalog> query = _all;

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(s =>
                (s.Name?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (s.Category?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        query = query.OrderBy(s => s.Category ?? "").ThenBy(s => s.Name ?? "");

        Services.Clear();
        foreach (var item in query)
            Services.Add(item);
    }

    public string FormatDuration(int totalMinutes)
    {
        var h = totalMinutes / 60;
        var m = totalMinutes % 60;

        if (h <= 0) return $"{m} min";
        if (m == 0) return $"{h} h";
        return $"{h} h {m} min";
    }

    public string FormatPrice(decimal price) => $"$ {price:N0} COP";

    [RelayCommand]
    public async Task AddAsync()
    {
        ErrorMessage = null;

        if (!ValidateInputs(out var msg))
        {
            ErrorMessage = msg;
            return;
        }

        try
        {
            var totalMinutes = ParseTotalMinutes();
            var price = ParsePrice();

            await _service.AddAsync(Name, Description, totalMinutes, price, Category);

            ClearForm();
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public void OpenDetails(ServiceCatalog? item)
    {
        if (item is null) return;

        Selected = item;
        LoadFromEntity(item);
        _editingId = null;
        IsEditing = false;
        IsDetailsOpen = true;
        ErrorMessage = null;
    }

    [RelayCommand]
    public void StartEdit(ServiceCatalog? item)
    {
        if (item is null) return;

        Selected = item;
        LoadFromEntity(item);
        _editingId = item.Id;
        IsDetailsOpen = true;
        IsEditing = true;
        ErrorMessage = null;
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
    public void CancelEdit()
    {
        if (Selected is null)
        {
            ExitDetails();
            return;
        }

        LoadFromEntity(Selected);
        _editingId = null;
        IsEditing = false;
        ErrorMessage = null;
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        ErrorMessage = null;

        if (!IsEditing || _editingId is null)
            return;

        if (!ValidateInputs(out var msg))
        {
            ErrorMessage = msg;
            return;
        }

        try
        {
            var totalMinutes = ParseTotalMinutes();
            var price = ParsePrice();

            await _service.UpdateAsync(_editingId.Value, Name, Description, totalMinutes, price, Category);

            await LoadAsync();

            var refreshed = _all.FirstOrDefault(x => x.Id == _editingId.Value);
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
    public async Task DeleteItemAsync(ServiceCatalog? item)
    {
        if (item is null) return;

        await _service.DeleteAsync(item.Id);
        await LoadAsync();

        if (Selected?.Id == item.Id)
            ExitDetails();
    }

    private void LoadFromEntity(ServiceCatalog s)
    {
        Name = s.Name ?? "";
        Description = s.Description;
        Category = s.Category;

        var h = s.DurationMinutes / 60;
        var m = s.DurationMinutes % 60;

        DurationHoursText = h.ToString(CultureInfo.InvariantCulture);
        DurationMinutesPartText = m.ToString(CultureInfo.InvariantCulture);

        PriceText = s.Price.ToString("0.##", CultureInfo.CurrentCulture);
    }

    private void ClearForm()
    {
        Name = "";
        Description = null;
        Category = null;
        DurationHoursText = "0";
        DurationMinutesPartText = "30";
        PriceText = "0";
    }

    private bool ValidateInputs(out string message)
    {
        message = "";

        if (string.IsNullOrWhiteSpace(Name))
        {
            message = "Completa nombre, duración (horas/minutos) y precio (COP).";
            return false;
        }

        if (!int.TryParse(DurationHoursText, out var h) || h < 0)
        {
            message = "Duración (horas) inválida.";
            return false;
        }

        if (!int.TryParse(DurationMinutesPartText, out var m) || m < 0 || m > 59)
        {
            message = "Duración (minutos) inválida.";
            return false;
        }

        if (h == 0 && m == 0)
        {
            message = "La duración no puede ser 0.";
            return false;
        }

        if (!decimal.TryParse(PriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out var p) || p < 0)
        {
            message = "Precio inválido.";
            return false;
        }

        return true;
    }

    private int ParseTotalMinutes()
    {
        var h = int.Parse(DurationHoursText);
        var m = int.Parse(DurationMinutesPartText);
        return (h * 60) + m;
    }

    private decimal ParsePrice()
    {
        return decimal.Parse(PriceText, NumberStyles.Number, CultureInfo.CurrentCulture);
    }
}