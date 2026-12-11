using Aldoshin.Domain.Entities;
using Aldoshin.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Aldoshin.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class CreateModel(ICategoryService categoryService, IProductService
productService) : PageModel
{
    public async Task<IActionResult> OnGet()
    {
        var categoryListData = await categoryService.GetCategoryListAsync();
        ViewData["CategoryId"] = new SelectList(categoryListData.Data, "Id",
"Name");
        return Page();
    }

    [BindProperty]
    public Dish Dish { get; set; } = default!;
    [BindProperty]
    public IFormFile? Image { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        await productService.CreateProductAsync(Dish, Image);

        return RedirectToPage("./Index");
    }
}
