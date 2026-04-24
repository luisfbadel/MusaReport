using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IFinancialMovementRepository _financialRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExpenseCategoryRepository _categoryRepository;

    public ExpenseService(
        IExpenseRepository expenseRepository,
        IFinancialMovementRepository financialRepository,
        IExpenseCategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _expenseRepository = expenseRepository;
        _financialRepository = financialRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(Expense expense)
    {
        var category = await _categoryRepository.GetByIdAsync(expense.ExpenseCategoryId)
            ?? throw new Exception("Categoría inválida");

        expense.Type = category.Type;

        await _expenseRepository.AddAsync(expense);

        var movement = new FinancialMovement(
            expense.Date,
            expense.Amount,
            category.Type, 
            expense.ExpenseCategoryId,
            expense.Observation,
            MovementOrigin.Manual
        );

        await _financialRepository.AddAsync(movement);
        await _unitOfWork.SaveChangesAsync();
    }
}
