using MusaReport.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Entities;

public class ExpenseCategory
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Name { get; private set; } = string.Empty;

    public MovementType Type { get; private set; }

    public bool IsActive { get; private set; } = true;

    public ExpenseCategory(string name, MovementType type)
    {
        SetName(name);
        Type = type;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nombre requerido");

        Name = name.Trim();
    }

    public void Deactivate()
    {
        if (!IsActive)
            return; // evita operaciones innecesarias

        IsActive = false;
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
    }
}
