   using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ParkingManagement.Domain.Interfaces;
using ParkingManagement.Infrastructure.Data;
using ParkingManagement.Infrastructure.Repositories;
using ParkingManagement.Infrastructure.Services;

namespace ParkingManagement.Infrastructure;

public static class DependencyInjection // avec static on n'instancie pas cette classe, on l'utilise comme un outil
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)//IServiceCollection me permet de regrouper les services. Elle sont appelees dans le projet API. Iconfiguration permet de recuperer les chaines de connexion
    {
        // 1. Entity Framework avec Oracle
        services.AddDbContext<ParkingDbContext>(options =>
            options.UseOracle(
                configuration.GetConnectionString("OracleConnection"),
                b => b.MigrationsAssembly(typeof(ParkingDbContext).Assembly.FullName)
            ));

        // 2. Repositories
        services.AddScoped<IParkingRepository, ParkingRepository>();
        services.AddScoped<IParkingSlotRepository, ParkingSlotRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITarifRepository, TarifRepository>();
        services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();

        // 3. Services externes
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IQrCodeService, QrCodeService>();

        return services;
    }
}