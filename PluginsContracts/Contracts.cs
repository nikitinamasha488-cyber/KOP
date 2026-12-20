namespace PluginsContracts;

public interface IReportDocumentContract
{
    string DocumentFormat { get; }
}

public interface IReportDocumentWithContextTextsContract : IReportDocumentContract
{
    Task CreateDocumentAsync(string filePath, string header, List<string> paragraphs);
}

public interface IReportDocumentWithContextTablesContract : IReportDocumentContract
{
    Task CreateDocumentAsync(string filePath, string header, List<string[,]> tables);
}

public interface IReportDocumentWithContextImagesContract : IReportDocumentContract
{
    Task CreateDocumentAsync(string filePath, string header, List<byte[]> images);
}

public interface IReportDocumentWithChartLineContract : IReportDocumentContract
{
    Task CreateDocumentAsync(string filePath, string header, string chartTitle,
        Dictionary<string, List<(int Parameter, double Value)>> series);
}

public interface IReportDocumentWithChartPieContract : IReportDocumentContract
{
    Task CreateDocumentAsync(string filePath, string header, string chartTitle,
        string seriesName, List<(string Parameter, double Value)> series);
}

public interface IReportDocumentWithChartBarContract : IReportDocumentContract
{
    Task CreateDocumentAsync(string filePath, string header, string chartTitle,
        string seriesName, List<(string Parameter, double Value)> series);
}

public interface IReportDocumentWithTableRowHeaderContract : IReportDocumentContract
{
    Task CreateDocumentAsync<T>(string filePath, string header,
        List<int> columnsWidth,
        List<(int StartIndex, int Count)> columnUnions,
        List<(int ColumnIndex, int RowIndex, string Header, string PropertyName, string FiledName)> headers,
        List<T> data);
}

public interface IReportDocumentWithTableColumnHeaderContract : IReportDocumentContract
{
    Task CreateDocumentAsync<T>(string filePath, string header,
        List<int> rowsHeights,
        List<(int StartIndex, int Count)> rowUnions,
        List<(int ColumnIndex, int RowIndex, string Header, string PropertyName, string FiledName)> headers,
        List<T> data);
}

public interface IReportDocumentWithTableColumnRowHeaderContract : IReportDocumentContract
{
    Task CreateDocumentAsync<T>(string filePath, string header,
        List<int> columnsWidth,
        List<int> rowsHeights,
        bool isHeaderFirstRow,
        List<(string Header, string PropertyName, string FiledName)> headers,
        List<T> data);
}