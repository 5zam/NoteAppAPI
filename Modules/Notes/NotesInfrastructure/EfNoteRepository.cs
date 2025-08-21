using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotesDomain;

namespace NotesInfrastructure
{
    public class EfNoteRepository : INoteRepository
    {
        private readonly NotesDbContext _dbContext;

        public EfNoteRepository(NotesDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Note> GetAll()
        {
            // Use EF Core to retrieve all notes
            return _dbContext.Notes.ToList();
        }

        public Note Add(Note note)
        {
            _dbContext.Notes.Add(note);
            _dbContext.SaveChanges();
            return note;
        }
    }
}
