using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Magnetometric.Entities;


public partial class MagnetometricContext : DbContext
{
    public MagnetometricContext() { }

    public MagnetometricContext(DbContextOptions<MagnetometricContext> options) : base(options) { }

    public virtual DbSet<Person> Persons { get; set; }
    public virtual DbSet<PersonRole> PersonRoles { get; set; }
    public virtual DbSet<Project> Projects { get; set; }
    public virtual DbSet<ProjectStatus> ProjectStatuses { get; set; }
    public virtual DbSet<Site> Sites { get; set; }
    public virtual DbSet<Profile> Profiles { get; set; }
    public virtual DbSet<Equipment> Equipments { get; set; }
    public virtual DbSet<EquipmentType> EquipmentTypes { get; set; }
    public virtual DbSet<EquipmentStatus> EquipmentStatuses { get; set; }
    public virtual DbSet<MagnetometricMeasurement> MagnetometricMeasurements { get; set; }
    public virtual DbSet<ProfileStatistic> ProfileStatistics { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Data Source=DANIIL\\SQLEXPRESS;Initial Catalog=MagnetometricDB;Integrated Security=True;Trust Server Certificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.PersonId);
            entity.ToTable("Persons");
            entity.Property(e => e.LastName).HasMaxLength(70);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(65);
            entity.Property(e => e.Login).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.HasOne(d => d.Role).WithMany(p => p.Persons)
                  .HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<PersonRole>(entity =>
        {
            entity.HasKey(e => e.RoleId);
            entity.ToTable("PersonRoles");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId);
            entity.ToTable("Projects");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Client).HasMaxLength(200);
            entity.Property(e => e.Purpose).HasMaxLength(500);
            entity.HasOne(d => d.Contractor).WithMany(p => p.Projects)
                  .HasForeignKey(d => d.ContractorId);
            entity.HasOne(d => d.Status).WithMany(p => p.Projects)
                  .HasForeignKey(d => d.StatusId);
        });

        modelBuilder.Entity<ProjectStatus>(entity =>
        {
            entity.HasKey(e => e.ProjectStatusId);
            entity.ToTable("ProjectStatuses");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Site>(entity =>
        {
            entity.HasKey(e => e.SiteId);
            entity.ToTable("Sites");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Latitude).HasColumnType("decimal(10,7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10,7)");
            entity.Property(e => e.AreaKm2).HasColumnType("decimal(10,2)");
            entity.HasOne(d => d.Project).WithMany(p => p.Sites)
                  .HasForeignKey(d => d.ProjectId);
        });

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasKey(e => e.ProfileId);
            entity.ToTable("Profiles");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.StartPointX).HasColumnType("decimal(10,2)");
            entity.Property(e => e.StartPointY).HasColumnType("decimal(10,2)");
            entity.Property(e => e.EndPointX).HasColumnType("decimal(10,2)");
            entity.Property(e => e.EndPointY).HasColumnType("decimal(10,2)");
            entity.Property(e => e.LengthM).HasColumnType("decimal(10,2)");
            entity.Property(e => e.AzimuthDegrees).HasColumnType("decimal(5,2)");
            entity.HasOne(d => d.Site).WithMany(p => p.Profiles)
                  .HasForeignKey(d => d.SiteId);
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.EquipmentId);
            entity.ToTable("Equipments");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.SerialNumber).HasMaxLength(50);
            entity.Property(e => e.SensitivityNT).HasColumnType("decimal(10,4)");
            entity.HasOne(d => d.EquipmentType).WithMany(e => e.Equipments)
                  .HasForeignKey(d => d.EquipmentTypeId);
            entity.HasOne(d => d.EquipmentStatus).WithMany(e => e.Equipments)
                  .HasForeignKey(d => d.EquipmentStatusId);
        });

        modelBuilder.Entity<EquipmentType>(entity =>
        {
            entity.HasKey(e => e.EquipmentTypeId);
            entity.ToTable("EquipmentTypes");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<EquipmentStatus>(entity =>
        {
            entity.HasKey(e => e.EquipmentStatusId);
            entity.ToTable("EquipmentStatuses");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<MagnetometricMeasurement>(entity =>
        {
            entity.HasKey(e => e.MeasurementId);
            entity.ToTable("MagnetometricMeasurements");
            entity.Property(e => e.DistanceM).HasColumnType("decimal(10,2)");
            entity.Property(e => e.XCoord).HasColumnType("decimal(12,3)");
            entity.Property(e => e.YCoord).HasColumnType("decimal(12,3)");
            entity.Property(e => e.Latitude).HasColumnType("decimal(10,7)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10,7)");
            entity.Property(e => e.ElevationM).HasColumnType("decimal(8,2)");
            entity.Property(e => e.TotalFieldNT).HasColumnType("decimal(10,2)");
            entity.Property(e => e.DiurnalVariationNT).HasColumnType("decimal(8,2)");
            entity.Property(e => e.GradientNT).HasColumnType("decimal(8,2)");
            entity.Property(e => e.AnomalyNT).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TemperatureC).HasColumnType("decimal(5,2)");
            entity.Property(e => e.MagneticNoise).HasColumnType("decimal(8,2)");
            entity.Property(e => e.Comment).HasMaxLength(500);

            entity.HasOne(d => d.Profile).WithMany(p => p.Measurements)
                  .HasForeignKey(d => d.ProfileId);
            entity.HasOne(d => d.Project).WithMany(p => p.Measurements)
                  .HasForeignKey(d => d.ProjectId);
            entity.HasOne(d => d.Equipment).WithMany(e => e.Measurements)
                  .HasForeignKey(d => d.EquipmentId);
            entity.HasOne(d => d.Operator).WithMany(p => p.Measurements)
                  .HasForeignKey(d => d.OperatorId);
        });

        modelBuilder.Entity<ProfileStatistic>(entity =>
        {
            entity.HasKey(e => e.ProfileStatId);
            entity.ToTable("ProfileStatistics");
            entity.Property(e => e.MinAnomalyNT).HasColumnType("decimal(10,2)");
            entity.Property(e => e.MaxAnomalyNT).HasColumnType("decimal(10,2)");
            entity.Property(e => e.MeanAnomalyNT).HasColumnType("decimal(10,2)");
            entity.Property(e => e.StdDevNT).HasColumnType("decimal(10,2)");
            entity.HasOne(d => d.Profile).WithMany(p => p.Statistics)
                  .HasForeignKey(d => d.ProfileId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}