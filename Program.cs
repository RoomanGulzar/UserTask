using Microsoft.EntityFrameworkCore;
using Task.Core.AutoMapper;
using Task.Core.Repository;
using Task.Core.Services;
using Task.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(
    x =>
    {
        x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    });



#region AutoMapper
builder.Services.AddAutoMapper(x =>
{
    x.AddProfile(typeof(AutoMapperProfile));
});
#endregion

#region Repository
builder.Services.AddScoped<IUserRepository, UserRepository>();
#endregion

#region Services
builder.Services.AddScoped<IUserService, UserService>();
#endregion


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
