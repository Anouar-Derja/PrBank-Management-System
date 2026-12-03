
using System.Data;

public static class clsDashboard
{
    public static int GetTotalUsers()
        => clsDashboardData.GetTotalUsers();

    public static int GetTotalClients()
        => clsDashboardData.GetTotalClients();

    public static int GetTotalTransactions()
        => clsDashboardData.GetTotalTransactions();

    public static decimal GetTotalBalance()
        => clsDashboardData.GetTotalBalance();

    public static DataTable GetRecentTransactions()
        => clsDashboardData.GetRecentTransactions();

    public static DataTable GetTransactionSummary()
        => clsDashboardData.GetTransactionSummary();
}
