using System.ComponentModel.DataAnnotations.Schema;

namespace InvestmentAiAssistant.Models;

public record MarketData(string Symbol, decimal Price, decimal Rsi, DateTime Timestamp);


public class InvestmentDecision
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Symbol { get; set; } = "NATGAS";
    public string Action { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal EntryPrice { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal? TakeProfit { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal? StopLoss { get; set; }

    [Column(TypeName = "text")]
    public string Reason { get; set; } = "Oczekiwanie...";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;

    [NotMapped]
    public bool IsLoading { get; set; } = false;
}

public class ChartDataPoint
{
    public DateTime Time { get; set; }
    public decimal Value { get; set; }
    public string FormattedValue => Value.ToString("F3");
}