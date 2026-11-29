using Dome1.Data;

using Microsoft.EntityFrameworkCore;
using System.Reflection;


using Dome1.UnitOfWork;
using Dome1.Repositories;
using Dome1.Services;
namespace Dome1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddDbContext<ClinicDbContext>(
                options =>
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString(
                            "ClinicConnection"
                        )
                    )
            );

            builder.Services.AddScoped<
                IUnitOfWork,
                ClinicUnitOfWork
            >();
            builder.Services.AddScoped<IDepartmentService, DepartmentService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IDoctorAvailabilityService,DoctorAvailabilityService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IPatientMedicalHistoryService,PatientMedicalHistoryService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("ClinicWebClient", policy =>
                {
                    policy
                        .WithOrigins("https://localhost:7073")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                var xmlFile =
                    $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

                var xmlPath =
                    Path.Combine(AppContext.BaseDirectory, xmlFile);

                options.IncludeXmlComments(xmlPath);
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("ClinicWebClient");
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}