using NotesApplication.DTOs;
using NotesApplication;
using NotesDomain;

namespace NoteApp.web.Endpoints; 

   
        public static class NotesEndpoints
        {
            // ✅ extension method signature
            public static IEndpointRouteBuilder MapNotesEndpoints(this IEndpointRouteBuilder app)
            {
                var notes = app.MapGroup("/notes").WithTags("Notes");

        // GET /notes
        notes.MapGet("/", (INoteService service) =>
        {
            var items = service.GetAllNotes(); // IEnumerable<Note>
            var dtos = items.Select(n => new NoteDto(n.Id, n.Text));
            return TypedResults.Ok(dtos);
        });

        // POST /notes
        notes.MapPost("/", (CreateNoteDto input, INoteService service) =>
        {
            var entity = new Note { Text = input.Text }; // no CreatedAt for Step 9
            var created = service.AddNote(entity);
            var dto = new NoteDto(created.Id, created.Text);
            return TypedResults.Created($"/notes/{dto.Id}", dto);
        }); ;

                //GET by id

                //update

                //delete
                return app;
            }
        }




