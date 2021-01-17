using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Game_CurrencyMapConfig : EntityMappingConfiguration<Game_Currency>
    {
        public override void Map(EntityTypeBuilder<Game_Currency>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

