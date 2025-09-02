using NotesLite.ViewModels;
using NotesLite.Models;

namespace NotesLite;

public partial class MainPage : ContentPage
{
    private NotesViewModel Vm => (NotesViewModel)BindingContext;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = new NotesViewModel();
    }

    private async void OnNoteSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Note selectedNote)
        {
            await Navigation.PushAsync(new NoteDetailPage { BindingContext = selectedNote });
            ((CollectionView)sender).SelectedItem = null;
        }
    }

    private async void OnAddNoteClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditNotePage(Vm.Notes));
    }

    private async void OnEditNoteClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Note note)
            await Navigation.PushAsync(new EditNotePage(Vm.Notes, note));
    }

    private async void OnDeleteNoteClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Note note)
        {
            bool confirm = await DisplayAlert("Delete", $"Delete \"{note.Title}\"?", "Yes", "No");
            if (confirm)
            {
                var ok = await Vm.DeleteAsync(note);
                if (!ok) await DisplayAlert("Error", "Could not delete via API.", "OK");
            }
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Vm.LoadAsync();
    }

    // NEW: filter notes as you type
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        Vm.Filter(e.NewTextValue);
    }
}
