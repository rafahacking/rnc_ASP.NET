namespace RNC.API.Models
{
    public class RncComment
    {
        public int Id { get; set; }
        public int RncId { get; set; }
        public int? UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Rnc? Rnc { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
