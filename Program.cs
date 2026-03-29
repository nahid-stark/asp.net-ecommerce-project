using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options => {
    options.InvalidModelStateResponseFactory = context => {
        var errors = context.ModelState.Where(err => err.Value!.Errors.Count > 0).Select(err => new {
            Field = err.Key,
            Errors = err.Value!.Errors.Select(x => x.ErrorMessage).ToArray(),
        }).ToList();

        var errorString = string.Join("; ", errors.Select(e =>
            $"{e.Field} : {string.Join(", ", e.Errors)}"
        ));

        return new BadRequestObjectResult(new {
            Message = "Validation Failed",
            //Errors = errors,
            Errors = errorString,
        });
    };
});

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();