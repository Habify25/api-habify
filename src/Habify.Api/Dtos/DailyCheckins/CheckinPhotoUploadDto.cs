using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.DailyCheckins
{
    public class CheckinPhotoUploadDto
    {
        [Required]
        public IFormFile File { get; set; } = null!;
    }
}