using EM.BusinessLogic.Interfaces.Persistence;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class GrantNumberRepository : SessionInfoRepository, IGrantNumberRepository
    {

        #region Constructor
        public GrantNumberRepository(IOracleContext context) : base(context) { }
        #endregion

        #region Public Methods
        public string GetNextGrantNumber(int planId, int userId, int companyId, string awardCode)
        {
            if (IsCompanyLevelGrantNumber(companyId))
                return GetCompanyLevelGrantNumber(userId, companyId, planId);
            return GetPlanLevelGrantNumber(planId, userId, companyId, awardCode);
        }
        #endregion

        #region Private Methods

        private bool IsCompanyLevelGrantNumber(int companyId)
        {
            return context.BS__EMS_COMPANIES.Any(company => company.COMPANYID == companyId && company.COMPLEVELGRANTNUMGENFLAG == "Y");
        }

        private string GetPlanLevelGrantNumber(int planId, int userId, int companyId, string awardCode)
        {
            var p1 = new OracleParameter("InStockOptionPlanID", planId);
            var p2 = new OracleParameter("InOptionTypeCode", awardCode);
            var p3 = new OracleParameter("InUserID", userId);
            var p4 = new OracleParameter("OutNextNumber", OracleDbType.Varchar2, ParameterDirection.Output);
            p4.Size = 38;

            var parameters = new object[] { p1, p2, p3, p4 };

            context.Database.ExecuteSqlCommand(
                "BEGIN " +
                "   SP_EMS_GET_NEXT_GRANTNUMBER(" +
                    "InStockOptionPlanID => :InStockOptionPlanID," +
                    "InOptionTypeCode => :InOptionTypeCode," +
                    "InUserID => :InUserID," +
                    "OutNextNumber => :OutNextNumber);" +
                 "END;",
                parameters);

            return p4.Value?.ToString() ?? "";
        }

        private string GetCompanyLevelGrantNumber(int userId, int companyId, int planId)
        {
            var p1 = new OracleParameter("InStockOptionPlanID", planId);
            var p2 = new OracleParameter("InCompanyId", companyId);
            var p3 = new OracleParameter("InUserId", userId);
            var p4 = new OracleParameter("OutNextNumber", OracleDbType.Varchar2, ParameterDirection.Output);
            p4.Size = 38;

            var parameters = new object[] { p1, p2, p3, p4 };

            context.Database.ExecuteSqlCommand(
                "BEGIN " +
                    "SP_EMS_GET_COMPANY_NEXT_GRANTNUMBER(" +
                    "InStockOptionPlanID => :InStockOptionPlanID, " +
                    "InCompanyId => :InCompanyId," +
                    "InUserId => :InUserId," +
                    "OutNextNumber => :OutNextNumber);" +   
                "END;",
                parameters);

            return p4.Value?.ToString() ?? "";
        }
        #endregion
    }
}
