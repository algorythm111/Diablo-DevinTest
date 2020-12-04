using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.InboundLogistics;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls
{
    public class CapTableUtility
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private IBLCredentials _credentials;
        private InboundLogisticsSoapClient _client;
        private readonly int _timeout;
        private readonly List<string> _errors;

        public CapTableUtility(int timeout)
        {
            _timeout = timeout;
            _errors = new List<string>();
        }

        [Transaction]
        public async Task<List<SharesNotSent>> GetSharesNotSentAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            try
            {
                var sharesNotSent = capControlsRepository.GetSharesNotSent(companyId);
                return sharesNotSent;
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Get Shares Not Sent", ex.Message);
                await KillSessions(ex.Message);
                return new List<SharesNotSent>();
            }
        }

        [Transaction]
        public async Task<bool> ResetSIData(ICompanyRepository companyRepository, ICapControlsRepository capControlsRepository,
            int companyId)
        {
            //get company
            var company = companyRepository.GetBasicCompanyById(companyId);
            //get webservice
            _client = GetIblWebService(capControlsRepository, company.ClientCompanyId);
            bool success = true;

            try
            {
                _errors.Clear();

                if (!await StartSession())
                {
                    HandleOtherErrors("Reset SI Data: ", "failed to start session");
                    return false;
                }
                return await EndSession();
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Reset SI Data", ex.Message);
                await KillSessions(ex.Message);
#if DEBUG
                Console.WriteLine("Failed to reset data for company: " + companyId, ex);
#endif

                return false;
            }
        }

        [Transaction]
        public async Task<bool> UpdateCapAnalyticsRunDateTimeAsync(ICapControlsRepository capControlsRepository, int companyId, int userId)
        {
            try
            {
                var result = capControlsRepository.UpdateCapAnalyticsRunDateTime(companyId, userId);
                return true;
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Update Cap Analytics Run Date Time", ex.Message);
                await KillSessions(ex.Message);
                return false;
            }
        }

        [Transaction]
        public async Task<bool> IsUserSAAsync(IUserRepository userRepository, int userId)
        {
            try
            {
                return userRepository.IsUserSA(userId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Is User System Admin", ex.Message);
                await KillSessions(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// RefreshSIData - routines to refresh all SI data from the EASi Database
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<string>> RefreshSIData(ICapControlsRepository capControlsRepository, ICompanyRepository companyRepository, int companyId, int userId)
        {
            //get company
            var company = companyRepository.GetBasicCompanyById(companyId);
            //get webservice
            _client = GetIblWebService(capControlsRepository, company.ClientCompanyId);

            try
            {
                _errors.Clear();

                ClearValidationData(capControlsRepository, companyId);
                if (!await StartSession()) return _errors;

                if (!await LoadInvestors(capControlsRepository, companyId)) return _errors;
                if (!await LoadCommonSeries(capControlsRepository, companyId)) return _errors;
                if (!await LoadCommonOwnership(capControlsRepository, companyId)) return _errors;
                if (!await LoadPreferredConvertibleSeries(capControlsRepository, companyId)) return _errors;
                if (!await LoadPreferredNonConvertibleSeries(capControlsRepository, companyId)) return _errors;
                if (!await LoadPreferredOwnership(capControlsRepository, companyId)) return _errors;
                if (!await LoadOptionPlanSeries(capControlsRepository, companyId)) return _errors;
                if (!await LoadVestingSchedule(capControlsRepository, companyId)) return _errors;
                if (!await LoadOptionPlanOwnership(capControlsRepository, companyId)) return _errors;
                if (!await LoadOptionPlanExercises(capControlsRepository, companyId)) return _errors;
                if (!await LoadWarrantPlanSeries(capControlsRepository, companyId)) return _errors;
                if (!await LoadWarrantPlanOwnership(capControlsRepository, companyId)) return _errors;
                if (!await LoadWarrantPlanExercise(capControlsRepository, companyId)) return _errors;


                await EndSession();
                return _errors;
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Refresh SI Data", ex.Message);
                await KillSessions(ex.Message);
                return _errors;
            }
        }

        /// <summary>
        /// clears data from ems_data_validation_report for the company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public void ClearValidationData(ICapControlsRepository capControlsRepository, int companyId)
        {
            capControlsRepository.ClearValidationData(companyId);
        }

        /// <summary>
        /// launches external Cap Controls application
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <returns></returns>
        [Transaction]
        public string RunCapTableAnalytics(ICapControlsRepository capControlsRepository)
        {
            return GetWebServiceUserPortalAddressString(capControlsRepository);
        }

        /// <summary>
        /// download Investor Objects
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<InvestorDataObject>> DownloadInvestorObjectsAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<InvestorDataObject> tmp = new List<InvestorDataObject>();

            try
            {
                tmp = capControlsRepository.GetInvestorObjects(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Investor Objects", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Common Series
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<CommonSeriesData>> DownloadCommonSeriesAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<CommonSeriesData> tmp = new List<CommonSeriesData>();

            try
            {
                tmp = capControlsRepository.GetCommonSeries(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Common Series", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Common Ownership
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<CommonOwnershipData>> DownloadCommonOwnershipAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<CommonOwnershipData> tmp = new List<CommonOwnershipData>();

            try
            {
                tmp = capControlsRepository.GetCommonOwnership(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Common Ownership", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Preferred Convertible Series
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<PreferredConvertibleSeriesData>> DownloadPreferredConvertibleSeriesAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<PreferredConvertibleSeriesData> tmp = new List<PreferredConvertibleSeriesData>();

            try
            {
                tmp = capControlsRepository.GetPreferredConvertibleSeries(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Preferred Convertible Series", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Preferred Non Convertible Series
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<PreferredNonConvertibleSeriesData>> DownloadPreferredNonConvertibleSeriesAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<PreferredNonConvertibleSeriesData> tmp = new List<PreferredNonConvertibleSeriesData>();

            try
            {
                tmp = capControlsRepository.GetPreferredNonConvertibleSeries(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Preferred Non Convertible Series", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Preferred Ownership
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<PreferredOwnershipData>> DownloadPreferredOwnershipAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<PreferredOwnershipData> tmp = new List<PreferredOwnershipData>();

            try
            {
                tmp = capControlsRepository.GetPreferredOwnership(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Preferred Ownership", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Option Plan Series
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<OptionPlanSeriesData>> DownloadOptionPlanSeriesAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<OptionPlanSeriesData> tmp = new List<OptionPlanSeriesData>();

            try
            {
                tmp = capControlsRepository.GetOptionPlanSeries(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Option Plan Series", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Option Plan Ownership
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<OptionPlanOwnershipData>> DownloadOptionPlanOwnershipAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<OptionPlanOwnershipData> tmp = new List<OptionPlanOwnershipData>();

            try
            {
                tmp = capControlsRepository.GetOptionPlanOwnership(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Option Plan Ownership", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Option Plan Exercises
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<OptionPlanExerciseData>> DownloadOptionPlanExercisesAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<OptionPlanExerciseData> tmp = new List<OptionPlanExerciseData>();

            try
            {
                tmp = capControlsRepository.GetOptionPlanExercises(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Option Plan Exercises", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Warrant Series
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<WarrantPlanSeriesData>> DownloadWarrantSeriesAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<WarrantPlanSeriesData> tmp = new List<WarrantPlanSeriesData>();

            try
            {
                tmp = capControlsRepository.GetWarrantSeries(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Warrant Series", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Warrant Ownership
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<WarrantPlanOwnershipData>> DownloadWarrantOwnershipAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<WarrantPlanOwnershipData> tmp = new List<WarrantPlanOwnershipData>();

            try
            {
                tmp = capControlsRepository.GetWarrantOwnership(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Warrant Ownership", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Warrant Exercise
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<WarrantPlanExerciseData>> DownloadWarrantExerciseAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<WarrantPlanExerciseData> tmp = new List<WarrantPlanExerciseData>();

            try
            {
                tmp = capControlsRepository.GetWarrantExercise(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Warrant Exercise", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        /// <summary>
        /// download Vesting Schedule Objects
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<List<VestingScheduleObjectData>> DownloadVestingScheduleObjectsAsync(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<VestingScheduleObjectData> tmp = new List<VestingScheduleObjectData>();

            try
            {
                tmp = capControlsRepository.GetVestingScheduleObjects(companyId);
            }
            catch (Exception ex)
            {
                HandleOtherErrors("Download Vesting Schedule Objects", ex.Message);
                await KillSessions(ex.Message);
                return tmp;
            }

            return tmp;
        }

        #region load transfer data objects
        /// <summary>
        /// Import investors
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadInvestors(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<InvestorDataObject> tmpInvestors = capControlsRepository.GetInvestorObjects(companyId);

            // convert InvestorDataObject to InvestorObject for the web service
            List<InvestorObject> lstInvestors = new List<InvestorObject>();
            try
            {
                foreach (InvestorDataObject tmp in tmpInvestors)
                {
                    InvestorObject inv = new InvestorObject();
                    inv.ExternalInvestorKey = tmp.EquityHolderId.ToString();
                    inv.LegalName = tmp.LegalName;
                    inv.InvestorID = tmp.InvestorId;
                    inv.InvestorGroup = tmp.InvestorGroup;
                    lstInvestors.Add(inv);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Investors", e.Message);
                await EndSession();
                return false;
            }

            var response = await _client.ImportInvestorsAsync(_credentials, lstInvestors.ToArray());

            var ro = response.Body.ImportInvestorsResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Investors", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import common series
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadCommonSeries(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<CommonSeriesData> tmpCommonSeries = capControlsRepository.GetCommonSeries(companyId);

            // convert CommonSeriesData to CommonSeries from web service
            CommonSeries commonSeries = new CommonSeries();
            try
            {
                commonSeries.ExternalSecuritySeriesKey = tmpCommonSeries[0].ExternalSecuritySeriesKey;
                commonSeries.SeriesName = tmpCommonSeries[0].SeriesName;
                commonSeries.AuthorizedShares = tmpCommonSeries[0].AuthShares;
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Common Series", e.Message);
                await EndSession();
                return false;
            }

            var response = await _client.ImportCommonSeriesAsync(_credentials, commonSeries);
            var ro = response.Body.ImportCommonSeriesResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Common Series", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import common ownership
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadCommonOwnership(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<CommonOwnershipData> tmpCommonOwnership = capControlsRepository.GetCommonOwnership(companyId);

            // convert CommonOwnershipData to CommonOwnership from web service
            List<CommonOwnership> lstCommonOwnership = new List<CommonOwnership>();
            try
            {
                foreach (CommonOwnershipData tmp in tmpCommonOwnership)
                {
                    CommonOwnership commonOwnership = new CommonOwnership();
                    commonOwnership.ExternalOwnershipKey = tmp.ExternalOwnershipKey;
                    commonOwnership.ExternalInvestorKey = tmp.ExternalInvestorKey;
                    commonOwnership.ExternalSecuritySeriesKey = tmp.SecuritySeriesKey;
                    commonOwnership.SharesIssued = tmp.NumberOfShares;
                    // issueDate cannot be null for web service
                    commonOwnership.IssuedDate = Convert.ToDateTime(tmp.IssueDate);
                    commonOwnership.OwnershipID = tmp.CertificateNumber;
                    commonOwnership.LegalName = tmp.LegalName;
                    commonOwnership.PreviousOwnershipKey = tmp.PreviousOwnershipKey.ToString();
                    var exerciseReleaseID = tmp.ExerciseReleaseId;
                    if (exerciseReleaseID.Trim().Length > 0)
                        commonOwnership.ExerciseKey = ((string) tmp.ExerciseReleaseId).Trim();
                    switch (tmp.Status)
                    {
                        case "A":
                            commonOwnership.Status = OwnershipStatus.Active;
                            break;
                        case "C":
                            commonOwnership.Status = OwnershipStatus.Cancelled;
                            break;
                    }
                    if (tmp.CancelDate != null) commonOwnership.CancelDate = Convert.ToDateTime(tmp.CancelDate);
                    lstCommonOwnership.Add(commonOwnership);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Common Ownership", e.Message);
                await EndSession();
                return false;
            }

            var response = await _client.ImportCommonOwnershipAsync(_credentials, lstCommonOwnership.ToArray());
            var ro = response.Body.ImportCommonOwnershipResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Common Ownership", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import preferred convertible series
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadPreferredConvertibleSeries(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<PreferredConvertibleSeriesData> tmpPreferredConvertible = capControlsRepository.GetPreferredConvertibleSeries(companyId);

            // convert PreferredConvertibleSeriesData to PreferredConvertibleSeries from web service
            List<PreferredConvertibleSeries> lstPreferredConvertible = new List<PreferredConvertibleSeries>();
            try
            {
                foreach (PreferredConvertibleSeriesData tmp in tmpPreferredConvertible)
                {
                    PreferredConvertibleSeries cps = new PreferredConvertibleSeries();
                    cps.ExternalSecuritySeriesKey = tmp.ExternalSecuritySeriesKey;
                    cps.SeriesName = tmp.SeriesName;
                    cps.ClosedDate = tmp.ClosedDate;
                    cps.PricePerShare = tmp.PricePerShare;
                    cps.AuthorizedShares = tmp.AuthShares;
                    cps.Seniority = (short)tmp.Seniority;
                    cps.ConversionPrice = tmp.ConversionPrice;
                    cps.Participation = tmp.Participation == "Y" ? true : false;
                    cps.ParticipationCapMultiple = tmp.ParticipationCapMultiple;
                    cps.LiquidationPreferenceMultiple = tmp.LiquidationPrefMultiplier;

                    bool hasDividends = (tmp.DividendsPaidConvertible == "neither" ? false : true);

                    if (hasDividends)
                    {
                        cps.Dividends = hasDividends;
                        cps.DividendYield = tmp.DividendYield;
                        cps.Compounding = (tmp.DividendCompounding == "Y" ? true : false);
                        switch (tmp.DividendsPaidConvertible)
                        {
                            case "Liquidation":
                                cps.DividendsPaidUpon = DividendsPaidUponOptions.Liquidation;
                                break;
                            case "Conversion":
                                cps.DividendsPaidUpon = DividendsPaidUponOptions.Conversion;
                                break;
                            case "Both":
                                cps.DividendsPaidUpon = DividendsPaidUponOptions.Both;
                                break;
                            case "Neither":
                                cps.DividendsPaidUpon = DividendsPaidUponOptions.Neither;
                                break;
                        }

                        switch (tmp.Frequency)
                        {
                            case "Annually":
                                cps.Frequency = Frequency.Annually;
                                break;
                            case "Semiannually":
                                cps.Frequency = Frequency.SemiAnnually;
                                break;
                            case "Quarterly":
                                cps.Frequency = Frequency.Quarterly;
                                break;
                            case "Monthly":
                                cps.Frequency = Frequency.Monthly;
                                break;
                            case "Daily":
                                cps.Frequency = Frequency.Daily;
                                break;
                            case "NA":
                                cps.Frequency = Frequency.NA;
                                break;
                        }
                    }

                    lstPreferredConvertible.Add(cps);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Convertible Preferred Series", e.Message);
                await EndSession();
                return false;
            }

            if (lstPreferredConvertible.Count == 0)
                return true;

            var response = await _client.ImportPreferredConvertibleSeriesAsync(_credentials, lstPreferredConvertible.ToArray());
            var ro = response.Body.ImportPreferredConvertibleSeriesResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Preferred Convertible Series", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import preferred non convertible series
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadPreferredNonConvertibleSeries(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<PreferredNonConvertibleSeriesData> tmpPreferredNonConvertible = capControlsRepository.GetPreferredNonConvertibleSeries(companyId);

            // convert PreferredNonConvertibleSeriesData to PreferredNonConvertibleSeries from web service
            List<PreferredNonConvertibleSeries> lstPreferredNonConvertible = new List<PreferredNonConvertibleSeries>();
            try
            {
                foreach (PreferredNonConvertibleSeriesData tmp in tmpPreferredNonConvertible)
                {
                    PreferredNonConvertibleSeries ncps = new PreferredNonConvertibleSeries();
                    ncps.ExternalSecuritySeriesKey = tmp.ExternalSecuritySeriesKey;
                    ncps.SeriesName = tmp.SeriesName;
                    ncps.ClosedDate = tmp.ClosedDate;
                    ncps.PricePerShare = tmp.PricePerShare;
                    ncps.AuthorizedShares = tmp.AuthShares;
                    ncps.Seniority = (short)tmp.Seniority;
                    ncps.Dividends = (tmp.DividendsPaidNonConvertible == "Y" ? true : false);
                    if (tmp.DividendsPaidNonConvertible == "Y")
                    {
                        ncps.Compounding = (tmp.DividendCompounding == "Y" ? true : false);
                        ncps.DividendYield = (decimal)tmp.DividendYield;
                        ncps.DividendsPaidUponRedemption = false;
                        if (!(tmp.Frequency == "na"))
                        {
                            switch (tmp.Frequency)
                            {
                                case "annually":
                                    ncps.Frequency = Frequency.Annually;
                                    break;
                                case "semiAnnually":
                                    ncps.Frequency = Frequency.SemiAnnually;
                                    break;
                                case "quarterly":
                                    ncps.Frequency = Frequency.Quarterly;
                                    break;
                                case "monthly":
                                    ncps.Frequency = Frequency.Monthly;
                                    break;
                                case "daily":
                                    ncps.Frequency = Frequency.Daily;
                                    break;
                            }
                        }
                        else
                        {
                            ncps.Frequency = Frequency.NA;
                        }
                    }

                    lstPreferredNonConvertible.Add(ncps);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Convertible Preferred Series", e.Message);
                await EndSession();
                return false;
            }

            if (lstPreferredNonConvertible.Count == 0)
                return true;

            var response = await _client.ImportPreferredNonConvertibleSeriesAsync(_credentials, lstPreferredNonConvertible.ToArray());
            var ro = response.Body.ImportPreferredNonConvertibleSeriesResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Preferred Non Convertible Series", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import preferred ownership
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadPreferredOwnership(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<PreferredOwnershipData> tmpInvestors = capControlsRepository.GetPreferredOwnership(companyId);

            // convert PreferredOwnershipData to PreferredOwnership from web service
            List<PreferredOwnership> lstPreferredOwnership = new List<PreferredOwnership>();
            try
            {
                foreach (PreferredOwnershipData tmp in tmpInvestors)
                {
                    PreferredOwnership po = new PreferredOwnership();
                    po.ExternalOwnershipKey = tmp.ExternalOwnershipKey;
                    po.ExternalInvestorKey = tmp.ExternalInvestorKey;
                    po.ExternalSecuritySeriesKey = tmp.SecuritySeriesKey;
                    po.SharesIssued = tmp.SharesIssued;
                    po.IssuedDate = tmp.IssueDate;
                    if (!String.IsNullOrEmpty(tmp.CertificateNumber))
                    {
                        po.OwnershipID = tmp.CertificateNumber;
                    }
                    else
                    {
                        po.OwnershipID = "";
                    }
                    po.LegalName = tmp.LegalName;

                    if (tmp.PreviousOwnershipKey != null)
                    {
                        po.PreviousOwnershipKey = tmp.PreviousOwnershipKey.ToString();
                    }
                    else
                    {
                        po.PreviousOwnershipKey = "";
                    }

                    if (!String.IsNullOrEmpty(tmp.ExerciseReleaseId))
                    {
                        var exerciseReleaseID = tmp.ExerciseReleaseId;
                        if (exerciseReleaseID.Trim().Length > 0)
                            po.ExerciseKey = (tmp.ExerciseReleaseId).Trim();
                    }
                    else
                    {
                        po.ExerciseKey = "";
                    }


                    switch (tmp.Status)
                    {
                        case "A":
                            po.Status = OwnershipStatus.Active;
                            break;
                        case "C":
                            po.Status = OwnershipStatus.Cancelled;
                            break;
                    }
                    if (tmp.CancelDate != null)
                        po.CancelDate = tmp.CancelDate;
                    lstPreferredOwnership.Add(po);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Preferred Ownership", e.Message);
                await EndSession();
                return false;
            }

            var response = await _client.ImportPreferredOwnershipAsync(_credentials, lstPreferredOwnership.ToArray());
            var ro = response.Body.ImportPreferredOwnershipResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Preferred Ownership", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import option plan series
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadOptionPlanSeries(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<OptionPlanSeriesData> tmpOptionPlanSeries = capControlsRepository.GetOptionPlanSeries(companyId);

            // convert OptionPlanSeriesData to OptionPlanSeries from web service
            List<OptionPlanSeries> lstOptionPlanSeries = new List<OptionPlanSeries>();
            try
            {
                foreach (OptionPlanSeriesData tmp in tmpOptionPlanSeries)
                {
                    OptionPlanSeries op = new OptionPlanSeries();
                    op.ExternalSecuritySeriesKey = tmp.ExternalSecuritySeriesKey;
                    op.SeriesName = tmp.SeriesName;
                    op.AuthorizedShares = tmp.AuthorizedSharesAllPlans;
                    op.TerminationDate = tmp.TerminationDate;
                    lstOptionPlanSeries.Add(op);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Option Plan Series", e.Message);
                await EndSession();
                return false;
            }

            if (lstOptionPlanSeries.Count == 0)
                return true;

            var response = await _client.ImportOptionPlanSeriesAsync(_credentials, lstOptionPlanSeries.ToArray());
            var ro = response.Body.ImportOptionPlanSeriesResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Option Plan Series", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import option plan ownership
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadOptionPlanOwnership(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<OptionPlanOwnershipData> tmpOptionPlanOwnership = capControlsRepository.GetOptionPlanOwnership(companyId);

            // convert OptionPlanOwnershipData to OptionPlanOwnership from web service
            List<OptionPlanOwnership> lstOptionPlanOwnership = new List<OptionPlanOwnership>();
            try
            {
                foreach (OptionPlanOwnershipData tmp in tmpOptionPlanOwnership)
                {
                    OptionPlanOwnership opown = new OptionPlanOwnership();
                    opown.ExternalOwnershipKey = tmp.ExternalOwnershipKey;
                    opown.ExternalInvestorKey = tmp.ExternalInvestorKey.ToString();
                    opown.ExternalSecuritySeriesKey = tmp.ExternalSecuritySeriesKey;
                    opown.SharesIssued = tmp.SharesGranted;
                    opown.IssuedDate = tmp.GrantDate;

                    opown.ExercisePrice = tmp.GrantPrice;

                    opown.ExpirationDate = tmp.ExpirationDate;
                    if (tmp.CancellationDate != null)
                        opown.CancelDate = tmp.CancellationDate;
                    opown.VestingStartDate = tmp.VestingStartDate;
                    opown.ExternalVestingScheduleKey = tmp.VestingScheduleId.ToString();
                    if (tmp.NbrDaysGrantExpires != null)
                        opown.ExpireDaysAfterTermination = tmp.NbrDaysGrantExpires;
                    switch (tmp.Status)
                    {
                        case "A":
                            opown.Status = OwnershipStatus.Active;
                            break;
                        case "C":
                            opown.Status = OwnershipStatus.Cancelled;
                            break;
                    }
                    lstOptionPlanOwnership.Add(opown);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Option Plan Ownership", e.Message);
                await EndSession();
                return false;
            }

            if (lstOptionPlanOwnership.Count == 0)
                return true;

            var response = await _client.ImportOptionPlanOwnershipAsync(_credentials, lstOptionPlanOwnership.ToArray());
            var ro = response.Body.ImportOptionPlanOwnershipResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Option Plan Ownership", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import option plan exercises
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadOptionPlanExercises(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<OptionPlanExerciseData> tmpOptionPlanExercises = capControlsRepository.GetOptionPlanExercises(companyId);

            // convert OptionPlanExerciseData to OptionPlanExercise from web service
            List<OptionPlanExercise> lstOptionPlanExercise = new List<OptionPlanExercise>();
            try
            {
                foreach (OptionPlanExerciseData tmp in tmpOptionPlanExercises)
                {
                    OptionPlanExercise opx = new OptionPlanExercise();
                    opx.ExternalOwnershipKey = tmp.ExternalOwnershipKey;
                    opx.ExternalExerciseKey = tmp.ExternalExerciseKey;
                    opx.SharesToExercise = tmp.SharesToExercise;
                    opx.ExerciseDate = tmp.ExerciseDate;
                    lstOptionPlanExercise.Add(opx);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Option Plan Exercises", e.Message);
                await EndSession();
                return false;
            }

            if (lstOptionPlanExercise.Count == 0)
                return true;

            var response = await _client.ImportOptionPlanExerciseAsync(_credentials, lstOptionPlanExercise.ToArray());
            var ro = response.Body.ImportOptionPlanExerciseResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Option Plan Exercises", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import warrant plan series
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadWarrantPlanSeries(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<WarrantPlanSeriesData> tmpWarrantSeries = capControlsRepository.GetWarrantSeries(companyId);

            // convert WarrantPlanSeriesData to WarrantSeries from web service
            List<WarrantSeries> lstWarrantSeries = new List<WarrantSeries>();
            try
            {
                foreach (WarrantPlanSeriesData tmp in tmpWarrantSeries)
                {
                    WarrantSeries wp = new WarrantSeries();
                    wp.ExternalSecuritySeriesKey = tmp.ExternalSecuritySeriesKey;
                    wp.SeriesName = tmp.SeriesName;
                    wp.ConvertsExternalSecuritySeriesKey = tmp.ConvertsExtSecuritySeriesKey;
                    wp.ExercisePrice = tmp.ExercisePrice;
                    wp.ExpiresInMonths = (short)tmp.ExpiresInMonths;
                    lstWarrantSeries.Add(wp);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Warrant Plan Series", e.Message);
                await EndSession();
                return false;
            }

            if (lstWarrantSeries.Count == 0)
                return true;

            var response = await _client.ImportWarrantSeriesAsync(_credentials, lstWarrantSeries.ToArray());
            var ro = response.Body.ImportWarrantSeriesResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Warrant Plan Series", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import warrant plan ownership
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadWarrantPlanOwnership(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<WarrantPlanOwnershipData> tmpWarrantOwnership = capControlsRepository.GetWarrantOwnership(companyId);

            // convert WarrantPlanOwnershipData to WarrantOwnership from web service
            List<WarrantOwnership> lstWarrantOwnership = new List<WarrantOwnership>();
            try
            {
                foreach (WarrantPlanOwnershipData tmp in tmpWarrantOwnership)
                {
                    WarrantOwnership wo = new WarrantOwnership();
                    wo.ExternalOwnershipKey = tmp.ExternalOwnershipKey;
                    wo.ExternalInvestorKey = tmp.ExternalInvestorKey;
                    wo.ExternalSecuritySeriesKey = tmp.ExternalSecuritySeriesKey;
                    wo.SharesIssued = tmp.SharesIssued;
                    wo.IssuedDate = tmp.IssuedDate ?? DateTime.MinValue;
                    wo.OwnershipID = tmp.OwnershipId;
                    wo.ExpirationDate = tmp.ExpirationDate ?? DateTime.MinValue;
                    if (tmp.CancelDate != null) wo.CancelDate = tmp.CancelDate;
                    wo.VestingStartDate = tmp.VestingStartDate;
                    if (tmp.ExpireDaysAfterTermination != null)
                        wo.ExpireDaysAfterTermination = tmp.ExpireDaysAfterTermination;
                    switch (tmp.Status)
                    {
                        case "A":
                            wo.Status = OwnershipStatus.Active;
                            break;
                        case "C":
                            wo.Status = OwnershipStatus.Cancelled;
                            break;
                    }
                    lstWarrantOwnership.Add(wo);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Warrant Ownership", e.Message);
                await EndSession();
                return false;
            }

            if (lstWarrantOwnership.Count == 0)
                return true;

            var response = await _client.ImportWarrantOwnershipAsync(_credentials, lstWarrantOwnership.ToArray());
            var ro = response.Body.ImportWarrantOwnershipResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Warrant Plan Ownership", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import warrant plan exercise
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadWarrantPlanExercise(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<WarrantPlanExerciseData> tmpWarrantExercise = capControlsRepository.GetWarrantExercise(companyId);

            // convert WarrantPlanExerciseData to WarrantExercise from web service
            List<WarrantExercise> lstWarrantExercise = new List<WarrantExercise>();
            try
            {
                foreach (WarrantPlanExerciseData tmp in tmpWarrantExercise)
                {
                    WarrantExercise we = new WarrantExercise();
                    we.ExternalOwnershipKey = tmp.ExternalOwnershipKey;
                    we.ExternalExerciseKey = tmp.ExternalExerciseKey;
                    we.SharesToExercise = tmp.SharesToExercise;
                    we.ExerciseDate = tmp.ExerciseDate;
                    lstWarrantExercise.Add(we);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Warrant Exericse", e.Message);
                await EndSession();
                return false;
            }

            if (lstWarrantExercise.Count == 0)
                return true;

            var response = await _client.ImportWarrantExerciseAsync(_credentials, lstWarrantExercise.ToArray());
            var ro = response.Body.ImportWarrantExerciseResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Warrant Plan Exercise", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Import vesting schedule
        /// </summary>
        /// <param name="capControlsRepository, companyId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<bool> LoadVestingSchedule(ICapControlsRepository capControlsRepository, int companyId)
        {
            List<VestingScheduleObjectData> tmpVestingSchedule = capControlsRepository.GetVestingScheduleObjects(companyId);

            // convert VestingScheduleObjectData to VestingScheduleObject from webservice
            List<VestingScheduleObject> lstVestingScheduleObject = new List<VestingScheduleObject>();
            try
            {
                foreach (VestingScheduleObjectData tmp in tmpVestingSchedule)
                {
                    VestingScheduleObject vs = new VestingScheduleObject();
                    vs.ExternalVestingScheduleKey = tmp.ExternalVestingScheduleKey;
                    vs.ScheduleName = tmp.ScheduleName;
                    vs.VestAsOfDate = tmp.VestAsOfDate;
                    vs.NumberOfSharesVested = tmp.NumberOfSharesVested;
                    lstVestingScheduleObject.Add(vs);
                }
            }
            catch (Exception e)
            {
                HandleOtherErrors("Import Vesting Schedule", e.Message);
                await EndSession();
                return false;
            }

            if (lstVestingScheduleObject.Count == 0)
                return true;

            var response = await _client.ImportVestingScheduleAsync(_credentials, lstVestingScheduleObject.ToArray());
            var ro = response.Body.ImportVestingScheduleResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Import Vesting Schedule", ro);
                await EndSession();
                return false;
            }
            return true;
        }

        #endregion load transfer data objects

        #region web service related
        /// <summary>
        /// getting the web service. this will set the web service client along with the credentials
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="clientCompanyId"></param>
        /// <returns></returns>
        [Trace]
        private InboundLogisticsSoapClient GetIblWebService(ICapControlsRepository capControlsRepository, string clientCompanyId)
        {
            if (_client == null)
            {
                var connectionString = GetWebServiceConnectionString(capControlsRepository);
                _client = new InboundLogisticsSoapClient("InboundLogisticsSoap", connectionString);
                _client.Endpoint.Binding.CloseTimeout = TimeSpan.FromMilliseconds(_timeout);
                _client.Endpoint.Binding.OpenTimeout = TimeSpan.FromMilliseconds(_timeout);
                _client.Endpoint.Binding.ReceiveTimeout = TimeSpan.FromMilliseconds(_timeout);
                _client.Endpoint.Binding.SendTimeout = TimeSpan.FromMilliseconds(_timeout);


                var userName = GetWebserviceUserName(capControlsRepository);
                var password = GetWebservicePassword(capControlsRepository);

                if (_credentials == null) _credentials = new IBLCredentials();
                _credentials.UserName = userName;
                _credentials.Password = password;
                _credentials.ClientKey = clientCompanyId;
            }
            return _client;
        }

        /// <summary>
        /// getting the web service connection string
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <returns></returns>
        [Trace]
        private string GetWebServiceConnectionString(ICapControlsRepository capControlsRepository)
        {
            return GetDeploymentContext(capControlsRepository, "SI_WebSvc_Address");
        }

        /// <summary>
        /// getting the user name from the app deployment table
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <returns></returns>
        [Trace]
        private string GetWebserviceUserName(ICapControlsRepository capControlsRepository)
        {
            return GetDeploymentContext(capControlsRepository, "SI_WebSvc_LoginID");
        }

        /// <summary>
        /// getting the password from app deployment table
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <returns></returns>
        [Trace]
        private string GetWebservicePassword(ICapControlsRepository capControlsRepository)
        {
            return GetDeploymentContext(capControlsRepository, "SI_WebSvc_Password");
        }

        /// <summary>
        /// getting the web service connection string
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <returns></returns>
        [Trace]
        private string GetWebServiceUserPortalAddressString(ICapControlsRepository capControlsRepository)
        {
            return GetDeploymentContext(capControlsRepository, "SI_UserPortal_Address");
        }


        /// <summary>
        /// getting the value from app deployment table. key is case sensitive
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="keyName"></param>
        /// <returns></returns>
        [Trace]
        private string GetDeploymentContext(ICapControlsRepository capControlsRepository, string keyName)
        {
            return capControlsRepository.GetDeploymentContext(keyName);
        }

        [Trace]
        private bool CheckClientConnectivity()
        {
            if (_client == null)
            {
                _errors.Add("Client is not connected to the webservice. Please connect to the webservice before using the client.");
                return false;
            }

            return true;
        }
        #endregion web service related



        #region transfer data

        /// <summary>
        /// start an import sesson with the web service
        /// </summary>
        /// <returns></returns>
        [Trace]
        private async Task<bool> StartSession()
        {
            var clientConnected = CheckClientConnectivity();
            if (!clientConnected) return false;

            var response = await _client.StartImportSessionAsync(_credentials);
            var ro = response.Body.StartImportSessionResult;

            if (ro.LSTReturnMessage.Length > 0 && ro.LSTReturnMessage[0].IsError &&
                ro.LSTReturnMessage[0].ObjectType == ObjectTypes.Session)
            {
                await KillSessions(ro.LSTReturnMessage[0].Message);
                response = await _client.StartImportSessionAsync(_credentials);
                ro = response.Body.StartImportSessionResult;
            }

            if (ro.ReturnID == null)
            {
                _errors.Add($"Session failed to authenticate: {ro.LSTReturnMessage[0].Message}");
                return false;
            }
            
            

            _credentials.SessionGUID = new Guid(ro.ReturnID);
            return true;

        }

        /// <summary>
        /// end session
        /// </summary>
        /// <returns></returns>
        [Trace]
        private async Task<bool> EndSession()
        {
            var clientConnected = CheckClientConnectivity();
            if (!clientConnected) return false;

            var response = await _client.EndImportSessionAsync(_credentials);
            var ro = response.Body.EndImportSessionResult;

            if (ro.LSTReturnMessage.Length > 0)
            {
                HandleErrors("Final End Session", ro);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Kill sessions
        /// </summary>
        /// <param name="message"></param>
        [Transaction]
        public async Task KillSessions(string message)
        {
            if (message.Length > 0)
            {
                _errors.Add(message);
            }

            await _client.KillActiveSessionsPerClientAsync(_credentials);
        }

        #endregion transfer data

        #region handle errors

        /// <summary>
        /// parse response body to get the error messages
        /// </summary>
        /// <param name="description"></param>
        /// <param name="ro"></param>
        [Trace]
        private void HandleErrors(string description, ReturnObject ro)
        {
            foreach (var returnMessage in ro.LSTReturnMessage)
            {
                if(returnMessage.IsError) HandleOtherErrors(description, returnMessage.Message);
            }
        }

        /// <summary>
        /// add the error message to error object
        /// </summary>
        /// <param name="description"></param>
        /// <param name="errorMessage"></param>
        [Trace]
        private void HandleOtherErrors(string description, string errorMessage)
        {
            _errors.Add($"{description} --> {errorMessage}");
            Log.Error($"{description} --> {errorMessage}");
        }

        #endregion handle errors
    }
}
