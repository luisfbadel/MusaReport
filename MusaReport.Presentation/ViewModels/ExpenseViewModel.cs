using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels
{
    public partial class ExpenseViewModel : ObservableObject
    {
        private readonly IExpenseService _expenseService;
        private readonly IExpenseCategoryService _categoryService;

        public ObservableCollection<ExpenseCategory> Categories { get; set; } = new();

        public ExpenseViewModel(
            IExpenseService expenseService,
            IExpenseCategoryService categoryService)
        {
            _expenseService = expenseService;
            _categoryService = categoryService;

            Date = DateTimeOffset.Now;
        }

        [ObservableProperty] private DateTimeOffset date;
        [ObservableProperty] private ExpenseCategory? selectedCategory;
        [ObservableProperty] private string observation = string.Empty;
        [ObservableProperty] private string amount = "0";
        [ObservableProperty] private string? errorMessage;

        partial void OnSelectedCategoryChanged(ExpenseCategory? value)
            => OnPropertyChanged(nameof(CanSave));

        partial void OnObservationChanged(string value)
            => OnPropertyChanged(nameof(CanSave));

        partial void OnAmountChanged(string value)
            => OnPropertyChanged(nameof(CanSave));


        public async Task LoadAsync()
        {
            var categories = await _categoryService.GetAllAsync();

            Categories.Clear();

            foreach (var c in categories
                .Where(x => x.IsActive &&
                       (x.Type == MovementType.Cost ||
                        x.Type == MovementType.Expense)))
            {
                Categories.Add(c);
            }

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

            if (SelectedCategory == null)
            {
                ErrorMessage = "Debe seleccionar una categoría.";
                return;
            }

            try
            {
                var expense = new Expense
                {
                    Date = Date.DateTime,
                    ExpenseCategoryId = SelectedCategory.Id,
                    Observation = Observation,
                    Amount = parsedAmount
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

            OnPropertyChanged(nameof(CanSave));
        }

        [RelayCommand]
        public void Cancel()
        {
            ErrorMessage = null;
            ClearForm();
        }

        public bool CanSave =>
            SelectedCategory != null &&
            !string.IsNullOrWhiteSpace(Observation) &&
            decimal.TryParse(Amount, out var parsed) &&
            parsed > 0;
    }
}