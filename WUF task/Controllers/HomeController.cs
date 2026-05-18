using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
//using WUF_task.Models;

namespace WUF_task.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
