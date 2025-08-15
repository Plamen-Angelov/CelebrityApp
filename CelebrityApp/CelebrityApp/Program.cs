using CelebrityApp.Scraper;
using CelebrityApp.Services;
using CelebrityApp.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient();
builder.Services.AddTransient<ICelebrityService, CelebrityService>();
builder.Services.AddTransient<IScraperService, ScraperService>();

builder.Services.AddValidatorsFromAssemblyContaining<CelebrityUpdateRequestValidator>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngularApp");

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapGet("/", () => "Hello from Docker");
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var scraperService = scope.ServiceProvider.GetRequiredService<IScraperService>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        if (!File.Exists("Data/celebrities.json"))
        {
            var celebrities = await scraperService.ScrapeIMDbListAsync();
            await scraperService.SaveScrapedDataAsync(celebrities);
            logger.LogInformation("Initial scrape completed");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Initial scrape failed");
    }
}

app.Run();
