using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Application.Ports;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels
{
    public partial class ExpenseCategoryViewModel : ObservableObject
    {
        private readonly IExpenseCategoryService _service;

        public ExpenseCategoryViewModel(IExpenseCategoryService service)
        {
            _service = service;
        }

        [ObservableProperty] private string name = string.Empty;
        [ObservableProperty] private MovementType selectedType = MovementType.Expense;
        [ObservableProperty] private string searchText = string.Empty;

        partial void OnNameChanged(string value)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        partial void OnSelectedTypeChanged(MovementType value)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        public List<MovementType> Types => new()
        {
            MovementType.Expense,
            MovementType.Cost
        };


        public ObservableCollection<ExpenseCategory> Categories { get; set; } = new();

        public IEnumerable<ExpenseCategory> FilteredCategories =>
            string.IsNullOrWhiteSpace(SearchText)
                ? Categories
                : Categories.Where(x => x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        partial void OnSearchTextChanged(string value)
        {
            OnPropertyChanged(nameof(FilteredCategories));
        }

        public bool CanSave =>
            !string.IsNullOrWhiteSpace(Name) &&
            Name.Length >= 3;

        // 🔹 CARGAR
        [RelayCommand]
        public async Task LoadAsync()
        {
            var data = await _service.GetAllAsync();

            Categories.Clear();
            foreach (var c in data)
                Categories.Add(c);

            OnPropertyChanged(nameof(FilteredCategories));
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            await _service.CreateAsync(Name, SelectedType);

            Name = string.Empty;
            SelectedType = MovementType.Expense;

            await LoadAsync();
        }

        [RelayCommand]
        public async Task EditAsync(ExpenseCategory category)
        {
            var dialog = new ContentDialog
            {
                Title = "Editar Categoría",
                Content = new TextBox { Text = category.Name },
                PrimaryButtonText = "Guardar",
                CloseButtonText = "Cancelar",
                XamlRoot = App.MainWindow.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                var newName = ((TextBox)dialog.Content).Text;

                await _service.UpdateNameAsync(category.Id, newName);
                await LoadAsync();
            }
        }

        [RelayCommand]
        public async Task ToggleActiveAsync(ExpenseCategory category)
        {
            if (category.IsActive)
                await _service.DeleteAsync(category.Id); // desactiva
            else
                await _service.ActivateAsync(category.Id); // activa

            await LoadAsync();
        }

        [RelayCommand]
        public async Task DeleteAsync(ExpenseCategory category)
        {
            var dialog = new ContentDialog
            {
                Title = "Confirmar eliminación",
                Content = $"¿Seguro que deseas eliminar '{category.Name}'?",
                PrimaryButtonText = "Eliminar",
                CloseButtonText = "Cancelar",
                XamlRoot = App.MainWindow.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result != ContentDialogResult.Primary)
                return;

            await _service.DeleteAsync(category.Id);
            await LoadAsync();
        }
    }
}
