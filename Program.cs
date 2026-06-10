var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.UseRouting();
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
courseCode = "CS-101", studentId = "S-001",
letterGrade = "A"
}));

app.Run();