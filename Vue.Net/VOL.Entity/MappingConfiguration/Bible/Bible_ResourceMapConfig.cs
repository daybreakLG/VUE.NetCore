using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Bible_ResourceMapConfig : EntityMappingConfiguration<Bible_Resource>
    {
        public override void Map(EntityTypeBuilder<Bible_Resource>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

