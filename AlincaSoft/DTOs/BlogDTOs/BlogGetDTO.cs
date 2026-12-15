namespace AlincaSoftApi.DTOs.BlogDTOs
{
    public class BlogGetDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Subtitle { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public LocalizedText ImageAlt { get; set; } = new();
        public DateTime  CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
