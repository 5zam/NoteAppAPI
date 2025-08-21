using NotesDomain;

namespace NotesApplication;

public class NoteService : INoteService
{
    private readonly INoteRepository _repository;

    public NoteService(INoteRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<Note> GetAllNotes()
    {
        return _repository.GetAll();
    }

    public Note AddNote(Note note)
    {
        return _repository.Add(note);
    }
}
