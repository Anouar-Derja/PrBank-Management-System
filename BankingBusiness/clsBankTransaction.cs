using Banking_DataAccess;
using System;

using System.Data;


namespace BankingBusiness
{
    public class clsBankTransaction
    {
        private readonly IBankTransactionData _bankTransactionData;

        public int TransactionID { get; set; }
        public int TransactionTypeID { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } 
        public string FromAccount { get; set; } 
        public string ToAccount { get; set; }
        public int UserID { get; set; }


        // Dependency injection constructor
        public clsBankTransaction(IBankTransactionData bankTransactionData)
        {
            _bankTransactionData = bankTransactionData
                ?? throw new ArgumentNullException(nameof(bankTransactionData));
        }
        public clsBankTransaction(
        int transactionID,
        int transactionTypeID,
        decimal amount,
        decimal balanceAfter,
        DateTime transactionDate,
        string description,
        string fromAccount,
        string toAccount,
        int userID) : this(new BankTransactionDataAdapter())
        {
            TransactionID = transactionID;
            TransactionTypeID = transactionTypeID;
            Amount = amount;
            BalanceAfter = balanceAfter;
            TransactionDate = transactionDate;
            Description = description ?? string.Empty;
            FromAccount = fromAccount ?? string.Empty;
            ToAccount = toAccount ?? string.Empty;
            UserID = userID;
        }


        public  DataTable GetAllBankTransaction()
        {
            return _bankTransactionData.GetAllBankTransaction();
        }
        public  bool GetTransactionInfoByID(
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
            return _bankTransactionData.GetTransactionInfoByID(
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
        public  int AddNewTransaction(
              int transactionTypeID,
              decimal amount,
              decimal balanceAfter,
              DateTime transactionDate,
              string description,
              string fromAccount,
              string toAccount,
              int userID)
        {
            return _bankTransactionData.AddNewTransaction(
                transactionTypeID,
                amount,
                balanceAfter,
                transactionDate,
                description,
                fromAccount,
                toAccount,
                userID);
        }
     
        public  DataTable GetTransactionsByUserID(int userID)
        {
            return _bankTransactionData.GetTransactionsByUserID(userID);
        }

        public  DataTable GetTransactionsByAccount(string accountNumber)
        {
            return _bankTransactionData.GetTransactionsByAccount(accountNumber);
        }

        

    }
}
