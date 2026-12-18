using StudentRegistrationSystem.Models;
using StudentRegistrationSystem.Services;

var frontendWebRoot = ResolveFrontendWebRoot();
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = frontendWebRoot
});

static string ResolveFrontendWebRoot()
{
    var candidates = new[]
    {
        Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "frontend", "wwwroot")),
        Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "frontend", "wwwroot")),
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "frontend", "wwwroot"))
    };

    return candidates.FirstOrDefault(Directory.Exists) ?? candidates[0];
}

// Configure MongoDB Settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// Register MongoDB Student Service
builder.Services.AddSingleton<IStudentService, StudentService>();

// Add MVC Controllers and Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Route directly to StudentsController by default
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}");

app.Run();
