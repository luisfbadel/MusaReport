using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Entities
{
    public class FinancialMovement
    {
        public Guid Id { get; private set; }

        public DateTime Date { get; private set; }

        public decimal Amount { get; private set; }

        public MovementType Type { get; private set; }

        public Guid ExpenseCategoryId { get; private set; }

        public string Observation { get; private set; }

        public MovementOrigin Origin { get; private set; }

        public Guid? ReferenceId { get; private set; }

        public FinancialMovement(
            DateTime date,
            decimal amount,
            MovementType type,
            Guid expenseCategoryId,
            string observation,
            MovementOrigin origin,
            Guid? referenceId = null)
        {
            if (amount <= 0)
                throw new ArgumentException("Valor del Costo o Gasto debe ser mayor que cero (0)");

            Date = date;
            Amount = amount;
            Type = type;
            ExpenseCategoryId = expenseCategoryId;
            Observation = observation;
            Origin = origin;
            ReferenceId = referenceId;
        }
    }
}
