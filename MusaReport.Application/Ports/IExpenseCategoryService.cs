using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Ports
{
    public interface IExpenseCategoryService
    {
        Task<List<ExpenseCategory>> GetAllAsync();
        Task CreateAsync(string name, MovementType type);
        Task DeleteAsync(Guid id);
        Task UpdateNameAsync(Guid id, string newName);
        Task ActivateAsync(Guid id);
    }
}
