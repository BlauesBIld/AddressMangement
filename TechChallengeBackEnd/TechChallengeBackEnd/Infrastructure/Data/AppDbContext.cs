using Microsoft.EntityFrameworkCore;
using TechChallengeBackEnd.Domain;

namespace TechChallengeBackEnd.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AddressEntry> AddressEntries => Set<AddressEntry>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Country> Countries => Set<Country>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(entity =>
        {
            entity.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.IsoCode)
                .HasMaxLength(10)
                .IsRequired();

            entity.HasIndex(x => x.IsoCode)
                .IsUnique();
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.LastName);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.PostalCode)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(x => x.Country)
                .WithMany(x => x.Cities)
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AddressEntry>(entity =>
        {
            entity.Property(x => x.Street)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.HouseNumber)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(x => x.Person)
                .WithMany(x => x.AddressEntries)
                .HasForeignKey(x => x.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.City)
                .WithMany(x => x.Addresses)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.Street);
        });

        modelBuilder.Entity<Country>().HasData(
            new Country { Id = 1, Name = "Austria", IsoCode = "AT" },
            new Country { Id = 2, Name = "Germany", IsoCode = "DE" },
            new Country { Id = 3, Name = "Switzerland", IsoCode = "CH" }
        );

        modelBuilder.Entity<Person>().HasData(
            new Person { Id = 1, FirstName = "Max", LastName = "Mustermann" },
            new Person { Id = 2, FirstName = "Anna", LastName = "Schmidt" },
            new Person { Id = 3, FirstName = "Lukas", LastName = "Gruber" },
            new Person { Id = 4, FirstName = "Julia", LastName = "Muller" },
            new Person { Id = 5, FirstName = "David", LastName = "Fischer" },
            new Person { Id = 6, FirstName = "Sophie", LastName = "Weber" },
            new Person { Id = 7, FirstName = "Noah", LastName = "Meier" }
        );

        modelBuilder.Entity<City>().HasData(
            new City { Id = 1, Name = "Vienna", PostalCode = "1010", CountryId = 1 },
            new City { Id = 2, Name = "St. Polten", PostalCode = "3100", CountryId = 1 },
            new City { Id = 3, Name = "Linz", PostalCode = "4020", CountryId = 1 },
            new City { Id = 4, Name = "Munich", PostalCode = "80331", CountryId = 2 },
            new City { Id = 5, Name = "Berlin", PostalCode = "10115", CountryId = 2 },
            new City { Id = 6, Name = "Zurich", PostalCode = "8001", CountryId = 3 }
        );

        modelBuilder.Entity<AddressEntry>().HasData(
            new AddressEntry { Id = 1, PersonId = 1, Street = "Hauptstrasse", HouseNumber = "1", CityId = 1 },
            new AddressEntry { Id = 2, PersonId = 2, Street = "Ringstrasse", HouseNumber = "12A", CityId = 1 },
            new AddressEntry { Id = 3, PersonId = 3, Street = "Bahnhofstrasse", HouseNumber = "5", CityId = 2 },
            new AddressEntry { Id = 4, PersonId = 4, Street = "Landstrasse", HouseNumber = "88", CityId = 3 },
            new AddressEntry { Id = 5, PersonId = 5, Street = "Marienplatz", HouseNumber = "3", CityId = 4 },
            new AddressEntry { Id = 6, PersonId = 6, Street = "Alexanderplatz", HouseNumber = "10", CityId = 5 },
            new AddressEntry { Id = 7, PersonId = 7, Street = "Bahnhofstrasse", HouseNumber = "22", CityId = 6 }
        );
    }
}
