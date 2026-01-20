using MasterChefSaleh.Contexts;
using MasterChefSaleh.ViewModels.ChefViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MasterChefSaleh.Controllers;

public class HomeController(AppDbContext _context) : Controller
{
  public async Task<IActionResult> Index()
    {
        var chef = await _context.Chefs.Select(c => new ChefGetVM()
        {
            Id = c.Id,
            FullName = c.FullName,
            ImagePath = c.ImagePath,
            PositionName = c.Position.Name

        }).ToListAsync();

        return View(chef);
    }
    [Authorize(Roles ="Member")]
    public IActionResult Test()
    {
        return Ok("Test");
    }
}
