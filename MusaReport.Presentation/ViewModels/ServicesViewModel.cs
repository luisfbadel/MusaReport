using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

    public bool CanAdd
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Name)) return false;

            if (!int.TryParse(DurationHoursText, out var h) || h < 0) return false;
            if (!int.TryParse(DurationMinutesPartText, out var m) || m < 0 || m > 59) return false;
            if (h == 0 && m == 0) return false;

            if (!decimal.TryParse(PriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out var p) || p < 0)
                return false;

            return true;
        }
    }

    public ServicesViewModel(ServiceCatalogService service)
    {
        _service = service;
    }

    partial void OnNameChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnDurationHoursTextChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnDurationMinutesPartTextChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnPriceTextChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnSearchTextChanged(string value) => ApplyFilterAndSort();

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

        if (!CanAdd)
        {
            ErrorMessage = "Completa nombre, duración (horas/minutos) y precio (COP).";
            return;
        }

        try
        {
            int h = int.Parse(DurationHoursText);
            int m = int.Parse(DurationMinutesPartText);
            int totalMinutes = (h * 60) + m;

            decimal price = decimal.Parse(PriceText, NumberStyles.Number, CultureInfo.CurrentCulture);

            await _service.AddAsync(Name, Description, totalMinutes, price, Category);

            Name = "";
            Description = null;
            Category = null;
            DurationHoursText = "0";
            DurationMinutesPartText = "30";
            PriceText = "0";

            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public async Task DeleteSelectedAsync()
    {
        if (Selected is null) return;

        await _service.DeleteAsync(Selected.Id);
        await LoadAsync();
    }
}