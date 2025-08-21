using Microsoft.EntityFrameworkCore;
using NotesDomain;

namespace NotesInfrastructure;

public class NotesDbContext: DbContext
{
    public NotesDbContext(DbContextOptions<NotesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Note> Notes => Set<Note>();
}
