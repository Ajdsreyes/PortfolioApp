var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// This allows you to use Controllers and Razor Views (.cshtml files)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// This allows your CSS, JS, and Images in wwwroot to be served
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// This Maps your URLs. 
// E.g., yourdomain.com/Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();