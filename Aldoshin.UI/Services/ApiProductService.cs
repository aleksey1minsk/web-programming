using System.Text.Json;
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

    public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
    {
        var responseData = new ResponseData<Dish>();
        var response = await httpClient.GetAsync($"{httpClient.BaseAddress}{id}");
        if (response.IsSuccessStatusCode)
        {
            responseData.Data = await response.Content.ReadFromJsonAsync<Dish>();
            return responseData;
        }
        responseData.Success = false;
        responseData.ErrorMessage = $"Не удалось получить объект: {response.StatusCode}";
        return responseData;
    }

    public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
    {
        product.Category = null;
        await httpClient.PutAsJsonAsync($"{httpClient.BaseAddress}{id}", product);
        if (formFile != null)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri($"{httpClient.BaseAddress.AbsoluteUri}/{id}")
            };
            var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(formFile.OpenReadStream());
            content.Add(streamContent, "image", formFile.FileName);
            request.Content = content;
            await httpClient.SendAsync(request);
        }
    }

    public async Task DeleteProductAsync(int id)
    {
        await httpClient.DeleteAsync($"{httpClient.BaseAddress}{id}");
    }

    public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile?
formFile)
    {
        var serializerOptions = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var responseData = new ResponseData<Dish>();

        var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress,
product);

        if (!response.IsSuccessStatusCode)
        {
            responseData.Success = false;
            responseData.ErrorMessage = $"Не удалось создать объект: {response.StatusCode}";
            return responseData;
        }
        if (formFile != null)
        {
            var dish = await response.Content.ReadFromJsonAsync<Dish>();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri($"{httpClient.BaseAddress.AbsoluteUri}/{dish.Id}")
            };

            var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(formFile.OpenReadStream());
            content.Add(streamContent, "image", formFile.FileName);
            request.Content = content;
            response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось сохранить изображение: {response.StatusCode}";
            }
        }
        return responseData;
    }
}
