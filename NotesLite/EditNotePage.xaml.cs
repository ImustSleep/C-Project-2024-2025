using System.Collections.ObjectModel;
using NotesLite.Models;

namespace NotesLite;

public partial class EditNotePage : ContentPage
{
    private readonly ObservableCollection<Note> _notes;
    private readonly bool _isNew;

    // New-note constructor
    public EditNotePage(ObservableCollection<Note> notes)
    {
        InitializeComponent();
        _notes = notes;
        var newNote = new Note { CreatedAt = DateTime.UtcNow };
        BindingContext = newNote;
        _isNew = true;
        Title = "New Note";
    }

    // Edit existing note constructor
    public EditNotePage(ObservableCollection<Note> notes, Note existing)
    {
        InitializeComponent();
        _notes = notes;
        BindingContext = existing; // two-way bind directly to the existing note
        _isNew = false;
        Title = "Edit Note";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (BindingContext is Note note && Navigation.NavigationStack.First() is MainPage home)
        {
            if (home.BindingContext is ViewModels.NotesViewModel vm)
            {
                bool ok;
                if (_isNew)
                    ok = await vm.AddAsync(note);
                else
                    ok = await vm.UpdateAsync(note);

                if (!ok) await DisplayAlert("Error", "Could not save note to API.", "OK");
            }
        }
        await Navigation.PopAsync();
    }

}
