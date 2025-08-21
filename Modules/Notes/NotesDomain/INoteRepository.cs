using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotesDomain
{
    public interface INoteRepository
    {
        IEnumerable<Note> GetAll();
        Note Add(Note note);
    }
}
