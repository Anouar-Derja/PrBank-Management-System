
using Banking_DataAccess;
using System.Data;

namespace BankingBusiness
{
    public class TransactionDataAdapter : ITransactionData
    {
        public bool ProcessDeposit(
            string accountNumber,
            decimal amount,
            string description,
            int userID)
        {
            return clsTransactionData.ProcessDeposit(
                accountNumber, amount, description, userID);
        }

        public bool ProcessWithdrawal(
            string accountNumber,
            decimal amount,
            string description,
            int userID)
        {
            return clsTransactionData.ProcessWithdrawal(
                accountNumber, amount, description, userID);
        }

        public bool TransferFunds(
            string fromAccount,
            string toAccount,
            decimal amount,
            string description,
            int userID,
            int transferOutTypeID,
            int transferInTypeID)
        {
            return clsTransactionData.TransferFunds(
                fromAccount, toAccount, amount, description,
                userID, transferOutTypeID, transferInTypeID);
        }

        public DataRow GetTransactionByID(int transactionID)
        {
            return clsTransactionData.GetTransactionByID(transactionID);
        }
    }
}
