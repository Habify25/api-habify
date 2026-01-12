using Habify.Api.Dtos.Groups;

namespace Habify.Api.Services.Interfaces
{
    public interface IGroupService
    {
        Task<GroupResponseDto> CreateGroupAsync(GroupCreateDto dto);
        Task<IEnumerable<GroupResponseDto>> GetMyGroupsAsync();
        Task<GroupResponseDto?> GetByInviteCodeAsync(string inviteCode);
        Task<GroupResponseDto?> GetByIdAsync(int groupId);
        Task<bool> UpdateGroupAsync(int groupId, GroupUpdateDto dto);
        Task<bool> DeleteGroupAsync(int groupId);
    }
}