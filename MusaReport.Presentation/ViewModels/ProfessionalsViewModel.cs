using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Presentation.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels;

public partial class ProfessionalsViewModel : ObservableObject
{
    private readonly ProfessionalService _service;

    private List<Professional> _allProfessionals = new();
    private Guid? _editingId;

    public ObservableCollection<Professional> Professionals { get; } = new();

    [ObservableProperty] private string firstName = string.Empty;
    [ObservableProperty] private string? middleName;

    [ObservableProperty] private string lastName1 = string.Empty;
    [ObservableProperty] private string? lastName2;

    [ObservableProperty] private DocumentType selectedDocumentType = DocumentType.CC;
    [ObservableProperty] private string documentNumber = string.Empty;

    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string phone = string.Empty;

    [ObservableProperty] private string? address;

    [ObservableProperty] private string commissionPercent = "40";

    [ObservableProperty] private string? errorMessage;

    [ObservableProperty] private Professional? selected;

    [ObservableProperty] private string searchText = string.Empty;
    [ObservableProperty] private DocumentTypeOption? selectedDocumentTypeOption;

    [ObservableProperty] private bool isDetailsOpen;
    [ObservableProperty] private bool isEditing;

    public IReadOnlyList<DocumentTypeOption> DocumentTypeOptions { get; } = new List<DocumentTypeOption>
    {
        new(DocumentType.CC, "C.C."),
        new(DocumentType.CE, "C.E."),
        new(DocumentType.TI, "T.I."),
        new(DocumentType.PPT, "PPT"),
        new(DocumentType.Passport, "Pasaporte"),
    };

    public bool IsFormReadOnly => IsDetailsOpen && !IsEditing;
    public bool IsDocumentEditable => !IsDetailsOpen || IsEditing;
    public bool IsDocumentNumberReadOnly => IsDetailsOpen && !IsEditing;

    public Visibility ShowAddButtonVisibility => (!IsDetailsOpen && !IsEditing) ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ShowExitButtonVisibility => (IsDetailsOpen && !IsEditing) ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ShowSaveButtonVisibility => (IsDetailsOpen && IsEditing) ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ShowCancelEditButtonVisibility => (IsDetailsOpen && IsEditing) ? Visibility.Visible : Visibility.Collapsed;

    public bool CanAdd =>
        !string.IsNullOrWhiteSpace(FirstName) &&
        !string.IsNullOrWhiteSpace(LastName1) &&
        !string.IsNullOrWhiteSpace(DocumentNumber) &&
        !string.IsNullOrWhiteSpace(Email) &&
        !string.IsNullOrWhiteSpace(Phone) &&
        TryParseCommission(out var p) &&
        p > 0m && p < 100m;

    public bool CanSave => CanAdd;

    public ProfessionalsViewModel(ProfessionalService service)
    {
        _service = service;
        SelectedDocumentTypeOption = DocumentTypeOptions.First(x => x.Value == DocumentType.CC);
        SelectedDocumentType = SelectedDocumentTypeOption.Value;
    }

    partial void OnFirstNameChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnLastName1Changed(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnDocumentNumberChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnEmailChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnPhoneChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }
    partial void OnCommissionPercentChanged(string value) { OnPropertyChanged(nameof(CanAdd)); OnPropertyChanged(nameof(CanSave)); }

    partial void OnSearchTextChanged(string value) => ApplyFilterAndSort();

    partial void OnSelectedDocumentTypeOptionChanged(DocumentTypeOption? value)
    {
        if (value is null) return;
        SelectedDocumentType = value.Value;
    }

