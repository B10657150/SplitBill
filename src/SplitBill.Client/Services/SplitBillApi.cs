using System.Net.Http.Json;
using SplitBill.Shared.Dtos;
using System.Net;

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

    public async Task<List<GroupResponse>> GetGroupsAsync()
    {
        var response = await _http.GetAsync("api/groups");
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<List<GroupResponse>>() ?? new();
    }

    public async Task<GroupResponse> CreateGroupAsync(string name)
    {
        var response = await _http.PostAsJsonAsync("api/groups", new CreateGroupRequest(name));
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<GroupResponse>())!;
    }

    public Task<GroupResponse?> GetGroupAsync(int groupId) =>
        GetOrNullAsync<GroupResponse>($"api/groups/{groupId}");

    public async Task<MemberResponse> AddMemberAsync(int groupId, string name)
    {
        var response = await _http.PostAsJsonAsync(
            $"api/groups/{groupId}/members", new CreateMemberRequest(name));
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<MemberResponse>())!;
    }

    public async Task DeleteMemberAsync(int groupId, int memberId)
    {
        var response = await _http.DeleteAsync($"api/groups/{groupId}/members/{memberId}");
        await EnsureSuccessAsync(response);
    }

    public async Task<List<ExpenseResponse>> GetExpensesAsync(int groupId)
    {
        var response = await _http.GetAsync($"api/groups/{groupId}/expenses");
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<List<ExpenseResponse>>() ?? new();
    }

    public async Task DeleteExpenseAsync(int groupId, int expenseId)
    {
        var response = await _http.DeleteAsync($"api/groups/{groupId}/expenses/{expenseId}");
        await EnsureSuccessAsync(response);
    }

    public async Task<ExpenseResponse> CreateExpenseAsync(int groupId, CreateExpenseRequest request)
    {
        var response = await _http.PostAsJsonAsync($"api/groups/{groupId}/expenses", request);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<ExpenseResponse>())!;
    }

    public Task<GroupBalanceResponse?> GetBalancesAsync(int groupId) =>
    GetOrNullAsync<GroupBalanceResponse>($"api/groups/{groupId}/balances");

    public Task<SettlementResponse?> GetSettlementsAsync(int groupId) =>
        GetOrNullAsync<SettlementResponse>($"api/groups/{groupId}/settlements");

    /// <summary>GET 一筆資料；404 回傳 null，其他錯誤拋出 ApiException</summary>
    private async Task<T?> GetOrNullAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return default;

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>();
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