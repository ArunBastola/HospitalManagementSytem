using HospitalMangementSytem.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore; // Ensure this directive is present  
using Microsoft.EntityFrameworkCore.SqlServer; // Add this directive to resolve 'UseSqlServer'  

// Create the app builder  
// Prepares your app:configuration,services,server (Kestrel)  
var builder = WebApplication.CreateBuilder(args); //(package required: Microsoft.NET.Sdk.Web)  

// 🔥 FORCE LOAD appsettings.json
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
//This enables REST API controllers(Without this:❌ your API routes like /api/patients will NOT work)  
builder.Services.AddControllers();

// connects to the database
builder.Services.AddDbContext<AppDbContext>(options =>
 options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Ensure Microsoft.EntityFrameworkCore.SqlServer package is installed  

// Helps tools(like Swagger) understand your API  
builder.Services.AddEndpointsApiExplorer();

Console.WriteLine(builder.Configuration.GetConnectionString("DefaultConnection"));

//builder.Services.AddSwaggerGen();  

// 👉 It allows your API to be called from other apps, like your Flutter app.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

//👉 Converts configuration into a running app  
var app = builder.Build();

//app.UseSwagger();  
//app.UseSwaggerUI();  

app.UseCors("AllowAll");
//Connects your controllers to routes(Without this:❌ API won’t respond)  
app.MapControllers();


//Starts your API at:http://localhost:5000  
app.Run();
