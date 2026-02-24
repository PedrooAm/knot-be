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
                .WithMany(u => u.Participants)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Event)
                .WithMany()
                .HasForeignKey(x => x.EventId);    
                
            builder.Property(ep => ep.HasAccepted).HasDefaultValue(false).IsRequired(false);
            builder.Property(ep => ep.IsManager).HasDefaultValue(false);
        }
    }
}