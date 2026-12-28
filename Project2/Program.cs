var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger UI ko IIS par bhi enable rakhne ke liye
app.UseSwagger();
app.UseSwaggerUI();

// Root URL (http://localhost:<port>/) par message dikhane ke liye
app.MapGet("/", () => "Project 2 is running successfully on IIS!")
   .WithName("GetProject2Root")
   .WithOpenApi();

// Ek sample endpoint Swagger mein test karne ke liye
app.MapGet("/project2-info", () => new
{
    Project = "Project2",
    Status = "Deployed via GitHub Actions CI/CD",
    Timestamp = DateTime.Now
})
.WithName("GetProject2Info")
.WithOpenApi();

app.Run();
