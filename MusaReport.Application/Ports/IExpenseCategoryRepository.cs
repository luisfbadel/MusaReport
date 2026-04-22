using MusaReport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Ports
{
    public interface IExpenseCategoryRepository
    {
        Task<List<ExpenseCategory>> GetActiveAsync();
        Task AddAsync(ExpenseCategory category);
        Task<ExpenseCategory> GetByNameAsync(string name);
        Task<List<ExpenseCategory>> GetAllAsync();
    }
}
