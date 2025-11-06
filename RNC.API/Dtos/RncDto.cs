namespace RNC.API.Dtos
{
    public class RncDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Status { get; set; }
        public int Priority { get; set; }
        public int CreatedByUserId { get; set; }
        public int? AssignedToUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string? Resolution { get; set; }
        public string? RootCause { get; set; }
        public UserDto? CreatedByUser { get; set; }
        public UserDto? AssignedToUser { get; set; }
        public List<RncCommentDto> Comments { get; set; } = new();
        public List<RncAttachmentDto> Attachments { get; set; } = new();
    }

    public class CreateRncDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Priority { get; set; } = 2;
        public DateTime? DueDate { get; set; }
    }

    public class UpdateRncDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
        public int? AssignedToUserId { get; set; }
        public string? Resolution { get; set; }
        public string? RootCause { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class RncCommentDto
    {
        public int Id { get; set; }
        public int RncId { get; set; }
        public int? UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public UserDto? User { get; set; }
    }

    public class CreateRncCommentDto
    {
        public string Content { get; set; } = string.Empty;
    }

    public class RncAttachmentDto
    {
        public int Id { get; set; }
        public int RncId { get; set; }
        public int? UserId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string? FileType { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime CreatedAt { get; set; }
        public UserDto? User { get; set; }
    }
}
