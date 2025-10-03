
using Microsoft.EntityFrameworkCore;
using Talabat.APIs.Extensions;
using Talabat.Infrastructure.persistence;
using Talabat.Application;
using Talabat.Infrastructure.persistence.Data;

namespace Talabat.APIs
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
           
            #region configure services

            // Add services to the container.

            builder.Services.AddControllers()
                .AddApplicationPart(typeof(Controllers.AssemblyInformation).Assembly);
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddApplicationServices();

            builder.Services.AddPersistenceServices(builder.Configuration);
           
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            #endregion

            var app = builder.Build();

            #region Update Database & Apply pending migrations and data Seeding -- initialization

            await app.InitializeStoreAsync();

            #endregion
            
            // Configure the HTTP request pipeline.

            #region Configure Middlewares

            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseStaticFiles();


            app.MapControllers(); 

            #endregion

            app.Run();
        }
    }
}
