
using System.Data;

namespace BankingBusiness
{
    public class DashboardDataAdapter : IDashboardData
    {
        public int GetTotalUsers()
        {
            return clsDashboardData.GetTotalUsers();
        }

        public int GetTotalClients()
        {
            return clsDashboardData.GetTotalClients();
        }

        public int GetTotalTransactions()
        {
            return clsDashboardData.GetTotalTransactions();
        }

        public decimal GetTotalBalance()
        {
            return clsDashboardData.GetTotalBalance();
        }

        public DataTable GetRecentTransactions()
        {
            return clsDashboardData.GetRecentTransactions();
        }

        public DataTable GetTransactionSummary()
        {
            return clsDashboardData.GetTransactionSummary();
        }
    }
}
