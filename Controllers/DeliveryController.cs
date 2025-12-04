using Microsoft.AspNetCore.Mvc;

public class DeliveryController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Delivery";
        ViewData["PageSubtitle"] = "Manage your deliveries";
        return View();
    }
}
