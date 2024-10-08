using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_USER_Configuration : EntityTypeConfiguration<BS__EMS_USER>
    {
        public BS__EMS_USER_Configuration()
        {
            Property(e => e.USERID)
                .HasPrecision(38, 0);


            Property(e => e.LOGINID)
                .IsUnicode(false);


            Property(e => e.CONTACTINFOID)
                .HasPrecision(38, 0);


            Property(e => e.PASSWORDMUSTCHANGE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PASSWORDCANNOTCHANGE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PASSWORDNEVEREXPIRES)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PASSWORDVALIDFORDAYS)
                .HasPrecision(38, 0);


            Property(e => e.ACCOUNTDISABLED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ACCOUNTPERMANENTDISABLED)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.UNSUCCESSFULLOGINATTEMPTS)
                .HasPrecision(38, 0);


            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);


            Property(e => e.PASSWORDRESTRICTEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.SSOENABLED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.RESETPASSWORDKEY)
              .IsFixedLength()
              .IsUnicode(false);

            Property(e => e.RESETPASSWORDKEYGENERATEDATE)
              .IsOptional();

            Property(e => e.NEWDEVICELOGINNOTIFY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.NEWDEVICELOGINCHALLENGE)
                .IsFixedLength()
                .IsUnicode(false);


            HasMany(e => e.BS__EMS_WEB_SITE_SESSION)
                .WithOptional(e => e.BS__EMS_USER)
                .WillCascadeOnDelete();


            HasOptional(e => e.EMS_SSO_COMMUNITY_USER)
                .WithRequired(e => e.BS__EMS_USER)
                .WillCascadeOnDelete();


            HasOptional(e => e.EMS_USER_AT_LARGE)
                .WithRequired(e => e.BS__EMS_USER)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_WORKFLOW_EMAIL)
                .WithOptional(e => e.BS__EMS_USER)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_PARTICIPANT_ADVISOR)
                .WithOptional(e => e.BS__EMS_USER)
                .HasForeignKey(e => e.ADVISORID)
                .WillCascadeOnDelete();


            //HasMany(e => e.EMS_PARTICIPANT_HOME_PAGE_MSG)
            //.WithOptional(e => e.BS__EMS_USER)
            //.WillCascadeOnDelete();


            HasOptional(e => e.EMS_CERTENT_INTERNAL_USER)
                .WithRequired(e => e.BS__EMS_USER)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_COMPANY_EXTENDED)
                .WithOptional(e => e.BS__EMS_USER)
                .HasForeignKey(e => e.TRANSFERAPPROVALUSERID);


            HasMany(e => e.EMS_EQUITYHOLDER_GROUPS_CREATED)
                .WithOptional(g => g.CREATEDBY)
                .HasForeignKey(g => g.CREATEDBYUSERID);


            HasMany(e => e.EMS_EQUITYHOLDER_GROUPS_LAST_MODIFIED)
                .WithOptional(g => g.LASTMODIFIEDBY)
                .HasForeignKey(g => g.LASTMODUSERID);

            HasMany(e => e.EMS_CARVE_OUT)
                .WithRequired(g => g.BS__EMS_USER)
                .HasForeignKey(g => g.CREATEDBYUSERID);

            HasMany(e => e.LOGI_EMS_USER_MAPPING)
              .WithRequired(r => r.BS__EMS_USER_USERID)
              .HasForeignKey(k => k.UserId);
        }
    }
}
