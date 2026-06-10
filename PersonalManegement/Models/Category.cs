namespace PersonalManegement.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        // User Relation
        public int UserId { get; set; }
        public User User { get; set; }
        // Session Realation
        public IEnumerable<Session> Sessions { get; set; }
    }
}
