using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace HealthInsuranceAPI.Data
{
    public class InsuranceContext : DbContext
    {
        public InsuranceContext(DbContextOptions<InsuranceContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<ClaimOfficer> ClaimOfficers { get; set; }
        public DbSet<ClaimHospital> ClaimHospitals { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<CustomerPolicy> CustomerPolicies { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Customer ↔ Policy (M-M via CustomerPolicy)
            modelBuilder.Entity<CustomerPolicy>()
                .HasKey(cp => cp.CustomerPolicyId);

            modelBuilder.Entity<CustomerPolicy>()
                .HasOne(cp => cp.Customer)
                .WithMany(c => c.CustomerPolicies)
                .HasForeignKey(cp => cp.CustomerId);

            modelBuilder.Entity<CustomerPolicy>()
                .HasOne(cp => cp.Policy)
                .WithMany(p => p.CustomerPolicies)
                .HasForeignKey(cp => cp.PolicyId);

            // 🔹 CustomerPolicy → Claim (1-M)
            modelBuilder.Entity<Claim>()
                .HasOne(c => c.CustomerPolicy)
                .WithMany()
                .HasForeignKey(c => c.CustomerPolicyId);

            // 🔹 Claim ↔ ClaimOfficer (1-1)
            modelBuilder.Entity<Claim>()
                .HasOne(c => c.ClaimOfficer)
                .WithMany(o => o.Claims)  // now ClaimOfficer can have many Claims
                .HasForeignKey(c => c.ClaimOfficerId)
                .OnDelete(DeleteBehavior.Restrict); // optional, prevents cascade delete

            // 🔹 Notification relationships
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Customer)
                .WithMany()
                .HasForeignKey(n => n.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Claim)
                .WithMany()
                .HasForeignKey(n => n.ClaimId)
                .OnDelete(DeleteBehavior.NoAction);


            // 🔹 Claim ↔ Hospital (M-M via ClaimHospital)
            modelBuilder.Entity<ClaimHospital>()
                .HasKey(ch => new { ch.ClaimId, ch.HospitalId });

            modelBuilder.Entity<ClaimHospital>()
                .HasOne(ch => ch.Claim)
                .WithMany(c => c.ClaimHospitals)
                .HasForeignKey(ch => ch.ClaimId);

            modelBuilder.Entity<ClaimHospital>()
                .HasOne(ch => ch.Hospital)
                .WithMany(h => h.ClaimHospitals)
                .HasForeignKey(ch => ch.HospitalId);

            // 🔹 User ↔ Customer (optional 1-1)
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 User ↔ ClaimOfficer (optional 1-1)
            modelBuilder.Entity<ClaimOfficer>()
                .HasOne(co => co.User)
                .WithOne()
                .HasForeignKey<ClaimOfficer>(co => co.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 User ↔ Hospital (optional 1-1)
            modelBuilder.Entity<Hospital>()
                .HasOne(h => h.User)
                .WithOne()
                .HasForeignKey<Hospital>(h => h.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ================================
            // 🔹 Seeding Sample Data
            // ================================

            // Customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, FullName = "John Doe", Email = "john@example.com", PhoneNumber = "9876543210", Address = "Chennai", DateOfBirth = new DateTime(1990, 5, 20), ImageUrl = null, UserId = 2},
                new Customer { CustomerId = 2, FullName = "Alice Smith", Email = "alice@example.com", PhoneNumber = "9123456780", Address = "Bangalore", DateOfBirth = new DateTime(1985, 11, 12), ImageUrl = null },
                new Customer { CustomerId = 3, FullName = "Robert Brown", Email = "robert@example.com", PhoneNumber = "9876501234", Address = "Mumbai", DateOfBirth = new DateTime(1988, 3, 5), ImageUrl = null },
                new Customer { CustomerId = 4, FullName = "Emily Davis", Email = "emily@example.com", PhoneNumber = "9123409876", Address = "Delhi", DateOfBirth = new DateTime(1992, 9, 18), ImageUrl = null }
            );

            // Policies (now independent of customers)
            modelBuilder.Entity<Policy>().HasData(
                new Policy { PolicyId = 1, PolicyNumber = "POL001", PolicyType = "Health", PremiumAmount = 5000, CoverageAmount = 100000, StartDate = new DateTime(2024, 1, 1), EndDate = new DateTime(2025, 1, 1) },
                new Policy { PolicyId = 2, PolicyNumber = "POL002", PolicyType = "Family", PremiumAmount = 8000, CoverageAmount = 200000, StartDate = new DateTime(2024, 6, 1), EndDate = new DateTime(2025, 6, 1) },
                new Policy { PolicyId = 3, PolicyNumber = "POL003", PolicyType = "Dental", PremiumAmount = 3000, CoverageAmount = 50000, StartDate = new DateTime(2024, 2, 1), EndDate = new DateTime(2025, 2, 1) },
                new Policy { PolicyId = 4, PolicyNumber = "POL004", PolicyType = "Vision", PremiumAmount = 6000, CoverageAmount = 150000, StartDate = new DateTime(2024, 7, 1), EndDate = new DateTime(2025, 7, 1) }
            );

            // Claim Officers
            modelBuilder.Entity<ClaimOfficer>().HasData(
                new ClaimOfficer { ClaimOfficerId = 1, OfficerName = "Raj Kumar", Email = "rajkumar@insurance.com", PhoneNumber = "9876540000", Department = "Health" },
                new ClaimOfficer { ClaimOfficerId = 2, OfficerName = "Meena R", Email = "meena@insurance.com", PhoneNumber = "9123450000", Department = "Claims", UserId = 3 },
                new ClaimOfficer { ClaimOfficerId = 3, OfficerName = "Anita Sharma", Email = "anita@insurance.com", PhoneNumber = "9001122334", Department = "Health" }
            );

            // Hospitals
            modelBuilder.Entity<Hospital>().HasData(
                new Hospital { HospitalId = 1, HospitalName = "Apollo Hospital", Address = "Chennai", ContactNumber = "044-22223333", ImageUrl = null, UserId = 4 },
                new Hospital { HospitalId = 2, HospitalName = "Fortis Hospital", Address = "Bangalore", ContactNumber = "080-22223344", ImageUrl = null, UserId = 5 },
                new Hospital { HospitalId = 3, HospitalName = "Max Hospital", Address = "Delhi", ContactNumber = "011-33334444", ImageUrl = null, UserId = 6 },
                new Hospital { HospitalId = 4, HospitalName = "Medanta Hospital", Address = "Gurgaon", ContactNumber = "0124-55556666", ImageUrl = null, UserId = 7 }
            );

            // CustomerPolicies (junction table)
            modelBuilder.Entity<CustomerPolicy>().HasData(
                new CustomerPolicy { CustomerPolicyId = 1, CustomerId = 1, PolicyId = 1, PurchaseDate = new DateTime(2024, 1, 1), ExpiryDate = new DateTime(2025, 1, 1), IsActive = true },
                new CustomerPolicy { CustomerPolicyId = 2, CustomerId = 2, PolicyId = 2, PurchaseDate = new DateTime(2024, 6, 1), ExpiryDate = new DateTime(2025, 6, 1), IsActive = true },
                new CustomerPolicy { CustomerPolicyId = 3, CustomerId = 3, PolicyId = 3, PurchaseDate = new DateTime(2024, 2, 1), ExpiryDate = new DateTime(2025, 2, 1), IsActive = true },
                new CustomerPolicy { CustomerPolicyId = 4, CustomerId = 4, PolicyId = 4, PurchaseDate = new DateTime(2024, 7, 1), ExpiryDate = new DateTime(2025, 7, 1), IsActive = true }
            );

            // Claims (now reference CustomerPolicy)
            modelBuilder.Entity<Claim>().HasData(
                new Claim { ClaimId = 1, ClaimDate = new DateTime(2024, 7, 10), SubmittedDate = new DateTime(2024, 7, 10), SettlementDate = null, ClaimAmount = 20000, Status = "Submitted", DocumentPath = null, CustomerPolicyId = 1, ClaimOfficerId = 1 },
                new Claim { ClaimId = 2, ClaimDate = new DateTime(2024, 8, 15), SubmittedDate = new DateTime(2024, 8, 15), SettlementDate = new DateTime(2024, 8, 20), ClaimAmount = 50000, Status = "Approved", DocumentPath = null, CustomerPolicyId = 2, ClaimOfficerId = 2 },
                new Claim { ClaimId = 3, ClaimDate = new DateTime(2024, 9, 5), SubmittedDate = new DateTime(2024, 9, 5), SettlementDate = null, ClaimAmount = 15000, Status = "Under Review", DocumentPath = null, CustomerPolicyId = 3, ClaimOfficerId = 1 },
                new Claim { ClaimId = 4, ClaimDate = new DateTime(2024, 10, 10), SubmittedDate = new DateTime(2024, 10, 10), SettlementDate = null, ClaimAmount = 25000, Status = "Submitted", DocumentPath = null, CustomerPolicyId = 4, ClaimOfficerId = 2 }
            );

            // ClaimHospital links
            modelBuilder.Entity<ClaimHospital>().HasData(
                new ClaimHospital { ClaimId = 1, HospitalId = 1 },
                new ClaimHospital { ClaimId = 2, HospitalId = 2 },
                new ClaimHospital { ClaimId = 3, HospitalId = 3 },
                new ClaimHospital { ClaimId = 4, HospitalId = 4 }
            );

            // Users
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "hashed_admin", Role = "Admin" },
                new User { UserId = 2, Username = "johnuser", PasswordHash = "hashed_john", Role = "Customer" },
                new User { UserId = 3, Username = "meenaofficer", PasswordHash = "hashed_meena", Role = "ClaimOfficer" },
                new User { UserId = 4, Username = "apollo_hosp", PasswordHash = "hashed_apollo", Role = "Hospital" },
                new User { UserId = 5, Username = "fortis_hosp", PasswordHash = "hashed_fortis", Role = "Hospital" },
                new User { UserId = 6, Username = "max_hosp", PasswordHash = "hashed_max", Role = "Hospital" },
                new User { UserId = 7, Username = "medanta_hosp", PasswordHash = "hashed_medanta", Role = "Hospital" }
            );
        }
    }
}
