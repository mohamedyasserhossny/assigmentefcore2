using assigmentefcore2.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace assigmentefcore2
{
    internal class eventdbcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =DESKTOP-EH7CR07\\SQLEXPRESS; Database = EventHubDB; Trusted_Connection = True; TrustServerCertificate = True");
        }

        public DbSet<organizer> organizers { set; get; }
        public DbSet<organizerprofile> organizerprofiles { set; get; }
        public DbSet<badges> badges { set; get; }


        public DbSet<Event> events { set; get; }


        public DbSet<attende> attendes { set; get; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                Assembly.GetExecutingAssembly());
        }
    }
}
