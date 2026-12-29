namespace KZYHDotNetTraining.RestApi.DataModel
{
    public class ToDoDataModel
    {
        public int ToDoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool DeleteFlag { get; set; }

    }
}
