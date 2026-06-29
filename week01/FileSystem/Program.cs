using System.Text;
using System.Text.Json;

string currentDirectory = Directory.GetCurrentDirectory();
string storesDirectory = Path.Combine(currentDirectory, "stores");

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();
    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);
    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);
        if (extension == ".json")
            salesFiles.Add(file);
    }
    return salesFiles;
}

double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;
    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        var sales = JsonSerializer.Deserialize<List<double>>(salesJson);
        if (sales != null)
            salesTotal += sales.Sum();
    }
    return salesTotal;
}

void GenerateSalesReport(string salesFolder)
{
    var files = FindFiles(salesFolder);
    double totalSales = 0;
    var report = new StringBuilder();
    var details = new StringBuilder();

    foreach (string file in files)
    {
        string salesJson = File.ReadAllText(file);
        var sales = JsonSerializer.Deserialize<List<double>>(salesJson);
        double fileTotal = sales != null ? sales.Sum() : 0;
        totalSales += fileTotal;
        string fileName = Path.GetFileName(file);
        details.AppendLine("  " + fileName + ": " + fileTotal.ToString("C"));
    }

    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine(" Total Sales: " + totalSales.ToString("C"));
    report.AppendLine();
    report.AppendLine(" Details:");
    report.Append(details);

    string reportPath = Path.Combine(salesFolder, "sales-summary.txt");
    File.WriteAllText(reportPath, report.ToString());
    Console.WriteLine(report.ToString());
}

var salesFiles = FindFiles(storesDirectory);
double salesTotal = CalculateSalesTotal(salesFiles);
Console.WriteLine("Total Sales: " + salesTotal.ToString("C"));

GenerateSalesReport(storesDirectory);