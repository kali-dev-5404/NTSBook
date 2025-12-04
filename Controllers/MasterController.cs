using Microsoft.AspNetCore.Mvc;

public class MasterController : Controller
{
    public IActionResult Organisation()
    {
        ViewData["Title"] = "Organisation | Master | NTS";
        ViewData["PageHeading"] = "Organisation";
        ViewData["PageSubtitle"] = "Manage organisation details";

        return View();
    }

    public IActionResult Branch()
    {
        ViewData["Title"] = "Branch | Master | NTS";
        ViewData["PageHeading"] = "Branch";
        ViewData["PageSubtitle"] = "Manage branches";

        return View();
    }

    public IActionResult Location()
    {
        ViewData["Title"] = "Location | Master | NTS";
        ViewData["PageHeading"] = "Location";
        ViewData["PageSubtitle"] = "Manage locations";

        return View();
    }
}
