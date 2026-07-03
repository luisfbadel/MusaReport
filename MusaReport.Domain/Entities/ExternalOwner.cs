using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Entities
{
    public sealed class ExternalOwner
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public decimal CommissionRate { get; set; } = 100;

        public bool IsActive { get; set; } = true;

        public ICollection<ProductCatalog> Products { get; set; } = new List<ProductCatalog>();
    }
}
