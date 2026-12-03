
using System.Data;

namespace BankingBusiness
{
    public interface ITransactionData
    {
        bool ProcessDeposit(
            string accountNumber,
            decimal amount,
            string description,
            int userID);

        bool ProcessWithdrawal(
            string accountNumber,
            decimal amount,
            string description,
            int userID);

        bool TransferFunds(
            string fromAccount,
            string toAccount,
            decimal amount,
            string description,
            int userID,
            int transferOutTypeID,
            int transferInTypeID);

        DataRow GetTransactionByID(int transactionID);
    }
}
