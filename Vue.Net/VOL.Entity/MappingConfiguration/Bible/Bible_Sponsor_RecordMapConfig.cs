using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Bible_Sponsor_RecordMapConfig : EntityMappingConfiguration<Bible_Sponsor_Record>
    {
        public override void Map(EntityTypeBuilder<Bible_Sponsor_Record>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

