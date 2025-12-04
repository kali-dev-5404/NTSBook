using Microsoft.AspNetCore.Mvc;

public class DayBooksController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Day Books";
        ViewData["PageSubtitle"] = "Manage your Day Books";
        return View();
    }
}
