using asp_dotnet_practice_proj.View;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options => {
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options => {
    options.InvalidModelStateResponseFactory = context => {
        // var errors = context.ModelState.Where(modelStateData => modelStateData.Value!.Errors.Count > 0)
        // .Select(modelStateErrorInstance => new {
        //     Field = modelStateErrorInstance.Key,
        //     Errors = modelStateErrorInstance.Value!.Errors
        //     .Select(errorData => errorData.ErrorMessage).ToArray(),
        // }).ToList();

        // string errorString = string.Join("; ", errors.Select(e =>
        //     $"{e.Field} : {string.Join(", ", e.Errors)}"
        // ));

        List<string> errors = context.ModelState.Where(modelStateData => modelStateData.Value!.Errors.Count > 0)
        .SelectMany(modelStateErrorInstance => modelStateErrorInstance.Value!.Errors
        .Select(errorData => errorData.ErrorMessage))
        .ToList();

        return new BadRequestObjectResult(ApiResponseTemplate<List<string>>.ErrorResponse(errors: errors, statusCode: 400, message: "Validation Failed"));
    };
});

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();