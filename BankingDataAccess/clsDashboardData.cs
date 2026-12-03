
using Banking_DataAccess;
using System;
using System.Data;
using System.Data.SqlClient;

public static class clsDashboardData
{

    private static readonly string ConnectionString =
        clsDataAccessSettings.ConnectionString;

    private static int GetCount(string query)
    {
        using (SqlConnection connection =
               new SqlConnection(ConnectionString))
        using (SqlCommand command =
               new SqlCommand(query, connection))
        {
            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public static int GetTotalUsers()
    {
        return GetCount("SELECT COUNT(*) FROM Users");
    }

    public static int GetTotalClients()
    {
        return GetCount("SELECT COUNT(*) FROM Customer");
    }

    public static int GetTotalTransactions()
    {
        return GetCount("SELECT COUNT(*) FROM BankTransaction");
    }

    public static decimal GetTotalBalance()
    {
        const string query = @"
            SELECT COALESCE(SUM(AccountBalance), 0)
            FROM Customer;";

        using (SqlConnection connection =
               new SqlConnection(ConnectionString))
        using (SqlCommand command =
               new SqlCommand(query, connection))
        {
            connection.Open();
            return Convert.ToDecimal(command.ExecuteScalar());
        }
    }

    public static DataTable GetRecentTransactions()
    {
        const string query = @"
            SELECT TOP 18
                COALESCE(c.FirstName + ' ' + c.LastName,
                         'Unknown Client') AS Client,
                tt.TypeName AS [Transaction],
                bt.Amount,
                bt.TransactionDate AS [Date]
            FROM BankTransaction bt
            INNER JOIN TransactionType tt
                ON tt.TransactionTypeID = bt.TransactionTypeID
            LEFT JOIN Customer c
                ON c.AccountNumber = bt.FromAccount
                OR c.AccountNumber = bt.ToAccount
            ORDER BY bt.TransactionDate DESC,
                     bt.TransactionID DESC;";

        DataTable table = new DataTable();

        using (SqlConnection connection =
               new SqlConnection(ConnectionString))
        using (SqlCommand command =
               new SqlCommand(query, connection))
        using (SqlDataAdapter adapter =
               new SqlDataAdapter(command))
        {
            adapter.Fill(table);
        }

        return table;
    }

    public static DataTable GetTransactionSummary()
    {
        const string query = @"
            SELECT
                tt.TypeName,
                COUNT(*) AS TransactionCount
            FROM BankTransaction bt
            INNER JOIN TransactionType tt
                ON tt.TransactionTypeID = bt.TransactionTypeID
            GROUP BY tt.TypeName;";

        DataTable table = new DataTable();

        using (SqlConnection connection =
               new SqlConnection(ConnectionString))
        using (SqlCommand command =
               new SqlCommand(query, connection))
        using (SqlDataAdapter adapter =
               new SqlDataAdapter(command))
        {
            adapter.Fill(table);
        }

        return table;
    }
}
