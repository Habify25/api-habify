using Habify.Api.Models;

namespace Habify.Api.Repositories.Interfaces
{
    public interface IGroupRepository
    {
        Task<Group?> GetByIdAsync(int id);
        Task<Group?> GetByInviteCodeAsync(string inviteCode);
        Task<IEnumerable<Group>> GetAllAsync();
        Task AddAsync(Group group);
        Task DeleteAsync(int id);
    }
}