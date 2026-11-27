using CampusNotesHub.Api.Data;
using CampusNotesHub.Api.Interfaces;
using CampusNotesHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusNotesHub.Api.Services;

public class SqlNoteRepository : INoteRepository
{
    private readonly AppDbContext _context;

    public SqlNoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LectureNote>> GetAllAsync()
    {
        return await _context.LectureNotes.ToListAsync();
    }

    public async Task AddAsync(LectureNote note)
    {
        _context.LectureNotes.Add(note);
        await _context.SaveChangesAsync();
    }

    public async Task<List<LectureNote>> SearchBySubjectAsync(string subjectCode)
    {
        return await _context.LectureNotes
            .Where(n => n.SubjectCode.ToLower().Contains(subjectCode.ToLower()))
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var note = await _context.LectureNotes.FindAsync(id);
        if (note == null)
        {
            return false;
        }

        _context.LectureNotes.Remove(note);
        await _context.SaveChangesAsync();
        return true;
    }
}