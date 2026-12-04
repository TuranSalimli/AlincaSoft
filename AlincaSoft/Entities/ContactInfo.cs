namespace AlincaSoftApi.Entities
{
    public class ContactInfo:BaseEntity
    {
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }


        public string? Instagram { get; set; }
        public string? Facebook { get; set; }
        public string? LinkedIn { get; set; }
        public string? YouTube { get; set; }
    }
}
