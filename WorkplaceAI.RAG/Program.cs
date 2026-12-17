using Microsoft.EntityFrameworkCore;
using WorkplaceAI.RAG.Data;
using WorkplaceAI.RAG.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<RagDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("RagDatabase")));

builder.Services.AddSingleton<DocumentChunker>();
builder.Services.AddScoped<DocumentChunkService>();
builder.Services.AddHttpClient<GeminiEmbeddingService>();
builder.Services.AddHttpClient<GeminiAnswerService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;

//    var dbContext = services
//        .GetRequiredService<RagDbContext>();

//    await DbSeeder.SeedDocumentsAsync(dbContext);

//    var chunkService = services
//        .GetRequiredService<DocumentChunkService>();

//    await chunkService.CreateChunksAsync();
//}


// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
