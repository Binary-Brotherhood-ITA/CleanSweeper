using Backend.Repositories;
using MongoDB.Driver;
var builder = WebApplication.CreateBuilder(args);

/* AddCors: 
 * Selvom frontend og backend kører på localhost, er de to forskellige origins, fordi portene er forskellige.
 * Browseren har derfor en sikkerhedsregel, der som udgangspunkt forhindrer frontend i at læse svar fra backend, medmindre backend giver tilladelse gennem CORS.
 * Her definerer vi sikkerhedspolitik: Vi tillader requests fra frontend på port 7030, Tillader HTTP-headers, Tillader alle metoder (GET, POST, PUT, DELETE osv.)
 */
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("https://localhost:7030")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add services to the container.
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Repositories 
builder.Services.AddScoped<UserAccountRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<CleaningTaskRepository>();
builder.Services.AddScoped<WorkTaskRepository>();
builder.Services.AddScoped<ServicePackageRepository>();


// MongoDB
var connectionString = builder.Configuration["MongoDB:ConnectionString"];
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Angiv MongoDB:ConnectionString via User Secrets eller MongoDB__ConnectionString.");
}

var databaseName = builder.Configuration["MongoDB:DatabaseName"] ?? "CleanSweeperDB";
var mongoClient = new MongoClient(connectionString);
builder.Services.AddSingleton<IMongoDatabase>(mongoClient.GetDatabase(databaseName));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Render afslutter HTTPS ved sin proxy. Lokalt håndterer API'et viderestillingen.
if (!builder.Configuration.GetValue<bool>("RENDER"))
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok("OK"));

app.Run();
