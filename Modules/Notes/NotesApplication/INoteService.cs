using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotesDomain;

namespace NotesApplication
{
    public interface INoteService
    {
        IEnumerable<Note> GetAllNotes();
        Note AddNote(Note note);
    }
}
