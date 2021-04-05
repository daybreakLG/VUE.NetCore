using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Bible_ClassificationMapConfig : EntityMappingConfiguration<Bible_Classification>
    {
        public override void Map(EntityTypeBuilder<Bible_Classification>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

