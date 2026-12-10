using Microsoft.EntityFrameworkCore;
using Biblioteca.Data;
using Microsoft.Extensions.ML;
using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LibraryContext")));

// Antrenarea modelului ML.NET
var dataPath = Path.Combine(
    builder.Environment.ContentRootPath, "Data");

var csvPath = Path.Combine(dataPath, "book-ratings.csv");
var modelPath = Path.Combine(dataPath, "BookRecommender.zip");

RecommendationTrainer.Train(csvPath, modelPath);

builder.Services
    .AddPredictionEnginePool<BookRating, BookRatingPrediction>()
    .FromFile(
        modelName: "BookRecommender",
        filePath: modelPath,
        watchForChanges: false);

builder.Services.AddScoped<RecommendationService>();

// Server MCP
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

// I8 - Modelul de embeddings
builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
    new OllamaApiClient(
        new Uri("http://localhost:11434"),
        DocumentIndex.EmbeddingModel));
// Î9 - A2: Client de chat Ollama
builder.Services.AddKeyedSingleton<IChatClient>("ollama",
    new OllamaApiClient(
        new Uri("http://localhost:11434"),
        "llama3.2"));

builder.Services.AddSingleton<DocumentIndex>();

var app = builder.Build();

// Initializarea bazei de date
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<LibraryContext>();

    LibrarySeed.Seed(context);

    RatingSeed.Seed(context,
        Path.Combine(app.Environment.ContentRootPath,
            "Data", "book-ratings.csv"));
}

// I8 - Construirea indexului RAG la pornire
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<LibraryContext>();

    var index = app.Services
        .GetRequiredService<DocumentIndex>();

    await index.BuildAsync(db, Path.Combine(
        app.Environment.ContentRootPath,
        "Docs",
        "regulament.md"));
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapMcp("/mcp");

app.Run();