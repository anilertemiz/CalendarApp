using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarApp.Data
{
    public class RefreshToken
    {
        public int Id { get; set; }

        [Required] public string Token { get; set; } = default!;
        public DateTime Expires { get; set; }
        public DateTime Created { get; set; }
        public string? CreatedByIp { get; set; }

        public DateTime? Revoked { get; set; }
        public string? RevokedByIp { get; set; }
        public string? ReplacedByToken { get; set; }
        public bool IsActive => Revoked == null && DateTime.UtcNow <= Expires;

        [Required] public string UserId { get; set; } = default!;
        [ForeignKey(nameof(UserId))] public AppUser User { get; set; } = default!;
    }
}
