using Microsoft.EntityFrameworkCore;
using NotesLite.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Docker.json", optional: true);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var cs = builder.Configuration.GetConnectionString("MySql")
         ?? "Server=db;Port=3306;Database=noteslite;User=noteslite;Password=notespass123;SslMode=None;TreatTinyAsBoolean=true";

builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseMySql(cs, ServerVersion.AutoDetect(cs)));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    var isContainer = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

    if (isContainer)
    {
        // Create table if it's missing 
        db.Database.EnsureCreated();
    }
    else
    {
        // Migration
        db.Database.Migrate();
        try { DbSeeder.Seed(db); } catch {  }
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
