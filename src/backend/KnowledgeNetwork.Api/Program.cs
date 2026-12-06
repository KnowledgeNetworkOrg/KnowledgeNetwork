using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    // Kinds go over the wire as words rather than numbers, so a reordered enum cannot change them.
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// The Vite dev server runs on its own origin, so the page can only call this API in development
// if that origin is allowed explicitly.
var devOrigins = builder.Configuration.GetSection("Frontend:DevOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(
    "frontend",
    policy => policy.WithOrigins(devOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("frontend");
app.MapControllers();

app.Run();
