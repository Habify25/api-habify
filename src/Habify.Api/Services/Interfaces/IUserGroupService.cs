using Habify.Api.Dtos.Groups;
using Habify.Api.Dtos.UserGroups;

namespace Habify.Api.Services.Interfaces
{
    public interface IUserGroupService
    {
        Task<bool> JoinGroupAsync(string userId, int groupId);
        Task<bool> LeaveGroupAsync(string userId, int groupId);

        Task<IEnumerable<GroupResponseDto>> GetGroupsForUserAsync(string userId);
        Task<IEnumerable<GroupMemberDto>> GetMembersForGroupAsync(int groupId);

        Task<bool> IsMemberAsync(string userId, int groupId);
    }
}