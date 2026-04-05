using asp_dotnet_practice_proj.View;
using Microsoft.AspNetCore.Mvc;

namespace asp_dotnet_practice_proj.Controllers;

[ApiController]
[Route("api/v1/category")]
public class CategoryController : ControllerBase {
    private static List<Category> categories = [];

    [HttpGet]
    public IActionResult GetCategories([FromQuery] string queryValue = "") {
        // if (!string.IsNullOrEmpty(queryValue)) {
        //     Console.WriteLine(queryValue);
        //     List<Category> searchedResult = [.. categories.Where(category => category.CategoryName.Contains(queryValue, StringComparison.OrdinalIgnoreCase))];
        //     return Ok(searchedResult);
        // }
        List<CategoryReadDTO> categoryList = categories.Select(category => new CategoryReadDTO {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            CreatedAt = category.CreatedAt,
        }).ToList();
        return Ok(ApiResponseTemplate<List<CategoryReadDTO>>.SuccessResponse(
            data: categoryList, 
            statusCode: 200, 
            message: "Working Fine :)"
        ));
    }

    [HttpPost]
    public IActionResult CreateCategory([FromBody] CategoryCreateDTO categoryDataFromUser) {
        Category newCategory = new() {
            CategoryId = Guid.NewGuid(),
            CategoryName = categoryDataFromUser.CategoryName,
            Description = categoryDataFromUser.Description,
            CreatedAt = DateTime.Now,
        };
        categories.Add(newCategory);

        CategoryReadDTO categoryReadDTO = new() {
            CategoryId = newCategory.CategoryId,
            CategoryName = newCategory.CategoryName,
            Description = newCategory.Description,
            CreatedAt = newCategory.CreatedAt,
        };
        return Created(
            $"/api/v1/categories/{newCategory.CategoryId}", 
            ApiResponseTemplate<CategoryReadDTO>.SuccessResponse(
                statusCode: 201,
                data: categoryReadDTO,
                message: "Category Created Successfully :)"
            ));
    }

    [HttpDelete("{categoryId:guid}")]
    public IActionResult DeleteCategoryById([FromRoute] Guid categoryId) {
        var foundCategory = categories.FirstOrDefault(Category => Category.CategoryId == categoryId);
        if (foundCategory == null) {
            return NotFound("No category found with this id!");
        }
        categories.Remove(foundCategory);
        return NoContent();
    }

    [HttpPut("{categoryId:guid}")]
    public IActionResult UpdateCategoryById([FromRoute] Guid categoryId, [FromBody] CategoryUpdateDTO updatedCategoryData) {
        var foundCategory = categories.FirstOrDefault(Category => Category.CategoryId == categoryId);
        if (foundCategory == null) {
            return NotFound("No category found with this id!");
        }
        List<string> changedFields = [];
        if(!string.IsNullOrWhiteSpace(updatedCategoryData.CategoryName)) {
            foundCategory.CategoryName = updatedCategoryData.CategoryName;
            changedFields.Add("Name");
        }
        if(!string.IsNullOrWhiteSpace(updatedCategoryData.Description)) {
            foundCategory.Description = updatedCategoryData.Description;
            changedFields.Add("Description");
        }
        if(changedFields.Count == 0) return BadRequest("No Data Provided For Update Request! :(");
        else return Ok(ApiResponseTemplate<object>.SuccessResponse(
            data: null, 
            statusCode: 200, 
            message: $"Data Updated for fields {string.Join(", ", changedFields)} :)"
        ));
    }
}