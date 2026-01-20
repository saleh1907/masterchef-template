namespace MasterChefSaleh.ViewModels.ChefViewModels;

public class ChefCreateVM
{
    public string FullName { get; set; } = string.Empty;

    public int  PositionId { get; set; }

    public IFormFile Image { get; set; } = null!;

}
