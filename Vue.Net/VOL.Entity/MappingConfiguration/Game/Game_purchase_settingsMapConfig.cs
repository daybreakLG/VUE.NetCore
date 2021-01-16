using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Game_Purchase_SettingsMapConfig : EntityMappingConfiguration<Game_Purchase_Settings>
    {
        public override void Map(EntityTypeBuilder<Game_Purchase_Settings>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

