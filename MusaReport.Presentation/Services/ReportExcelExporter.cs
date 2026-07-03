using ClosedXML.Excel;
using MusaReport.Presentation.Models;
using System.Collections.Generic;
using System.Linq;

namespace MusaReport.Presentation.Services;

public static class ReportExcelExporter
{
    public static void Export(string filePath,
        IReadOnlyList<ReportListRow> rows,
        IReadOnlyList<ReportTotalsTile> totals,
        string title,
        string rangeText,
        string professionalText)
    {
        using var wb = new XLWorkbook();

        var ws = wb.Worksheets.Add("Registros");

        // Header
        ws.Cell(1, 1).Value = "MusaReport - Reporte";
        ws.Cell(2, 1).Value = title;
        ws.Cell(3, 1).Value = $"Rango: {rangeText}";
        ws.Cell(4, 1).Value = $"Profesional: {professionalText}";
        ws.Range(1, 1, 1, 10).Merge().Style.Font.SetBold().Font.SetFontSize(16);
        ws.Range(2, 1, 4, 10).Merge();

        var headerRow = 6;
        var col = 1;

        ws.Cell(headerRow, col++).Value = "Fecha";
        ws.Cell(headerRow, col++).Value = "Inicio";
        ws.Cell(headerRow, col++).Value = "Fin";
        ws.Cell(headerRow, col++).Value = "Profesional";
        ws.Cell(headerRow, col++).Value = "Cliente";
        ws.Cell(headerRow, col++).Value = "Servicios";
        ws.Cell(headerRow, col++).Value = "Duración";
        ws.Cell(headerRow, col++).Value = "Total";
        ws.Cell(headerRow, col++).Value = "Pago";
        ws.Cell(headerRow, col++).Value = "Reserva";

        ws.Range(headerRow, 1, headerRow, 10).Style.Font.SetBold();
        ws.Range(headerRow, 1, headerRow, 10).Style.Fill.SetBackgroundColor(XLColor.LightGray);

        var r = headerRow + 1;

        foreach (var row in rows)
        {
            col = 1;
            ws.Cell(r, col++).Value = row.DateText;
            ws.Cell(r, col++).Value = row.StartTime;
            ws.Cell(r, col++).Value = row.EndTime;
            ws.Cell(r, col++).Value = row.Professional;
            ws.Cell(r, col++).Value = row.Client;
            ws.Cell(r, col++).Value = row.Services;
            ws.Cell(r, col++).Value = row.Duration;
            ws.Cell(r, col++).Value = row.TotalValue;
            ws.Cell(r, col++).Value = row.PaymentMethod;
            ws.Cell(r, col++).Value = row.BookingSource;
            r++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(headerRow);

        var wt = wb.Worksheets.Add("Totales");
        wt.Cell(1, 1).Value = "Totales";
        wt.Cell(1, 1).Style.Font.SetBold().Font.SetFontSize(14);

        wt.Cell(3, 1).Value = "Concepto";
        wt.Cell(3, 2).Value = "Valor";
        wt.Range(3, 1, 3, 2).Style.Font.SetBold();
        wt.Range(3, 1, 3, 2).Style.Fill.SetBackgroundColor(XLColor.LightGray);

        var tr = 4;
        foreach (var t in totals)
        {
            wt.Cell(tr, 1).Value = t.Title;
            wt.Cell(tr, 2).Value = t.Value;
            tr++;
        }

        wt.Columns().AdjustToContents();

        wb.SaveAs(filePath);
    }

    public static void ExportFinancialMovements(
    string filePath,
    IReadOnlyList<FinancialMovementExportRow> rows,
    string title,
    string rangeText)
    {
        using var wb = new XLWorkbook();

        var ws = wb.Worksheets.Add("PyG Detallado");

        ws.Cell(1, 1).Value = "MusaReport - Estado de Resultados";
        ws.Cell(2, 1).Value = $"Rango: {rangeText}";//title;
        //ws.Cell(3, 1).Value = $"Rango: {rangeText}";

        ws.Range(1, 1, 1, 7).Merge().Style.Font.SetBold().Font.SetFontSize(16);
        ws.Range(2, 1, 3, 7).Merge();

        var headerRow = 5;

        ws.Cell(headerRow, 1).Value = "Fecha";
        ws.Cell(headerRow, 2).Value = "Tipo";
        ws.Cell(headerRow, 3).Value = "Categoría";
        ws.Cell(headerRow, 4).Value = "Origen";
        ws.Cell(headerRow, 5).Value = "Valor";
        ws.Cell(headerRow, 6).Value = "Observación";
        ws.Cell(headerRow, 7).Value = "Detalle";

        ws.Range(headerRow, 1, headerRow, 7)
            .Style.Font.SetBold()
            .Fill.SetBackgroundColor(XLColor.LightGray);

        var r = headerRow + 1;

        foreach (var row in rows)
        {
            ws.Cell(r, 1).Value = row.Date;
            ws.Cell(r, 2).Value = row.Type;
            ws.Cell(r, 3).Value = row.Category;
            ws.Cell(r, 4).Value = row.Origin;
            ws.Cell(r, 5).Value = row.Value;
            ws.Cell(r, 6).Value = row.Observation;
            ws.Cell(r, 7).Value = row.Detail;

            r++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(headerRow);

        wb.SaveAs(filePath);
    }
}