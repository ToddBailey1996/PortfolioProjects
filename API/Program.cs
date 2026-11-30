using System.Net.Http.Headers;
using System.Text;
using API;
using API.Data;
using API.Entities;
using API.Extensions;
using API.Interfaces;
using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddSwaggerGen();
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();

if (allowedOrigins == null || allowedOrigins.Length == 0)
{
    // This will show up in your Azure Log Stream
    //Console.WriteLine("CRITICAL: CORS AllowedOrigins is empty!");
     throw new InvalidOperationException(
        "CORS AllowedOrigins is missing or empty.");
}
else 
{
    foreach (var origin in allowedOrigins)
    {
        Console.WriteLine($"CORS Allowed: {origin}");
    }
}
if (allowedOrigins == null || allowedOrigins.Length == 0)
{
    // Fallback explicitly for production so it never fails silently or throws
    allowedOrigins = new[] { "https://victorious-bay-0a79a331e.6.azurestaticapps.net" };
}
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddHealthChecks();
var octopusApiKey = builder.Configuration["Octopus:ApiKey"] ?? throw new InvalidOperationException("Octopus API key is missing.");
var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{octopusApiKey}:"));
var apiKey = builder.Configuration["Octopus:ApiKey"];
var accountNumber = builder.Configuration["Octopus:AccountNumber"];
builder.Services.AddHttpClient<IOctopusEnergyService, OctopusEnergyService>(client =>
{
   client.BaseAddress = new Uri("https://api.oegb-kraken.energy/v1/");
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Basic", credentials);
});


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionMiddleware>();

// 3. Routing - THIS IS MISSING IN YOUR CODE
app.UseRouting();
app.UseCors("CorsPolicy");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles(); // <-- Ensures files from 'wwwroot' are served
// ... other code ...c
app.MapControllers();
app.MapFallbackToFile("index.html"); 


/*try{
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppContext>();
    context.Database.Migrate(); // Ensures database exists and tables are created

    if (!context.Users.Any(u => u.UserName == "admin"))
    {
        byte[] hash, salt;
        PasswordHelper.CreatePasswordHash("Password01", out hash, out salt);

        var admin = new AppUser
        {
            UserName = "admin",
            PasswordHash = hash,
            PasswordSalt = salt,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        context.Users.Add(admin);
        context.SaveChanges();
    }
}
}catch(Exception ex){
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex,"An error occurred during migration");
}*/
Console.WriteLine($"Environment: {app.Environment.EnvironmentName}");
Console.WriteLine(
    $"AllowedOrigins: {string.Join(", ", allowedOrigins ?? Array.Empty<string>())}");
app.MapHealthChecks("/health");
app.Run();
