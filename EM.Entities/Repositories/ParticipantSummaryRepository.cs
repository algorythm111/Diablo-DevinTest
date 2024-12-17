using System;
using System.Data;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    class ParticipantSummaryRepository : IVBRepository
    {
        [Trace]
        public DataSet GetReportData(IOracleContext context, ReportResult result)
        {
            var companyId = result.Report.CompanyId ?? 0;
            var toDate = Convert.ToDateTime(result.Report.ReportToDate);
            var fromDate = Convert.ToDateTime(result.Report.ReportFromDate);

            using (var cmd = new OracleCommand("sp_ems_filter_rpt_eqh", context.Database.Connection as OracleConnection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;
                cmd.Parameters.Add("in_companyid", OracleDbType.Int32).Value = companyId;
                cmd.Parameters.Add("in_asofdate", OracleDbType.Date).Value = toDate;
                cmd.ExecuteNonQuery();
            }
            
            // PARTICIPANTS
            var participantSql = GetParticipantSql();
            var participantTable = new DataTable("Participant Awards");
            using (var cmd = new OracleCommand(participantSql, context.Database.Connection as OracleConnection))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("toDate", OracleDbType.Date).Value = toDate;
                cmd.Parameters.Add("companyId", OracleDbType.Decimal).Value = companyId;
                new OracleDataAdapter(cmd).Fill(participantTable);
            }

            // Loop through participants and add RS and Options as rows
            var resultSet = new DataSet();
            foreach (DataRow row in participantTable.Rows)
            {
                var awardSql = GetAwardSql();
                var eqhTable = new DataTable();
                using (var cmd = new OracleCommand(awardSql, context.Database.Connection as OracleConnection))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add("toDate", OracleDbType.Date).Value = toDate;
                    cmd.Parameters.Add("equityHolderId", OracleDbType.Decimal).Value = row.Field<decimal>("equityHolderId");
                    cmd.Parameters.Add("fromDate", OracleDbType.Date).Value = fromDate;
                    new OracleDataAdapter(cmd).Fill(eqhTable);
                }

                // It sucks but we're going to shove all the participant information into the first row of the table
                foreach (DataColumn column in participantTable.Columns)
                {
                    var columnName = column.ToString();
                    eqhTable.Columns.Add(columnName, typeof(string));
                    if (eqhTable.Rows.Count > 0)
                    {
                        eqhTable.Rows[0][columnName] = row[columnName];
                    }
                }
                resultSet.Tables.Add(eqhTable);
            }
            return resultSet;
        }

        [Trace]
        public string GetParticipantSql()
        {
            return @"select c.companyname,
                                       f_ems_equityholder_name(eqh.equityholderid, 'H') name,
                                       nvl(eqh.equityholdercode, 'N/A') equityholdercode,
                                       eqh.equityholderid,
                                       eqh.suspendvestuponterm,
                                       eql.addressline1,
                                       eql.addressline2,
                                       eql.addressline3,
                                       eql.addressline4,
                                       eql.DistrictOrRegion,
                                       eql.City,
                                       eql.StateOrProvinceCode,
                                       eql.CountryCode,
                                       eql.PostalCode,
                                       case
                                         when eqd.director = 'Y' or eqd.namedexecutive = 'Y' or eqd.officerflag = 'Y' or eqd.insider = 'Y' then
                                          trim(replace(replace(decode(eqd.director, 'Y', 'Director,', ' ') ||
                                                               decode(eqd.namedexecutive, 'Y', 'Named Executive,', ' ') ||
                                                               decode(eqd.officerflag, 'Y', 'Officer,', ' ') ||
                                                               decode(eqd.insider, 'Y', 'Insider,', ' ') || '$',
                                                               ',$'),
                                                       '$'))
                                         else
                                          'Regular employee'
                                       end EmployeeType,
                                       decode(eqd.relationshiptocompanycode, 'E', 'Employee', 'Nonemployee') RelationshipToCompany,
                                       decode(eqd.statuscode, 'A', 'Active', 'L', 'Leave', 'T', 'Terminated') EmployeeStatus,
                                       f_ems_eqh_most_recent_stat_chg(eqh.equityholderid, 'A', :todate) HireDate,
                                       case
                                         when eqd.statuscode = 'T' then
                                          f_ems_eqh_most_recent_stat_chg(eqh.equityholderid, 'T', :todate)
                                         else
                                          null
                                       end TermDate
                                  from bs__ems_company c
                                 inner join ems_equityholder eqh
                                    on eqh.companyId = c.companyId
                                 inner join ems_equityholder_data eqd
                                    on eqh.equityHolderId = eqd.equityHolderId
                                  left join (select x.equityholderid,
                                                    addressline1,
                                                    addressline2,
                                                    addressline3,
                                                    addressline4,
                                                    DistrictOrRegion,
                                                    City,
                                                    StateOrProvinceCode,
                                                    CountryCode,
                                                    PostalCode
                                               from ems_equityholder_location x, ems_equityholder y
                                              where x.equityholderid = y.equityholderid
                                                and y.companyid = :companyId
                                                and locationtypecode = 'R'
                                                and asofdate = (select max(asofdate)
                                                                  from ems_equityholder_location
                                                                 where equityholderid = x.equityholderid
                                                                   and locationtypecode = 'R'
                                                                   and asofdate <= :todate)) eql
                                    on eql.equityholderid = eqh.equityholderid
                                 where eqh.companyid = :companyId
                                   and eqh.equityholderid in (select teqh.equityHolderId from ems_temp_equityholderid teqh)
                                   and eqd.asofdate = (select max(ed.asofdate)
                                                         from ems_equityholder_data ed
                                                        where ed.equityholderid = eqd.equityholderid
                                                          and ed.asofdate <= :todate)
                                   and (eqh.equityholderid in
                                       (select equityholderid
                                           from bs__ems_option_grant
                                          where companyid = :companyId
                                            and status in ('A', 'R', 'C')
                                            and (((select count(*) from ems_report_xml_params where lower(paramcode) = 'awardtype') = 0) or
                                                lower(optiontypecode) in
                                                (select lower(paramvalue) from ems_report_xml_params where lower(paramcode) = 'awardtype'))) or
                                       eqh.equityholderid in
                                       (select equityholderid
                                           from ems_seedcapital_sec_issue
                                          where companyid = :companyId
                                            and status in ('A')) or
                                       eqh.equityholderid in
                                       (select equityholderid
                                           from ems_rs_award
                                          where companyid = :companyId
                                            and status in ('A', 'R', 'C')
                                            and (((select count(*) from ems_report_xml_params where lower(paramcode) = 'awardtype') = 0) or
                                                lower(restrictedstocktypecode) in
                                                (select lower(paramvalue) from ems_report_xml_params where lower(paramcode) = 'awardtype'))))
                                 order by 2";
        }

        [Trace]
        public string GetAwardSql()
        {
            // Because the exercise shares can't be marked as vested or unvested, we assume earlier shares are vested first and only
            //   the latest exercises will show early exercise shares
            // exerciseSharesVested = lesser of the "vested shares" and "exercise shares" (because exercised shares can never be more than vested shares) minus the "exercise shares unvested"
            // exerciseSharesUnvested = exercised shares as of exercise date - vested shares - shares cancelled or forfeited
             return @"select x.*, 
                             least(x.totalSharesVested,x.exerciseShares-greatest(least(x.sharesExercised,(x.exerciseSharesToDate-x.totalSharesVested-x.SharesForfeited)),0)) exerciseSharesVested,
                             greatest(least(x.sharesExercised,(x.exerciseSharesToDate-x.totalSharesVested-x.SharesForfeited)),0) exerciseSharesUnvested, null convertibledebtid, null issuedate,
                             null principalinvested, null interestaccrued, null estimatedconversionprice, null estimatedconversionshares, null discountpercentage, null converted,null piusharesrepurchased
                        from
                           (select
                                 upper(f_bs__ems_fmt_grant_number(g.grantid)) sortBy,
                                'O' awardTable,
                                 g.grantid awardId,
                                 f_bs__ems_fmt_grant_number(g.grantid) awardNumber,
                                 g.grantdate awardDate,
                                 f_ems_get_option_type(g.optiontypecode) awardType,
                                 g.sharesgranted sharesAwarded,
                                 f_bs__ems_grant_vested_balance(g.grantid, :todate) sharesVested,
                                 f_ems_grant_item(g.grantid, :todate, 'SF') + f_ems_grant_item(g.grantid, :todate, 'SE') SharesForfeited,
                                 g.grantComment awardComment,
                                 g.grantprice,
                                 f_bs__ems_grant_share_balance(g.grantid, :todate) ShareBalance,
                                 (select nvl(sum(f_ems_exercise_item(se.exerciseid, :todate, 'SE')), 0)
                                    from bs__ems_stock_option_exercise se
                                   where g.grantid = se.grantid
                                     and se.status not in ('M', 'P', 'C')
                                     and nvl(se.transcode, 'EXER') = 'EXER') sharesExercised,
                                 least(nvl(g.sharesexpireddate, to_date('1/1/3000', 'mm/dd/yyyy')), g.expirationdate) LastDateToExercise,
                                 null marketPriceAtAward,
                                 null purchasePrice,
                                 null unvested,
                                 ox.exercisedate,
                                 ox.sharesexercised exerciseShares,
                                 ox.marketprice,
                                 ox.sharesexercised * ox.exerciseprice exercisecost,
                                 F_EMS_TRANSACTION_TAXABLE_GAIN(ox.EXERCISEID,
                                                                'OptionExercise',
                                                                ox.SHARESEXERCISED,
                                                                ox.SAMEDAYSALESHARES,
                                                                ox.STATUS,
                                                                ox.EXERCISEDATE,
                                                                ox.EXERCISEPRICE,
                                                                ox.MARKETPRICE,
                                                                ox.GRANTID,
                                                                ox.TAXPRICECODE,
                                                                ox.TRADEPRICE) Gain,
                                 nvl(ox.exercisecomment, ' ') exercisecomment,
                                 (select nvl(sum(se.sharesexercised),0)
                                    from bs__ems_stock_option_exercise se
                                   where  se.grantid = g.grantid 
                                     and se.status not in ('M', 'P', 'C')
                                     and nvl(se.transcode, 'EXER') = 'EXER'
                                     and se.exercisedate<=ox.EXERCISEDATE
                                     and se.exercisedate<=:todate) exerciseSharesToDate,
                                 F_EMS_GET_SHARES_VESTED(g.grantid,'O',:todate) totalSharesVested,
                                  (select nvl(sum(si.numberofshares),0)
                                  from bs__ems_security_issue si
                                  where si.exerciseid=ox.exerciseid
                                    and issuedate<=:todate
                                    and issuetypecode in ('P','O')) repurchasedShares
                            from bs__ems_option_grant g
                            left join bs__ems_stock_option_exercise ox
                              on ox.grantId = g.grantid
                             and ox.exercisedate <= :todate
                             and ox.status not in ('M', 'P', 'C')
                             and nvl(ox.transcode, 'EXER') = 'EXER'
                           where g.equityholderid = :equityHolderId
                             and g.status in ('A', 'C', 'R')
                             and g.grantdate between :fromDate and :todate
                             and (((select count(*) from ems_report_xml_params where lower(paramcode) = 'awardtype') = 0) or
                                 lower(g.optiontypecode) in
                                 (select lower(paramvalue) from ems_report_xml_params where lower(paramcode) = 'awardtype'))
                             and (((select count(*) from ems_report_xml_params where lower(paramcode) = 'planname') = 0) or
                                 g.stockoptionplanid in (select paramid from ems_report_xml_params where lower(paramcode) = 'planname'))
                          ) x
                          union all
                          select 
                                 upper(awardNumber) sortBy,
                                 'R' awardTable,
                                 awardId,
                                 awardNumber,
                                 awardDate,
                                 decode(restrictedstocktypecode, 'A', 'RSA', 'P', 'RSP', 'U', 'RSU', restrictedstocktypecode) as awardType,
                                 (sharesorunitsissued + DeuTotalShares) sharesAwarded,
                                 greatest(sharesvested + DeuVestedShares - piusharesrepurchased,0) sharesVested,
                                 SharesForfeited,
                                 awardComment,
                                 null grantPrice,
                                 null shareBalance,
                                 null sharesExercised,
                                 null lastDateToExercise,
                                 marketpriceataward,
                                 purchaseprice, 
                                 Unvested,
                                 null exerciseDate,
                                 null exerciseShares,
                                 null marketPrice,
                                 null exerciseCost,
                                 null gain,
                                 null exerciseComment,
                                 null exerciseSharesToDate,
                                 null totalSharesVested,
                                 null repurchasedShares,
                                 null exerciseSharesVested,
                                 null exerciseSharesUnvested,
                                 null convertibledebtid,
                                 null issuedate,
                                 null principalinvested,
                                 null interestaccrued,
                                 null estimatedconversionprice,
                                 null estimatedconversionshares,
                                 null discountpercentage,
                                 null converted 
                                , piusharesrepurchased
                            from (select r.rsAwardId awardId,
                                         F_BS__EMS_FMT_AWARD_NUMBER(r.rsAwardId) awardnumber,
                                         r.awarddate,
                                         r.marketpriceataward,
                                         decode (restrictedstocktypecode, 'PIU', nvl(r.grantprice,0), nvl(r.purchaseprice, 0))  as purchaseprice, -------------  Code change to be done in ParticipantSummaryRepository.cs
                                         r.sharesorunitsissued,
                                         restrictedstocktypecode,
                                         awardcomment,
                                         pkg_ems_rs_award.SHARES_VESTED_LESS_CANCELLED(r.rsawardid, :todate, 'N') sharesvested,
                                         round(f_ems_rs_share_balance(r.rsawardid, :todate), 2) unvested,
                                         f_ems_rs_get_shares_forf(r.rsawardid, r.awarddate, :todate) +
                                         (select nvl(sum(pkg_ems_deu.F_EMS_DEU_CANCELLED(eq.divequivalentsid, :todate)), 0)
                                            from ems_div_equivalents eq
                                           where eq.rsawardid = r.rsawardid and eq.IsInPreview = 'N') as SharesForfeited,
                                         nvl(pkg_ems_deu.F_EMS_DEU_TOTAL_SHARES_VESTED(r.rsawardid, :todate), 0) DeuVestedShares,
                                         nvl(pkg_ems_deu.F_EMS_DEU_TOTAL_SHARES_AWARDED(r.rsawardid, :todate), 0) DeuTotalShares
                                         , pkg_ems_security_transactions.f_ems_get_repurchased_shares(r.rsawardid, :todate)piusharesrepurchased
                                    from ems_rs_award r
                                   inner join bs__ems_stock_option_plan p
                                      on r.stockoptionplanid = p.stockoptionplanid
                                   where r.equityholderid = :equityHolderId
                                     and r.status in ('A', 'C', 'R')
                                     and r.awarddate between :fromDate and :todate
                                     and (((select count(*) from ems_report_xml_params where lower(paramcode) = 'awardtype') = 0) or
                                         lower(r.restrictedstocktypecode) in
                                         (select lower(paramvalue) from ems_report_xml_params where lower(paramcode) = 'awardtype'))
                                     and (((select count(*) from ems_report_xml_params where lower(paramcode) = 'planname') = 0) or
                                         r.stockoptionplanid in
                                         (select paramid from ems_report_xml_params where lower(paramcode) = 'planname'))
                                 )
                          union all
                          select to_char(scic.debtidnumber) sortBy
                                 , 'C' awardTable
                                 , null awardid
                                 , null awardnumber
                                 , null awarddate
                                 , null awardtype
                                 , null sharesawarded
                                 , null sharesvested
                                 , null sharesforfeited
                                 , null awardcomment
                                 , null grantprice
                                 , null sharebalance
                                 , null sharesexercised
                                 , null lastdatetoexercise
                                 , null marketpriceataward
                                 , null purchaseprice
                                 , null unvested
                                 , scic.issuedate exercisedate
                                 , null exerciseshares
                                 , null marketprice
                                 , null exercisecost
                                 , null gain
                                 , null exercistcomment
                                 , null exercisesharestodate
                                 , null totalshaersvested
                                 , null repurchasedshares
                                 , null exercisesharesvested
                                 , null exercisesharesunvested
                                 , scic.debtidnumber convertibledebtid
                                 , scic.issuedate
                                 , scic.debtissued as principalinvested
                                 , round(PKG_EMS_RPT_SEED_CAPITAL.f_calc_intr_accrued_to_date(scic.companyid, scic.id, :todate, scic.equityholderid), 2) as interestaccrued
                                 , scic.conversionprice
                                 , PKG_EMS_RPT_SEED_CAPITAL.f_calc_conversion_shares(scic.companyid, scic.id
                                      , scic.debtissued + PKG_EMS_RPT_SEED_CAPITAL.f_calc_intr_accrued_to_date(scic.companyid, scic.id, :todate, scic.equityholderid)
                                      , scic.equityholderid) as conversionshares
                                 , scic.discountpercentage
                                 , CASE WHEN scic.conversiondate is null THEN 'N'
                                        ELSE 'Y'
                                   END as converted ,null piusharesrepurchased
                            from   ems_seedcapital_sec_issue scic
                            where  scic.equityholderid = :equityHolderId
                                   and scic.issuetypecode = 'C'
                                   and scic.issuedate >= :fromDate
                                   and (scic.conversiondate is null
                                        or trunc(scic.conversiondate) > :todate)
                                   and scic.debtissued >= 0
                                   and scic.status <> 'P' 
                          union all
                          select to_char(scis.debtidnumber) sortBy
                                 , 'F' awardTable
                                 , null awardid
                                 , null awardnumber
                                 , null awarddate
                                 , null awardtype
                                 , null sharesawarded
                                 , null sharesvested
                                 , null sharesforfeited
                                 , null awardcomment
                                 , null grantprice
                                 , null sharebalance
                                 , null sharesexercised
                                 , null lastdatetoexercise
                                 , null marketpriceataward
                                 , null purchaseprice
                                 , null unvested
                                 , scis.issuedate exercisedate
                                 , null exerciseshares
                                 , null marketprice
                                 , null exercisecost
                                 , null gain
                                 , null exercistcomment
                                 , null exercisesharestodate
                                 , null totalshaersvested
                                 , null repurchasedshares
                                 , null exercisesharesvested
                                 , null exercisesharesunvested
                                 , scis.debtidnumber convertibledebtid
                                 , scis.issuedate
                                 , scis.debtissued as principalinvested
                                 , null as interestaccrued
                                 , scis.conversionprice
                                 , PKG_EMS_RPT_SEED_CAPITAL.f_calc_conversion_shares(scis.companyid, scis.id, scis.debtissued, scis.equityholderid) as conversionshares
                                 , scis.discountpercentage
                                 , CASE WHEN scis.conversiondate is null THEN 'N'
                                       ELSE 'Y'
                                   END as converted ,null piusharesrepurchased
                          from   ems_seedcapital_sec_issue scis
                          where  scis.equityholderid = :equityHolderId
                                 and scis.issuetypecode = 'F'
                                 and scis.issuedate >= :fromDate
                                 and (scis.conversiondate is null
                                      or trunc(scis.conversiondate) > :todate)
                                 and scis.debtissued >= 0
                                 and scis.status <> 'P' 
                        order by 1,18";
        }

    }
}
