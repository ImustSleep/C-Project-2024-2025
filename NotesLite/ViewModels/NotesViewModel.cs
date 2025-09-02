using System.Collections.ObjectModel;
using NotesLite.Models;
using NotesLite.Services;

namespace NotesLite.ViewModels;

public class NotesViewModel
{
    private readonly ApiNotesService _api = new();

    public ObservableCollection<Note> Notes { get; } = new();
    public ObservableCollection<Note> FilteredNotes { get; } = new();

    public async Task LoadAsync()
    {
        Notes.Clear();
        var items = await _api.GetAllAsync();
        foreach (var n in items) Notes.Add(n);

        ApplyFilter(""); // show all initially
    }

    public void Filter(string query)
    {
        FilteredNotes.Clear();
        var filtered = string.IsNullOrWhiteSpace(query)
            ? Notes
            : Notes.Where(n =>
                n.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                n.Content.Contains(query, StringComparison.OrdinalIgnoreCase));

        foreach (var n in filtered) FilteredNotes.Add(n);
    }

    public async Task<bool> AddAsync(Note note)
    {
        var created = await _api.CreateAsync(note);
        if (created is null) return false;
        Notes.Add(created);
        Filter(""); // refresh
        return true;
    }

    public async Task<bool> UpdateAsync(Note note)
    {
        var ok = await _api.UpdateAsync(note);
        if (ok) Filter(""); // refresh
        return ok;
    }

    public async Task<bool> DeleteAsync(Note note)
    {
        var ok = await _api.DeleteAsync(note.Id);
        if (ok)
        {
            Notes.Remove(note);
            Filter(""); // refresh
        }
        return ok;
    }

    private void ApplyFilter(string query) => Filter(query);
}
