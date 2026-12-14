namespace SplitBill.Api.Entities;

public class Expense
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string Description { get; set; } = string.Empty;

    public string Currency { get; set; } = "TWD";       // 原始幣別
    public decimal OriginalAmount { get; set; }         // 原始金額
    public decimal ExchangeRate { get; set; } = 1m;     // 1 單位外幣 = 多少台幣
    public DateOnly RateDate { get; set; }              // 實際採用的匯率日期
    public decimal Amount { get; set; }                 // 換算後的台幣，分帳用這個

    public int PaidByMemberId { get; set; }
    public DateTime SpentAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Group Group { get; set; } = null!;
    public Member PaidBy { get; set; } = null!;
    public List<ExpenseShare> Shares { get; set; } = new();
}