using Microsoft.AspNetCore.Mvc;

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
            //CreatedAt = category.CreatedAt,
        }).ToList();
        return Ok(categoryList);
    }

    [HttpPost]
    public IActionResult CreateCategory([FromBody] CategoryCreateDTO categoryDataFromUser) {
        if (!ModelState.IsValid) {
            var errors = ModelState.Where(err => err.Value!.Errors.Count > 0).Select(err => new {
                Field = err.Key,
                Errors = err.Value!.Errors.Select(x => x.ErrorMessage).ToArray(),
            }).ToList();

            var errorString = string.Join("; ", errors.Select(e => 
            $"{e.Field} : {string.Join(", ", e.Errors)}"
            ));

            return BadRequest(errorString);
        }
        Category newCategory = new() {
            CategoryId = Guid.NewGuid(),
            CategoryName = categoryDataFromUser.CategoryName,
            Description = categoryDataFromUser.Description,
            CreatedAt = DateTime.UtcNow,
        };
        categories.Add(newCategory);
        return Created($"/api/v1/categories/{newCategory.CategoryId}", newCategory);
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
        foundCategory.CategoryName = updatedCategoryData.CategoryName;
        foundCategory.Description = updatedCategoryData.Description;
        return NoContent();
    }
}