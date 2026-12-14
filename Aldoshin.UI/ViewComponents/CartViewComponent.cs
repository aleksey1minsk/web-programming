using Aldoshin.Domain.Models;
using Aldoshin.UI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Aldoshin.UI.ViewComponents;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var cart = HttpContext.Session.Get<Cart>("cart");
        return View(cart);
    }
}
