using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;

namespace MusaReport.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IFinancialMovementRepository _financialRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ExpenseService(
        IExpenseRepository expenseRepository,
        IFinancialMovementRepository financialRepository,
        IUnitOfWork unitOfWork)
    {
        _expenseRepository = expenseRepository;
        _financialRepository = financialRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(Expense expense)
    {
        // 1️⃣ Guardar gasto
        await _expenseRepository.AddAsync(expense);

        // 2️⃣ Crear movimiento financiero
        var movement = new FinancialMovement(
            expense.Date,
            expense.Amount,
            expense.Type,
            expense.ExpenseCategoryId,
            expense.Observation,
            MovementOrigin.Manual
        );

        await _financialRepository.AddAsync(movement);
        await _unitOfWork.SaveChangesAsync();
    }
}
