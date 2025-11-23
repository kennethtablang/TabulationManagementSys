using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TabulationManagementSys.Models;

namespace TabulationManagementSys.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Contest> Contests { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Criterion> Criteria { get; set; }
        public DbSet<Contestant> Contestants { get; set; }
        public DbSet<JudgeAssignment> JudgeAssignments { get; set; }
        public DbSet<Round> Rounds { get; set; }
        public DbSet<RoundContestant> RoundContestants { get; set; }
        public DbSet<Score> Scores { get; set; }
        public DbSet<ContestResult> ContestResults { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SpecialAward> SpecialAwards { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision for scoring
            modelBuilder.Entity<Category>()
                .Property(c => c.WeightPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Criterion>()
                .Property(c => c.WeightPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Criterion>()
                .Property(c => c.MaxScore)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Criterion>()
                .Property(c => c.MinScore)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Score>()
                .Property(s => s.ScoreValue)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ContestResult>()
                .Property(r => r.TotalScore)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ContestResult>()
                .Property(r => r.AverageScore)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RoundContestant>()
                .Property(rc => rc.TotalScore)
                .HasPrecision(10, 2);

            // Indexes for performance
            modelBuilder.Entity<Contest>()
                .HasIndex(c => c.Status);

            modelBuilder.Entity<Contest>()
                .HasIndex(c => c.EventDate);

            modelBuilder.Entity<Contestant>()
                .HasIndex(c => new { c.ContestId, c.ContestantNumber })
                .IsUnique();

            modelBuilder.Entity<JudgeAssignment>()
                .HasIndex(ja => new { ja.ContestId, ja.JudgeCode })
                .IsUnique();

            modelBuilder.Entity<Score>()
                .HasIndex(s => new { s.ContestantId, s.JudgeAssignmentId, s.CategoryId, s.CriterionId });

            modelBuilder.Entity<ContestResult>()
                .HasIndex(r => new { r.ContestId, r.Rank });

            modelBuilder.Entity<SystemSetting>()
                .HasIndex(s => s.SettingKey)
                .IsUnique();

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<AuditLog>()
                .HasIndex(a => a.CreatedAt);

            // Configure Photo storage for Contestant
            modelBuilder.Entity<Contestant>()
                .Property(c => c.PhotoData)
                .HasColumnType("varbinary(max)");

            // Relationships

            // Contest -> Categories (One-to-Many)
            modelBuilder.Entity<Contest>()
                .HasMany(c => c.Categories)
                .WithOne(cat => cat.Contest)
                .HasForeignKey(cat => cat.ContestId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contest -> Contestants (One-to-Many)
            modelBuilder.Entity<Contest>()
                .HasMany(c => c.Contestants)
                .WithOne(con => con.Contest)
                .HasForeignKey(con => con.ContestId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contest -> JudgeAssignments (One-to-Many)
            modelBuilder.Entity<Contest>()
                .HasMany(c => c.JudgeAssignments)
                .WithOne(ja => ja.Contest)
                .HasForeignKey(ja => ja.ContestId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contest -> Rounds (One-to-Many)
            modelBuilder.Entity<Contest>()
                .HasMany(c => c.Rounds)
                .WithOne(r => r.Contest)
                .HasForeignKey(r => r.ContestId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category -> Criteria (One-to-Many)
            modelBuilder.Entity<Category>()
                .HasMany(cat => cat.Criteria)
                .WithOne(crit => crit.Category)
                .HasForeignKey(crit => crit.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Category -> Scores (One-to-Many)
            modelBuilder.Entity<Category>()
                .HasMany(cat => cat.Scores)
                .WithOne(s => s.Category)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Criterion -> Scores (One-to-Many)
            modelBuilder.Entity<Criterion>()
                .HasMany(crit => crit.Scores)
                .WithOne(s => s.Criterion)
                .HasForeignKey(s => s.CriterionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contestant -> Scores (One-to-Many)
            modelBuilder.Entity<Contestant>()
                .HasMany(con => con.Scores)
                .WithOne(s => s.Contestant)
                .HasForeignKey(s => s.ContestantId)
                .OnDelete(DeleteBehavior.Restrict);

            // ApplicationUser -> JudgeAssignments (One-to-Many)
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.JudgeAssignments)
                .WithOne(ja => ja.Judge)
                .HasForeignKey(ja => ja.JudgeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ApplicationUser -> AuditLogs (One-to-Many)
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.AuditLogs)
                .WithOne(al => al.User)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // JudgeAssignment -> Scores (One-to-Many)
            modelBuilder.Entity<JudgeAssignment>()
                .HasMany(ja => ja.Scores)
                .WithOne(s => s.JudgeAssignment)
                .HasForeignKey(s => s.JudgeAssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // JudgeAssignment -> Category (Many-to-One, Optional)
            modelBuilder.Entity<JudgeAssignment>()
                .HasOne(ja => ja.AssignedCategory)
                .WithMany()
                .HasForeignKey(ja => ja.AssignedCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // Round -> RoundContestants (One-to-Many)
            modelBuilder.Entity<Round>()
                .HasMany(r => r.RoundContestants)
                .WithOne(rc => rc.Round)
                .HasForeignKey(rc => rc.RoundId)
                .OnDelete(DeleteBehavior.Cascade);

            // Contestant -> RoundContestants (One-to-Many)
            modelBuilder.Entity<Contestant>()
                .HasMany<RoundContestant>()
                .WithOne(rc => rc.Contestant)
                .HasForeignKey(rc => rc.ContestantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Score -> Round (Many-to-One, Optional)
            modelBuilder.Entity<Score>()
                .HasOne(s => s.Round)
                .WithMany()
                .HasForeignKey(s => s.RoundId)
                .OnDelete(DeleteBehavior.SetNull);

            // ContestResult relationships
            modelBuilder.Entity<ContestResult>()
                .HasOne(cr => cr.Contest)
                .WithMany()
                .HasForeignKey(cr => cr.ContestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ContestResult>()
                .HasOne(cr => cr.Contestant)
                .WithMany()
                .HasForeignKey(cr => cr.ContestantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ContestResult>()
                .HasOne(cr => cr.Round)
                .WithMany()
                .HasForeignKey(cr => cr.RoundId)
                .OnDelete(DeleteBehavior.SetNull);

            // SpecialAward relationships
            modelBuilder.Entity<SpecialAward>()
                .HasOne(sa => sa.Contest)
                .WithMany()
                .HasForeignKey(sa => sa.ContestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpecialAward>()
                .HasOne(sa => sa.Winner)
                .WithMany()
                .HasForeignKey(sa => sa.WinnerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Query Filters for Soft Delete
            modelBuilder.Entity<ApplicationUser>()
                .HasQueryFilter(u => !u.IsDeleted);

            modelBuilder.Entity<Contest>()
                .HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<Category>()
                .HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<Criterion>()
                .HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<Contestant>()
                .HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<JudgeAssignment>()
                .HasQueryFilter(ja => !ja.IsDeleted);

            modelBuilder.Entity<Round>()
                .HasQueryFilter(r => !r.IsDeleted);

            modelBuilder.Entity<RoundContestant>()
                .HasQueryFilter(rc => !rc.IsDeleted);

            modelBuilder.Entity<Score>()
                .HasQueryFilter(s => !s.IsDeleted);

            modelBuilder.Entity<ContestResult>()
                .HasQueryFilter(cr => !cr.IsDeleted);

            modelBuilder.Entity<SpecialAward>()
                .HasQueryFilter(sa => !sa.IsDeleted);

            modelBuilder.Entity<SystemSetting>()
                .HasQueryFilter(ss => !ss.IsDeleted);
        }

        // Override SaveChanges to automatically update timestamps
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Modified)
                {
                    ((BaseEntity)entry.Entity).UpdatedAt = DateTime.UtcNow;
                }
            }

            // Update ApplicationUser timestamps
            var userEntries = ChangeTracker.Entries()
                .Where(e => e.Entity is ApplicationUser && e.State == EntityState.Modified);

            foreach (var entry in userEntries)
            {
                ((ApplicationUser)entry.Entity).UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}