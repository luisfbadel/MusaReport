using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using MusaReport.Application.Models;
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

public partial class ReportsCreateViewModel : ObservableObject
{
    private readonly ReportService _reports;
    private readonly ProfessionalService _professionals;
    private readonly ClientService _clients;
    private readonly ServiceCatalogService _services;
    private readonly ProductCatalogService _products;
    private readonly INavigationService _nav;

    private List<Professional> _allPros = new();
    private List<Client> _allClients = new();
    private List<ServiceCatalog> _allServices = new();
    private List<ProductCatalog> _allProducts = new();

    public ObservableCollection<Professional> ProfessionalSuggestions { get; } = new();
    public ObservableCollection<Client> ClientSuggestions { get; } = new();
    public ObservableCollection<ServiceCatalog> ServiceSuggestions { get; } = new();
    public ObservableCollection<ProductCatalog> ProductSuggestions { get; } = new();
    public ObservableCollection<ProductCatalog> Products { get; } = new();
    public ObservableCollection<ServiceCatalog> SelectedServices { get; } = new();
    public ObservableCollection<SelectedProductItem> SelectedProducts { get; } = new();

    [ObservableProperty] private string professionalSearch = "";
    [ObservableProperty] private string clientSearch = "";
    [ObservableProperty] private string serviceSearch = "";
    [ObservableProperty] private string productSearch = "";

    [ObservableProperty] private Professional? selectedProfessional;
    [ObservableProperty] private Client? selectedClient;

    [ObservableProperty] private DateTimeOffset selectedDate = DateTimeOffset.Now;
    [ObservableProperty] private TimeSpan startTime = new TimeSpan(9, 0, 0);

    [ObservableProperty] private PaymentMethod selectedPaymentMethod = PaymentMethod.Cash;
    [ObservableProperty] private BookingSource selectedBookingSource = BookingSource.NoAppointment;

    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;

    public IReadOnlyList<Option<PaymentMethod>> PaymentMethodOptions { get; } =
        new List<Option<PaymentMethod>>
        {
            new(PaymentMethod.NequiTransfer,        "Transferencia Nequi"),
            new(PaymentMethod.BancolombiaTransfer,  "Transferencia Bancolombia"),
            new(PaymentMethod.Cash,                 "Efectivo"),
            new(PaymentMethod.Card,                 "Tarjeta"),
        };

    public IReadOnlyList<Option<BookingSource>> BookingSourceOptions { get; } =
        new List<Option<BookingSource>>
        {
            new(BookingSource.NoAppointment, "Sin cita"),
            new(BookingSource.WhatsApp,      "WhatsApp"),
            new(BookingSource.Instagram,     "Instagram"),
            new(BookingSource.PlaniApp,      "PlaniApp"),
        };

    [ObservableProperty] private Option<PaymentMethod>? selectedPaymentMethodOption;
    [ObservableProperty] private Option<BookingSource>? selectedBookingSourceOption;

    public decimal TotalValue =>
    SelectedServices.Sum(x => x.Price)
    + SelectedProducts.Sum(x => x.Total);
    public int TotalMinutes => SelectedServices.Sum(x => x.DurationMinutes);

    public TimeSpan EndTime => StartTime.Add(TimeSpan.FromMinutes(TotalMinutes));

    public string SelectedProfessionalText => SelectedProfessional?.FullName ?? "";
    public string SelectedClientText => SelectedClient?.FullName ?? "";

    public string TotalMinutesText
    {
        get
        {
            var total = TotalMinutes;
            var h = total / 60;
            var m = total % 60;

            if (h <= 0) return $"{m} min";
            if (m == 0) return $"{h} h";
            return $"{h} h {m} min";
        }
    }

    public string TotalValueText
        => $"$ {TotalValue:N0} COP";

    public string EndTimeText
    {
        get
        {
            var dt = DateTime.Today.Add(EndTime);
            var raw = dt.ToString("h:mm tt", CultureInfo.InvariantCulture); 
            return raw.Replace("AM", "a. m.").Replace("PM", "p. m.");
        }
    }

    public bool CanSave =>
        SelectedProfessional is not null &&
        SelectedClient is not null &&
        (
            SelectedServices?.Any() == true ||
            SelectedProducts?.Any() == true
        );

