using System.ComponentModel.DataAnnotations;

public class CategoryCreateDTO {

    [Required(ErrorMessage = "Category name is required")]
    public string CategoryName { get; set; } = string.Empty;

     [Required(ErrorMessage = "Category Description is must required")] 
     [MinLength(3, ErrorMessage = "Must be atleast 3 characters long")]
    public string Description { get; set; } = string.Empty;
}