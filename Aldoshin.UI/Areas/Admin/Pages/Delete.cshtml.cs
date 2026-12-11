using Aldoshin.Domain.Entities;
using Aldoshin.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aldoshin.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class DeleteModel(IProductService productService) : PageModel
{
    public Dish Dish { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var response = await productService.GetProductByIdAsync(id.Value);
        if (!response.Success || response.Data == null)
        {
            return NotFound();
        }
        Dish = response.Data;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await productService.DeleteProductAsync(id);
        return RedirectToPage("./Index");
    }
}
