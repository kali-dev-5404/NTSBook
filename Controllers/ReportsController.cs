using Microsoft.AspNetCore.Mvc;

public class ReportsController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Reports";
        ViewData["PageSubtitle"] = "Manage your Reports";
        return View();
    }
}
