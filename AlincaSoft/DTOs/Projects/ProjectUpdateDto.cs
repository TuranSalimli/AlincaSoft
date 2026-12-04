namespace AlincaSoftApi.DTOs.Projects
{
    public class ProjectUpdateDto
    {
        public Guid CategoryId { get; set; }
        public string Title { get; set; }
        public string Subtitle  { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public IFormFile? Image { get; set; }
        public List<IFormFile>? Images { get; set; }
    }
}
