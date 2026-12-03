using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Principal;

namespace Banking_DataAccess
{
    public class clsBankTransactionData
    {

        public static bool GetTransactionInfoByID(
            int transactionID,
            ref int transactionTypeID,
            ref decimal amount,
            ref decimal balanceAfter,
            ref DateTime transactionDate,
            ref string description,
            ref string fromAccount,
            ref string toAccount,
            ref int userID)
        {
            const string query = @"
        SELECT
            TransactionTypeID,
            Amount,
            BalanceAfter,
            TransactionDate,
            Description,
            FromAccount,
            ToAccount,
            UserID
        FROM BankTransaction
        WHERE TransactionID = @TransactionID";

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@TransactionID", SqlDbType.Int).Value = transactionID;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    transactionTypeID = reader.GetInt32(
                        reader.GetOrdinal("TransactionTypeID"));

                    amount = reader.GetDecimal(
                        reader.GetOrdinal("Amount"));

                    balanceAfter = reader.GetDecimal(
                        reader.GetOrdinal("BalanceAfter"));

                    transactionDate = reader.GetDateTime(
                        reader.GetOrdinal("TransactionDate"));

                    int descriptionIndex = reader.GetOrdinal("Description");
                    description = reader.IsDBNull(descriptionIndex)
                        ? null
                        : reader.GetString(descriptionIndex);

                    int fromAccountIndex = reader.GetOrdinal("FromAccount");
                    fromAccount = reader.IsDBNull(fromAccountIndex)
                        ? null
                        : reader.GetString(fromAccountIndex);

                    int toAccountIndex = reader.GetOrdinal("ToAccount");
                    toAccount = reader.IsDBNull(toAccountIndex)
                        ? null
                        : reader.GetString(toAccountIndex);

                    userID = reader.GetInt32(
                        reader.GetOrdinal("UserID"));

                    return true;
                }
            }
        }


        public static DataTable GetAllBankTransaction()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT
                bt.TransactionID,
                tt.TypeName,
                bt.Amount,
                bt.BalanceAfter,
                bt.TransactionDate,
                bt.Description,
                bt.FromAccount,
                bt.ToAccount,
                bt.UserID
            FROM BankTransaction bt
            INNER JOIN TransactionType tt
                ON bt.TransactionTypeID = tt.TransactionTypeID
            ORDER BY bt.TransactionDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }

            return dataTable;
        }


        public static int AddNewTransaction(
            int transactionTypeID,
            decimal amount,
            decimal balanceAfter,
            DateTime transactionDate,
            string description,
            string fromAccount,
            string toAccount,
            int userID)
        {
            int transactionID = -1;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            INSERT INTO BankTransaction
            (
                TransactionTypeID,
                Amount,
                BalanceAfter,
                TransactionDate,
                Description,
                FromAccount,
                ToAccount,
                UserID
            )
            VALUES
            (
                @TransactionTypeID,
                @Amount,
                @BalanceAfter,
                @TransactionDate,
                @Description,
                @FromAccount,
                @ToAccount,
                @UserID
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@TransactionTypeID", SqlDbType.Int)
                        .Value = transactionTypeID;

                    SqlParameter amountParameter =
                        command.Parameters.Add("@Amount", SqlDbType.Decimal);
                    amountParameter.Precision = 18;
                    amountParameter.Scale = 2;
                    amountParameter.Value = amount;

                    SqlParameter balanceParameter =
                        command.Parameters.Add("@BalanceAfter", SqlDbType.Decimal);
                    balanceParameter.Precision = 18;
                    balanceParameter.Scale = 2;
                    balanceParameter.Value = balanceAfter;

                    command.Parameters.Add("@TransactionDate", SqlDbType.DateTime)
                        .Value = transactionDate;

                    command.Parameters.Add("@Description", SqlDbType.VarChar, 50)
                        .Value = (object)description ?? DBNull.Value;

                    command.Parameters.Add("@FromAccount", SqlDbType.VarChar, 50)
                        .Value = (object)fromAccount ?? DBNull.Value;

                    command.Parameters.Add("@ToAccount", SqlDbType.VarChar, 50)
                        .Value = (object)toAccount ?? DBNull.Value;

                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        transactionID = Convert.ToInt32(result);
                    }
                }
            }

            return transactionID;
        }


        public static DataTable GetTransactionsByUserID(int userID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT
                TransactionID,
                TransactionTypeID,
                Amount,
                BalanceAfter,
                TransactionDate,
                Description,
                FromAccount,
                ToAccount,
                UserID
            FROM BankTransaction
            WHERE UserID = @UserID
            ORDER BY TransactionDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }

            return dataTable;
        }



        public static DataTable GetTransactionsByAccount(string accountNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT
                TransactionID,
                TransactionTypeID,
                Amount,
                BalanceAfter,
                TransactionDate,
                Description,
                FromAccount,
                ToAccount,
                UserID
            FROM BankTransaction
            WHERE FromAccount = @AccountNumber
               OR ToAccount = @AccountNumber
            ORDER BY TransactionDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@AccountNumber", SqlDbType.VarChar, 50)
                        .Value = accountNumber;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }

            return dataTable;
        }

    }
}