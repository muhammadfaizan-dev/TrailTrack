using Microsoft.AspNetCore.Mvc;

namespace TrailTrack.Controllers
{
    public class SeatMapController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ConfirmSeats([FromBody] List<string> selectedSeats)
        {
            // Database mein save karo baad mein
            return Json(new { success = true, seats = selectedSeats });
        }
    }
}