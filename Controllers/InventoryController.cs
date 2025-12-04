using Microsoft.AspNetCore.Mvc;

public class InventoryController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Inventory";
        ViewData["PageSubtitle"] = "Manage your stock items";
        return View();
    }
}
