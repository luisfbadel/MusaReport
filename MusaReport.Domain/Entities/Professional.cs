using MusaReport.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusaReport.Domain.Entities;

public sealed class Professional
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName1 { get; set; } = string.Empty;
    public string? LastName2 { get; set; }
    public DocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    [NotMapped]
    public string FullName =>
        string.Join(" ",
            new[] { FirstName, MiddleName, LastName1, LastName2 }
            .Where(x => !string.IsNullOrWhiteSpace(x)));
    public override string ToString()
        => $"{FullName} - {DocumentType} {DocumentNumber}";
}