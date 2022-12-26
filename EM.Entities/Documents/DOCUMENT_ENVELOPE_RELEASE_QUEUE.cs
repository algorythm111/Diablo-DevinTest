using EM.DTO.Documents.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_RELEASE_QUEUE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [ForeignKey(nameof(DOCUMENT_PACKAGE))]
        public decimal PACKAGEID { get; set; }

        [Required]
        public RecipientDynamicType RECIPIENTDYNAMICTYPE { get; set; }

        public RecipientLinkType? LINKTYPE { get; set; }

        [Required]
        public int ENTITYID { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime CREATEDATETIME { get; set; }

        public int? USERID { get; set; }

        public int? ROLEID { get; set; }

        public QueueStatus STATUS { get; set; }

        public DateTime STATUSDATETIME { get; set; }


        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
    }
}
