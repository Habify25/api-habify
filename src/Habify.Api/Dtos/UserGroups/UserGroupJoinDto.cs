using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.UserGroups
{
    public class UserGroupJoinDto
    {
        [Required]
        public string UserId { get; set; } = default!;

        [Required]
        public string InviteCode { get; set; } = default!;
    }
}