public class CategoryReadDTO {
    public Guid CategoryId { get; set; }
    public required string CategoryName { get; set; }
    public required string Description { get; set; } = string.Empty;
    //public DateTime CreatedAt { get; set; }
}