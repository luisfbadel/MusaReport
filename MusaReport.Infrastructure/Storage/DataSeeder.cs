using MusaReport.Application.Ports;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Infrastructure.Storage
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(
            IExpenseCategoryRepository categoryRepository)
        {
            var categories = await categoryRepository.GetAllAsync();

            if (!categories.Any(c => c.Name == "Ventas"))
            {
                await categoryRepository.AddAsync(
                    new ExpenseCategory("Ventas", MovementType.Income));
            }

            if (!categories.Any(c => c.Name == "Comisiones"))
            {
                await categoryRepository.AddAsync(
                    new ExpenseCategory("Comisiones", MovementType.Cost));
            }
        }
    }
}
