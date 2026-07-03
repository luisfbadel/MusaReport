using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Application.Models
{

    public sealed class CreateProductRequest
    {
        public Guid ProductId { get; init; }

        public int Quantity { get; init; }
    }
}
