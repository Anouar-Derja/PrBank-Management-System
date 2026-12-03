
using Banking_DataAccess;
using System;
using System.Data;

namespace BankingBusiness
{
    public class BankTransactionDataAdapter : IBankTransactionData
    {
        public bool GetTransactionInfoByID(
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
            return clsBankTransactionData.GetTransactionInfoByID(
                transactionID,
                ref transactionTypeID,
                ref amount,
                ref balanceAfter,
                ref transactionDate,
                ref description,
                ref fromAccount,
                ref toAccount,
                ref userID);
        }

        public DataTable GetAllBankTransaction()
        {
            return clsBankTransactionData.GetAllBankTransaction();
        }

        public int AddNewTransaction(
            int transactionTypeID,
            decimal amount,
            decimal balanceAfter,
            DateTime transactionDate,
            string description,
            string fromAccount,
            string toAccount,
            int userID)
        {
            return clsBankTransactionData.AddNewTransaction(
                transactionTypeID,
                amount,
                balanceAfter,
                transactionDate,
                description,
                fromAccount,
                toAccount,
                userID);
        }

        public DataTable GetTransactionsByUserID(int userID)
        {
            return clsBankTransactionData.GetTransactionsByUserID(userID);
        }

        public DataTable GetTransactionsByAccount(string accountNumber)
        {
            return clsBankTransactionData.GetTransactionsByAccount(accountNumber);
        }
    }
}
