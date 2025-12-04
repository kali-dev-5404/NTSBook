using Microsoft.AspNetCore.Mvc;

public class InvoiceController : Controller
{
    public IActionResult Index()
    {
        ViewData["PageHeading"] = "Invoices";
        ViewData["PageSubtitle"] = "View and manage all invoices";
        return View();
    }
}
