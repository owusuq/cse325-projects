# CSE 325 - Week 01 Notes

## Part 1: Web API Evidence

### Pizza List (GET /pizza) - 200 OK
1 Classic Italian    False
2 Veggie             True
3 Pepperoni          False
4 BBQ Chicken        False  ← added record

### POST /pizza - 201 Created
5 Hawaiian           False

### PUT /pizza/1 - 204 No Content
Updated pizza #1 name to "Classic Italian Updated"

### DELETE /pizza/2 - 204 No Content
Deleted Veggie pizza (id 2)

## Part 2: Sales Summary Function

```csharp
static void GenerateSalesSummary(string salesFolder)
{
    string[] salesFiles = Directory.GetFiles(salesFolder, "*.txt", SearchOption.AllDirectories);
    decimal totalSales = 0;
    var details = new StringBuilder();

    foreach (string filePath in salesFiles)
    {
        string fileName = Path.GetFileName(filePath);
        string storeName = Path.GetFileName(Path.GetDirectoryName(filePath)!);
        decimal fileTotal = 0;

        foreach (string line in File.ReadLines(filePath))
        {
            if (decimal.TryParse(line.Trim(), out decimal amount))
                fileTotal += amount;
        }

        totalSales += fileTotal;
        details.AppendLine($"  {storeName}/{fileName}: {fileTotal.ToString("C")}");
    }

    var report = new StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {totalSales.ToString("C")}");
    report.AppendLine();
    report.AppendLine(" Details:");
    report.Append(details);

    string reportPath = Path.Combine(salesFolder, "sales-summary.txt");
    File.WriteAllText(reportPath, report.ToString());
    Console.WriteLine(report.ToString());
}
```