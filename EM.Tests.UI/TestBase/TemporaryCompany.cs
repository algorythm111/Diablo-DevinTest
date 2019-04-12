using EM.BusinessLogic.Companies;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.TestBase
{
    public class TemporaryCompany : IDisposable
    {
        private readonly WebApiClient apiClient;

        public int CompanyId { get; }
        public string CompanyName { get; }

        public TemporaryCompany(string userName, string password, int roleId, int existingCompanyId, Company company)
        {
            apiClient = WebApiClient.Login(userName, password, roleId, existingCompanyId);
            CompanyId = apiClient.CreateCompany(company).CheckSuccess().CreatedIds.Single();
            CompanyName = company.CompanyName;
        }

        public TemporaryCompany(Company company) :
            this(EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, (int)LoginRole.StockOptionAdmin, EnvironmentManager.Instance.CompanyId, company)
        {
        }

        public void Dispose()
        {
            if (CompanyId != 0)
                apiClient.DeleteCompany(CompanyId).CheckSuccess();
        }
    }
}
