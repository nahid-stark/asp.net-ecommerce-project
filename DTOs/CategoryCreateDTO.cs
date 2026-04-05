using System.ComponentModel.DataAnnotations;

public class CategoryCreateDTO {

    [Required(ErrorMessage = "Category name is required")]
    public required string CategoryName { get; set; }

     [Required(ErrorMessage = "Category Description is must required")] 
     [MinLength(3, ErrorMessage = "Must be atleast 3 characters long")]
    public required string Description { get; set; }
}