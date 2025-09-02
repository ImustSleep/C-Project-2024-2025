using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using NotesLite.Models;


namespace NotesLite.Services
{
    public class ApiNotesService
    {
        private const string BASE_URL = "http://localhost:8080";

        private readonly HttpClient _http = new() { BaseAddress = new Uri(BASE_URL) };

        public async Task<List<Note>> GetAllAsync(string? q = null)
        {
            var url = string.IsNullOrWhiteSpace(q) ? "/api/notes" : $"/api/notes?q={Uri.EscapeDataString(q)}";
            var result = await _http.GetFromJsonAsync<List<Note>>(url);
            return result ?? new List<Note>();
        }

        public async Task<Note?> CreateAsync(Note note)
        {
            var resp = await _http.PostAsJsonAsync("/api/notes", note);
            return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<Note>() : null;
        }

        public async Task<bool> UpdateAsync(Note note)
        {
            var resp = await _http.PutAsJsonAsync($"/api/notes/{note.Id}", note);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resp = await _http.DeleteAsync($"/api/notes/{id}");
            return resp.IsSuccessStatusCode;
        }

    }
}
