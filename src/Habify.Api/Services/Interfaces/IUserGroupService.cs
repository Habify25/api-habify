using Habify.Api.Dtos.Groups;

namespace Habify.Api.Services.Interfaces
{
    public interface IUserGroupService
    {
        Task<bool> JoinGroupAsync(int groupId);
        Task<bool> LeaveGroupAsync(int groupId);
        Task<bool> IsMemberAsync(int groupId);
        Task<IEnumerable<GroupResponseDto>> GetGroupsForUserAsync();
        Task<IEnumerable<GroupMemberDto>> GetMembersForGroupAsync(int groupId);

        //for admin controller
        Task<int> CountMembersAsync(int groupId);

    }
}