using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace QuanLyTourDuLich.DAL.Models
{
    public partial class DbConnection : DbContext
    {
        public DbConnection()
            : base("name=DbConnection")
        {
        }

        public virtual DbSet<Bookings> Bookings { get; set; }
        public virtual DbSet<Destinations> Destinations { get; set; }
        public virtual DbSet<Tours> Tours { get; set; }
        public virtual DbSet<User_tour> User_tour { get; set; }
        public virtual DbSet<Ratings> Ratings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bookings>()
                .Property(e => e.ID_user)
                .IsUnicode(false);

            modelBuilder.Entity<User_tour>()
                .Property(e => e.ID_user)
                .IsUnicode(false);

            modelBuilder.Entity<Ratings>()
             .Property(e => e.UserID)
             .IsUnicode(false);
        }
    }
}
