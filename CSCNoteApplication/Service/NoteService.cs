using CSCNoteAppDomain.Models;
using CSCNotesApplication.Inferfaces;
using CSCNotesApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCNotesApplication.Service
{
    public class NoteService: INoteService
    {
        private readonly INoteRepository _noteRepository;
        public NoteService(INoteRepository noteRepository)
        {
            _noteRepository = noteRepository;
        }

        public async Task<NoteDto> CreateAsync(NoteDto dto)
        {
            var note = new Note
            {
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _noteRepository.AddAsync(note);

            dto.Id = created.Id;
            dto.CreatedAt = created.CreatedAt;

            return dto;
        }

        public async Task<List<NoteDto>> GetAllAsync()
        {
            var notes = await _noteRepository.GetAllAsync();

            return notes.Select(n => new NoteDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                CreatedAt = n.CreatedAt
            }).ToList();
        }

        public async Task<NoteDto?> GetByIdAsync(int id)
        {
            var note = await _noteRepository.GetByIdAsync(id);
            if (note == null) return null;

            return new NoteDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                CreatedAt = note.CreatedAt
            };
        }

        public async Task<NoteDto?> UpdateAsync(NoteDto dto)
        {
            var note = new Note
            {
                Id = dto.Id,
                Title = dto.Title,
                Content = dto.Content
            };

            var updated = await _noteRepository.UpdateAsync(note);
            if (updated == null) return null;
            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await _noteRepository.DeleteAsync(id);
        }
    }
}
