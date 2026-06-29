using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Pos.Services.Impresion;
using Pos.Services.Reportes;

namespace Pos.Services.Pdf;

/// <summary>Genera documentos PDF (factura y reportes) con QuestPDF (licencia Community).</summary>
public class PdfService
{
    private readonly ImpresionService _impresion;
    private readonly ReportesService _reportes;

    static PdfService() => QuestPDF.Settings.License = LicenseType.Community;

    public PdfService(ImpresionService impresion, ReportesService reportes)
    {
        _impresion = impresion;
        _reportes = reportes;
    }

    private static string M(decimal v) => ReciboFormatter.Moneda(v);

    /// <summary>Factura tamaño carta para imprimir en impresora normal o enviar por email.</summary>
    public byte[] Factura(int facturaId)
    {
        var d = _impresion.CargarRecibo(facturaId);
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(t => t.FontSize(10).FontFamily("Segoe UI").FontColor("#1D1D1F"));

                page.Header().Column(col =>
                {
                    col.Item().Text(d.NegocioNombre).Bold().FontSize(20).FontColor("#0071E3");
                    if (!string.IsNullOrWhiteSpace(d.Nit)) col.Item().Text($"NIT: {d.Nit}");
                    if (!string.IsNullOrWhiteSpace(d.Direccion)) col.Item().Text(d.Direccion!);
                    if (!string.IsNullOrWhiteSpace(d.Telefono)) col.Item().Text($"Tel: {d.Telefono}");
                });

                page.Content().PaddingVertical(14).Column(col =>
                {
                    col.Item().PaddingBottom(8).Text($"FACTURA DE VENTA No. {d.NumeroFactura}").Bold().FontSize(14);
                    col.Item().Text($"Fecha: {d.Fecha:dd/MM/yyyy HH:mm}");
                    col.Item().Text($"Cliente: {d.ClienteNombre}");

                    col.Item().PaddingTop(12).Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.ConstantColumn(45); c.RelativeColumn(); c.ConstantColumn(90); c.ConstantColumn(90); });
                        table.Header(h =>
                        {
                            h.Cell().Background("#F5F5F7").Padding(5).Text("Cant").Bold();
                            h.Cell().Background("#F5F5F7").Padding(5).Text("Descripción").Bold();
                            h.Cell().Background("#F5F5F7").Padding(5).AlignRight().Text("V. Unit").Bold();
                            h.Cell().Background("#F5F5F7").Padding(5).AlignRight().Text("Total").Bold();
                        });
                        foreach (var it in d.Items)
                        {
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).Text(it.Cantidad.ToString());
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).Text(it.Nombre);
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).AlignRight().Text(M(it.PrecioUnitario));
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).AlignRight().Text(M(it.Total));
                        }
                    });

                    col.Item().PaddingTop(12).AlignRight().Width(220).Column(t =>
                    {
                        FilaTotal(t, "Base gravable", M(d.Subtotal));
                        if (d.Iva > 0) FilaTotal(t, "IVA", M(d.Iva));
                        if (d.Impoconsumo > 0) FilaTotal(t, "Impoconsumo", M(d.Impoconsumo));
                        if (d.Descuento > 0) FilaTotal(t, "Descuento", "-" + M(d.Descuento));
                        if (d.Propina > 0) FilaTotal(t, "Propina", M(d.Propina));
                        t.Item().PaddingTop(4).LineHorizontal(1).LineColor("#1D1D1F");
                        t.Item().Row(r =>
                        {
                            r.RelativeItem().Text("TOTAL").Bold().FontSize(13);
                            r.ConstantItem(110).AlignRight().Text(M(d.Total)).Bold().FontSize(13);
                        });
                    });

                    col.Item().PaddingTop(10).Text($"Forma de pago: {d.MetodoPago}");
                });

                page.Footer().AlignCenter().Text("¡Gracias por su compra!").FontColor("#86868B");
            });
        }).GeneratePdf();
    }

    private static void FilaTotal(ColumnDescriptor col, string etiqueta, string valor)
    {
        col.Item().Row(r =>
        {
            r.RelativeItem().Text(etiqueta).FontColor("#86868B");
            r.ConstantItem(110).AlignRight().Text(valor);
        });
    }

    /// <summary>Reporte de ventas del periodo (KPIs, productos más vendidos, ventas por método).</summary>
    public byte[] Reporte(DateTime desde, DateTime hasta, string periodoLabel)
    {
        var r = _reportes.Resumen(desde, hasta);
        var productos = _reportes.ProductosMasVendidos(desde, hasta, 20);
        var metodos = _reportes.VentasPorMetodo(desde, hasta);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(t => t.FontSize(10).FontFamily("Segoe UI").FontColor("#1D1D1F"));

                page.Header().Column(col =>
                {
                    col.Item().Text("Reporte de Ventas").Bold().FontSize(18).FontColor("#0071E3");
                    col.Item().Text($"Periodo: {periodoLabel}  ({desde:dd/MM/yyyy} - {hasta.AddDays(-1):dd/MM/yyyy})").FontColor("#86868B");
                });

                page.Content().PaddingVertical(14).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        Kpi(row, "Ventas", M(r.TotalVentas));
                        Kpi(row, "Facturas", r.CantidadFacturas.ToString());
                        Kpi(row, "Ticket prom.", M(r.TicketPromedio));
                        Kpi(row, "Impuestos", M(r.TotalImpuestos));
                        Kpi(row, "Propinas", M(r.TotalPropinas));
                    });

                    col.Item().PaddingTop(18).Text("Productos más vendidos").Bold().FontSize(13);
                    col.Item().PaddingTop(4).Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.RelativeColumn(); c.ConstantColumn(70); c.ConstantColumn(100); });
                        table.Header(h =>
                        {
                            h.Cell().Background("#F5F5F7").Padding(5).Text("Producto").Bold();
                            h.Cell().Background("#F5F5F7").Padding(5).AlignRight().Text("Cant.").Bold();
                            h.Cell().Background("#F5F5F7").Padding(5).AlignRight().Text("Total").Bold();
                        });
                        foreach (var p in productos)
                        {
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).Text(p.Nombre);
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).AlignRight().Text(p.Cantidad.ToString());
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).AlignRight().Text(M(p.Total));
                        }
                    });

                    col.Item().PaddingTop(18).Text("Ventas por método de pago").Bold().FontSize(13);
                    col.Item().PaddingTop(4).Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.RelativeColumn(); c.ConstantColumn(120); });
                        table.Header(h =>
                        {
                            h.Cell().Background("#F5F5F7").Padding(5).Text("Método").Bold();
                            h.Cell().Background("#F5F5F7").Padding(5).AlignRight().Text("Total").Bold();
                        });
                        foreach (var m in metodos)
                        {
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).Text(m.Metodo);
                            table.Cell().BorderBottom(0.5f).BorderColor("#E5E5EA").Padding(5).AlignRight().Text(M(m.Total));
                        }
                    });
                });

                page.Footer().AlignRight().Text(t => { t.Span("Generado "); t.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontColor("#86868B"); });
            });
        }).GeneratePdf();
    }

    private static void Kpi(RowDescriptor row, string titulo, string valor)
    {
        row.RelativeItem().Border(0.5f).BorderColor("#E5E5EA").Background("#FBFBFD").Padding(8).Column(c =>
        {
            c.Item().Text(titulo.ToUpperInvariant()).FontSize(8).FontColor("#86868B").Bold();
            c.Item().Text(valor).FontSize(13).Bold();
        });
    }
}
