using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace demoOlimpAttemt1.models
{
    public partial class tarifsDB : DbContext
    {
        public tarifsDB()
            : base("name=tarifsDB")
        {
        }

        public virtual DbSet<additional_gb> additional_gb { get; set; }
        public virtual DbSet<additional_min> additional_min { get; set; }
        public virtual DbSet<additional_sms> additional_sms { get; set; }
        public virtual DbSet<contracts> contracts { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<tarif> tarif { get; set; }
        public virtual DbSet<users> users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<additional_gb>()
                .Property(e => e.add_gb_cost)
                .HasPrecision(18, 0);

            modelBuilder.Entity<additional_gb>()
                .HasMany(e => e.tarif)
                .WithRequired(e => e.additional_gb)
                .HasForeignKey(e => e.add_gb_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<additional_min>()
                .Property(e => e.add_min_cost)
                .HasPrecision(18, 0);

            modelBuilder.Entity<additional_min>()
                .HasMany(e => e.tarif)
                .WithRequired(e => e.additional_min)
                .HasForeignKey(e => e.add_min_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<additional_sms>()
                .Property(e => e.add_sms_cost)
                .HasPrecision(18, 0);

            modelBuilder.Entity<additional_sms>()
                .HasMany(e => e.tarif)
                .WithRequired(e => e.additional_sms)
                .HasForeignKey(e => e.add_sms_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<contracts>()
                .Property(e => e.total_cost)
                .HasPrecision(18, 0);

            modelBuilder.Entity<tarif>()
                .HasMany(e => e.contracts)
                .WithRequired(e => e.tarif)
                .HasForeignKey(e => e.tarif_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<users>()
                .Property(e => e.passport_given_date)
                .IsFixedLength();

            modelBuilder.Entity<users>()
                .HasMany(e => e.contracts)
                .WithRequired(e => e.users)
                .HasForeignKey(e => e.user_id)
                .WillCascadeOnDelete(false);
        }
    }
}
