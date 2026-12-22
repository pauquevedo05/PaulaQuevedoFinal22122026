using Microsoft.EntityFrameworkCore;
using FinalProgramacion22.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProgramacion22.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venta> Ventas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=FinalProgramacion22.db"
            );
        }
    }
}
