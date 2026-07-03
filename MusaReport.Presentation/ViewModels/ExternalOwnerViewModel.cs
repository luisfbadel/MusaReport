using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Wordprocessing;
using MusaReport.Application.Services;
using MusaReport.Presentation.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Presentation.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels
{
    public partial class ExternalOwnerViewModel : ObservableObject
    {
        private readonly ExternalOwnerService _service;

        private List<ExternalOwner> _all = new();

        public ObservableCollection<ExternalOwner> Items { get; } = new();

        [ObservableProperty] private string name = "";
        [ObservableProperty] private string? phone;
        [ObservableProperty] private string? email;
        [ObservableProperty] private string commissionText = "0";

        [ObservableProperty] private string? errorMessage;

        public ExternalOwnerViewModel(ExternalOwnerService service)
        {
            _service = service;
        }

        public bool CanSave =>
            !string.IsNullOrWhiteSpace(Name) &&
            decimal.TryParse(CommissionText, out var c) &&
            c > 0 && c <= 100;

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

            if (!decimal.TryParse(CommissionText, out var commission))
            {
                ErrorMessage = "Comisión inválida.";
                return;
            }

            try
            {
                await _service.AddAsync(Name, Phone, Email, commission);

                Name = "";
                Phone = null;
                Email = null;
                CommissionText = "0";

                await LoadAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }


    }
}
