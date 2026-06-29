# CSE 325 - Week 01 Notes

## Part 1: Web API - Pizza CRUD Evidence

### GET all pizzas (Status: 200 OK)
id  name              isGlutenFree
1   Classic Italian   False
2   Veggie            True
3   Pepperoni         False
4   BBQ Chicken       False

### POST - Add Hawaiian pizza (Status: 201 Created)
Request body: {"name":"Hawaiian","isGlutenFree":false}
Response: id=5, name=Hawaiian, isGlutenFree=False

### PUT - Update pizza/1 (Status: 204 No Content)
Request body: {"id":1,"name":"Classic Italian Updated","isGlutenFree":false}

### DELETE - Delete pizza/2 (Status: 204 No Content)
URI: http://localhost:5058/pizza/2

---

## Part 2: Sales Summary Function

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