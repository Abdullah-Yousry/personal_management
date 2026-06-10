namespace PersonalManegement.Models
{
    public class User 
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; } = UserRole.User;
        // Sessions realations
        public ICollection<Session> Sessions { get; set; }
        // Category realations
        public ICollection<Category> Categories{ get; set; }
    }
    public enum UserRole { User, Admin}
}
