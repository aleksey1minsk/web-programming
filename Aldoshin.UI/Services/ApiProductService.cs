using Aldoshin.Domain.Entities;
using Aldoshin.Domain.Models;

namespace Aldoshin.UI.Services;

public class ApiProductService(HttpClient httpClient) : IProductService
{
    public async Task<ResponseData<ProductListModel<Dish>>>
GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
    {
        var uri = httpClient.BaseAddress;

        var queryData = new Dictionary<string, string>();
        queryData.Add("pageNo", pageNo.ToString());
        if (!String.IsNullOrEmpty(categoryNormalizedName))
        {
            queryData.Add("category", categoryNormalizedName);
        }
        var query = QueryString.Create(queryData);

        var result = await httpClient.GetAsync(uri + query.Value);
        if (result.IsSuccessStatusCode)
        {
            return await result.Content
                   .ReadFromJsonAsync<ResponseData<ProductListModel<Dish>>>();
        };

        var response = new ResponseData<ProductListModel<Dish>>
        { Success = false, ErrorMessage = "Ошибка чтения API" };
        return response;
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
