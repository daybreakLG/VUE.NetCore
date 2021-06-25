using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Bible_Video_TaskMapConfig : EntityMappingConfiguration<Bible_Video_Task>
    {
        public override void Map(EntityTypeBuilder<Bible_Video_Task>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

