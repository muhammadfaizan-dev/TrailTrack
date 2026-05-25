using Microsoft.AspNetCore.Mvc;

namespace TrailTrack.Controllers
{
    public class TrainTrackerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}