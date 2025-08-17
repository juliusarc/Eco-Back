using eco_back.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace eco_back.Infrastructure
{
    public class PlanoSaudeContext : DbContext
    {
        public PlanoSaudeContext(DbContextOptions<PlanoSaudeContext> options)
        : base(options) { }

        public DbSet<Titular> Titulares { get; set; }
        public DbSet<Dependente> Dependentes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Titular>()
                .HasKey(t => t.CPF);

            modelBuilder.Entity<Titular>()
                .HasMany(t => t.Dependentes)
                .WithOne(d => d.Titular)
                .HasForeignKey(d => d.CPFTitular)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Dependente>()
                .HasKey(d => d.CPF);

            base.OnModelCreating(modelBuilder);
        }
    }
}