    public ReportsCreateViewModel(
        ReportService reports,
        ProfessionalService professionals,
        ClientService clients,
        ServiceCatalogService services,
        ProductCatalogService products,
        INavigationService nav)
    {
        _reports = reports;
        _professionals = professionals;
        _clients = clients;
        _services = services;
        _products = products;
        _nav = nav;

        SelectedPaymentMethodOption = PaymentMethodOptions.First(x => x.Value == PaymentMethod.Cash);
        SelectedBookingSourceOption = BookingSourceOptions.First(x => x.Value == BookingSource.NoAppointment);
        SelectedPaymentMethod = SelectedPaymentMethodOption.Value;
        SelectedBookingSource = SelectedBookingSourceOption.Value;

        SelectedServices.CollectionChanged += (_, __) =>
        {
            OnPropertyChanged(nameof(TotalValue));
            OnPropertyChanged(nameof(TotalMinutes));
            OnPropertyChanged(nameof(EndTime));

            OnPropertyChanged(nameof(TotalMinutesText));
            OnPropertyChanged(nameof(TotalValueText));
            OnPropertyChanged(nameof(EndTimeText));

            OnPropertyChanged(nameof(CanSave));
        };

        SelectedProducts.CollectionChanged += (_, __) =>
        {
            OnPropertyChanged(nameof(TotalValue));
            OnPropertyChanged(nameof(TotalMinutes)); // aunque sea 0
            OnPropertyChanged(nameof(EndTime));

            OnPropertyChanged(nameof(TotalMinutesText));
            OnPropertyChanged(nameof(TotalValueText));
            OnPropertyChanged(nameof(EndTimeText));

            OnPropertyChanged(nameof(CanSave));
        };
    }

    partial void OnSelectedProfessionalChanged(Professional? value)
    {
        OnPropertyChanged(nameof(CanSave));
        OnPropertyChanged(nameof(SelectedProfessionalText));
    }

    partial void OnSelectedClientChanged(Client? value)
    {
        OnPropertyChanged(nameof(CanSave));
        OnPropertyChanged(nameof(SelectedClientText));
    }

    partial void OnStartTimeChanged(TimeSpan value)
    {
        OnPropertyChanged(nameof(EndTime));
        OnPropertyChanged(nameof(EndTimeText));
    }

    partial void OnSelectedPaymentMethodOptionChanged(Option<PaymentMethod>? value)
    {
        if (value is null) return;
        SelectedPaymentMethod = value.Value;
    }

