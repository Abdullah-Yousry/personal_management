namespace PersonalManegement.Models
{
    public class Session
    {
        public int SessionId { get; set; }
        public int TotalTimeInMin { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public DateTime? Date { get; set; } // take th time of the first start 
        public string Description { get; set; }
        public DateTime? StartTime { get; set; } // REQUIRED for the Start/Stop logic
        public Status Status { get; set; }

        // User realations
        public int UserId { get; set; }
        public User User { get; set; }
        // Category realations
        public int CategoryId { get; set; }
        public Category Category{ get; set; }
    }
    public enum Status
    {
        Pending,
        Running,
        Paused,
        Finished
    }

}
