using MusaReport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Ports
{
    public interface IExpenseCategoryService
    {
        Task<List<ExpenseCategory>> GetAllAsync();
        Task CreateAsync(string name);
    }
}
