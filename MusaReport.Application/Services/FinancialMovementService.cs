using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace MusaReport.Application.Services
{
    public class FinancialMovementService : IFinancialMovementService
    {
        private readonly IFinancialMovementRepository _financialRepository;
        private readonly IExpenseCategoryRepository _categoryRepository;

        public FinancialMovementService(IFinancialMovementRepository financialRepository,
                                        IExpenseCategoryRepository categoryRepository)
        {
            _financialRepository = financialRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task GenerateFromReportEntry(ReportEntry reportEntry)
        {
            if ((reportEntry.Services == null || !reportEntry.Services.Any()) &&
               (reportEntry.Products == null || !reportEntry.Products.Any()))
                return;

            var serviceCategory = await _categoryRepository.GetByNameAsync("Servicios");
            
            var commissionCategory = await _categoryRepository.GetByNameAsync("Comisiones");

            var movementDate = reportEntry.ServiceDate.ToDateTime(reportEntry.StartTime);

            var serviceIncome = reportEntry.Services?
                .Sum(x => x.PriceSnapshot) ?? 0;

            var productIncome = reportEntry.Products?
                .Sum(p => p.Quantity * p.PriceSnapshot) ?? 0;

            var totalIncome = serviceIncome + productIncome;

            var totalCommission = reportEntry.Services?
                .Sum(x => x.ProfessionalShareSnapshot) ?? 0;

            var parts = new List<string>();

            if (serviceIncome > 0)
                parts.Add("Servicios");

            if (productIncome > 0)
                parts.Add("Productos");

            var incomeObservation = parts.Any()
                ? $"Venta de {string.Join(" y ", parts)}"
                : "Venta";

            if (totalIncome > 0)
            {
                var income = new FinancialMovement(
                    movementDate,
                    totalIncome,
                    MovementType.Income,
                    serviceCategory.Id,
                    incomeObservation,
                    MovementOrigin.System,
                    reportEntry.Id
                );

                await _financialRepository.AddAsync(income);
            }

            if (totalCommission > 0)
            {
                var cost = new FinancialMovement(
                    movementDate,
                    totalCommission,
                    MovementType.Cost,
                    commissionCategory.Id,
                    "Comisión estilista",
                    MovementOrigin.System,
                    reportEntry.Id
                );

                await _financialRepository.AddAsync(cost);
            }
        }
    }
}
