using Aldoshin.Domain.Entities;
using Aldoshin.Domain.Models;

namespace Aldoshin.UI.Services;

public interface ICategoryService
{
    public Task<ResponseData<List<Category>>> GetCategoryListAsync();
}
