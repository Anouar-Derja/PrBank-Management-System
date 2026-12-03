
using System;
using System.Data;

namespace BankingBusiness
{
    public class clsDashboard
    {
        private readonly IDashboardData _dashboardData;

        public clsDashboard()
            : this(new DashboardDataAdapter())
        {
        }

        public clsDashboard(IDashboardData dashboardData)
        {
            _dashboardData = dashboardData
                ?? throw new ArgumentNullException(nameof(dashboardData));
        }

        public int GetTotalUsers()
        {
            return _dashboardData.GetTotalUsers();
        }

        public int GetTotalClients()
        {
            return _dashboardData.GetTotalClients();
        }

        public int GetTotalTransactions()
        {
            return _dashboardData.GetTotalTransactions();
        }

        public decimal GetTotalBalance()
        {
            return _dashboardData.GetTotalBalance();
        }

        public DataTable GetRecentTransactions()
        {
            return _dashboardData.GetRecentTransactions();
        }

        public DataTable GetTransactionSummary()
        {
            return _dashboardData.GetTransactionSummary();
        }
    }
}
