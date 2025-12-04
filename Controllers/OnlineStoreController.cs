using Microsoft.AspNetCore.Mvc;

public class OnlineStoreController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Online Store";
        ViewData["PageSubtitle"] = "Manage your Online Store";
        return View();
    }
}
