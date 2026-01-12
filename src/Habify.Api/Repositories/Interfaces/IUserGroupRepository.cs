using Habify.Api.Models;

namespace Habify.Api.Repositories.Interfaces
{
    public interface IUserGroupRepository
    {
        Task<bool> IsMemberAsync(string userId, int groupId);
        Task AddUserAsync(string userId, int groupId);
        Task RemoveUserAsync(string userId, int groupId);

        Task<IEnumerable<Group>> GetGroupsForUserAsync(string userId);
        Task<IEnumerable<UserGroup>> GetMembersForGroupAsync(int groupId);

        Task<int> CountMembersAsync(int groupId);

    }
}