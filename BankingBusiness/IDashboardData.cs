
using System.Data;

namespace BankingBusiness
{
    public interface IDashboardData
    {
        int GetTotalUsers();

        int GetTotalClients();

        int GetTotalTransactions();

        decimal GetTotalBalance();

        DataTable GetRecentTransactions();

        DataTable GetTransactionSummary();
    }
}
