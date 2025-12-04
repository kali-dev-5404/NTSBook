using Microsoft.AspNetCore.Mvc;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Dashboard | NTS";
        ViewData["PageHeading"] = "Dashboard";
        ViewData["PageSubtitle"] = "Overview of your business";

        return View();
    }
}

