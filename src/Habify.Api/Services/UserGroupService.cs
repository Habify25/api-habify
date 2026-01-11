using Habify.Api.Dtos.Groups;
using Habify.Api.Dtos.UserGroups;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;

namespace Habify.Api.Services
{
    public class UserGroupService : IUserGroupService
    {
        private readonly IUserGroupRepository _userGroupRepository;
        private readonly IGroupRepository _groupRepository;

        public UserGroupService(
            IUserGroupRepository userGroupRepository,
            IGroupRepository groupRepository)
        {
            _userGroupRepository = userGroupRepository;
            _groupRepository = groupRepository;
        }

        public async Task<bool> JoinGroupAsync(string userId, int groupId)
        {
            var group = await _groupRepository.GetByIdAsync(groupId);
            if (group == null)
                return false;

            await _userGroupRepository.AddUserAsync(userId, groupId);
            return true;
        }

        public async Task<bool> LeaveGroupAsync(string userId, int groupId)
        {
            if (!await _userGroupRepository.IsMemberAsync(userId, groupId))
                return false;

            await _userGroupRepository.RemoveUserAsync(userId, groupId);
            return true;
        }

        public async Task<bool> IsMemberAsync(string userId, int groupId)
        {
            return await _userGroupRepository.IsMemberAsync(userId, groupId);
        }

        public async Task<IEnumerable<GroupResponseDto>> GetGroupsForUserAsync(string userId)
        {
            var groups = await _userGroupRepository.GetGroupsForUserAsync(userId);

            return groups.Select(g => new GroupResponseDto
            {
                GroupId = g.GroupId,
                Name = g.Name,
                InviteCode = g.InviteCode,
                CreatedAt = g.CreatedAt
            });
        }

        public async Task<IEnumerable<GroupMemberDto>> GetMembersForGroupAsync(int groupId)
        {
            var members = await _userGroupRepository.GetMembersForGroupAsync(groupId);

            return members.Select(m => new GroupMemberDto
            {
                UserId = m.UserId,
                UserName = m.UserId, // placeholder until Identity is added
                JoinedAt = m.JoinedAt
            });
        }
    }
}