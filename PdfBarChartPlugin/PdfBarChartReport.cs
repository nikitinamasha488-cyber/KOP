using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PluginsContracts;

namespace PdfBarChartPlugin;

public class PdfBarChartReport : IReportDocumentWithChartBarContract
{


    public string DocumentFormat => "pdf";

    public Task CreateDocumentAsync(string filePath, string header, string chartTitle,
        string seriesName, List<(string Parameter, double Value)> series)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentNullException(nameof(filePath), "Не указан путь до файла");
        if (string.IsNullOrWhiteSpace(header))
            throw new ArgumentNullException(nameof(header), "Не задан заголовок документа");
        if (string.IsNullOrWhiteSpace(chartTitle))
            throw new ArgumentNullException(nameof(chartTitle), "Не задан заголовок диаграммы");
        if (series is null)
            throw new ArgumentNullException(nameof(series), "Список серий не задан");
        if (series.Count == 0)
            throw new ArgumentOutOfRangeException(nameof(series), "Список серий пустой");

        return Task.Run(() => Build(filePath, header, chartTitle, seriesName, series));
    }

    private static void Build(string filePath, string header, string chartTitle,
        string seriesName, List<(string Parameter, double Value)> series)
    {

        using var doc = new PdfDocument();
        var page = doc.AddPage();

        using (var gfx = XGraphics.FromPdfPage(page))
        {
            var fontTitle = new XFont("Arial", 18, XFontStyleEx.Bold);
            var fontSub = new XFont("Arial", 12, XFontStyleEx.Bold);
            var fontText = new XFont("Arial", 9, XFontStyleEx.Regular);

            double w = page.Width.Point;
            double left = 70, right = w - 40;
            double top = 140, bottom = 480;
            gfx.DrawString(header, fontTitle, XBrushes.Black,
                new XRect(0, 30, w, 30), XStringFormats.TopCenter);
            gfx.DrawString(chartTitle, fontSub, XBrushes.Black,
                new XRect(0, 75, w, 20), XStringFormats.TopCenter);

            double max = series.Max(s => s.Value);
            if (max <= 0) max = 1;

            for (int i = 0; i <= 5; i++)
            {
                double y = bottom - (bottom - top) * i / 5;
                gfx.DrawLine(XPens.LightGray, left, y, right, y);
                gfx.DrawString((max * i / 5).ToString("0.##"), fontText, XBrushes.Black,
                    new XRect(0, y - 6, left - 6, 12), XStringFormats.TopRight);
            }

            gfx.DrawLine(XPens.Black, left, top, left, bottom);
            gfx.DrawLine(XPens.Black, left, bottom, right, bottom);

            double slot = (right - left) / series.Count;
            double barWidth = slot * 0.6;

            for (int i = 0; i < series.Count; i++)
            {
                var (name, value) = series[i];
                double height = (bottom - top) * value / max;
                double x = left + slot * i + (slot - barWidth) / 2;

                gfx.DrawRectangle(XBrushes.SteelBlue, x, bottom - height, barWidth, height);
                gfx.DrawString(value.ToString("0.##"), fontText, XBrushes.Black,
                    new XRect(x - 10, bottom - height - 14, barWidth + 20, 12),
                    XStringFormats.TopCenter);

                string label = name.Length > 14 ? name[..13] + "…" : name;
                gfx.DrawString(label, fontText, XBrushes.Black,
                    new XRect(left + slot * i, bottom + 6, slot, 14),
                    XStringFormats.TopCenter);
            }

            gfx.DrawRectangle(XBrushes.SteelBlue, left, bottom + 40, 10, 10);
            gfx.DrawString(seriesName ?? string.Empty, fontText, XBrushes.Black,
                new XRect(left + 16, bottom + 39, 300, 12), XStringFormats.TopLeft);
        }

        doc.Save(filePath);
    }
}