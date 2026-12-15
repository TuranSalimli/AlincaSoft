namespace AlincaSoftApi.DTOs.BlogDTOs
{
    public class BlogPostDTO
    {
        public string Title { get; set; }
        public string? Subtitle { get; set; }
        public string Description { get; set; }
        public IFormFile? Image { get; set; }
        public LocalizedText ImageAlt { get; set; } = new();
    }
}
