using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Lookups.Configurations
{
    public class BS__LOOKUP_CATEGORY_Configuration : EntityTypeConfiguration<BS__LOOKUP_CATEGORY>
    {
        public BS__LOOKUP_CATEGORY_Configuration()
        {
            
                Property(e => e.LOOKUPCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOOKUPCATEGORY)
                .IsUnicode(false);

            
                Property(e => e.COMPANYSPECIFICFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PARENTCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.EMS_LOOKUP_CATEGORY_TYPE)
                .WithOptional(e => e.BS__LOOKUP_CATEGORY)
                .WillCascadeOnDelete();

            
                HasMany(e => e.BS__LOOKUP_CATEGORY1)
                .WithOptional(e => e.BS__LOOKUP_CATEGORY2)
                .HasForeignKey(e => e.PARENTCATEGORYID);
        }
    }
}
