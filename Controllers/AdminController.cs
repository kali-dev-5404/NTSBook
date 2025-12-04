using Microsoft.AspNetCore.Mvc;

public class AdminController : Controller
{
    public IActionResult CreateUser()
    {
        ViewData["Title"] = "Create User | Admin | NTS";
        ViewData["PageHeading"] = "Create User";
        ViewData["PageSubtitle"] = "Manage organisation details";

        return View();
    }

    public IActionResult UserList()
    {
        ViewData["Title"] = "User List | Admin | NTS";
        ViewData["PageHeading"] = "User List";
        ViewData["PageSubtitle"] = "Manage branches";

        return View();
    }

    public IActionResult UserAccess()
    {
        ViewData["Title"] = "User Access | Admin | NTS";
        ViewData["PageHeading"] = "User Access";
        ViewData["PageSubtitle"] = "Manage locations";

        return View();
    }
    public IActionResult RoleAccess()
    {
        ViewData["Title"] = "Role Access | Admin | NTS";
        ViewData["PageHeading"] = "Role Access";
        ViewData["PageSubtitle"] = "Manage role access";

        return View();
    }

}
