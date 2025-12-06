using CSCNoteAppDomain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCNotesApplication.Inferfaces
{
    public interface INoteRepository
    {
        Task<Note> AddAsync(Note note);
        Task<Note?> UpdateAsync(Note note);
        Task<bool> DeleteAsync(int id);
        Task<Note?> GetByIdAsync(int id);
        Task<List<Note>> GetAllAsync();
    }
}
