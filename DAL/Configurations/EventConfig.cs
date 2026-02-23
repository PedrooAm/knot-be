using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace DAL.Configurations
{ 
        public class EventConfig : IEntityTypeConfiguration<Event>
        {
                public void Configure(EntityTypeBuilder<Event> builder)
                {
                        //items
                       builder.HasMany(x => x.Items)
                           .WithOne(i => i.Event)
                           .HasForeignKey(i => i.EventId);
                           
                        
                }
        }


}