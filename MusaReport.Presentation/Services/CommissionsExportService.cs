using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace MusaReport.Presentation.Services;

public sealed class CommissionsExportService
{
    private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("es-CO");

    public async Task ExportLocalPdfAsync(
        IReadOnlyList<Models.CommissionRow> rows,
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default)
    {
        if (rows.Count == 0) return;

        var file = await PickSaveFileAsync(
            suggestedName: $"Comisiones_Local_{from:yyyyMMdd}_{to:yyyyMMdd}.pdf",
            fileType: ".pdf",
            mime: "application/pdf");

        if (file is null) return;

        var bytes = BuildLocalPdf(rows, from, to);

        await WriteBytesAsync(file, bytes, ct);
    }

    public async Task ExportProfessionalPdfAsync(
        IReadOnlyList<Models.CommissionRow> rows,
        string professionalName,
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default)
    {
        if (rows.Count == 0) return;

        var safeName = MakeSafeFileName(professionalName);
        var file = await PickSaveFileAsync(
            suggestedName: $"Comisiones_{safeName}_{from:yyyyMMdd}_{to:yyyyMMdd}.pdf",
            fileType: ".pdf",
            mime: "application/pdf");

        if (file is null) return;

        var bytes = BuildProfessionalPdf(rows, professionalName, from, to);

        await WriteBytesAsync(file, bytes, ct);
    }

