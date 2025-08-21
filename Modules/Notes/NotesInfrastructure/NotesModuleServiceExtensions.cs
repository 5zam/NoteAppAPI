using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotesApplication;
using NotesDomain;

namespace NotesInfrastructure
{
    public static class NotesModuleServiceExtensions
    {
        public static IServiceCollection AddNotesModule(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext (Scoped by default with AddDbContext)
            services.AddDbContext<NotesDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("NotesConnection")));

            // Repository & Service (Scoped to match DbContext)
            services.AddScoped<INoteRepository, EfNoteRepository>();
            services.AddScoped<INoteService, NoteService>();

            return services;
        }
    }
}
