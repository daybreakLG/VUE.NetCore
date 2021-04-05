using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Bible_LaunchPageMapConfig : EntityMappingConfiguration<Bible_LaunchPage>
    {
        public override void Map(EntityTypeBuilder<Bible_LaunchPage>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

