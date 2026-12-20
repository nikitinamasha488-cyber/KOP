using ClosedXML.Excel;
using PluginsContracts;

namespace ExcelImagesPlugin;

public class ExcelImagesReport : IReportDocumentWithContextImagesContract
{
    public string DocumentFormat => "xlsx";

    public Task CreateDocumentAsync(string filePath, string header, List<byte[]> images)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentNullException(nameof(filePath), "Не указан путь до файла");
        if (string.IsNullOrWhiteSpace(header))
            throw new ArgumentNullException(nameof(header), "Не задан заголовок документа");
        if (images is null)
            throw new ArgumentNullException(nameof(images), "Список изображений не задан");
        if (images.Count == 0)
            throw new ArgumentOutOfRangeException(nameof(images), "Передан пустой список изображений");
        foreach (var img in images)
        {
            if (img is null)
                throw new ArgumentNullException(nameof(images), "В списке есть изображение с не заданным набором байт");
            if (img.Length == 0)
                throw new ArgumentOutOfRangeException(nameof(images), "В списке есть изображение с пустым набором байт");
        }

        return Task.Run(() => Build(filePath, header, images));
    }

    private static void Build(string filePath, string header, List<byte[]> images)
    {
        const int maxWidth = 400;   // px
        const double rowPx = 20;    // высота строки Excel по умолчанию

        var streams = new List<MemoryStream>();
        try
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Изображения");

            var title = ws.Cell(1, 1);
            title.Value = header;
            title.Style.Font.Bold = true;
            title.Style.Font.FontSize = 16;

            int row = 3;
            foreach (var bytes in images)
            {
                var ms = new MemoryStream(bytes);
                streams.Add(ms);

                var pic = ws.AddPicture(ms).MoveTo(ws.Cell(row, 1));
                double k = Math.Min(1.0, maxWidth / (double)pic.OriginalWidth);
                int w = (int)(pic.OriginalWidth * k);
                int h = (int)(pic.OriginalHeight * k);
                pic.WithSize(w, h);

                row += (int)Math.Ceiling(h / rowPx) + 1;
            }

            workbook.SaveAs(filePath);
        }
        finally
        {
            foreach (var s in streams) s.Dispose();
        }
    }
}