using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Infrastructure.Data;

namespace ParkingManagement.API.Controllers;

[ApiController]
[Route("api/test")]
public class DatabaseTestController : ControllerBase
{
    private readonly ParkingDbContext _context;
    private readonly ILogger<DatabaseTestController> _logger;

    public DatabaseTestController(ParkingDbContext context, ILogger<DatabaseTestController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("database")]
    public async Task<ActionResult> TestDatabaseConnection()
    {
        try
        {
            _logger.LogInformation("Tentative de connexion à la base de données Oracle...");

            // Test 1 : Connexion simple
            var canConnect = await _context.Database.CanConnectAsync();

            if (!canConnect)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "❌ Impossible de se connecter à la base de données",
                    timestamp = DateTime.UtcNow
                });
            }

            // Test 2 : Récupérer quelques données
            var tableCounts = new
            {
                parkings = await _context.Parkings.CountAsync(),
                places = await _context.Places.CountAsync(),
                utilisateurs = await _context.Utilisateurs.CountAsync()
            };

            // Test 3 : Informations sur la base
            var dbInfo = new
            {
                provider = _context.Database.ProviderName,
                database = _context.Database.GetDbConnection().Database,
                dataSource = _context.Database.GetDbConnection().DataSource,
                state = _context.Database.GetDbConnection().State.ToString()
            };

            _logger.LogInformation("✅ Connexion Oracle réussie!");

            return Ok(new
            {
                success = true,
                message = "✅ Connexion à Oracle réussie!",
                timestamp = DateTime.UtcNow,
                database = dbInfo,
                counts = tableCounts
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Erreur de connexion à Oracle");

            return StatusCode(500, new
            {
                success = false,
                message = "❌ Erreur de connexion à la base de données",
                error = ex.Message,
                innerError = ex.InnerException?.Message,
                connectionString = GetMaskedConnectionString(),
                timestamp = DateTime.UtcNow
            });
        }
    }

    [HttpGet("tables")]
    public async Task<ActionResult> CheckTables()
    {
        try
        {
            // Vérifier si les tables existent
            var tableStatus = new List<object>();

            // Vérifier chaque table
            var tablesToCheck = new[]
            {
                new { Name = "PARKING", Query = "SELECT COUNT(*) FROM PARKING" },
                new { Name = "PLACE", Query = "SELECT COUNT(*) FROM PLACE" },
                new { Name = "UTILISATEUR", Query = "SELECT COUNT(*) FROM UTILISATEUR" },
                new { Name = "CLIENT", Query = "SELECT COUNT(*) FROM CLIENT" },
                new { Name = "RESERVATION", Query = "SELECT COUNT(*) FROM RESERVATION" },
                new { Name = "TICKET", Query = "SELECT COUNT(*) FROM TICKET" },
                new { Name = "PAIEMENT", Query = "SELECT COUNT(*) FROM PAIEMENT" }
            };

            foreach (var table in tablesToCheck)
            {
                try
                {
                    // Utiliser une requête SQL directe
                    var count = await _context.Database
                        .SqlQueryRaw<int>($"SELECT COUNT(*) FROM {table.Name}")
                        .FirstOrDefaultAsync();

                    tableStatus.Add(new
                    {
                        table = table.Name,
                        exists = true,
                        rowCount = count
                    });
                }
                catch
                {
                    tableStatus.Add(new
                    {
                        table = table.Name,
                        exists = false,
                        rowCount = 0
                    });
                }
            }

            return Ok(new
            {
                success = true,
                tables = tableStatus,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Erreur lors de la vérification des tables",
                error = ex.Message
            });
        }
    }

    [HttpGet("connection-string")]
    public ActionResult GetConnectionStringInfo()
    {
        try
        {
            var connection = _context.Database.GetDbConnection();

            return Ok(new
            {
                dataSource = connection.DataSource,
                database = connection.Database,
                state = connection.State.ToString(),
                serverVersion = connection.ServerVersion,
                connectionTimeout = connection.ConnectionTimeout,
                maskedConnectionString = GetMaskedConnectionString()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }

    private string GetMaskedConnectionString()
    {
        try
        {
            var connectionString = _context.Database.GetDbConnection().ConnectionString;

            // Masquer le mot de passe pour la sécurité
            if (connectionString.Contains("Password="))
            {
                var start = connectionString.IndexOf("Password=") + 9;
                var end = connectionString.IndexOf(";", start);
                if (end == -1) end = connectionString.Length;

                var password = connectionString.Substring(start, end - start);
                return connectionString.Replace(password, "*****");
            }

            return connectionString;
        }
        catch
        {
            return "Impossible de récupérer la chaîne de connexion";
        }
    }
}