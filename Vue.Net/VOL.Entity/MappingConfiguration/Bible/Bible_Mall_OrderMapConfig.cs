using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Bible_Mall_OrderMapConfig : EntityMappingConfiguration<Bible_Mall_Order>
    {
        public override void Map(EntityTypeBuilder<Bible_Mall_Order>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

