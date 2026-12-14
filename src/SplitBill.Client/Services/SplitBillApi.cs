using System.Net.Http.Json;
using SplitBill.Shared.Dtos;

namespace SplitBill.Client.Services;

public record ApiProblem(string? Title, string? Detail, Dictionary<string, string[]>? Errors);

public class ApiException(string message) : Exception(message);

public class SplitBillApi
{
    private readonly HttpClient _http;

    public SplitBillApi(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<GroupResponse>> GetGroupsAsync() =>
        await _http.GetFromJsonAsync<List<GroupResponse>>("api/groups") ?? new();

    public async Task<GroupResponse> CreateGroupAsync(string name)
    {
        var response = await _http.PostAsJsonAsync("api/groups", new CreateGroupRequest(name));
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<GroupResponse>())!;
    }

    /// <summary>API 回傳錯誤時，把 ProblemDetails 轉成看得懂的訊息</summary>
    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        ApiProblem? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
        }
        catch
        {
            // 回應不是 JSON，使用預設訊息
        }

        var message =
            problem?.Detail
            ?? problem?.Errors?.Values.SelectMany(v => v).FirstOrDefault()
            ?? problem?.Title
            ?? $"發生錯誤（{(int)response.StatusCode}）";

        throw new ApiException(message);
    }
}