using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Components.Configuration;
using System;
using System.Configuration;

namespace EM.Tests.UI.TestBase
{
    public class BaseSetup : IDisposable
    {
        public int CompanyId { get; }
        private Lazy<WebApiClient> lazyApiClient;
        private Lazy<DbSetup> lazyDbSetup;
        private Lazy<TemporaryEntities> lazyTemporaryEntities;

        public WebApiClient ApiClient => lazyApiClient.Value;

        public BaseTest Db => lazyDbSetup.Value;

        public TemporaryEntities TemporaryEntities => lazyTemporaryEntities.Value;

        protected BaseSetup(int companyId) : base()
        {
            CompanyId = companyId;
            lazyApiClient = new Lazy<WebApiClient>(() => WebApiClient.Login(EnvironmentManager.Instance.TestingEnvironment.Users[TestingEnvironmentUserId.MultipleRolesRW].Name, EnvironmentManager.Instance.TestingEnvironment.Users[TestingEnvironmentUserId.MultipleRolesRW].Password, EnvironmentManager.Instance.RoleId, companyId));
            lazyDbSetup = new Lazy<DbSetup>(DbSetup.Instance);
            lazyTemporaryEntities = new Lazy<TemporaryEntities>(() => new TemporaryEntities(ApiClient));
        }

        public BaseSetup() : this(EnvironmentManager.Instance.CompanyId)
        {
        }

        public virtual void Dispose()
        {
            if (lazyTemporaryEntities.IsValueCreated)
                lazyTemporaryEntities.Value.Dispose();
            if (lazyDbSetup.IsValueCreated)
                lazyDbSetup.Value.Dispose();
            if (lazyApiClient.IsValueCreated)
                lazyApiClient.Value.Dispose();
        }

        private class DbSetup : BaseTest
        {
            private DbSetup()
            {
            }

            public static DbSetup Instance()
            {
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                config.ConnectionStrings.ConnectionStrings["OracleContext"].ConnectionString = EnvironmentManager.Instance.TestingEnvironment.ConnectionString;
                config.AppSettings.Settings["DefaultSchema"].Value = EnvironmentManager.Instance.TestingEnvironment.DefaultSchema;
                config.Save();
                ConfigurationManager.RefreshSection("appSettings");
                ConfigurationManager.RefreshSection("connectionStrings");
                return new DbSetup();
            }
        }
    }
}
