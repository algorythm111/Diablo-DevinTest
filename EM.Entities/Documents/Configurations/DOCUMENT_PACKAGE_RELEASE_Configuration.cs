using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_RELEASE_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE_RELEASE>
    {
        public DOCUMENT_PACKAGE_RELEASE_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE_RELEASE");
            HasKey(pr => pr.DOCUMENTPACKAGERELEASEID);
            HasRequired(pr => pr.BS__EMS_COMPANY).WithMany().HasForeignKey(pr => pr.COMPANYID);
            Property(pr => pr.COUNTER).HasPrecision(38, 0).IsRequired();
        }
    }
}
