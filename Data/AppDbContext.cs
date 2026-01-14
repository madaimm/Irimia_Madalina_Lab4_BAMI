using Microsoft.EntityFrameworkCore;
using Irimia_Madalina_Lab4_BAMI.Models;

namespace Irimia_Madalina_Lab4_BAMI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Asigură-te că numele este EXACT "PredictionHistories"
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}