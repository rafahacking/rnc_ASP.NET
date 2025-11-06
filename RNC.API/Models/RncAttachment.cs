namespace RNC.API.Models
{
    public class RncAttachment
    {
        public int Id { get; set; }
        public int RncId { get; set; }
        public int? UserId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string? FileType { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Rnc? Rnc { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
