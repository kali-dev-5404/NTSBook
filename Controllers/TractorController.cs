using Microsoft.AspNetCore.Mvc;

namespace NTSBook.Controllers
{
  public class TractorController : Controller
  {
    public IActionResult Index()
    {
      ViewData["Title"] = "Tractor";
      ViewData["Page"] = "tractor";
      return View();
    }

    public IActionResult Rent()
    {
      ViewData["Title"] = "Tractor Rent";
      ViewData["Page"] = "tractorrent";
      return View();
    }

    public IActionResult RentByCustomer()
    {
      ViewData["Title"] = "Tractor Rent by Customer";
      ViewData["Page"] = "tractorrentbycustomer";
      return View();
    }
  }
}
