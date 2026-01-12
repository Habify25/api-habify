using Habify.Api.Models;

namespace Habify.Api.Repositories.Interfaces
{
    public interface IGroupRepository
    {
        Task<Group?> GetByIdAsync(int id);
        Task<Group?> GetByInviteCodeAsync(string inviteCode);
        Task<IEnumerable<Group>> GetAllAsync();
        Task<IEnumerable<Group>> GetByUserAsync(string userId);

        Task AddAsync(Group group);
        Task UpdateAsync(Group group);
        Task DeleteAsync(int id);

        Task<string> GenerateInviteCodeAsync();
        Task AddUserToGroupAsync(string userId, int groupId);
    }
}