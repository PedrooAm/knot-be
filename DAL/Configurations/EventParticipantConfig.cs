using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations
{
    public class EventParticipantConfig : IEntityTypeConfiguration<EventParticipant>
    {
        public void Configure(EntityTypeBuilder<EventParticipant> builder)
        {
            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId);

            builder.HasOne(x => x.Event)
                .WithMany()
                .HasForeignKey(x => x.EventId);    
                
            builder.Property(ep => ep.HasAccepted).HasDefaultValue(false);
            builder.Property(ep => ep.IsManager).HasDefaultValue(false);
        }
    }
}