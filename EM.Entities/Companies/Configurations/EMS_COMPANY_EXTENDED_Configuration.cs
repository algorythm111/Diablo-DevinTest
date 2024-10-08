using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_EXTENDED_Configuration : EntityTypeConfiguration<EMS_COMPANY_EXTENDED>
    {
        public EMS_COMPANY_EXTENDED_Configuration()
        {

            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);


            Property(e => e.DTC)
            .IsUnicode(false);


            Property(e => e.CUSIP)
            .IsUnicode(false);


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


            Property(e => e.TRANSFERAPPROVALUSERID)
            .HasPrecision(38, 0);


            Property(e => e.EMPEXERCISEMESSAGE)
            .IsUnicode(false);


            Property(e => e.TAXPRICECODE)
            .IsUnicode(false);


            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);


            Property(e => e.DISPLAYLINE1)
            .IsUnicode(false);


            Property(e => e.DISPLAYLINE2)
            .IsUnicode(false);


            Property(e => e.DISPLAYLINE3)
            .IsUnicode(false);


            Property(e => e.PPTPORTALMARKETPRICESECURITYID)
            .HasPrecision(38, 0);


            Property(e => e.SHOWESPPWIZARD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ESPP_INITIAL_ENR_ELECTION_MSG)
            .IsUnicode(false);


            Property(e => e.ESPP_CHANGE_ELECTION_MSG)
            .IsUnicode(false);


            Property(e => e.ESPP_DECLINE_ELECTION_MSG)
            .IsUnicode(false);


            Property(e => e.ZEROMARKETPRICE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPTPORTALSHOWSECURITIESLIST)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXECCOMPDISCLOSUREGAINPRICE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXECCOMPDISCLOSUREBASIS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXECCOMPDISCLOSUREPRICEDAY)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXECCOMPDISCLOSUREEXCLOSED)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.SHOWRSTAXELECTIONWIZARD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.VANITYURLPREFIX)
            .IsUnicode(false);


            Property(e => e.PPTPORTALCHOICE)
            .HasPrecision(38, 0);


            Property(e => e.ALLOWPPTSALEPRICEENTRY)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPTPORTALSECURITYPRICECHOICE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPTPORTSHOWSALESASNAONEXERCISE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.USETEFORDTAREVERSALS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.LASTCAPANALYTICSUSERID)
            .HasPrecision(38, 0);


            Property(e => e.ISDISPVALUE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ISDISPPORTSTM)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_SHOWSHAREISSUES)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_RPT_PORTFOLIOSTATEMENT)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_RPT_HOLDINGSTATEMENT)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_RPT_RSUSTATEMENT)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_RPT_EXERCISESTATEMENT)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_RPT_TAX_3921)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_RPT_TAX_3922)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_CHART_EST_VALUE_METHOD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_SHOWTRANSACTIONS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_SHOWPORTFOLIO)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_SHOWDASHBOARD)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_SHOWDOCUMENTS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_GRANT_DETAILS_SHOW_FMV)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_CHART_SHOW_FMV)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_REPORT_ENABLE_DATE_RANGE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_DASH_SHOW_CHART)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_DASH_SHOW_ACTIVITY)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_DASH_SHOW_NEWS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_DASH_SHOW_ACTIONS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_LGCY_HDR_SHOW_FMV)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_LGCY_GRID_HDR_SHOW_FMV)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_LGCY_HDR_SHOW_COMPANY_NAME)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_LGCY_GRID_SHOW_PLAN_COL)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_ENABLE_BROKER_INFO)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_ENBL_EXER)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_ENBL_CASHDIV)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_APPLY_MAXPERFFACTOR)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_ENBL_EXER_MULTIGRANT)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_ENBL_EXER_FIXORDERS)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_ENBL_EXER_MULTI_PENDING)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_LABELS)
            .IsUnicode(false);


            Property(e => e.PPT_DASH_CHART_MODELER)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_GRNTDET_TERMDET)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_RSTAX_ELECT_WIZ)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_GRANT_ACCEPTANCE)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_PRT_ESPP)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_ENABLE)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_EXERCISE_ABILITY)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_SHOWESPP)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_RPT_ESSPPARTSUMMARY)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_RPT_OPTIONSAREXERCISE)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_RPT_OPTOUTSTANDINTHEMONEY)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_RPT_RELEASESUMMARY)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.PPT_PC_CD_ID)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.PPT_PC_CD_ISSUEDATE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_PRINCIPAL)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_INTERESTRATE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_INTERESTACCRUED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_CONVERSIONPRICE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_DISCOUNTPERCENT)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_DISCOUNTPRICE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_ESTCONVERSIONSHRS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_CONVERSIONSECURITY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_CONVERTED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_CONVERSIONDATE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_CD_MATURITYDATE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_ACTION)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_ID)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_ISSUEDATE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_PRINCIPAL)
                 .IsFixedLength()
                 .IsUnicode(false);

            Property(e => e.PPT_PC_SF_CONVERSIONPRICE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_DISCOUNT)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_DISCOUNTPRICE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_ESTCONVERSIONSHRS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_CONVERSIONSECURITY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_CONVERTED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_CONVERSIONDATE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_SF_TOTAL)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_DIDIVID)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DITRANSACTIONID)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DISEQUENCENUMBER)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DIRECORDDATE)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DIPAYMENTDATE)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DISECURITYAWARDTYPE)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DICASHPERSHAREUNIT)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DISHARESUNITSHELD)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DICASHVALUE)
                .IsFixedLength()
                .IsUnicode(false);
            
            Property(e => e.PPT_PC_DITOTAL)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIGRANTAGREEMENTACTION)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIGRANTNUMBER)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIGRANTDATE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIGRANTTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIGRANTPRICE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIVALUEATGRANT)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIPLAN)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIGRANTED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIVESTED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIUNVESTED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIRELEASED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PICANCELLED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PICURRENTFAIRVALUE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIVESTEDVALUE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PIUNVESTEDVALUE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_PC_PITOTALROW)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.EMDEFAULTREPORTTYPE)
                .IsUnicode(false);

            Property(e => e.ESPPDEFAULTREPORTTYPE)
                .IsUnicode(false);

            Property(e => e.HIDEINTERACTIVE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.HIDEINTERACTIVEV1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SIGNATUREAGREEMENTTEXT)
                .IsUnicode(false);

            Property(e => e.PPT_DECIMALIZATION)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ENABLEAUDITUI)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CREATEZEROLIMITREACHED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.HIDESTATISTICALVOLATILITY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_RPT_GRANTSTATUSSTATEMENT)
            .IsFixedLength()
            .IsUnicode(false);

            Property(e => e.DEFAULTLONGSHARESSECURITYID)
                .HasPrecision(38, 0);

            Property(e => e.EXERCISEAGREEMENTTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PPT_SHOWESTIMATEDPRICEVALUE)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
