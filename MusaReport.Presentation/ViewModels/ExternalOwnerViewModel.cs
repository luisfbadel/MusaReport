using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels
{
    public partial class ExternalOwnerViewModel : ObservableObject
    {
        private readonly ExternalOwnerService _service;
        private readonly INavigationService _nav;

        private List<ExternalOwner> _all = new();

        public ObservableCollection<ExternalOwner> Items { get; } = new();

        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string? phone;

        [ObservableProperty]
        private string? email;

        [ObservableProperty]
        private string commissionText = "0";

        [ObservableProperty]
        private string? errorMessage;

        public ExternalOwnerViewModel(
            ExternalOwnerService service,
            INavigationService nav)
        {
            _service = service;
            _nav = nav;
        }

        public bool CanSave =>
            !string.IsNullOrWhiteSpace(Name) &&
            decimal.TryParse(CommissionText, out var c) &&
            c > 0 &&
            c <= 100;

        partial void OnNameChanged(string value)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        partial void OnCommissionTextChanged(string value)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            _all = (await _service.GetAllAsync()).ToList();

            Items.Clear();
            foreach (var i in _all)
                Items.Add(i);
        }

        [RelayCommand]
        public async Task AddAsync()
        {
            ErrorMessage = null;

            if (!CanSave)
            {
                ErrorMessage = "Nombre y comisión válida son obligatorios.";
                return;
            }

            if (!decimal.TryParse(CommissionText, out var commission))
            {
                ErrorMessage = "Comisión inválida.";
                return;
            }

            try
            {
                await _service.AddAsync(Name, Phone, Email, commission);

                ClearForm();

                await LoadAsync();

                _nav.NavigateTo("products");
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        [RelayCommand]
        public void Cancel()
        {
            ClearForm();
            _nav.NavigateTo("products");
        }

        [RelayCommand]
        public void BackToProducts()
        {
            _nav.NavigateTo("products");
        }

        private void ClearForm()
        {
            Name = "";
            Phone = null;
            Email = null;
            CommissionText = "0";
            ErrorMessage = null;

            OnPropertyChanged(nameof(CanSave));
        }
    }
}