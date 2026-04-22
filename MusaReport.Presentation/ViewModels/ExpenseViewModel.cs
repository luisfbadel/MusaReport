using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MusaReport.Presentation.ViewModels
{
    public partial class ExpenseViewModel : ObservableObject
    {
        private readonly IExpenseService _expenseService;
        private readonly IExpenseCategoryService _categoryService;

        public ObservableCollection<ExpenseCategory> Categories { get; set; } = new();

        public ExpenseViewModel(IExpenseService expenseService,
        IExpenseCategoryService categoryService)
        {
            _expenseService = expenseService;
            _categoryService = categoryService;
            Date = DateTime.Now;
        }

        partial void OnSelectedCategoryChanged(ExpenseCategory? value)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        partial void OnObservationChanged(string value)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        partial void OnAmountChanged(string value)
        {
            OnPropertyChanged(nameof(CanSave));
        }

        [ObservableProperty] private DateTimeOffset date = DateTimeOffset.Now;

        [ObservableProperty] private string newCategoryName = string.Empty;

        [ObservableProperty] private ExpenseCategory? selectedCategory;

        [ObservableProperty] private string observation = string.Empty;

        [ObservableProperty] private string amount = "0";

        [ObservableProperty] private string? errorMessage;
        
        [ObservableProperty] private MovementType selectedType = MovementType.Expense;

        public List<MovementType> Types => new()
        {
            MovementType.Expense,
            MovementType.Cost
        };

        public async Task LoadAsync()
        {
            var categories = await _categoryService.GetAllAsync();

            Categories.Clear();

            foreach (var c in categories)
                Categories.Add(c);

            OnPropertyChanged(nameof(CanSave));
        }

        [RelayCommand]
        public async Task Save()
        {
            ErrorMessage = null;

            if (!CanSave)
            {
                ErrorMessage = "Todos los campos son obligatorios y el valor debe ser válido.";
                return;
            }

            if (!decimal.TryParse(Amount, out var parsedAmount))
            {
                ErrorMessage = "Valor inválido.";
                return;
            }

            try
            {
                var expense = new Expense
                {
                    Date = Date.DateTime,
                    ExpenseCategoryId = SelectedCategory.Id,
                    Observation = Observation,
                    Amount = parsedAmount,
                    Type = SelectedType
                };

                await _expenseService.CreateAsync(expense);

                ClearForm();
                await LoadAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        [RelayCommand]
        public void ClearForm()
        {
            Amount = "0";
            Observation = string.Empty;
            SelectedCategory = null;
            Date = DateTimeOffset.Now;
        }

        [RelayCommand]
        public void Cancel()
        {
            ErrorMessage = null;
            ClearForm();
        }

        [RelayCommand]
        public async Task CreateCategory()
        {
            var dialog = new ContentDialog
            {
                Title = "Nueva Categoría",
                Content = new TextBox
                {
                    PlaceholderText = "Nombre de la categoría"
                },
                PrimaryButtonText = "Guardar",
                CloseButtonText = "Cancelar",
                XamlRoot = App.MainWindow.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                var textBox = (TextBox)dialog.Content;
                var name = textBox.Text;

                if (!string.IsNullOrWhiteSpace(name))
                {
                    await _categoryService.CreateAsync(name);

                    await LoadAsync();
                }
            }
        }

        public bool CanSave =>
        SelectedCategory != null &&
        !string.IsNullOrWhiteSpace(Observation) &&
        decimal.TryParse(Amount, out var parsed) &&
        parsed > 0;
        }

}
