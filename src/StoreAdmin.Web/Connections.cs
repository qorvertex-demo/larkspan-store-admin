using System.Configuration;
using System.Data;
using Npgsql;
using StoreAdmin.Data;

namespace StoreAdmin.Web
{
    /// <summary>Both databases, from Web.config's connectionStrings.</summary>
    public static class Connections
    {
        public static CommerceOrders CommerceOrders()
        {
            var cs = ConfigurationManager.ConnectionStrings["CommerceReadOnly"].ConnectionString;
            return new CommerceOrders(() => (IDbConnection)new NpgsqlConnection(cs));
        }

        public static CustomerCredit CustomerCredit()
        {
            return new CustomerCredit(ConfigurationManager.ConnectionStrings["Erp"].ConnectionString);
        }
    }
}
