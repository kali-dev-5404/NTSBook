using Microsoft.AspNetCore.Mvc;

public class ClientController : Controller
{
    public IActionResult Customer()
    {
        ViewData["PageHeading"] = "Customer";
        ViewData["PageSubtitle"] = "Manage customers";
        return View();
    }

    public IActionResult Supplier()
    {
        ViewData["PageHeading"] = "Supplier";
        ViewData["PageSubtitle"] = "Manage suppliers";
        return View();
    }
}
