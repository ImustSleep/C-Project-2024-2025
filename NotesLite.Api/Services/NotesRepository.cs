using NotesLite.Api.Models;


namespace NotesLite.Api.Services
{
    public interface INotesRepository
    {
        IEnumerable<Note> GetAll(string? q = null);
        Note? Get(int id);
        Note Add(Note note);
        bool Update(int id, Note note);
        bool Delete(int id);

    }
    public class NotesRepository : INotesRepository
    {
        private readonly List<Note> _notes = new()
        {
            new Note { Id = 1, Title = "Groceries", Content = "Eggs, milk, bread", CreatedAt = DateTime.UtcNow.AddHours(-6) },
            new Note { Id = 2, Title = "Study", Content = "MAUI MVVM + API steps", CreatedAt = DateTime.UtcNow.AddHours(-3) },
            new Note { Id = 3, Title = "Ideas", Content = "Try search feature later", CreatedAt = DateTime.UtcNow.AddHours(-1) }
        };

        private int _nextId = 4;

        public IEnumerable<Note> GetAll(string? q = null)
        {
            if (string.IsNullOrWhiteSpace(q))
                return _notes;
            return _notes.Where(n => (n.Title?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                      (n.Content?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        public Note? Get(int id)
        {
            return _notes.FirstOrDefault(n => n.Id == id);
        }

        public Note Add (Note note)
        {
            note.Id = _nextId++;
            note.CreatedAt = DateTime.UtcNow;
            _notes.Add(note);
            return note;
        }

        public bool Update(int id, Note note)
        {
            var existing = Get(id);
            if (existing is null)
            {
                return false;
            }
            existing.Title = note.Title;
            existing.Content = note.Content;
            return true;
        }

        public bool Delete(int id)
        {
            var n = Get(id);
            return n is not null && _notes.Remove(n);
        }
    }
}
