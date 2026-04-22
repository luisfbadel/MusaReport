using MusaReport.Domain.Entities;

namespace MusaReport.Application.Ports
{
    public interface IExpenseRepository
    {
        Task AddAsync(Expense expense);
    }
}
