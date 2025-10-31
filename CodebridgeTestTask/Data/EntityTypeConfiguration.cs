using DogsHouseService.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DogsHouseService.Data
{
    public class EntityTypeConfiguration: IEntityTypeConfiguration<Dog>
    {
        public void Configure(EntityTypeBuilder<Dog> builder) 
        {
            builder.HasKey(d => d.Id);
            builder.HasIndex(d => d.Id).IsUnique();
            builder.Property(d => d.Name).HasMaxLength(100).HasColumnType("NVARCHAR(100)").IsRequired();
            builder.Property(d => d.Color).HasMaxLength(50).HasColumnType("NVARCHAR(50)").IsRequired();
            builder.Property(d => d.TailLength).HasColumnType("INT").IsRequired();
            builder.Property(d => d.Weight).HasColumnType("INT").IsRequired();

            builder.ToTable(nameof(Dog));
        }
    }
}
