using MaxDriveAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
var cs = builder.Configuration.GetConnectionString("DefaultConnection")
         ?? throw new InvalidOperationException("Missing DefaultConnection.");
builder.Services.AddDbContext<ApplicationDbContext>(opt => opt.UseSqlServer(cs));

// CORS: allow your VS Code Live Server origins
const string FrontEndPolicy = "FrontEnd";
builder.Services.AddCors(opt =>
{
    opt.AddPolicy(FrontEndPolicy, p =>
        p.WithOrigins("http://localhost:5500", "http://127.0.0.1:5500")
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// add this BEFORE MapControllers
app.UseCors(FrontEndPolicy);

app.UseAuthorization();
app.MapControllers();
app.Run();
