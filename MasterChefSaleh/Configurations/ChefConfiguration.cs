using MasterChefSaleh.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterChefSaleh.Configurations;

public class ChefConfiguration : IEntityTypeConfiguration<Chef>
{
    public void Configure(EntityTypeBuilder<Chef> builder)
    {
        builder.Property(x => x.FullName).IsRequired().HasMaxLength(256);
        
        builder.Property(x => x.ImagePath).IsRequired().HasMaxLength(256);




        builder.HasOne(x=>x.Position).WithMany(x=>x.Chefs).HasForeignKey(x=>x.PositionId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Cascade);    
    }
}
