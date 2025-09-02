using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NotesLite.Api.Data;

// EF uses this at design-time for Add-Migration / Update-Database.
// It ignores Program.cs and appsettings.json.
public class NotesDbContextFactory : IDesignTimeDbContextFactory<NotesDbContext>
{
    public NotesDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<NotesDbContext>();

        // HARD-CODED because I couldn't get it to work anyother way.
        var cs = "Server=127.0.0.1;Port=3306;Database=noteslite;User=noteslite;Password=notespass123;SslMode=None;TreatTinyAsBoolean=true";


        options.UseMySql(cs, ServerVersion.AutoDetect(cs));
        return new NotesDbContext(options.Options);
    }
}
