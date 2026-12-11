using Aldoshin.Domain.Entities;
using Aldoshin.Domain.Models;

namespace Aldoshin.UI.Services;

public class MemoryProductService : IProductService
{
    List<Dish> _dishes;
    List<Category> _categories;
    private readonly IConfiguration _config;

    public MemoryProductService(
                            IConfiguration config,
                            ICategoryService categoryService)
    {
        _config = config;
        _categories = categoryService.GetCategoryListAsync()
                                    .Result
                                    .Data;
        SetupData();
    }

    private void SetupData()
    {
        _dishes = new List<Dish>
        {
            new Dish {Id = 1, Name="Суп-харчо",
                Description="Очень острый, невкусный",
                Calories =200, Image="Images/harcho.jpg",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
            new Dish { Id = 2, Name="Борщ",
                Description="Много сала, без сметаны",
                Calories =330, Image="Images/borsch.jpg",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
            new Dish { Id = 3, Name="Котлета пожарская",
                Description="Хлеб - 80%, Морковь - 20%",
                Calories =635, Image="Images/kotleta.jpg",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("main-dishes")).Id},
            new Dish { Id = 4, Name="Салат Цезарь",
                Description="С курицей и соусом",
                Calories =290, Image="Images/salad.jpg",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("salads")).Id},
            new Dish { Id = 5, Name="Компот",
                Description="Из сухофруктов",
                Calories =80, Image="Images/kompot.jpg",
                CategoryId=
_categories.Find(c=>c.NormalizedName.Equals("drinks")).Id},
        };
    }

    public Task<ResponseData<ProductListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
    {
        var result = new ResponseData<ProductListModel<Dish>>();
        int? categoryId = null;

        if (categoryNormalizedName != null)
            categoryId = _categories
            .Find(c =>
c.NormalizedName.Equals(categoryNormalizedName))
             ?.Id;

        var data = _dishes
            .Where(d => categoryId == null ||
d.CategoryId.Equals(categoryId))?
            .ToList();

        int pageSize = _config.GetSection("ItemsPerPage").Get<int>();
        int totalPages = (int)Math.Ceiling(data.Count /
(double)pageSize);

        var listData = new ProductListModel<Dish>()
        {
            Items = data.Skip((pageNo - 1) *
pageSize).Take(pageSize).ToList(),
            CurrentPage = pageNo,
            TotalPages = totalPages
        };

        result.Data = listData;

        if (data.Count == 0)
        {
            result.Success = false;
            result.ErrorMessage = "Нет объектов в выбраннной категории";
        }
        return Task.FromResult(result);
    }

    public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
    {
        throw new NotImplementedException();
    }

    public Task DeleteProductAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
    {
        throw new NotImplementedException();
    }
}
