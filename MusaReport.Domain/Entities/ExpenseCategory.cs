using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Entities;
public class ExpenseCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
