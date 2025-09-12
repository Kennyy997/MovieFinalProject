using Microsoft.AspNetCore.Mvc;
using MovieFinalProject.Areas.Admin.Controllers;

namespace MovieFinalProject.Areas.Admin.Controllers
{
    public class DashBoardController : AdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
