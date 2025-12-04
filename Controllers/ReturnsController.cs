using Microsoft.AspNetCore.Mvc;

public class ReturnsController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Returns";
        ViewData["PageSubtitle"] = "Manage your Returns";
        return View();
    }
}
