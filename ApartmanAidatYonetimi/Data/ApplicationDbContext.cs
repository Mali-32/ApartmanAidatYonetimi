using System.Collections.Generic;
using ApartmanAidatYonetimi.Models;
using Microsoft.EntityFrameworkCore;

namespace ApartmanAidatYonetimi.Data
{
    
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        
        public DbSet<AppUser> Kullanicilar { get; set; }
        public DbSet<AidatBorc> Aidatlar { get; set; }
    }
}