using FinalProject.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infrastracture
{
    public class Context:IdentityDbContext<AppUser>
    {
        public DbSet<Message> Messages { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("server=;initial catalog=FinalProjectDB;integrated security=true;TrustServerCertificate=true");


            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<AppUser>().HasKey(x => x.Id);

            builder.Entity<AppUser>()
                .HasMany(u => u.ReceivedMessages)
                .WithOne(rm => rm.Receiver)
                .HasForeignKey(x => x.ReceiverId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<AppUser>()
                .HasMany(u => u.SentMessages)
                .WithOne(rm => rm.Sender)
                .HasForeignKey(x => x.SenderId)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(builder);
        }
    }
}
