using CampusNotesHub.Api.Models;

namespace CampusNotesHub.Api.Interfaces;

public interface INoteRepository
{
    Task<List<LectureNote>> GetAllAsync();
    Task AddAsync(LectureNote note);
    Task<List<LectureNote>> SearchBySubjectAsync(string subjectCode);
    Task<bool> DeleteAsync(int id);
}