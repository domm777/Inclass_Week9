using Shared.Exceptions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

// if NOTHING WORKS USE THIS // IT'S DANGEROUSE // USE LAST RESORT
//builder.Services.AddSwaggerGen(c => {
//    // This tells Swagger to just pick the first one if there is a duplicate URL conflict
//    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
//});

var app = builder.Build();

// refrence global exception middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment()){
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

// Example Endpoint
app.MapGet("/weatherforecast", () => {
    return Results.Ok(new { Service = "Service A", Message = "Hello from Service A" });
});
app.Run();
