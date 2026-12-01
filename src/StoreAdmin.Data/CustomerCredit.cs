using System;
using System.Data;
using System.Data.SqlClient;

namespace StoreAdmin.Data
{
    public class CreditPosition
    {
        public string CustomerNo { get; set; }
        public string Name { get; set; }
        public decimal CreditLimit { get; set; }
        public bool CreditHold { get; set; }
        public decimal OpenBalance { get; set; }
        public decimal AvailableCredit { get; set; }
    }

    /// <summary>
    /// The ERP's own answer to "can this customer buy on account": the
    /// usp_GetCustomerCredit procedure in erp-db. Plain ADO.NET, as it was
    /// written in 2015.
    /// </summary>
    public class CustomerCredit
    {
        private readonly string _erpConnectionString;

        public CustomerCredit(string erpConnectionString)
        {
            _erpConnectionString = erpConnectionString;
        }

        public CreditPosition Get(string customerNo)
        {
            using (var connection = new SqlConnection(_erpConnectionString))
            using (var command = new SqlCommand("erp.usp_GetCustomerCredit", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@CustomerNo", SqlDbType.VarChar, 20).Value = customerNo;
                connection.Open();
                try
                {
                    using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }
                        return new CreditPosition
                        {
                            CustomerNo = reader.GetString(reader.GetOrdinal("CustomerNo")),
                            Name = reader.GetString(reader.GetOrdinal("Name")),
                            CreditLimit = reader.GetDecimal(reader.GetOrdinal("CreditLimit")),
                            CreditHold = reader.GetBoolean(reader.GetOrdinal("CreditHold")),
                            OpenBalance = reader.GetDecimal(reader.GetOrdinal("OpenBalance")),
                            AvailableCredit = reader.GetDecimal(reader.GetOrdinal("AvailableCredit")),
                        };
                    }
                }
                catch (SqlException e) when (e.Number == 50404)
                {
                    // THROW 50404 from the procedure: no such customer.
                    return null;
                }
            }
        }
    }
}
