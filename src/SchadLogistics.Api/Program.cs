using Microsoft.EntityFrameworkCore;
using SchadLogistics.Infrastructure.Data;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// INTENTIONAL ISSUE: Hard-coded connection string (no configuration)
var connectionString = "Server=.\\SQLEXPRESS;Database=SchadLogisticsDb;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<SchadLogisticsDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<SchadLogisticsDbContext>();
    try
    {
        context.Database.Migrate();
        DataSeeder.Seed(context);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error migrating database: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
