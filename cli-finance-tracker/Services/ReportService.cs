using FinanceTracker.Data;
using FinanceTracker.Models;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace FinanceTracker.Services;

public class ReportService(AppDbContext db)
{
    public async Task PrintMonthlyReport(int year, int month)
    {
        var txs = await db.Transactions
            .Where(t => t.Date.Year == year && t.Date.Month == month)
            .ToListAsync();

        var income = txs.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var expenses = txs.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        AnsiConsole.Write(new Rule($"[bold yellow]{year}-{month:D2} Summary[/]").RuleStyle("grey"));

        var summaryTable = new Table();
        summaryTable.AddColumns("Metric", "Amount");
        summaryTable.AddRow("[green]Total Income[/]", $"[green]${income:F2}[/]");
        summaryTable.AddRow("[red]Total Expenses[/]", $"[red]${expenses:F2}[/]");
        summaryTable.AddRow("[bold]Net[/]", $"[bold]{(income - expenses >= 0 ? "[green]" : "[red]")}${income - expenses:F2}[/]");
        AnsiConsole.Write(summaryTable);

        var byCategory = txs.Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category)
            .Select(g => new { Category = g.Key, Total = g.Sum(t => t.Amount) })
            .OrderByDescending(x => x.Total);

        var catTable = new Table().Title("[bold]Expenses by Category[/]");
        catTable.AddColumns("Category", "Amount", "% of Expenses");
        foreach (var cat in byCategory)
            catTable.AddRow(cat.Category, $"${cat.Total:F2}", expenses > 0 ? $"{cat.Total / expenses * 100:F1}%" : "0%");
        AnsiConsole.Write(catTable);
    }

    public async Task ExportCsvAsync(string outputPath)
    {
        var txs = await db.Transactions.OrderBy(t => t.Date).ToListAsync();
        var lines = new List<string> { "Id,Date,Type,Category,Amount,Note" };
        lines.AddRange(txs.Select(t => $"{t.Id},{t.Date:yyyy-MM-dd},{t.Type},{t.Category},{t.Amount},{t.Note}"));
        await File.WriteAllLinesAsync(outputPath, lines);
        AnsiConsole.MarkupLine($"[green]Exported {txs.Count} transactions to {outputPath}[/]");
    }
}
