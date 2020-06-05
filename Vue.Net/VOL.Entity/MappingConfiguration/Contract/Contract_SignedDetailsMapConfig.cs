using VOL.Entity.MappingConfiguration;
using VOL.Entity.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace VOL.Entity.MappingConfiguration
{
    public class Contract_SignedDetailsMapConfig : EntityMappingConfiguration<Contract_SignedDetails>
    {
        public override void Map(EntityTypeBuilder<Contract_SignedDetails>
        builderTable)
        {
          //b.Property(x => x.StorageName).HasMaxLength(45);
        }
     }
}

