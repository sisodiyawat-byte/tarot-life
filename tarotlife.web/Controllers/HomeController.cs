using Microsoft.AspNetCore.Mvc;
using tarotlife.web.Models;
using tarotlife.web.Services;

namespace tarotlife.web.Controllers;

public sealed class HomeController(SiteContentService siteContentService) : Controller
{
    public IActionResult Index()
    {
        var model = siteContentService.GetHomePage();
        return View(model);
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier
        });
    }
}
