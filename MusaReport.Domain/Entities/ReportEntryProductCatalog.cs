using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Entities
{
    public sealed class ReportEntryProductCatalog
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid ReportEntryId { get; set; }
        public ReportEntry ReportEntry { get; set; } = null!;

        public Guid ProductId { get; set; }

        public string ProductNameSnapshot { get; set; } = string.Empty;

        public decimal PriceSnapshot { get; set; }

        public int Quantity { get; set; }

        public decimal TotalValue { get; set; }
    }
}
