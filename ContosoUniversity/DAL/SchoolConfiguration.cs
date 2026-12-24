using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace ContosoUniversity.DAL
{
    public class SchoolConfiguration : DbConfiguration
    {
        public SchoolConfiguration()
        {
            // Formerly the <entityFramework> section of Web.config.
            SetDefaultConnectionFactory(new LocalDbConnectionFactory("mssqllocaldb"));
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetExecutionStrategy("System.Data.SqlClient", () => new SqlAzureExecutionStrategy());

            // Formerly registered with DbInterception.Add in Global.asax Application_Start.
            AddInterceptor(new SchoolInterceptorTransientErrors());
            AddInterceptor(new SchoolInterceptorLogging());
        }
    }
}