    partial void OnIsDetailsOpenChanged(bool value)
    {
        OnPropertyChanged(nameof(IsFormReadOnly));
        OnPropertyChanged(nameof(IsDocumentEditable));
        OnPropertyChanged(nameof(IsDocumentNumberReadOnly));
        OnPropertyChanged(nameof(ShowAddButtonVisibility));
        OnPropertyChanged(nameof(ShowExitButtonVisibility));
        OnPropertyChanged(nameof(ShowSaveButtonVisibility));
        OnPropertyChanged(nameof(ShowCancelEditButtonVisibility));
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsFormReadOnly));
        OnPropertyChanged(nameof(IsDocumentEditable));
        OnPropertyChanged(nameof(IsDocumentNumberReadOnly));
        OnPropertyChanged(nameof(ShowAddButtonVisibility));
        OnPropertyChanged(nameof(ShowExitButtonVisibility));
        OnPropertyChanged(nameof(ShowSaveButtonVisibility));
        OnPropertyChanged(nameof(ShowCancelEditButtonVisibility));
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        _allProfessionals = (await _service.GetAllAsync()).ToList();
        ApplyFilterAndSort();
    }

    private void ApplyFilterAndSort()
    {
        var q = (SearchText ?? "").Trim();

        IEnumerable<Professional> query = _allProfessionals;

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(p =>
                (p.FullName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.DocumentNumber?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Email?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Phone?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        query = query
            .OrderBy(p => p.FirstName ?? "")
            .ThenBy(p => p.MiddleName ?? "")
            .ThenBy(p => p.LastName1 ?? "")
            .ThenBy(p => p.LastName2 ?? "");

        Professionals.Clear();
        foreach (var item in query)
            Professionals.Add(item);
    }

    [RelayCommand]
    public async Task AddAsync()
    {
        ErrorMessage = null;

        if (!CanAdd)
        {
            ErrorMessage = "Completa los campos obligatorios (*) y un % de comisión válido (1-99).";
            return;
        }

        if (!TryParseCommission(out var percent))
        {
            ErrorMessage = "El % de comisión no es válido.";
            return;
        }

        try
        {
            await _service.AddAsync(
                firstName: FirstName,
                middleName: MiddleName,
                lastName1: LastName1,
                lastName2: LastName2,
                documentType: SelectedDocumentType,
                documentNumber: DocumentNumber,
                email: Email,
                phone: Phone,
                address: Address,
                commissionPercent: percent);

            ClearForm();
            await LoadAsync();
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public async Task OpenDetailsAsync(Professional? item)
    {
        if (item is null) return;

        Selected = item;
        LoadFromEntity(item);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var percent = await _service.GetCommissionPercentForDateAsync(item.Id, today);
        CommissionPercent = percent <= 0 ? "0" : percent.ToString("0.##", CultureInfo.InvariantCulture);

        _editingId = null;
        IsEditing = false;
        IsDetailsOpen = true;
        ErrorMessage = null;
    }

    [RelayCommand]
    public async Task StartEditAsync(Professional? item)
    {
        if (item is null) return;

        Selected = item;
        LoadFromEntity(item);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var percent = await _service.GetCommissionPercentForDateAsync(item.Id, today);
        CommissionPercent = percent <= 0 ? "0" : percent.ToString("0.##", CultureInfo.InvariantCulture);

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
    public async Task CancelEditAsync()
    {
        if (Selected is null)
        {
            ExitDetails();
            return;
        }

        await OpenDetailsAsync(Selected);
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        ErrorMessage = null;

        if (!IsEditing || _editingId is null)
            return;

        if (!CanSave)
        {
            ErrorMessage = "Completa los campos obligatorios (*) y un % de comisión válido (1-99).";
            return;
        }

        if (!TryParseCommission(out var percent))
        {
            ErrorMessage = "El % de comisión no es válido.";
            return;
        }

        try
        {
            await _service.UpdateAsync(
                id: _editingId.Value,
                firstName: FirstName,
                middleName: MiddleName,
                lastName1: LastName1,
                lastName2: LastName2,
                documentType: SelectedDocumentType,
                documentNumber: DocumentNumber,
                email: Email,
                phone: Phone,
                address: Address,
                commissionPercent: percent);

            await LoadAsync();

            var refreshed = _allProfessionals.FirstOrDefault(x => x.Id == _editingId.Value);
            if (refreshed is not null)
                Selected = refreshed;

            IsEditing = false;
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public async Task DeleteItemAsync(Professional? item)
    {
        if (item is null) return;

        await _service.DeleteAsync(item.Id);
        await LoadAsync();

        if (Selected?.Id == item.Id)
            ExitDetails();
    }

    private void LoadFromEntity(Professional p)
    {
        FirstName = p.FirstName ?? "";
        MiddleName = p.MiddleName;
        LastName1 = p.LastName1 ?? "";
        LastName2 = p.LastName2;
        SelectedDocumentTypeOption = DocumentTypeOptions.First(x => x.Value == p.DocumentType);
        DocumentNumber = p.DocumentNumber ?? "";
        Email = p.Email ?? "";
        Phone = p.Phone ?? "";
        Address = p.Address;
    }

    private void ClearForm()
    {
        FirstName = "";
        MiddleName = null;
        LastName1 = "";
        LastName2 = null;
        SelectedDocumentTypeOption = DocumentTypeOptions.First(x => x.Value == DocumentType.CC);
        DocumentNumber = "";
        Email = "";
        Phone = "";
        Address = null;
        CommissionPercent = "40";
    }

    private bool TryParseCommission(out decimal percent)
    {
        percent = 0m;
        var raw = (CommissionPercent ?? "").Trim().Replace(",", ".");
        return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out percent);
    }
}