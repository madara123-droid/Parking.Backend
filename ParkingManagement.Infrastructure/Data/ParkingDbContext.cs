using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Domain.Entities;

namespace ParkingManagement.Infrastructure.Data;

public class ParkingDbContext : DbContext
{
    public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options) { }

    // DbSets correspondant à tes tables Oracle
    //ici je construit un mapping entre les entites et les tables de la base de donnee
    public DbSet<Parking> Parkings { get; set; }
    public DbSet<ParkingSlot> Places { get; set; }
    public DbSet<Tarif> Tarifs { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Vehicule> Vehicules { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Paiement> Paiements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //ici je definie les regles de mapping entre les entites et les tables de la base de donnee
        base.OnModelCreating(modelBuilder);

        // Configuration pour Oracle - IMPORTANT pour les séquences
        modelBuilder.HasDefaultSchema("SYSTEM"); // Remplace par ton schema si différent

        // 🔧 CONFIGURATION TABLE PARKING
        modelBuilder.Entity<Parking>// dans cette ligne je dis declare ma classe Parking afin de l'utiliser pour la configuration (le mappage)
            (entity =>
        {
            entity.ToTable("PARKING");
            entity.HasKey(e => e.Id).HasName("PK_PARKING");// ici je defini la cle primaire

            entity.Property(e => e.Id)
                  .HasColumnName("ID_PARKING")
                  .ValueGeneratedOnAdd(); // je ne genere as en tant que tel , mais je dis a EF core que cette propriete est auto generer par la base de donnee

            entity.Property(e => e.Nom)
                  .HasColumnName("NOM")
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.Adresse)
                  .HasColumnName("ADRESSE")
                  .HasMaxLength(100);

            entity.Property(e => e.CapaciteTotale)
                  .HasColumnName("CAPACITE_TOTALE");
        });

        // 🔧 CONFIGURATION TABLE PLACE
        modelBuilder.Entity<ParkingSlot>(entity =>
        {
            entity.ToTable("PLACE");
            entity.HasKey(e => e.Id).HasName("PK_PLACE");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_PLACE")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.ParkingId)
                  .HasColumnName("ID_PARKING");

            entity.Property(e => e.Numero)
                  .HasColumnName("NUMERO")
                  .HasMaxLength(20);

            entity.Property(e => e.Type)
                  .HasColumnName("TYPE_PLACE")
                  .HasMaxLength(20)
                  .HasConversion<string>();

            entity.Property(e => e.Statut)
                  .HasColumnName("STATUT")
                  .HasMaxLength(20)
                  .HasConversion<string>();

            entity.Property(e => e.Couverte)
                  .HasColumnName("COUVERTE")
                  .HasConversion(
                      v => v ? "Y" : "N",
                      v => v == "Y"
                  );

            entity.Property(e => e.TarifHoraire)
                  .HasColumnName("TARIF_HORAIRE")
                  .HasColumnType("NUMBER(10,2)");

            // Relation avec Parking
            entity.HasOne(e => e.Parking)
                  .WithMany(p => p.Places)
                  .HasForeignKey(e => e.ParkingId)
                  .HasConstraintName("FK_PLACE_PARKING")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 🔧 CONFIGURATION TABLE TARIF
        modelBuilder.Entity<Tarif>(entity =>
        {
            entity.ToTable("TARIF");
            entity.HasKey(e => e.Id).HasName("PK_TARIF");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_TARIF")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.ParkingId)
                  .HasColumnName("ID_PARKING");

            entity.Property(e => e.TypePlace)
                  .HasColumnName("TYPE_PLACE")
                  .HasMaxLength(20);

            entity.Property(e => e.TarifHoraire)
                  .HasColumnName("TARIF_HORAIRE")
                  .HasColumnType("NUMBER(10,2)");

            entity.Property(e => e.TarifJournalier)
                  .HasColumnName("TARIF_JOURNALIER")
                  .HasColumnType("NUMBER(10,2)");

            entity.Property(e => e.TarifMensuel)
                  .HasColumnName("TARIF_MENSUEL")
                  .HasColumnType("NUMBER(10,2)");

            entity.HasOne<Parking>()
                  .WithMany(p => p.Tarifs)
                  .HasForeignKey(e => e.ParkingId)
                  .HasConstraintName("FK_TARIF_PARKING")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 🔧 CONFIGURATION TABLE UTILISATEUR
        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.ToTable("UTILISATEUR");
            entity.HasKey(e => e.Id).HasName("PK_UTILISATEUR");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_UTILISATEUR")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.Nom)
                  .HasColumnName("NOM")
                  .HasMaxLength(20);

            entity.Property(e => e.Email)
                  .HasColumnName("EMAIL")
                  .HasMaxLength(20);

            entity.Property(e => e.Telephone)
                  .HasColumnName("TELEPHONE")
                  .HasMaxLength(20);

            entity.Property(e => e.Role)
                  .HasColumnName("ROLE")
                  .HasMaxLength(20);
        });

        // 🔧 CONFIGURATION TABLE CLIENT (Héritage Table-per-Hierarchy)
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("CLIENT");

            // Clé primaire qui est aussi clé étrangère vers UTILISATEUR
            entity.HasKey(e => e.Id).HasName("PK_CLIENT");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_CLIENT")
                  .ValueGeneratedNever(); // IMPORTANT: Pas d'auto-génération car c'est la même que UTILISATEUR

            entity.Property(e => e.ImmatriculationPrincipale)
                  .HasColumnName("IMMATRICULATION")
                  .HasMaxLength(20);

            // Relation 1:1 avec Utilisateur
            entity.HasOne<Utilisateur>()
                  .WithOne()
                  .HasForeignKey<Client>(e => e.Id)
                  .HasConstraintName("FK_CLIENT_UTILISATEUR")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 🔧 CONFIGURATION TABLE VEHICULE
        modelBuilder.Entity<Vehicule>(entity =>
        {
            entity.ToTable("VEHICULE");
            entity.HasKey(e => e.Id).HasName("PK_VEHICULE");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_VEHICULE")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.ClientId)
                  .HasColumnName("ID_CLIENT");

            entity.Property(e => e.Immatriculation)
                  .HasColumnName("IMMATRICULATION")
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.TypeVehicule)
                  .HasColumnName("TYPE_VEHICULE")
                  .HasMaxLength(20);

            entity.Property(e => e.Marque)
                  .HasColumnName("MARQUE")
                  .HasMaxLength(50);

            entity.Property(e => e.Modele)
                  .HasColumnName("MODELE")
                  .HasMaxLength(50);

            // Index unique sur l'immatriculation
            entity.HasIndex(e => e.Immatriculation)
                  .IsUnique()
                  .HasDatabaseName("UK_VEHICULE_IMMATRICULATION");

            entity.HasOne(e => e.Client)
                  .WithMany(c => c.Vehicules)
                  .HasForeignKey(e => e.ClientId)
                  .HasConstraintName("FK_VEHICULE_CLIENT")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 🔧 CONFIGURATION TABLE RESERVATION
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("RESERVATION");
            entity.HasKey(e => e.Id).HasName("PK_RESERVATION");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_RESREVATION") // Note: Faute de frappe dans ta table?
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.ClientId)
                  .HasColumnName("ID_CLIENT");

            entity.Property(e => e.ParkingSlotId)
                  .HasColumnName("ID_PLACE");

            entity.Property(e => e.DateDebut)
                  .HasColumnName("DATE_DEBUT");

            entity.Property(e => e.DateFin)
                  .HasColumnName("DATE_FIN");

            entity.Property(e => e.Statut)
                  .HasColumnName("STATUT")
                  .HasMaxLength(20)
                  .HasConversion<string>();

            entity.HasOne(e => e.Client)
                  .WithMany(c => c.Reservations)
                  .HasForeignKey(e => e.ClientId)
                  .HasConstraintName("FK_RESERVATION_CLIENT")
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ParkingSlot)
                  .WithMany()
                  .HasForeignKey(e => e.ParkingSlotId)
                  .HasConstraintName("FK_RESERVATION_PLACE")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 🔧 CONFIGURATION TABLE TICKET
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("TICKET");
            entity.HasKey(e => e.Id).HasName("PK_TICKET");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_TICKET")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.HeureEntree)
                  .HasColumnName("HEURE_ENTREE");

            entity.Property(e => e.HeureSortie)
                  .HasColumnName("HEURE_SORTIE");

            entity.Property(e => e.ParkingSlotId)
                  .HasColumnName("ID_PLACE");

            entity.Property(e => e.Montant)
                  .HasColumnName("MONTANT")
                  .HasColumnType("NUMBER(10,2)");

            entity.HasOne(e => e.ParkingSlot)
                  .WithMany()
                  .HasForeignKey(e => e.ParkingSlotId)
                  .HasConstraintName("FK_TICKET_PLACE")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // 🔧 CONFIGURATION TABLE PAIEMENT
        modelBuilder.Entity<Paiement>(entity =>
        {
            entity.ToTable("PAIEMENT");
            entity.HasKey(e => e.Id).HasName("PK_PAIEMENT");

            entity.Property(e => e.Id)
                  .HasColumnName("ID_PAIEMENT")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.TicketId)
                  .HasColumnName("ID_TICKET");

            entity.Property(e => e.DatePaiement)
                  .HasColumnName("DATE_PAIEMENT");

            entity.Property(e => e.Montant)
                  .HasColumnName("MONTANT")
                  .HasColumnType("NUMBER(10,2)");

            entity.Property(e => e.ModePaiement)
                  .HasColumnName("MODE_PAIEMENT")
                  .HasMaxLength(20)
                  .HasConversion<string>();

            entity.HasOne(e => e.Ticket)// un paiement est associe a un seul ticket
                  .WithOne(t => t.Paiement)// un ticket a un seul paiement
                  .HasForeignKey<Paiement>(e => e.TicketId)// la cle etrangere est dans la table paiement
                  .HasConstraintName("FK_PAIEMENT_TICKET")// nom de la contrainte
                  .OnDelete(DeleteBehavior.Cascade);// si le ticket est supprime, le paiement l'est aussi
        });
    }
}