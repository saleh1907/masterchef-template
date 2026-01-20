namespace MasterChefSaleh.Models;

public class Chef
{
    public int Id { get; set; }
    public string FullName { get; set; }=string.Empty;

    public string ImagePath { get; set; } = string.Empty;

    public  int PositionId { get; set; }

    public Position Position { get; set; } = null!;
}
