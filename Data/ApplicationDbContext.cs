using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Scotty_Care.Models;

namespace Scotty_Care.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Scooty> Scooties { get; set; }

        public DbSet<ServiceRecord> ServiceRecords { get; set; }

        public DbSet<MileageRecord> MileageRecords { get; set; }

        public DbSet<ScootyDocument> ScootyDocuments { get; set; }
        public DbSet<PurchaseRequest> PurchaseRequests { get; set; }
    }
}