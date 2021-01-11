using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Game_Currency_RecordMapConfig : EntityMappingConfiguration<Game_Currency_Record>
    {
        public override void Map(EntityTypeBuilder<Game_Currency_Record>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

