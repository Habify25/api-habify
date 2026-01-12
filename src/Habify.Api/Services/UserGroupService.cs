using Habify.Api.Dtos.Groups;
using Habify.Api.Dtos.UserGroups;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;
using Habify.Api.Auth;

namespace Habify.Api.Services
{
    public class UserGroupService : IUserGroupService
    {
        private readonly IUserGroupRepository _userGroupRepository;
        private readonly IGroupRepository _groupRepository;
        private readonly UserContextService _userContext;

        public UserGroupService(
            IUserGroupRepository userGroupRepository,
            IGroupRepository groupRepository,
            UserContextService userContext)
        {
            _userGroupRepository = userGroupRepository;
            _groupRepository = groupRepository;
            _userContext = userContext;
        }

        // Adds the authenticated user to a group.
        // Returns true if the user is (or becomes) a member.
        public async Task<bool> JoinGroupAsync(int groupId)
        {
            var userId = _userContext.GetUserId();

            // Ensure the group exists before joining.
            var group = await _groupRepository.GetByIdAsync(groupId);
            if (group == null)
                return false;

            // If the user is already a member, treat as success (idempotent behavior).
            if (await _userGroupRepository.IsMemberAsync(userId, groupId))
                return true;

            await _userGroupRepository.AddUserAsync(userId, groupId);
            return true;
        }

        // Removes the authenticated user from a group.
        // Returns true even if the user was not a member (final state is correct).
        public async Task<bool> LeaveGroupAsync(int groupId)
        {
            var userId = _userContext.GetUserId();

            // If the user is not a member, nothing needs to be changed.
            if (!await _userGroupRepository.IsMemberAsync(userId, groupId))
                return true;

            await _userGroupRepository.RemoveUserAsync(userId, groupId);
            return true;
        }

        // Checks whether the authenticated user belongs to a specific group.
        public async Task<bool> IsMemberAsync(int groupId)
        {
            var userId = _userContext.GetUserId();
            return await _userGroupRepository.IsMemberAsync(userId, groupId);
        }

        // Returns all groups the authenticated user belongs to.
        public async Task<IEnumerable<GroupResponseDto>> GetGroupsForUserAsync()
        {
            var userId = _userContext.GetUserId();
            var groups = await _userGroupRepository.GetGroupsForUserAsync(userId);

            return groups.Select(g => new GroupResponseDto
            {
                GroupId = g.GroupId,
                Name = g.Name,
                InviteCode = g.InviteCode,
                CreatedAt = g.CreatedAt
            });
        }

        // Returns all members of a specific group.
        // Usernames are placeholders until Identity usernames are implemented.
        public async Task<IEnumerable<GroupMemberDto>> GetMembersForGroupAsync(int groupId)
        {
            var members = await _userGroupRepository.GetMembersForGroupAsync(groupId);

            return members.Select(m => new GroupMemberDto
            {
                UserId = m.UserId,
                UserName = m.UserId, // TODO: Replace with actual username when Identity is extended.
                JoinedAt = m.JoinedAt
            });
        }

       public async Task<int> CountMembersAsync(int groupId)
        {
            return await _userGroupRepository.CountMembersAsync(groupId);
        }

    }
}