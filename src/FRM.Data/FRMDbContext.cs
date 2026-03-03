using Microsoft.EntityFrameworkCore;
using FRM.Models;

namespace FRM.Data
{
    /// <summary>
    /// DbContext for Fraud Risk Management system
    /// </summary>
    public class FRMDbContext : DbContext
    {
        public FRMDbContext(DbContextOptions<FRMDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<FraudCase> FraudCases { get; set; }
        public virtual DbSet<RiskAssessment> RiskAssessments { get; set; }
        public virtual DbSet<Investigation> Investigations { get; set; }
        public virtual DbSet<Investigator> Investigators { get; set; }
        public virtual DbSet<Evidence> Evidence { get; set; }
        public virtual DbSet<Subject> Subjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // FraudCase configuration
            modelBuilder.Entity<FraudCase>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CaseNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.ReportedBy).HasMaxLength(100);
                entity.Property(e => e.ReportedByEmail).HasMaxLength(255);
                entity.Property(e => e.EstimatedAmount).HasPrecision(18, 2);
                entity.Property(e => e.CreatedBy).HasMaxLength(100);
                entity.Property(e => e.ModifiedBy).HasMaxLength(100);

                // Index on CaseNumber for quick lookups
                entity.HasIndex(e => e.CaseNumber).IsUnique();
            });

            // RiskAssessment configuration
            modelBuilder.Entity<RiskAssessment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Assessment).HasMaxLength(2000);
                entity.Property(e => e.AssessedBy).HasMaxLength(100);
                entity.HasOne(e => e.FraudCase)
                    .WithMany(f => f.RiskAssessments)
                    .HasForeignKey(e => e.FraudCaseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Investigation configuration
            modelBuilder.Entity<Investigation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Notes).HasMaxLength(2000);
                entity.Property(e => e.Findings).HasMaxLength(2000);
                entity.HasOne(e => e.FraudCase)
                    .WithMany(f => f.Investigations)
                    .HasForeignKey(e => e.FraudCaseId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Investigator)
                    .WithMany(i => i.Investigations)
                    .HasForeignKey(e => e.InvestigatorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Investigator configuration
            modelBuilder.Entity<Investigator>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.Department).HasMaxLength(100);
            });

            // Evidence configuration
            modelBuilder.Entity<Evidence>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EvidenceType).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.FileName).HasMaxLength(255);
                entity.Property(e => e.FilePath).HasMaxLength(500);
                entity.Property(e => e.CollectedBy).HasMaxLength(100);
                entity.Property(e => e.ChainOfCustody).HasMaxLength(2000);
                entity.HasOne(e => e.FraudCase)
                    .WithMany(f => f.Evidence)
                    .HasForeignKey(e => e.FraudCaseId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Investigation)
                    .WithMany(i => i.Evidence)
                    .HasForeignKey(e => e.InvestigationId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Subject configuration
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.AccountNumber).HasMaxLength(50);
                entity.Property(e => e.CustomerId).HasMaxLength(50);
                entity.Property(e => e.Address).HasMaxLength(255);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.State).HasMaxLength(2);
                entity.Property(e => e.ZipCode).HasMaxLength(10);
            });
        }
    }
}
