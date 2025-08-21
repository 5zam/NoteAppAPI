

using Microsoft.EntityFrameworkCore;
using NoteApp.web.Endpoints;
using NotesInfrastructure;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


//dbcontext
//builder.Services.AddDbContext<NotesDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("NotesConnection")));

//repositry , service
//builder.Services.AddScoped<INoteRepository, EfNoteRepository>();
//builder.Services.AddScoped<INoteService, NoteService>();


//extension method
builder.Services.AddNotesModule(builder.Configuration);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


//endpoints 
app.MapNotesEndpoints();



app.Run();

