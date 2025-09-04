
namespace EventPlannerWebApplication.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public int UserType { get; set; }

        public string UserTypeText
        {
            get
            {
                return UserType switch
                {
                    1 => "Admin User",
                    2 => "Standard User",
                    3 => "External User",
                    4 => "Guest User",
                    _ => "Unknown"
                };
            }
        }
    }
}