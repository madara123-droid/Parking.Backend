using ParkingManagement.Application;
using ParkingManagement.Infrastructure;
using ParkingManagement.API.Middlewares; // ✅ AJOUT

var builder = WebApplication.CreateBuilder(args);// c'est la que tout commence , tu donne a une variable tout ce qu'il faut pour construire unne application

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Parking Management API",
        Version = "v1",
        Description = "API pour la gestion de parking avec architecture Clean"
    });
});

// CORS pour le frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Nos couches métier
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// ✅✅✅ MIDDLEWARE D'EXCEPTIONS EN PREMIER !!!
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Parking Management API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Routes de santé
app.MapGet("/", () => "🚗 Parking Management API is running! - /swagger pour la documentation");
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
}));

app.Run();