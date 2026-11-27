using CampusNotesHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusNotesHub.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // මේකෙන් තමයි Database එකේ "LectureNotes" කියන Table එක හැදෙන්නේ
    public DbSet<LectureNote> LectureNotes { get; set; }
}