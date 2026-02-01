using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.Groups
{
    public class JoinGroupRequestDto
    {
        [Required]
        [StringLength(10)]
        public string InviteCode { get; set; } = default!;
    }
}
