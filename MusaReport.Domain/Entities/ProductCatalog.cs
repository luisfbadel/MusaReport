using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Entities
{
    public sealed class ProductCatalog
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public OwnerType OwnerType { get; set; } = OwnerType.Local;
        public Guid? OwnerId { get; set; }
        public ExternalOwner? Owner { get; set; }
    }
}
