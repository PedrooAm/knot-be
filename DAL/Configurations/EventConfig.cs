using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations;

    public class EventConfig : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasOne(e => e.CreatorUser)
                .WithMany(u => u.CreatedEvents)
                .HasForeignKey(e => e.CreatorUserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Property(e => e.Title).IsRequired().HasMaxLength(255);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(255);
            builder.Property(e => e.Location).IsRequired().HasMaxLength(255);
            builder.Property(e => e.PricePerPerson).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.ImageUrl).HasMaxLength(500);
        }
    }
