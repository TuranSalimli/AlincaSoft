namespace AlincaSoftApi.Entities
{
    public class About : BaseEntity
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string? ImageUrl { get; set; }
    }
}
