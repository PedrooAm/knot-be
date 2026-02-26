using Microsoft.EntityFrameworkCore;
using DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Email).HasMaxLength(100);
            builder.Property(u => u.Password);
            
            builder.Property(x => x.Initials)
                .HasColumnType("char(2)");
            
            builder.Property(x => x.Color)
                .HasMaxLength(20);

            builder.Property(x => x.IsAdmin).HasDefaultValue(false);


         }


    }
}