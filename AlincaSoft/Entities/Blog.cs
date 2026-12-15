namespace AlincaSoftApi.Entities
{
    public class Blog :AuditableEntity
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public LocalizedText ImageAlt { get; set; } = new();
    }
}
