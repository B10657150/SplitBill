namespace SplitBill.Api.Entities;

public class Expense
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int PaidByMemberId { get; set; }
    public DateTime SpentAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Group Group { get; set; } = null!;
    public Member PaidBy { get; set; } = null!;
    public List<ExpenseShare> Shares { get; set; } = new();
}