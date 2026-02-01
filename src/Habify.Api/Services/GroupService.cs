using Habify.Api.Dtos.Groups;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;
using Habify.Api.Auth;

namespace Habify.Api.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly UserContextService _userContext;
        private readonly IUserGroupRepository _userGroupRepository;

        public GroupService(
            IGroupRepository groupRepository,
            IUserGroupRepository userGroupRepository,
            UserContextService userContext)
        {
            _groupRepository = groupRepository;
            _userGroupRepository = userGroupRepository;
            _userContext = userContext;
        }

        // Creates a new group and assigns ownership to the authenticated user.
        public async Task<GroupResponseDto> CreateGroupAsync(GroupCreateDto dto)
        {
            var userId = _userContext.GetUserId();
            var inviteCode = await _groupRepository.GenerateInviteCodeAsync();

            var group = new Group
            {
                Name = dto.Name,
                InviteCode = inviteCode,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = userId
            };

            await _groupRepository.AddAsync(group);
            await _userGroupRepository.AddUserAsync(userId, group.GroupId);

            return new GroupResponseDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                InviteCode = group.InviteCode,
                CreatedAt = group.CreatedAt
            };
        }

        // Returns all groups created by the authenticated user.
        public async Task<IEnumerable<GroupResponseDto>> GetMyGroupsAsync()
        {
            var userId = _userContext.GetUserId();
            var groups = await _groupRepository.GetByUserAsync(userId);

            return groups.Select(g => new GroupResponseDto
            {
                GroupId = g.GroupId,
                Name = g.Name,
                InviteCode = g.InviteCode,
                CreatedAt = g.CreatedAt
            });
        }

        // Retrieves a group by its invite code (no ownership required).
        public async Task<GroupResponseDto?> GetByInviteCodeAsync(string inviteCode)
        {
            var group = await _groupRepository.GetByInviteCodeAsync(inviteCode);
            if (group == null)
                return null;

            return new GroupResponseDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                InviteCode = group.InviteCode,
                CreatedAt = group.CreatedAt
            };
        }

        // Retrieves a group by ID (no ownership required for viewing).
        public async Task<GroupResponseDto?> GetByIdAsync(int groupId)
        {
            var group = await _groupRepository.GetByIdAsync(groupId);
            if (group == null)
                return null;

            return new GroupResponseDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                InviteCode = group.InviteCode,
                CreatedAt = group.CreatedAt
            };
        }

        // Updates a group only if the authenticated user is the creator.
        public async Task<bool> UpdateGroupAsync(int groupId, GroupUpdateDto dto)
        {
            var userId = _userContext.GetUserId();
            var group = await _groupRepository.GetByIdAsync(groupId);

            if (group == null)
                return false;

            // Ownership enforcement
            if (group.CreatedByUserId != userId)
                return false;

            group.Name = dto.Name;
            await _groupRepository.UpdateAsync(group);

            return true;
        }

        // Deletes a group only if the authenticated user is the creator.
        public async Task<bool> DeleteGroupAsync(int groupId)
        {
            var userId = _userContext.GetUserId();
            var group = await _groupRepository.GetByIdAsync(groupId);

            if (group == null)
                return false;

            // Ownership enforcement
            if (group.CreatedByUserId != userId)
                return false;

            await _groupRepository.DeleteAsync(groupId);
            return true;
        }
    }
}