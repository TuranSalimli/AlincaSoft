namespace AlincaSoftApi.Entities
{
    public class ProjectImage :BaseEntity
    {
        public Guid ProjectId { get; set; }

        public string ImageUrl { get; set; }

        public Project Project { get; set; }
    }
}
