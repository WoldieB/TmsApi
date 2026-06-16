using Microsoft.AspNetCore.Authentication;
using TmsApi;

using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);
// ... your existing service registrations ... 
builder.Services.AddOpenApi();


builder.Services.AddControllers();
builder.Services.AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>(
        "Training", null);

builder.Services.AddAuthorization();

builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddSingleton<IEnrollmentService, EnrollmentService>();
//builder.Services.AddScoped<ITmsRepository, TmsRepository>();

// 🔧 DI VALIDATION
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});


builder.Services
    .AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

// 🔧 MIDDLEWARE ORDER
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    app.UseExceptionHandler("/error");
}



app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// ENDPOINT
// app.MapGet("/test-enroll",
// async (IEnrollmentService service) =>
// {
//     await service.EnrollAsync("S-001", "CS-101");

//     await service.EnrollAsync("S-001", "CS-101");

//     return Results.Ok();
// });

// app.MapGet("/api/error", () =>
// {
// throw new TmsDatabaseException("Simulated database failure for ProblemDetails testing");
// });
app.Run();


