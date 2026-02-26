using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations
{
    public class ItemConfig : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.HasOne(x => x.AssignedUser)
                .WithMany(u => u.AssignedItems)
                .HasForeignKey(x => x.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
            
            builder.HasOne(i => i.CreatorUser)
                .WithMany(u => u.CreatedItems)
                .HasForeignKey(i => i.CreatorUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            
            builder.HasOne(f => f.Event)
                .WithMany(e => e.Items)
                .HasForeignKey(f => f.EventId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        }   
    }
}