using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Game_PurchaseMapConfig : EntityMappingConfiguration<Game_Purchase>
    {
        public override void Map(EntityTypeBuilder<Game_Purchase>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

