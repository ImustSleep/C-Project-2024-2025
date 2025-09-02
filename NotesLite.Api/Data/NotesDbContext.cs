using Microsoft.EntityFrameworkCore;
using NotesLite.Api.Models;

namespace NotesLite.Api.Data;

public class NotesDbContext : DbContext
{
    public NotesDbContext(DbContextOptions<NotesDbContext> options) : base(options) { }

    public DbSet<Note> Notes => Set<Note>();
}
