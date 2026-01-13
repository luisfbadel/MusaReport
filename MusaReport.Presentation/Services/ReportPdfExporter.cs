using MusaReport.Presentation.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MusaReport.Presentation.Services;

public static class ReportPdfExporter
{
    public static void Export(string filePath,
        IReadOnlyList<ReportListRow> rows,
        IReadOnlyList<ReportTotalsTile> totals,
        string title,
        string rangeText,
        string professionalText)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Size(PageSizes.A4.Landscape());
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("MusaReport - Reporte").FontSize(18).SemiBold();
                    col.Item().Text(title).FontSize(12);
                    col.Item().Text($"Rango: {rangeText}");
                    col.Item().Text($"Profesional: {professionalText}");
                    col.Item().LineHorizontal(1);
                });

                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    // Totales
                    col.Item().Text("Totales").FontSize(12).SemiBold();
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(2);
                            c.RelativeColumn(1);
                        });

                        t.Header(h =>
                        {
                            h.Cell().Element(CellHeader).Text("Concepto");
                            h.Cell().Element(CellHeader).AlignRight().Text("Valor");
                        });

                        foreach (var tt in totals)
                        {
                            t.Cell().Element(CellBody).Text(tt.Title);
                            t.Cell().Element(CellBody).AlignRight().Text(tt.Value);
                        }
                    });

                    col.Item().LineHorizontal(1);

                    // Tabla principal
                    col.Item().Text("Registros").FontSize(12).SemiBold();

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(70);   // Fecha
                            columns.ConstantColumn(60);   // Inicio
                            columns.ConstantColumn(60);   // Fin
                            columns.RelativeColumn(1.2f); // Profesional
                            columns.RelativeColumn(1.2f); // Cliente
                            columns.RelativeColumn(2.0f); // Servicios
                            columns.ConstantColumn(70);   // Duración
                            columns.ConstantColumn(80);   // Total
                            columns.ConstantColumn(80);   // Pago
                            columns.ConstantColumn(80);   // Reserva
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeader).Text("Fecha");
                            header.Cell().Element(CellHeader).Text("Inicio");
                            header.Cell().Element(CellHeader).Text("Fin");
                            header.Cell().Element(CellHeader).Text("Profesional");
                            header.Cell().Element(CellHeader).Text("Cliente");
                            header.Cell().Element(CellHeader).Text("Servicios");
                            header.Cell().Element(CellHeader).Text("Duración");
                            header.Cell().Element(CellHeader).AlignRight().Text("Total");
                            header.Cell().Element(CellHeader).Text("Pago");
                            header.Cell().Element(CellHeader).Text("Reserva");
                        });

                        foreach (var r in rows)
                        {
                            table.Cell().Element(CellBody).Text(r.DateText);
                            table.Cell().Element(CellBody).Text(r.StartTime);
                            table.Cell().Element(CellBody).Text(r.EndTime);
                            table.Cell().Element(CellBody).Text(r.Professional);
                            table.Cell().Element(CellBody).Text(r.Client);
                            table.Cell().Element(CellBody).Text(r.Services);
                            table.Cell().Element(CellBody).Text(r.Duration);
                            table.Cell().Element(CellBody).AlignRight().Text(r.TotalValue);
                            table.Cell().Element(CellBody).Text(r.PaymentMethod);
                            table.Cell().Element(CellBody).Text(r.BookingSource);
                        }
                    });
                });

                page.Footer().AlignRight().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        })
        .GeneratePdf(filePath);

        static IContainer CellHeader(IContainer container)
            => container.DefaultTextStyle(x => x.SemiBold())
                        .PaddingVertical(4)
                        .PaddingHorizontal(4)
                        .Background(Colors.Grey.Lighten3)
                        .BorderBottom(1)
                        .BorderColor(Colors.Grey.Lighten1);

        static IContainer CellBody(IContainer container)
            => container.PaddingVertical(3)
                        .PaddingHorizontal(4)
                        .BorderBottom(1)
                        .BorderColor(Colors.Grey.Lighten4);
    }
}