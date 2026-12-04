namespace AlincaSoftApi.DTOs.About
{
    public class AboutGetDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string? ImageUrl { get; set; }
        public bool Isdeleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
