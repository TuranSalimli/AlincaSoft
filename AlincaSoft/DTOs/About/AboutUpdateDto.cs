namespace AlincaSoftApi.DTOs.About
{
    public class AboutUpdateDto
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public IFormFile? Image { get; set; }
    }
}
