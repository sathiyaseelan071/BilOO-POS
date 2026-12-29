using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BilOO_POS
{
    internal static class Global
    {
        internal static MdiBilOOPOS? mdiBilOOPOS;
        internal static string applicationName = "BilOO-POS";
        internal static int currentUserId = 1;
        internal static string currentUserName = "Admin";
        internal static int currentBillCounterId = 0;
        internal static string currentBillCounterName = string.Empty;
        internal static int[] defectiveCategories = { 1, 2, 3 }; // Vegetables, Fruits, Banana
        internal static readonly string CompanyID = GetConfiguredCompanyID();
        internal static readonly bool IsHeadOffice =
            string.Equals(ConfigurationManager.AppSettings["IsHeadOffice"]?.Trim(), "YES", StringComparison.OrdinalIgnoreCase);
        internal static readonly string sqlLocalConnectionString =
            ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
        internal static readonly string sqlHeadOfficeConnectionString =
            ConfigurationManager.ConnectionStrings["SqlHeadOfficeConnectionAzure"].ConnectionString;
        internal static string sqlConnectionString =
            IsHeadOffice ? sqlHeadOfficeConnectionString : sqlLocalConnectionString;
        internal static readonly string sqlMasterConnectionString =
            ConfigurationManager.ConnectionStrings["SqlMasterConnection"].ConnectionString;
        internal static string sqlDatabaseName =>
            new SqlConnectionStringBuilder(sqlConnectionString).InitialCatalog;

        private static string GetConfiguredCompanyID()
        {
            string companyID = ConfigurationManager.AppSettings["CompanyID"]?.Trim().ToUpperInvariant() ?? "HEAD";
            if (companyID.Length != 4)
            {
                throw new ConfigurationErrorsException(
                    "CompanyID must contain exactly four letters, for example HEAD, NATJ or MUNI.");
            }

            return companyID;
        }

        internal static void EnsureHeadOfficeAccess()
        {
            if (!IsHeadOffice)
            {
                throw new UnauthorizedAccessException("This option is available only at the head office.");
            }
        }
    }

    public static class CommonUtils
    {
        public static bool MatchesBarcode(this DataRow row, string barcode)
        {
            if (row == null || string.IsNullOrWhiteSpace(barcode))
            {
                return false;
            }

            string[] columns = { "BarCode", "BarCode2", "BarCode3", "BarCode4", "BarCode5" };
            return columns.Where(row.Table.Columns.Contains)
                .Select(column => row[column]?.ToString() ?? string.Empty)
                .Any(value => value.Contains(barcode, StringComparison.OrdinalIgnoreCase));
        }

        public static bool IsDataTableValid(this DataTable dataTable)
        {
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static decimal GetTotalAmountFromStrings(params string[] amounts)
        {
            decimal total = 0;
            foreach (string amount in amounts)
            {
                total += string.IsNullOrEmpty(amount.Trim()) ? 0 : Convert.ToDecimal(amount.Trim());
            }
            return total;
        }

    }
}
