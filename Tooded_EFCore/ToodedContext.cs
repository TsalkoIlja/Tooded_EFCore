using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tooded_EFCore
{
    public class ToodedContext : DbContext
    {
        public DbSet<Toode> Toodetabel { get; set; }
        public DbSet<Kategooria> Kategooriatabel { get; set; }
        public DbSet<Kasutaja> Kasutajad { get; set; }

        // Tavaline konstruktor rakenduse jaoks
        public ToodedContext()
        {
        }

        // Konstruktor testide jaoks (SQLite)
        public ToodedContext(DbContextOptions<ToodedContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Kui ühendus on juba seadistatud, ei muuda seda
            if (optionsBuilder.IsConfigured)
                return;

            // Rakenduse tavaline ühendus LocalDB-ga
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=Tooded_DB_Uus;Trusted_Connection=True;Encrypt=False;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kategooria>().ToTable("Kategooriatabel");
            modelBuilder.Entity<Toode>().ToTable("Toodetabel");
        }
    }
}

