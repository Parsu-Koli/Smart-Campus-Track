using Microsoft.EntityFrameworkCore;
using SCT_BLL.Interfaces;
using SCT_BLL.Services;
using SCT_DAL.Data;
using SCT_DAL.Repository.Implementation;
using SCT_DAL.Repository.Interface;

namespace SCT_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddControllers();
            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

           
            builder.Services.AddScoped<IHodRepository, HodRepository>();
            builder.Services.AddScoped<IHodService, HodService>();

            var app = builder.Build();

            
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
