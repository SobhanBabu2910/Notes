using CSCNotesApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCNotesApplication.Inferfaces
{
    public interface INoteService
    {
        Task<NoteDto> CreateAsync(NoteDto dto);
        Task<NoteDto?> UpdateAsync(NoteDto dto);
        Task<bool> DeleteAsync(int id);
        Task<NoteDto?> GetByIdAsync(int id);
        Task<List<NoteDto>> GetAllAsync();
    }
}
