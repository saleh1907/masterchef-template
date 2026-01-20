namespace MasterChefSaleh.Models;

public class Position
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Chef> Chefs { get; set; } = [];
}
