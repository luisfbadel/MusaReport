using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using MusaReport.Application.Exceptions;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Presentation.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels;

public partial class ClientsViewModel : ObservableObject
{
    private readonly ClientService _service;

    private List<Client> _allClients = new();
    private Guid? _editingId;

    public ObservableCollection<Client> Clients { get; } = new();

    [ObservableProperty] private string firstName = string.Empty;
    [ObservableProperty] private string? middleName;

    [ObservableProperty] private string lastName1 = string.Empty;
    [ObservableProperty] private string? lastName2;

    [ObservableProperty] private DocumentType selectedDocumentType = DocumentType.CC;
    [ObservableProperty] private string documentNumber = string.Empty;

    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string phone = string.Empty;

    [ObservableProperty] private string? address;

    [ObservableProperty] private string? errorMessage;

    [ObservableProperty] private Client? selected;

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
        !string.IsNullOrWhiteSpace(Phone);

    public bool CanSave => CanAdd;

    public ClientsViewModel(ClientService service)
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
        _allClients = (await _service.GetAllAsync()).ToList();
        ApplyFilterAndSort();
    }

    private void ApplyFilterAndSort()
    {
        var q = (SearchText ?? "").Trim();

        IEnumerable<Client> query = _allClients;

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(c =>
                (c.FullName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.DocumentNumber?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Email?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (c.Phone?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        query = query
            .OrderBy(c => c.FirstName ?? "")
            .ThenBy(c => c.MiddleName ?? "")
            .ThenBy(c => c.LastName1 ?? "")
            .ThenBy(c => c.LastName2 ?? "");

        Clients.Clear();
        foreach (var item in query)
            Clients.Add(item);
    }

    [RelayCommand]
    public async Task AddAsync()
    {
        ErrorMessage = null;

        if (!CanAdd)
        {
            ErrorMessage = "Completa los campos obligatorios (*) antes de agregar.";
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
                address: Address);

            ClearForm();
            await LoadAsync();
        }
        catch (DuplicateClientException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public void OpenDetails(Client? item)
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
    public void StartEdit(Client? item)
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

        if (!CanSave)
        {
            ErrorMessage = "Completa los campos obligatorios (*) antes de guardar.";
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
                address: Address);

            await LoadAsync();

            var refreshed = _allClients.FirstOrDefault(x => x.Id == _editingId.Value);
            if (refreshed is not null)
                Selected = refreshed;

            IsEditing = false;
        }
        catch (DuplicateClientException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public async Task DeleteItemAsync(Client? item)
    {
        if (item is null) return;

        await _service.DeleteAsync(item.Id);
        await LoadAsync();

        if (Selected?.Id == item.Id)
            ExitDetails();
    }

    private void LoadFromEntity(Client c)
    {
        FirstName = c.FirstName ?? "";
        MiddleName = c.MiddleName;
        LastName1 = c.LastName1 ?? "";
        LastName2 = c.LastName2;
        SelectedDocumentTypeOption = DocumentTypeOptions.First(x => x.Value == c.DocumentType);
        DocumentNumber = c.DocumentNumber ?? "";
        Email = c.Email ?? "";
        Phone = c.Phone ?? "";
        Address = c.Address;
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
    }
}