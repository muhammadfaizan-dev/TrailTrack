using Microsoft.AspNetCore.Mvc;

namespace TrailTrack.Web.Controllers
{
    public class FlowBuilderController : Controller
    {
        public IActionResult BookingFlow(int id, string from, string to,
            string seats, string classType, decimal amount, string date)
        {
            ViewBag.BookingId = id;
            ViewBag.From = from;
            ViewBag.To = to;
            ViewBag.Seats = seats;
            ViewBag.Class = classType;
            ViewBag.Amount = amount;
            ViewBag.Date = date;
            return View();
        }
    }
}