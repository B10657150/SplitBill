namespace SplitBill.Api.Entities;

public class Member
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string Name { get; set; } = string.Empty;

    public Group Group { get; set; } = null!;
}