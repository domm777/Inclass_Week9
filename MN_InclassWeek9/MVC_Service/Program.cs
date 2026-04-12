using Shared.Exceptions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// httpClient to point to the API Gateway
builder.Services.AddHttpClient("GatewayClient", client => {
    // URL of the API Gateway
    client.BaseAddress = new Uri("http://localhost:5062");
    // required by gateway middleware
    client.DefaultRequestHeaders.Add("X-Api-Key", "super-secret-key-123");
});

var app = builder.Build();

// register global exception middleware from class lib
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
