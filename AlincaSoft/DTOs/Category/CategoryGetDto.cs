namespace AlincaSoftApi.DTOs.Category
{
    public class CategoryGetDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
