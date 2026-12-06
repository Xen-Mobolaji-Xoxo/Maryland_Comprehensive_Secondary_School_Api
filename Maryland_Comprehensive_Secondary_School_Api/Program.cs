using Maryland_Comprehensive_Secondary_School_Api.Controllers;
using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Class_Details_Repository;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Session_Repository;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Status_Repository;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Subject_Repository;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Term_Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddNewtonsoftJson();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IClass_Details_Repository,Class_Details_Repository>();
builder.Services.AddScoped(typeof(IMcss_Repository<>), typeof(Mcss_Repository<>));
builder.Services.AddScoped<ISession_Repository,Session_Repository>();
builder.Services.AddScoped<IStatus_Repository, Status_Repository>();
builder.Services.AddScoped<IHi_De_Creator, Hi_De_Creator>();
builder.Services.AddScoped<ISubject_Repository, Subject_Repository>();
builder.Services.AddScoped<ITerm_Repository, Term_Repository>();
//builder.Services.AddScoped<Gnr>();
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
builder.Services.AddDbContext < Mcss_Db>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectMCSSDb"));
});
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
