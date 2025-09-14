using MVC_Identity_Notes.Models;

namespace MVC_Identity_Notes.Interfaces
{
    public interface INoteRepository
    {
        Task<IEnumerable<Note>> GetUserNotesAsync(string userId);
        Task<Note> GetNoteByIdAsync(int id, string userId);
        Task AddNoteAsync(Note note);
        Task UpdateNoteAsync(Note note);
        Task DeleteNoteAsync(int id, string userId);
    }
}
