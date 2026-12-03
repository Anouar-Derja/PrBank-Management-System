using Banking_DataAccess;
using System;
using System.Data;

namespace BankingBusiness
{
    public class clsTransactionType
    {
        private readonly ITransactionData _transactionData;
        public int TransactionTypeID { get; set; }
        public string TypeName { get; set; }
        public string Description { get; set; }
        public enum TransactionType
        {
            Deposit = 1,
            Withdrawal = 2,
            TransferOut = 3,
            TransferIn = 4
        }
        // Default constructor
        public clsTransactionType()
            : this(new TransactionDataAdapter())
        {
        }

        // Dependency injection constructor
        public clsTransactionType(ITransactionData transactionData)
        {
            _transactionData = transactionData
                ?? throw new ArgumentNullException(nameof(transactionData));

            TransactionTypeID = -1;
            TypeName = string.Empty;
            Description = string.Empty;
        }

        // Parameterized constructor
        public clsTransactionType(int transactionTypeID, string typeName, string description) : this(new TransactionDataAdapter())
        {
            TransactionTypeID = transactionTypeID;
            TypeName = typeName ?? string.Empty;
            Description = description ?? string.Empty;
        }
        public  bool ProcessDeposit(
               string accountNumber,
                   decimal amount,
              string description,
                   int userID)
        {
            return _transactionData.ProcessDeposit(
                accountNumber,
                amount,
                description,
                userID);
        }


        public  bool ProcessWithdrawal(
              string accountNumber,
               decimal amount,
             string description, int userID)
        {
            return _transactionData.ProcessWithdrawal(
             accountNumber,
             amount,
             description,
             userID);
        }
        public  bool TransferFunds(
      string fromAccount,
      string toAccount,
      decimal amount,
      string description,
      int userID)
        {
            return _transactionData.TransferFunds(
                fromAccount,
                toAccount,
                amount,
                description,
                userID,
                (int)TransactionType.TransferOut,
                (int)TransactionType.TransferIn);
        }
        public  DataRow GetTransactionByID(int transactionID)
        {

            return _transactionData.GetTransactionByID(transactionID);
        }
    }
}