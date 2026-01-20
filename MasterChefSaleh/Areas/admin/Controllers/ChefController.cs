using MasterChefSaleh.Contexts;
using MasterChefSaleh.Models;
using MasterChefSaleh.ViewModels.ChefViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MasterChefSaleh.Areas.admin.Controllers;
[Area("Admin")]
[Authorize(Roles ="Member")]

public class ChefController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string _folderPath;

    public ChefController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _folderPath = Path.Combine(_environment.WebRootPath, "images");
    }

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
    public async Task<IActionResult> Create()
    {
        await _sendpositionwithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ChefCreateVM vm)
    {
       await _sendpositionwithViewBag();

      if(!ModelState.IsValid)
            return View(vm);

        var isExistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);

        if (!isExistPosition) {

            ModelState.AddModelError("PositionId","This Position is not found");
            return View(vm);
        }


        if (vm.Image.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("image", "imagenin size 2 mbdan coxdur");
            return View(vm);
        }
        if (!vm.Image.ContentType.Contains("image"))
        {
            ModelState.AddModelError("image", "yalniz image formatinda sekil yukleye bilersiniz");
        }

        string uniqueFileName = Guid.NewGuid().ToString() + vm.Image.FileName;

     

        string path=Path.Combine(_folderPath, uniqueFileName);

        using FileStream stream = new(path, FileMode.Create);

        await vm.Image.CopyToAsync(stream);

        Chef chef = new()
        {
            FullName = vm.FullName,
            PositionId = vm.PositionId,
            ImagePath = uniqueFileName

        };

        await _context.Chefs.AddAsync(chef);

        await _context.SaveChangesAsync();  
        return RedirectToAction("Index");


    }


    public async Task<IActionResult> Delete(int id)
    {
        var chef= await _context.Chefs.FindAsync(id);

        if (chef is null)
            return NotFound();

        _context.Chefs.Remove(chef);
        await _context.SaveChangesAsync();

        string deleteImagePath = Path.Combine(_folderPath, chef.ImagePath);

       if (System.IO.File.Exists(deleteImagePath))
        System.IO.File.Delete(deleteImagePath);

       return RedirectToAction("Index");

    }

    private async Task _sendpositionwithViewBag()
    {
        var position = await _context.Positions.Select(c => new SelectListItem()
        {
           Text=c.Name,
           Value=c.Id.ToString(),
        }).ToListAsync();
        ViewBag.Positions = position;
    }
}
