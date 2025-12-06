using CSCNoteAppDomain.Models;
using CSCNotesApplication.Inferfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCNotesInfrasture.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly AppDbContext _dbContext;
        public NoteRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Note>> GetAllAsync()
        {
            return await _dbContext.Notes
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<Note?> GetByIdAsync(int id)
        {
            return await _dbContext.Notes.FindAsync(id);
        }
        public async Task<Note> AddAsync(Note note)
        {
            _dbContext.Notes.Add(note);
            await _dbContext.SaveChangesAsync();
            return note;
        }

        public async Task<Note?> UpdateAsync(Note note)
        {
            var existing = await _dbContext.Notes.FindAsync(note.Id);
            if (existing == null) return null;

            existing.Title = note.Title;
            existing.Content = note.Content;

            await _dbContext.SaveChangesAsync();
            return existing;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var note = await _dbContext.Notes.FindAsync(id);

            if (note == null)
                return false;

            _dbContext.Notes.Remove(note);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
