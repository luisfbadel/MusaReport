using MusaReport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Ports
{
    public interface IFinancialMovementRepository
    {
        Task AddAsync(FinancialMovement movement);
        Task<List<FinancialMovement>> GetByMonthAsync(int year, int month);
        Task<List<FinancialMovement>> GetByDateRangeAsync(DateTime from, DateTime to);
    }
}
