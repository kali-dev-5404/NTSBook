using Microsoft.AspNetCore.Mvc;

public class MilkShopController : Controller
{
    public IActionResult DairyShop()
    {
        ViewData["Title"] = "Dairy Shop | Milk Shop | NTS";
        ViewData["PageHeading"] = "Dairy Shop";
        ViewData["PageSubtitle"] = "Manage dairy listings";

        return View();
    }

    public IActionResult DairyList()
    {
        ViewData["Title"] = "Dairy List | Milk Shop | NTS";
        ViewData["PageHeading"] = "Dairy List";
        ViewData["PageSubtitle"] = "Manage dairy listings";

        return View();
    }
}
