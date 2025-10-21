
using Adel_Mostafa_0523056.ApplicationDbContextFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.CoachRepoFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.CompetitionRepoFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.GenericRepoFolder;
using Adel_Mostafa_0523056.RepositoriesFolder.PlayerRepo;
using Adel_Mostafa_0523056.RepositoriesFolder.TeamRepoFolder;
using Microsoft.EntityFrameworkCore;

namespace Adel_Mostafa_0523056
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
            builder.Services.AddControllers();

            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            builder.Services.AddScoped<ICoachRepo, CoachRepo>();
            builder.Services.AddScoped<ITeamRepo, TeamRepo>();
            builder.Services.AddScoped<IPlayerRepo, PlayerRepo>();
            builder.Services.AddScoped<ICompetitionRepo, CompetitionRepo>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