    public async Task ExportLocalExcelAsync(
        IReadOnlyList<Models.CommissionRow> rows,
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default)
    {
        if (rows.Count == 0) return;

        var file = await PickSaveFileAsync(
            suggestedName: $"Comisiones_Local_{from:yyyyMMdd}_{to:yyyyMMdd}.xlsx",
            fileType: ".xlsx",
            mime: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        if (file is null) return;

        var bytes = BuildLocalExcel(rows, from, to);

        await WriteBytesAsync(file, bytes, ct);
    }

    public async Task ExportProfessionalExcelAsync(
        IReadOnlyList<Models.CommissionRow> rows,
        string professionalName,
        DateOnly from,
        DateOnly to,
        CancellationToken ct = default)
    {
        if (rows.Count == 0) return;

        var safeName = MakeSafeFileName(professionalName);
        var file = await PickSaveFileAsync(
            suggestedName: $"Comisiones_{safeName}_{from:yyyyMMdd}_{to:yyyyMMdd}.xlsx",
            fileType: ".xlsx",
            mime: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        if (file is null) return;

        var bytes = BuildProfessionalExcel(rows, professionalName, from, to);

        await WriteBytesAsync(file, bytes, ct);
    }

    private byte[] BuildLocalPdf(IReadOnlyList<Models.CommissionRow> rows, DateOnly from, DateOnly to)
    {
        var gross = rows.Sum(x => x.Price);
        var pro = rows.Sum(x => x.ProfessionalShare);
        var local = rows.Sum(x => x.LocalShare);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(24);
                page.Size(PageSizes.A4.Landscape());
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("Comisiones - Local").FontSize(16).SemiBold();

                    col.Item().Text($"Rango: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}")
                       .Style(TextStyle.Default.FontColor(Colors.Grey.Darken2));

                    col.Item().PaddingTop(8).Row(r =>
                    {
                        r.RelativeItem().Text($"Bruto: {gross.ToString("C0", _culture)}");
                        r.RelativeItem().Text($"Comisión: {pro.ToString("C0", _culture)}");
                        r.RelativeItem().Text($"Local: {local.ToString("C0", _culture)}");
                    });
                });

                page.Content().PaddingTop(12).Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.ConstantColumn(80);
                        cols.ConstantColumn(60);
                        cols.ConstantColumn(60);
                        cols.RelativeColumn();
                        cols.RelativeColumn();
                        cols.RelativeColumn();
                        cols.ConstantColumn(70);
                        cols.ConstantColumn(60);
                        cols.ConstantColumn(80);
                        cols.ConstantColumn(80);
                    });

                    static IContainer CellStyle(IContainer c) =>
                        c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(4).PaddingHorizontal(4);

                    table.Header(h =>
                    {
                        h.Cell().Element(CellStyle).Text("Fecha").SemiBold();
                        h.Cell().Element(CellStyle).Text("Inicio").SemiBold();
                        h.Cell().Element(CellStyle).Text("Fin").SemiBold();
                        h.Cell().Element(CellStyle).Text("Profesional").SemiBold();
                        h.Cell().Element(CellStyle).Text("Cliente").SemiBold();
                        h.Cell().Element(CellStyle).Text("Servicio").SemiBold();
                        h.Cell().Element(CellStyle).AlignRight().Text("Precio").SemiBold();
                        h.Cell().Element(CellStyle).AlignRight().Text("%").SemiBold();
                        h.Cell().Element(CellStyle).AlignRight().Text("Comisión").SemiBold();
                        h.Cell().Element(CellStyle).AlignRight().Text("Local").SemiBold();
                    });

                    foreach (var r in rows.OrderBy(x => x.DateText).ThenBy(x => x.StartTime))
                    {
                        table.Cell().Element(CellStyle).Text(r.DateText);
                        table.Cell().Element(CellStyle).Text(r.StartTime);
                        table.Cell().Element(CellStyle).Text(r.EndTime);
                        table.Cell().Element(CellStyle).Text(r.Professional);
                        table.Cell().Element(CellStyle).Text(r.Client);
                        table.Cell().Element(CellStyle).Text(r.ServiceName);
                        table.Cell().Element(CellStyle).AlignRight().Text(r.Price.ToString("C0", _culture));
                        table.Cell().Element(CellStyle).AlignRight().Text(r.CommissionRateText);
                        table.Cell().Element(CellStyle).AlignRight().Text(r.ProfessionalShare.ToString("C0", _culture));
                        table.Cell().Element(CellStyle).AlignRight().Text(r.LocalShare.ToString("C0", _culture));
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Generado: ")
                        .Style(TextStyle.Default.FontSize(9).FontColor(Colors.Grey.Darken2));

                    text.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
                        .Style(TextStyle.Default.FontSize(9));
                });
            });
        }).GeneratePdf();
    }

    private byte[] BuildProfessionalPdf(IReadOnlyList<Models.CommissionRow> rows, string professionalName, DateOnly from, DateOnly to)
    {
        var total = rows.Sum(x => x.Price);
        var commission = rows.Sum(x => x.ProfessionalShare);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(24);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text($"Comisiones - {professionalName}").FontSize(16).SemiBold();

                    col.Item().Text($"Rango: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}")
                       .Style(TextStyle.Default.FontColor(Colors.Grey.Darken2));

                    col.Item().PaddingTop(8).Row(r =>
                    {
                        r.RelativeItem().Text($"Total servicios: {total.ToString("C0", _culture)}");
                        r.RelativeItem().Text($"Total comisión: {commission.ToString("C0", _culture)}");
                    });
                });

                page.Content().PaddingTop(12).Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.ConstantColumn(80);
                        cols.ConstantColumn(60);
                        cols.ConstantColumn(60);
                        cols.RelativeColumn();
                        cols.RelativeColumn();
                        cols.ConstantColumn(80);
                        cols.ConstantColumn(80);
                    });

                    static IContainer CellStyle(IContainer c) =>
                        c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(4).PaddingHorizontal(4);

                    table.Header(h =>
                    {
                        h.Cell().Element(CellStyle).Text("Fecha").SemiBold();
                        h.Cell().Element(CellStyle).Text("Inicio").SemiBold();
                        h.Cell().Element(CellStyle).Text("Fin").SemiBold();
                        h.Cell().Element(CellStyle).Text("Cliente").SemiBold();
                        h.Cell().Element(CellStyle).Text("Servicio").SemiBold();
                        h.Cell().Element(CellStyle).AlignRight().Text("Precio").SemiBold();
                        h.Cell().Element(CellStyle).AlignRight().Text("Comisión").SemiBold();
                    });

                    foreach (var r in rows.OrderBy(x => x.DateText).ThenBy(x => x.StartTime))
                    {
                        table.Cell().Element(CellStyle).Text(r.DateText);
                        table.Cell().Element(CellStyle).Text(r.StartTime);
                        table.Cell().Element(CellStyle).Text(r.EndTime);
                        table.Cell().Element(CellStyle).Text(r.Client);
                        table.Cell().Element(CellStyle).Text(r.ServiceName);
                        table.Cell().Element(CellStyle).AlignRight().Text(r.Price.ToString("C0", _culture));
                        table.Cell().Element(CellStyle).AlignRight().Text(r.ProfessionalShare.ToString("C0", _culture));
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Generado: ")
                        .Style(TextStyle.Default.FontSize(9).FontColor(Colors.Grey.Darken2));

                    text.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
                        .Style(TextStyle.Default.FontSize(9));
                });
            });
        }).GeneratePdf();
    }

    private byte[] BuildLocalExcel(IReadOnlyList<Models.CommissionRow> rows, DateOnly from, DateOnly to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Comisiones Local");

        ws.Cell(1, 1).Value = "Comisiones - Local";
        ws.Cell(2, 1).Value = $"Rango: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}";

        var headers = new[]
        {
            "Fecha","Inicio","Fin","Profesional","Cliente","Servicio","Precio","% Comisión","Comisión","Local"
        };

        for (int i = 0; i < headers.Length; i++)
            ws.Cell(4, i + 1).Value = headers[i];

        int row = 5;
        foreach (var r in rows.OrderBy(x => x.DateText).ThenBy(x => x.StartTime))
        {
            ws.Cell(row, 1).Value = r.DateText;
            ws.Cell(row, 2).Value = r.StartTime;
            ws.Cell(row, 3).Value = r.EndTime;
            ws.Cell(row, 4).Value = r.Professional;
            ws.Cell(row, 5).Value = r.Client;
            ws.Cell(row, 6).Value = r.ServiceName;
            ws.Cell(row, 7).Value = (double)r.Price;
            ws.Cell(row, 8).Value = r.CommissionRateText;
            ws.Cell(row, 9).Value = (double)r.ProfessionalShare;
            ws.Cell(row, 10).Value = (double)r.LocalShare;
            row++;
        }

        ws.Cell(row + 1, 6).Value = "Totales:";
        ws.Cell(row + 1, 7).Value = (double)rows.Sum(x => x.Price);
        ws.Cell(row + 1, 9).Value = (double)rows.Sum(x => x.ProfessionalShare);
        ws.Cell(row + 1, 10).Value = (double)rows.Sum(x => x.LocalShare);

        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private byte[] BuildProfessionalExcel(IReadOnlyList<Models.CommissionRow> rows, string professionalName, DateOnly from, DateOnly to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Comisiones Profesional");

        ws.Cell(1, 1).Value = $"Comisiones - {professionalName}";
        ws.Cell(2, 1).Value = $"Rango: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}";

        var headers = new[] { "Fecha", "Inicio", "Fin", "Cliente", "Servicio", "Precio", "Comisión" };
        for (int i = 0; i < headers.Length; i++)
            ws.Cell(4, i + 1).Value = headers[i];

        int row = 5;
        foreach (var r in rows.OrderBy(x => x.DateText).ThenBy(x => x.StartTime))
        {
            ws.Cell(row, 1).Value = r.DateText;
            ws.Cell(row, 2).Value = r.StartTime;
            ws.Cell(row, 3).Value = r.EndTime;
            ws.Cell(row, 4).Value = r.Client;
            ws.Cell(row, 5).Value = r.ServiceName;
            ws.Cell(row, 6).Value = (double)r.Price;
            ws.Cell(row, 7).Value = (double)r.ProfessionalShare;
            row++;
        }

        ws.Cell(row + 1, 5).Value = "Totales:";
        ws.Cell(row + 1, 6).Value = (double)rows.Sum(x => x.Price);
        ws.Cell(row + 1, 7).Value = (double)rows.Sum(x => x.ProfessionalShare);

        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private static async Task WriteBytesAsync(StorageFile file, byte[] bytes, CancellationToken ct)
    {
        using var stream = await file.OpenStreamForWriteAsync();
        stream.SetLength(0);
        await stream.WriteAsync(bytes.AsMemory(0, bytes.Length), ct);
        await stream.FlushAsync(ct);
    }

    private static string MakeSafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "Profesional" : cleaned.Trim();
    }

    private static async Task<StorageFile?> PickSaveFileAsync(string suggestedName, string fileType, string mime)
    {
        var picker = new FileSavePicker();
        picker.SuggestedFileName = suggestedName;
        picker.FileTypeChoices.Add(mime, new List<string> { fileType });

        var hwnd = WindowNative.GetWindowHandle(App.MainWindow);
        InitializeWithWindow.Initialize(picker, hwnd);

        return await picker.PickSaveFileAsync();
    }
}