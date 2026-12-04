namespace AlincaSoftApi.Entities
{
    public class Project :BaseEntity
    {
        public Guid CategoryId { get; set; }
        public string Title  { get; set; }
        public string Subtitle { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public string ImageUrl { get; set; }
        public ICollection<ProjectImage> ProjectImages { get; set; }
        public Category Category { get; set; }


    }
}
