using StudentCRM.Data;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Pages service
builder.Services.AddRazorPages();

// Register DatabaseHelper so it can be used in all pages
builder.Services.AddSingleton<DatabaseHelper>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();