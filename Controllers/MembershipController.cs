using Microsoft.AspNetCore.Mvc;

namespace NTSBook.Controllers
{
  public class MembershipController : Controller
  {
    public IActionResult Index()
    {
      ViewData["Title"] = "Membership";
      ViewData["Page"] = "membership";
      return View();
    }
  }
}
