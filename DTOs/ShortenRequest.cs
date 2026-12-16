using System.ComponentModel.DataAnnotations;

namespace UrlShortenerApi.DTOs
{
    public class ShortenRequest
    {
        [Required]
        [Url]
        [StringLength(2048)]
        public string OriginalUrl { get; set; } = string.Empty;
        
        [StringLength(6, MinimumLength = 1)]
        [RegularExpression("^[a-z0-9]*$")]
        public string? CustomCode { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}