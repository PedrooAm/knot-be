using Microsoft.EntityFrameworkCore;
using DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations
{

    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Email).HasMaxLength(100)
                .IsRequired();
            
            builder.Property(u => u.Password)
                .IsRequired();
            
            //to store the initials as char
            builder.Property(x => x.Initials)
                .IsRequired()
                .HasColumnType("char(2)");

            //to store the color code
            builder.Property(x => x.Color)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.IsAdmin).HasDefaultValue(false);


         }


    }
}