using EM.DTO.Documents.Enums;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Documents
{
    public abstract class DOCUMENT_PACKAGE_RECIPIENT
    {
        public decimal DOCUMENTPACKAGERECIPIENTID { get; set; }
        public decimal DOCUMENTPACKAGEID { get; set; }
        public decimal RECIPIENTINDEX { get; set; }
        public decimal SIGNORDER { get; set; }
        public abstract RecipientType RecipientType { get; }
        public RecipientRole RecipientRole { get; set; }
        public RecipientAuth RecipientAuth { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public string OPTIONAL { get; set; }

        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
    }
}
