using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Bible_LivestreamingMapConfig : EntityMappingConfiguration<Bible_Livestreaming>
    {
        public override void Map(EntityTypeBuilder<Bible_Livestreaming>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

