using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.WindowsAppSDK.Runtime.Packages;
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

    public IReadOnlyList<DocumentTypeOption> DocumentTypeOptions { get; } = new List<DocumentTypeOption>
    {
        new(DocumentType.CC, "C.C."),
        new(DocumentType.CE, "C.E."),
        new(DocumentType.TI, "T.I."),
        new(DocumentType.PPT, "PPT"),
        new(DocumentType.Passport, "Pasaporte"),
    };

    public bool CanAdd =>
        !string.IsNullOrWhiteSpace(FirstName) &&
        !string.IsNullOrWhiteSpace(LastName1) &&
        !string.IsNullOrWhiteSpace(DocumentNumber) &&
        !string.IsNullOrWhiteSpace(Email) &&
        !string.IsNullOrWhiteSpace(Phone);

    public ClientsViewModel(ClientService service)
    {
        _service = service;
        SelectedDocumentTypeOption = DocumentTypeOptions.First(x => x.Value == DocumentType.CC);
        SelectedDocumentType = SelectedDocumentTypeOption.Value;
    }

    partial void OnFirstNameChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnLastName1Changed(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnDocumentNumberChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnEmailChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnPhoneChanged(string value) => OnPropertyChanged(nameof(CanAdd));

    partial void OnSearchTextChanged(string value) => ApplyFilterAndSort();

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

            FirstName = "";
            MiddleName = null;
            LastName1 = "";
            LastName2 = null;
            SelectedDocumentTypeOption = DocumentTypeOptions.First(x => x.Value == DocumentType.CC);
            DocumentNumber = "";
            Email = "";
            Phone = "";
            Address = null;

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
    public async Task DeleteSelectedAsync()
    {
        if (Selected is null) return;

        await _service.DeleteAsync(Selected.Id);
        await LoadAsync();
    }

    partial void OnSelectedDocumentTypeOptionChanged(DocumentTypeOption? value)
    {
        if (value is null) return;
        SelectedDocumentType = value.Value;
    }
}