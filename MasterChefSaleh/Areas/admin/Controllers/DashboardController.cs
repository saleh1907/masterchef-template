using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MasterChefSaleh.Areas.admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Member")]

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
