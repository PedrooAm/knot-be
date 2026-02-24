using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace DAL.Configurations
{
    public class ItemConfig : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            //User 
            builder
                .HasOne(x => x.AssignedUser)
                .WithMany(u => u.Items)
                .HasForeignKey(f => f.AssignedUserId);
            
            //Event
            builder 
                .HasOne(x => x.Event)
                .WithMany(e => e.Items)
                .HasForeignKey(f => f.EventId);
        }
    }
}