    partial void OnSelectedBookingSourceOptionChanged(Option<BookingSource>? value)
    {
        if (value is null) return;
        SelectedBookingSource = value.Value;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            _allPros = (await _professionals.GetAllAsync()).ToList();
            _allClients = (await _clients.GetAllAsync()).ToList();
            _allServices = (await _services.GetAllAsync()).ToList();
            _allProducts = (await _products.GetAllAsync()).ToList();

            ApplyProfessionalSuggestions("");
            ApplyClientSuggestions("");
            ApplyServiceSuggestions("");
            ApplyProductSuggestions("");
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void ApplyProfessionalSuggestions(string text)
    {
        ProfessionalSuggestions.Clear();

        foreach (var p in FilterBy(text, _allPros, x => $"{x.FullName} {x.DocumentNumber} {x.Email} {x.Phone}")
            .Take(30))
        {
            ProfessionalSuggestions.Add(p);
        }
    }

    public void ApplyClientSuggestions(string text)
    {
        ClientSuggestions.Clear();

        foreach (var c in FilterBy(text, _allClients, x => $"{x.FullName} {x.DocumentNumber} {x.Email} {x.Phone}")
            .Take(30))
        {
            ClientSuggestions.Add(c);
        }
    }

    public void ApplyServiceSuggestions(string text)
    {
        ServiceSuggestions.Clear();

        foreach (var s in FilterBy(text, _allServices, x => $"{x.Name} {x.Category}")
            .Take(30))
        {
            ServiceSuggestions.Add(s);
        }
    }

    public void ApplyProductSuggestions(string text)
    {
        ProductSuggestions.Clear();

        foreach (var p in FilterBy(text, _allProducts, x => $"{x.Name}")
            .Take(30))
        {
            ProductSuggestions.Add(p);
        }
    }
    private static IEnumerable<T> FilterBy<T>(string text, IEnumerable<T> source, Func<T, string?> selector)
    {
        var q = (text ?? "").Trim();
        if (string.IsNullOrWhiteSpace(q)) return source;

        return source.Where(x =>
            (selector(x) ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
    }

    [RelayCommand]
    public void AddService(ServiceCatalog? service)
    {
        if (service is null) return;
        if (SelectedServices.Any(x => x.Id == service.Id)) return;

        SelectedServices.Add(service);
        ServiceSearch = "";
    }

    [RelayCommand]
    public void AddProduct(ProductCatalog? product)
    {
        if (product is null) return;

        var existing = SelectedProducts.FirstOrDefault(x => x.ProductId == product.Id);

        if (existing != null)
        {
            existing.Quantity++;

            OnPropertyChanged(nameof(TotalValue));
            OnPropertyChanged(nameof(TotalValueText));

            return;
        }

        SelectedProducts.Add(new SelectedProductItem(product));
        OnPropertyChanged(nameof(TotalValue));
        OnPropertyChanged(nameof(TotalValueText));
        ProductSearch = "";
    }

    [RelayCommand]
    public void RemoveService(ServiceCatalog? service)
    {
        if (service is null) return;

        var existing = SelectedServices.FirstOrDefault(x => x.Id == service.Id);
        if (existing is not null)
            SelectedServices.Remove(existing);
    }

    [RelayCommand]
    public void RemoveProduct(SelectedProductItem? item)
    {
        if (item is null) return;

        if (item.Quantity > 1)
        {
            item.Quantity--;
        }
        else
        {
            SelectedProducts.Remove(item);
        }

        OnPropertyChanged(nameof(TotalValue));
        OnPropertyChanged(nameof(TotalValueText));
    }

    [RelayCommand]
    public void GoToNewClient()
    {
        _nav.NavigateTo("clients");
    }

    [RelayCommand]
    public void SetToday()
    {
        SelectedDate = DateTimeOffset.Now;
    }

    [RelayCommand]
    public void IncreaseProductQuantity(SelectedProductItem? item)
    {
        if (item is null) return;

        item.Quantity++;

        OnPropertyChanged(nameof(TotalValue));
        OnPropertyChanged(nameof(TotalValueText));
    }

    [RelayCommand]
    public void DecreaseProductQuantity(SelectedProductItem? item)
    {
        if (item is null) return;

        if (item.Quantity > 1)
            item.Quantity--;
        else
            SelectedProducts.Remove(item);

        OnPropertyChanged(nameof(TotalValue));
        OnPropertyChanged(nameof(TotalValueText));
    }
    public async Task SaveConfirmedAsync()
    {
        ErrorMessage = null;

        if (!CanSave)
        {
            ErrorMessage = "Completa profesional, cliente y al menos un producto o servicio.";
            return;
        }

        var date = DateOnly.FromDateTime(SelectedDate.DateTime);
        var start = TimeOnly.FromTimeSpan(StartTime);

        var req = new CreateReportRequest
        {
            ProfessionalId = SelectedProfessional!.Id,
            ClientId = SelectedClient!.Id,
            ServiceCatalogIds = SelectedServices.Select(x => x.Id).ToList(),
            Products = SelectedProducts.Select(p => new CreateProductRequest
            {
                ProductId = p.ProductId,
                Quantity = p.Quantity
            }).ToList(),
            ServiceDate = date,
            StartTime = start,
            PaymentMethod = SelectedPaymentMethod,
            BookingSource = SelectedBookingSource
        };

        IsBusy = true;
        try
        {
            await _reports.CreateAsync(req);
            ClearForm();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ClearForm()
    {
        SelectedProfessional = null;
        SelectedClient = null;

        SelectedServices.Clear();
        SelectedProducts.Clear();

        ProfessionalSearch = "";
        ClientSearch = "";
        ServiceSearch = "";

        SelectedDate = DateTimeOffset.Now;
        StartTime = new TimeSpan(9, 0, 0);

        SelectedPaymentMethodOption = PaymentMethodOptions.First(x => x.Value == PaymentMethod.Cash);
        SelectedBookingSourceOption = BookingSourceOptions.First(x => x.Value == BookingSource.NoAppointment);

        SelectedPaymentMethod = SelectedPaymentMethodOption.Value;
        SelectedBookingSource = SelectedBookingSourceOption.Value;

        OnPropertyChanged(nameof(SelectedProfessionalText));
        OnPropertyChanged(nameof(SelectedClientText));

        OnPropertyChanged(nameof(TotalMinutesText));
        OnPropertyChanged(nameof(TotalValueText));
        OnPropertyChanged(nameof(EndTimeText));

        OnPropertyChanged(nameof(CanSave));
    }
}