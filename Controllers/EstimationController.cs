using Microsoft.AspNetCore.Mvc;

public class EstimationController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Estimation";
        ViewData["PageSubtitle"] = "Manage your estimates";
        return View();
    }
}
