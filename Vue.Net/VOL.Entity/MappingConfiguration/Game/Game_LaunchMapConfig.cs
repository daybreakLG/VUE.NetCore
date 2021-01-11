using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Game_LaunchMapConfig : EntityMappingConfiguration<Game_Launch>
    {
        public override void Map(EntityTypeBuilder<Game_Launch>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

