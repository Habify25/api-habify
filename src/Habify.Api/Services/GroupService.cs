using Habify.Api.Dtos.Groups;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;

namespace Habify.Api.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;

        public GroupService(IGroupRepository groupRepository)
        {
            _groupRepository = groupRepository;
        }

        public async Task<GroupResponseDto> CreateGroupAsync(GroupCreateDto dto)
        {
            var inviteCode = await _groupRepository.GenerateInviteCodeAsync();

            var group = new Group
            {
                Name = dto.Name,
                InviteCode = inviteCode,
                CreatedAt = DateTime.UtcNow
            };

            await _groupRepository.AddAsync(group);

            return new GroupResponseDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                InviteCode = group.InviteCode,
                CreatedAt = group.CreatedAt
            };
        }

        public async Task<IEnumerable<GroupResponseDto>> GetByUserAsync(string userId)
        {
            var groups = await _groupRepository.GetByUserAsync(userId);

            return groups.Select(g => new GroupResponseDto
            {
                GroupId = g.GroupId,
                Name = g.Name,
                InviteCode = g.InviteCode,
                CreatedAt = g.CreatedAt
            });
        }

        public async Task<GroupResponseDto?> GetByInviteCodeAsync(string inviteCode)
        {
            var group = await _groupRepository.GetByInviteCodeAsync(inviteCode);
            if (group == null) return null;

            return new GroupResponseDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                InviteCode = group.InviteCode,
                CreatedAt = group.CreatedAt
            };
        }

        public async Task<GroupResponseDto?> GetByIdAsync(int groupId)
        {
            var group = await _groupRepository.GetByIdAsync(groupId);
            if (group == null) return null;

            return new GroupResponseDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                InviteCode = group.InviteCode,
                CreatedAt = group.CreatedAt
            };
        }

        public async Task<bool> UpdateGroupAsync(int groupId, GroupUpdateDto dto)
        {
            var group = await _groupRepository.GetByIdAsync(groupId);
            if (group == null) return false;

            group.Name = dto.Name;
            await _groupRepository.UpdateAsync(group);

            return true;
        }

        public async Task DeleteGroupAsync(int groupId)
        {
            await _groupRepository.DeleteAsync(groupId);
        }
    }
}