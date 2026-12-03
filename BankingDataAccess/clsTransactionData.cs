using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Banking_DataAccess
{
    public class clsTransactionData
    {
       
        public static bool TransferFunds(string fromAccount, string toAccount, decimal amount, string description, int userID, int transferOutTypeID,
         int transferInTypeID)
        {
            //  Validate input
            if (string.IsNullOrWhiteSpace(fromAccount) || string.IsNullOrWhiteSpace(toAccount) ||string.Equals(fromAccount, toAccount, StringComparison.OrdinalIgnoreCase) ||
            amount <= 0 || amount != decimal.Round(amount, 2) || userID <= 0 ||   transferOutTypeID <= 0 ||   transferInTypeID <= 0 ||transferOutTypeID == transferInTypeID)
            {
                return false;
            }

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    //  Validate both accounts exist using the Customer table
                    if (!CustomerExists(connection, transaction, fromAccount) ||
                        !CustomerExists(connection, transaction, toAccount))
                    {
                        return RollbackTransaction(transaction);
                    }

                    // Debit the sender's account
                    const string debitQuery = @"
                        UPDATE Customer
                        SET AccountBalance = AccountBalance - @Amount
                        OUTPUT INSERTED.AccountBalance
                        WHERE AccountNumber = @FromAccount
                        AND AccountBalance >= @Amount;";

                    decimal senderBalanceAfter;

                    using (SqlCommand command = new SqlCommand(debitQuery, connection, transaction))
                    {
                        SqlParameter amountParameter =
                            command.Parameters.Add("@Amount", SqlDbType.Decimal);

                        amountParameter.Precision = 18;
                        amountParameter.Scale = 2;
                        amountParameter.Value = amount;

                        command.Parameters.Add("@FromAccount", SqlDbType.VarChar, 50)
                                          .Value = fromAccount;

                        object result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                            return RollbackTransaction(transaction);

                        senderBalanceAfter = Convert.ToDecimal(result);
                    }

                    //  Credit the recipient's account
                    const string creditQuery = @"
                       UPDATE Customer
                       SET AccountBalance = AccountBalance + @Amount
                       OUTPUT INSERTED.AccountBalance
                       WHERE AccountNumber = @ToAccount;";

                    decimal recipientBalanceAfter;


                    using (SqlCommand command =
                        new SqlCommand(creditQuery, connection, transaction))
                    {
                        SqlParameter amountParameter =
                            command.Parameters.Add("@Amount", SqlDbType.Decimal);

                        amountParameter.Precision = 18;
                        amountParameter.Scale = 2;
                        amountParameter.Value = amount;

                        command.Parameters.Add("@ToAccount", SqlDbType.VarChar, 50)
                                          .Value = toAccount;

                        object result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                            return RollbackTransaction(transaction);

                        recipientBalanceAfter = Convert.ToDecimal(result);
                    }


                    // Record sender's transaction (Transfer Out)
                    RecordTransaction(
                        connection,
                        transaction,
                        fromAccount,
                        toAccount,
                        -amount,
                        senderBalanceAfter,
                        description,
                        userID,
                         transferOutTypeID);

                    // Record recipient's transaction (Transfer In)
                    RecordTransaction(
                        connection,
                        transaction,
                        toAccount,
                        fromAccount,
                        amount,
                        recipientBalanceAfter,
                        "Transfer from " + fromAccount,
                        userID,
                        transferInTypeID);

                    transaction.Commit();
                    return true;

                }
                catch
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                        // Rollback may fail if the connection is broken.
                    }

                    throw; // Re-throw the original exception.
                }
            }

            
        }

        // Helper method to check if customer exists
        private static bool CustomerExists(SqlConnection connection, SqlTransaction transaction, string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return false;
            const string query = @"
        SELECT CASE
            WHEN EXISTS (
                SELECT 1
                FROM Customer
                WHERE AccountNumber = @AccountNumber
            )
            THEN 1
            ELSE 0
        END;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@AccountNumber", SqlDbType.VarChar, 50)
                                  .Value = accountNumber;

                return Convert.ToBoolean(command.ExecuteScalar());
            }
        }

        private static void RecordTransaction(SqlConnection connection,  SqlTransaction transaction,  string fromAccount, string toAccount,
                                                  decimal amount,decimal balanceAfter,string description, int userID,int transactionTypeID)
        {
            const string query = @"
                   INSERT INTO BankTransaction
               (
               TransactionTypeID,
                 Amount,
                BalanceAfter,
                Description,
                 FromAccount,
                 ToAccount,
                  TransactionDate,
                  UserID
                )
              VALUES
             (
                 @TransactionTypeId,
                 @Amount,
                 @BalanceAfter,
                @Description,
                @FromAccount,
                @ToAccount,
                 GETDATE(),
                @UserId
               );";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@TransactionTypeId", SqlDbType.Int)
                                  .Value = transactionTypeID;

                SqlParameter amountParameter =
                    command.Parameters.Add("@Amount", SqlDbType.Decimal);

                amountParameter.Precision = 18;
                amountParameter.Scale = 2;
                amountParameter.Value = Math.Abs(amount);

                SqlParameter balanceParameter =
                    command.Parameters.Add("@BalanceAfter", SqlDbType.Decimal);

                balanceParameter.Precision = 18;
                balanceParameter.Scale = 2;
                balanceParameter.Value = balanceAfter;

                command.Parameters.Add("@Description", SqlDbType.VarChar, 255)
                                  .Value = (object)description ?? DBNull.Value;

                command.Parameters.Add("@FromAccount", SqlDbType.VarChar, 50)
                                  .Value = (object)fromAccount ?? DBNull.Value;

                command.Parameters.Add("@ToAccount", SqlDbType.VarChar, 50)
                                  .Value = (object)toAccount ?? DBNull.Value;

                command.Parameters.Add("@UserId", SqlDbType.Int)
                                  .Value = userID;

                command.ExecuteNonQuery();
            }
        }

        public static DataRow GetTransactionByID(int transactionID)
        {
            const string query = @"
            SELECT
            bt.TransactionID,
            bt.TransactionTypeID,
            tt.TypeName,
            bt.Amount,
            bt.BalanceAfter,
            bt.Description,
            bt.FromAccount,
            bt.ToAccount,
            bt.TransactionDate,
            bt.UserID
            FROM BankTransaction AS bt
            INNER JOIN TransactionType AS tt
            ON bt.TransactionTypeID = tt.TransactionTypeID
            WHERE bt.TransactionID = @TransactionID;";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@TransactionID", SqlDbType.Int)
                                  .Value = transactionID;

                DataTable dt = new DataTable();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    dt.Load(reader);
                }

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }



        public static bool GetTransactionTypeInfoByID(
            int transactionTypeID,
            ref string typeName,
            ref string description)
        {
              const string query = @"
              SELECT TypeName, Description
              FROM TransactionType
               WHERE TransactionTypeID = @TransactionTypeID;";

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@TransactionTypeID", SqlDbType.Int)
                                  .Value = transactionTypeID;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    typeName = reader["TypeName"] == DBNull.Value
                        ? string.Empty
                        : reader["TypeName"].ToString();

                    description = reader["Description"] == DBNull.Value
                        ? string.Empty
                        : reader["Description"].ToString();

                    return true;
                }
            }
        }



        public static DataTable GetAllTransactionTypes()
        {
            const string query = @"
                     SELECT
                    TransactionTypeID,
                     TypeName,
                      Description
                      FROM TransactionType
                      ORDER BY TypeName;";

            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }



        public static int AddNewTransactionType(string typeName, string description)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return -1;

            const string query = @"
               INSERT INTO TransactionType (TypeName, Description)
               VALUES (@TypeName, @Description);
   
               SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@TypeName", SqlDbType.VarChar, 100)
                                  .Value = typeName;

                command.Parameters.Add("@Description", SqlDbType.VarChar, 255)
                                  .Value = (object)description ?? DBNull.Value;

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    return Convert.ToInt32(result);

                return -1;
            }
        }



        public static DataTable GetAllBankTransactions()
            {
                DataTable dt = new DataTable();

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"SELECT bt.TransactionID, bt.TransactionTypeID, tt.TypeName, 
                 bt.Amount, bt.BalanceAfter, bt.TransactionDate, 
                 bt.Description, bt.FromAccount, bt.ToAccount, bt.UserID
                 FROM BankTransaction bt
                 INNER JOIN TransactionType tt ON bt.TransactionTypeID = tt.TransactionTypeID
                 ORDER BY bt.TransactionDate DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                       
                            connection.Open();
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                dt.Load(reader);
                            }
                      
                    }
                }

                return dt;
            }

        public static bool ProcessWithdrawal(
            string accountNumber,
            decimal amount,
            string description,
            int userID)
        {
            // 1. Validate input
            if (string.IsNullOrWhiteSpace(accountNumber) || amount <= 0)
                return false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 2. Verify that the customer exists
                        if (!CustomerExists(connection, transaction, accountNumber))
                            return RollbackTransaction(transaction);

                        // 3. Withdraw money only if sufficient funds exist
                        const string updateQuery = @"
                       UPDATE Customer
                       SET AccountBalance = AccountBalance - @Amount
                       OUTPUT INSERTED.AccountBalance
                       WHERE AccountNumber = @AccountNumber
                       AND AccountBalance >= @Amount;";
 
                        decimal newBalance;

                        using (SqlCommand command =
                            new SqlCommand(updateQuery, connection, transaction))
                        {
                            SqlParameter amountParameter =
                                command.Parameters.Add("@Amount", SqlDbType.Decimal);

                            amountParameter.Precision = 18;
                            amountParameter.Scale = 2;
                            amountParameter.Value = amount;

                            command.Parameters.Add("@AccountNumber", SqlDbType.VarChar, 50)
                                              .Value = accountNumber;

                            object result = command.ExecuteScalar();

                            // No row returned: insufficient funds or account unavailable
                            if (result == null || result == DBNull.Value)
                                return RollbackTransaction(transaction);

                            newBalance = Convert.ToDecimal(result);
                        }

                        // 4. Record the withdrawal
                        RecordTransaction(
                            connection,
                            transaction,
                            fromAccount: accountNumber,
                            toAccount: null,
                            amount: -amount,
                            balanceAfter: newBalance,
                            description: description,
                            userID: userID,
                            transactionTypeID: 2);

                        // 5. Commit transaction
                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Rollback may fail if the connection is broken
                        }

                        return false;
                    }
                }
            }
        }

        private static bool RollbackTransaction(SqlTransaction transaction)
        {
            transaction.Rollback();
            return false;
        }
        public static bool ProcessDeposit(string accountNumber, decimal amount, string description, int userID)
        { 
            //  Validate input
            if (string.IsNullOrWhiteSpace(accountNumber) || amount <= 0)
                return false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                connection.Open();


                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Validate account exists
                    if (!CustomerExists(connection, transaction, accountNumber))
                    {
                        return RollbackTransaction(transaction);
                    }

                    // 2. Increase the account balance and retrieve the new balance
                    const string updateQuery = @"
                         UPDATE Customer
                    SET AccountBalance = AccountBalance + @Amount
                    OUTPUT INSERTED.AccountBalance
                    WHERE AccountNumber = @AccountNumber;";

                    decimal newBalance;

                    using (SqlCommand command = new SqlCommand(updateQuery, connection, transaction))
                    {
                        SqlParameter amountParameter =
                            command.Parameters.Add("@Amount", SqlDbType.Decimal);

                        amountParameter.Precision = 18;
                        amountParameter.Scale = 2;
                        amountParameter.Value = amount;

                        command.Parameters.Add("@AccountNumber", SqlDbType.VarChar, 50)
                                          .Value = accountNumber;

                        object result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                            return RollbackTransaction(transaction);

                        newBalance = Convert.ToDecimal(result);
                    }

                    // 4. Record the deposit
                    RecordTransaction(
                        connection,
                        transaction,
                        fromAccount: null,
                        toAccount: accountNumber,
                        amount: amount,
                        balanceAfter: newBalance,
                        description: description,
                        userID: userID,
                        transactionTypeID: 1);

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }

        }
        
    }
}
