namespace TodoApi.Models
{
    public class TodoItem
    {
        public long Id { get; set; }
        public string? Title { get; set; }   // <-- match controller
        public bool IsCompleted { get; set; } // <-- match controller
    }
}
