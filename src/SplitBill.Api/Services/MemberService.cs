using Microsoft.EntityFrameworkCore;
using Npgsql;
using SplitBill.Shared.Dtos;
using SplitBill.Api.Entities;
using SplitBill.Api.Repositories;

namespace SplitBill.Api.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _repository;

    public MemberService(IMemberRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<MemberResponse>> GetAsync(int groupId, int memberId)
    {
        var member = await _repository.GetAsync(groupId, memberId);
        return member is null
            ? Result<MemberResponse>.NotFound("找不到成員")
            : Result<MemberResponse>.Success(ToResponse(member));
    }

    public async Task<Result<MemberResponse>> CreateAsync(int groupId, CreateMemberRequest request)
    {
        var name = request.Name.Trim();

        if (!await _repository.GroupExistsAsync(groupId))
            return Result<MemberResponse>.NotFound("找不到群組");

        if (await _repository.NameExistsAsync(groupId, name))
            return Result<MemberResponse>.Conflict($"群組內已有名為「{name}」的成員");

        var member = new Member { GroupId = groupId, Name = name };
        _repository.Add(member);

        try
        {
            await _repository.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            // 兩個請求同時通過上面的檢查時，由資料庫的唯一索引擋下
            return Result<MemberResponse>.Conflict($"群組內已有名為「{name}」的成員");
        }

        return Result<MemberResponse>.Success(ToResponse(member));
    }

    public async Task<Result<bool>> DeleteAsync(int groupId, int memberId)
    {
        var member = await _repository.GetAsync(groupId, memberId);
        if (member is null)
            return Result<bool>.NotFound("找不到成員");

        if (await _repository.HasExpensesAsync(memberId))
            return Result<bool>.Conflict("此成員已有支出紀錄，無法刪除");

        _repository.Remove(member);
        await _repository.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    public async Task<Result<MemberResponse>> UpdateAsync(int groupId, int memberId, UpdateMemberRequest request)
    {
        var name = request.Name.Trim();

        var member = await _repository.GetAsync(groupId, memberId);
        if (member is null)
            return Result<MemberResponse>.NotFound("找不到成員");

        if (await _repository.NameExistsAsync(groupId, name, excludeMemberId: memberId))
            return Result<MemberResponse>.Conflict($"群組內已有名為「{name}」的成員");

        member.Name = name;

        try
        {
            await _repository.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Result<MemberResponse>.Conflict($"群組內已有名為「{name}」的成員");
        }

        return Result<MemberResponse>.Success(ToResponse(member));
    }

    private static MemberResponse ToResponse(Member member) =>
        new(member.Id, member.Name);

    private static bool IsUniqueViolation(DbUpdateException ex) =>
    ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}