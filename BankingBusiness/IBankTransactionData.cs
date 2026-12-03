
using System;
using System.Data;

namespace BankingBusiness
{
    public interface IBankTransactionData
    {
        bool GetTransactionInfoByID(
            int transactionID,
            ref int transactionTypeID,
            ref decimal amount,
            ref decimal balanceAfter,
            ref DateTime transactionDate,
            ref string description,
            ref string fromAccount,
            ref string toAccount,
            ref int userID);

        DataTable GetAllBankTransaction();

        int AddNewTransaction(
            int transactionTypeID,
            decimal amount,
            decimal balanceAfter,
            DateTime transactionDate,
            string description,
            string fromAccount,
            string toAccount,
            int userID);

        DataTable GetTransactionsByUserID(int userID);

        DataTable GetTransactionsByAccount(string accountNumber);
    }
}
