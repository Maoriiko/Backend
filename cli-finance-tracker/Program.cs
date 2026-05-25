using System.CommandLine;
using FinanceTracker.Data;
using FinanceTracker.Models;
using FinanceTracker.Services;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite("Data Source=finance.db").Options);
db.Database.EnsureCreated();
var reportSvc = new ReportService(db);

var root = new RootCommand("CLI Finance Tracker");

// add command
var addCmd = new Command("add", "Add a transaction");
var typeOpt = new Option<string>("--type", "income or expense") { IsRequired = true };
var amountOpt = new Option<decimal>("--amount") { IsRequired = true };
var catOpt = new Option<string>("--category", "Transaction category") { IsRequired = true };
var noteOpt = new Option<string?>("--note", "Optional note");
var dateOpt = new Option<DateTime?>("--date", "Date (default: today)");
addCmd.AddOption(typeOpt); addCmd.AddOption(amountOpt);
addCmd.AddOption(catOpt); addCmd.AddOption(noteOpt); addCmd.AddOption(dateOpt);
addCmd.SetHandler(async (type, amount, cat, note, date) =>
{
    var tx = new Transaction
    {
        Type = Enum.Parse<TransactionType>(type, true),
        Amount = amount, Category = cat, Note = note,
        Date = date ?? DateTime.Today
    };
    db.Transactions.Add(tx);
    await db.SaveChangesAsync();
    AnsiConsole.MarkupLine($"[green]✓[/] Added {tx.Type} of [bold]${amount:F2}[/] in [yellow]{cat}[/]");
}, typeOpt, amountOpt, catOpt, noteOpt, dateOpt);

// report command
var reportCmd = new Command("report", "Monthly report");
var monthOpt = new Option<string>("--month", "Month in YYYY-MM format (default: current)");
reportCmd.AddOption(monthOpt);
reportCmd.SetHandler(async (month) =>
{
    var parsed = string.IsNullOrEmpty(month) ? DateTime.Today : DateTime.Parse(month + "-01");
    await reportSvc.PrintMonthlyReport(parsed.Year, parsed.Month);
}, monthOpt);

// list command
var listCmd = new Command("list", "List recent transactions");
listCmd.SetHandler(async () =>
{
    var txs = await db.Transactions.OrderByDescending(t => t.Date).Take(20).ToListAsync();
    var table = new Table();
    table.AddColumns("ID", "Date", "Type", "Category", "Amount", "Note");
    foreach (var t in txs)
        table.AddRow(t.Id.ToString(), t.Date.ToString("yyyy-MM-dd"),
            t.Type == TransactionType.Income ? "[green]Income[/]" : "[red]Expense[/]",
            t.Category, $"${t.Amount:F2}", t.Note ?? "");
    AnsiConsole.Write(table);
});

// export command
var exportCmd = new Command("export", "Export to CSV");
var outputOpt = new Option<string>("--output", () => "transactions.csv", "Output file path");
exportCmd.AddOption(outputOpt);
exportCmd.SetHandler(async (output) => await reportSvc.ExportCsvAsync(output), outputOpt);

root.AddCommand(addCmd);
root.AddCommand(reportCmd);
root.AddCommand(listCmd);
root.AddCommand(exportCmd);
return await root.InvokeAsync(args);
