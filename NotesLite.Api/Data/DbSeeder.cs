using System.Linq;
using NotesLite.Api.Models;

namespace NotesLite.Api.Data
{
    public static class DbSeeder
    {
        public static void Seed(NotesDbContext context)
        {
            // Ensure DB exists (safe in dev)
            context.Database.EnsureCreated();

            // Only add seed rows if table is empty
            if (!context.Notes.Any())
            {
                context.Notes.AddRange(
                    new Note { Title = "First Note", Content = "This is your first seeded note." },
                    new Note { Title = "Shopping", Content = "Milk, eggs, bread" },
                    new Note { Title = "Todo", Content = "Finish MAUI project" }
                );

                context.SaveChanges();
            }
        }
    }
}
