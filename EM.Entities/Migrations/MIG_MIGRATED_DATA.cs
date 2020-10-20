using EM.BusinessLogic.Migrations;
using EM.Entities.Documents;

namespace EM.Entities.Migrations
{
    public class MIG_MIGRATED_DATA
    {
        public decimal MIGMIGRATEDDATAID { get; set; }
        public decimal MIGMIGRATIONSCHEDULEID { get; set; }
        public MigratedDataType MIGRATIONDATATYPE { get; set; }
        public decimal? DOCUMENTPACKAGEID { get; set; }
        public decimal? DOCUMENTPACKAGEDOCUMENTID { get; set; }
        public decimal? DOCUMENTENVELOPEID { get; set; }

        public MIG_MIGRATION_SCHEDULE MIG_MIGRATION_SCHEDULE { get; set; }
        public DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public DOCUMENT_PACKAGE_DOCUMENT DOCUMENT_PACKAGE_DOCUMENT { get; set; }
        public DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
    }
}
