using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_COMPANY_Configuration : EntityTypeConfiguration<BS__EMS_COMPANY>
    {
        public BS__EMS_COMPANY_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            Property(e => e.INCORPSTATELOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.PUBLICLYTRADED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.TICKERSYMBOL)
                .IsUnicode(false);

            Property(e => e.TRADINGEXCHANGELOOKUPID)
                .HasPrecision(38, 0);

            Property(e => e.FISCALYEAREND)
                .HasPrecision(38, 0);

            Property(e => e.FEDTAXBRACKET)
                .HasPrecision(6, 2);

            Property(e => e.STATETAXBRACKET)
                .HasPrecision(6, 2);

            Property(e => e.PRIMARYCONTACTID)
                .HasPrecision(38, 0);

            Property(e => e.PRESIDENT)
                .IsUnicode(false);

            Property(e => e.SECRETARY)
                .IsUnicode(false);

            Property(e => e.OWNERSHIPPCTCALCMETHOD)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.COUNTRY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.TREASSTOCKACCTMETHOD)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.COMPANYNAME)
                .IsUnicode(false);

            Property(e => e.ADDRESSLINE1)
                .IsUnicode(false);

            Property(e => e.ADDRESSLINE2)
                .IsUnicode(false);

            Property(e => e.CITY)
                .IsUnicode(false);

            Property(e => e.STATE)
                .IsUnicode(false);

            Property(e => e.ZIPCODE)
                .IsUnicode(false);

            Property(e => e.FAX)
                .IsUnicode(false);

            Property(e => e.PHONE)
                .IsUnicode(false);

            Property(e => e.WEBSITEADDRESS)
                .IsUnicode(false);

            Property(e => e.TAXID)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.TRANSFERAGENTID)
                .HasPrecision(38, 0);

            Property(e => e.EMAILACTIVE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.FEDSTATUTORYRATE)
                .HasPrecision(38, 0);

            Property(e => e.PRE123RFORFEITURETREATMENT)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CLIENTCOMPANYID)
                .IsUnicode(false);

            Property(e => e.TRANSITIONMETHOD)
                .IsUnicode(false);

            Property(e => e.APICCALCMETHOD)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.USEHYPERBOLICFORFCALC)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.USEFIFO4EXPENSEREVERSAL)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.EXPENSENETILLSETTLED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PREFASEXPVALMETHOD)
                .IsUnicode(false);

            Property(e => e.COMPANYTYPES)
                .IsUnicode(false);

            Property(e => e.FTPPASSWORD)
                .IsUnicode(false);

            Property(e => e.SFASLASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.EXTERNALUSERFILENAME)
                .IsUnicode(false);

            Property(e => e.AUTO422ADJ)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ENABLEISOSPLITJOB)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.DEFAULTEPFPERCENTAGE)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.COMPANYSALESREPID)
                .HasPrecision(38, 0);

            Property(e => e.RENEWALCYCLE)
                .HasPrecision(38, 0);

            Property(e => e.BILLINGCYCLE)
                .HasPrecision(38, 0);

            Property(e => e.FASONLY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.DEFAULTROLE)
                .HasPrecision(38, 0);

            Property(e => e.DEFAULTSECURITYLEVEL)
                .HasPrecision(38, 0);

            Property(e => e.CHANNELPARTNERID)
                .HasPrecision(38, 0);

            Property(e => e.BILLCHANNELPARTNER)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.EASIMGTNOTES)
                .IsUnicode(false);

            Property(e => e.BLOCKSAACCESS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ECHOSUBSCRIBER)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SOPTID)
                .IsUnicode(false);

            Property(e => e.PARTICIPANTTAXLOCATIONCODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PEERGROUPVOLATILITYENABLEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.EXERDATENONSALEMKTCLOSEDRULE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ALLOWSDSFIXELECTEDMKTCLOSED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.MINIMUMSALEEXERCISESPREAD)
                .HasPrecision(38, 0);

            Property(e => e.MINIMUMNONSALEEXERCISESPREAD)
                .HasPrecision(38, 0);

            Property(e => e.MINIMUMSALEPROCEEDS)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYDEDICATEDFIXBROKER)
                .HasPrecision(38, 0);

            Property(e => e.SOARELREQSETTLEMENTSALE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SOARELREQSETTLEMENTNONSALE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ALLOWFIXAUTOEXECWHENAPPRREQ)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.USEENTIRETAXBENEFITINCEDLTN)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PARTICIPANTTRANSACTIONSENABLED)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.PARTICIPANTAIAPENABLED)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PARTICIPANTLTIPENABLED)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.UDBIFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.IGNOREIFRSTAXBENEFIT)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ALLOWSTCFIX)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.USESALEPRICEONPROXYREPORTS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ALLOWPASSWORDRESETONPPTPORTAL)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ALLOWONLINEAUTHENTICATION)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.INCLUDEDEU)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.DEUPRECISION)
            .HasPrecision(38, 0);


            Property(e => e.DBIAUTOMATICAPPROVALFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.DBISAAUTOMATICAPPROVALFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.RETURNFORFCREDITAFTERSPO)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.DTAREVERSALTAXRATEASOF)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ENABLEPARTIALDEFERRALS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.SECTION16FILERFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.SENDRSRELEASESTOBROKERFLAG)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ALLOW_ESPP_FVO)
            .HasPrecision(38, 0);


            Property(e => e.CAPTABLEANALYTICSFLAG)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.EXERCISEPRECISION)
                .HasPrecision(38, 0);

            Property(e => e.USETAXID4EQHCODE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.USEBANKINGFORINCREMENTAL)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.INTRINSICVAL4LIABAWARDS)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.ONTERMINATIONDISABLESSO)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.USEALTERNATEOUTSTANDINGTRANSFERS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.REPORTPARAMETERSONCSV)
                .IsUnicode(false);

            Property(e => e.ENABLERESIDUALCARRYFORWARD)
             .IsFixedLength()
             .IsUnicode(false);

            Property(e => e.SETFMVWITHDBJOB)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.OVERRIDEEXPIREFTPPASSWORD)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ESPPRELEASEDATELABELFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.COMPLEVELGRANTNUMGENFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            HasOptional(e => e.EMS_BROKER)
                .WithRequired(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_OPTION_GRANT)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_ROLE_MENU_ITEM)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();

            HasMany(e => e.EMS_BROKER_VALIDATION_ERROR)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete(false);

            HasMany(e => e.EASIMGT_COMPANY_PRODUCT)
                .WithOptional(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete();


            HasOptional(e => e.EMS_AUTOEX_COMPANY_CONFIG)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_AUTOEXSVC)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_AWARD)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasOptional(e => e.EMS_COMPANY_PRICE_FEED_CONFIG)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_COMPANY1)
            .WithOptional(e => e.BS__EMS_COMPANY2)
            .HasForeignKey(e => e.COMPANYDEDICATEDFIXBROKER);


            HasMany(e => e.BS__LOOKUP_VALUE)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .HasForeignKey(e => e.COMPANYID)
            .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_COMPANY11)
            .WithOptional(e => e.BS__EMS_COMPANY3)
            .HasForeignKey(e => e.TRANSFERAGENTID);


            HasMany(e => e.EMS_WORKFLOW_NOTIFICATION)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasOptional(e => e.EMS_COMPANY_CLONED)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EASIMGT_COMPANY_BILLING_EVENT)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_CONTACT_INFO1)
            .WithOptional(e => e.BS__EMS_COMPANY1)
            .HasForeignKey(e => e.COMPANYID)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_EQUITYHOLDER)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            //HasMany(e => e.BS__EMS_VARIABLE_OPTION_SCHED)
            //    .WithOptional(e => e.BS__EMS_COMPANY)
            //    .WillCascadeOnDelete();


            //HasMany(e => e.EMS_CE_PERFORMANCE)
            //.WithOptional(e => e.BS__EMS_COMPANY)
            //.WillCascadeOnDelete();


            HasMany(e => e.EMS_EXPECTED_VEST_FACTOR)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_FORFEITURE_EXP_PERCENTAGE)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_OPTION_EXPECTED_LIFE)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_PLAN)
                .WithOptional(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_REPORT_BATCH)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_RS_AWARD)
                .WithOptional(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete();


            HasMany(e => e.EMS_SCHEDULE)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_SECURITIES)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasOptional(e => e.EMS_SSO_PROVIDER)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_TAX_ENTITY)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_TRANCHE_ACCELERATION)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_TRANSACTION)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.BS__EMS_VESTING_TEMPLATE)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_WORKFLOW_EMAIL)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.ESPP_FORFEITURE_EXP_PERCENTAGE)
                .WithOptional(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete();


            HasMany(e => e.ESPP_YR_CONTRIBS)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            //    HasMany(e => e.EMS_FIX_ORDER_TRANSFORMATION)
            //    .WithRequired(e => e.BS__EMS_COMPANY)
            //    .HasForeignKey(e => e.BROKERID);


            //    HasMany(e => e.S16COMPANY)
            //    .WithOptional(e => e.BS__EMS_COMPANY)
            //    .WillCascadeOnDelete();


            HasOptional(e => e.EMS_COMPANY_NOTIFICATION)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasOptional(e => e.EMS_BROKER_INTERFACE_LIST)
                .WithRequired(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete();


            //    HasMany(e => e.EMS_SORT_BUCKETS)
            //    .WithOptional(e => e.BS__EMS_COMPANY)
            //    .WillCascadeOnDelete();


            HasOptional(e => e.EMS_COMPANY_EXTENDED)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_EQUITYHOLDER_YTD_COMP)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasOptional(e => e.BS__EMS_STOCK_OPT_EXER_NXT_NUM)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasOptional(e => e.EMS_ORDER_NEXT_NUM)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_TAX_ITEM)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();


            HasMany(e => e.EMS_TAX_ITEM_WITHHOLDING)
            .WithOptional(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();

            HasMany(e => e.EMS_CARVE_OUT)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .HasForeignKey(e => e.COMPANYID)
            .WillCascadeOnDelete();

            HasMany(e => e.EMS_COMPANY_CURRENCIES)
                .WithRequired(e => e.BS__EMS_COMPANY)
                .HasForeignKey(e => e.COMPANYID)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_FEATURE_COMPANY)
                .WithRequired(e => e.BS__EMS_COMPANY)
                .HasForeignKey(e => e.COMPANYID)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_SSO_PROVIDER1)
                .WithMany(e => e.BS__EMS_COMPANY1)
                .Map(m => m.ToTable("EMS_SSO_COMPANY_RELATION").MapLeftKey("COMPANYID").MapRightKey("PROVIDERCOMPANYID"));

            HasOptional(e => e.ESPP_NOTIFICATION_PREFERENCE)
                .WithRequired(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_REPORT_COMPANY)
                .WithRequired(e => e.BS__EMS_COMPANY)
                .WillCascadeOnDelete(true);

            HasOptional(e => e.BS__EMS_COMPANY_GRANT_NEXT_NUM)
            .WithRequired(e => e.BS__EMS_COMPANY)
            .WillCascadeOnDelete();

        }

    }
}
