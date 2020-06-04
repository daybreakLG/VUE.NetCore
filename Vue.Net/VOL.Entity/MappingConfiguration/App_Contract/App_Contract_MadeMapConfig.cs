using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class App_Contract_MadeMapConfig : EntityMappingConfiguration<App_Contract_Made>
    {
        public override void Map(EntityTypeBuilder<App_Contract_Made>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

