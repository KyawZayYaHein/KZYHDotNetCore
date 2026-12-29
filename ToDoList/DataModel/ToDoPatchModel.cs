namespace ToDoList.DataModel
{
    public class ToDoPatchModel
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool? IsCompleted { get; set; }
        public DateOnly? DueDate { get; set; }
        public bool? DeleteFlag { get; set; }

    }
}
