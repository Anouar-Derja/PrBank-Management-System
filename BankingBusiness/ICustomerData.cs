
using System;
using System.Data;

namespace BankingBusiness
{
    public interface ICustomerData
    {
        bool GetCustomerInfoByAccountNumber(
            string accountNumber,
            ref int customerID,
            ref string pinCode,
            ref string firstName,
            ref string lastName,
            ref string phone,
            ref DateTime dateOfBirth,
            ref decimal accountBalance,
            ref string accountStatus,
            ref DateTime createdAt,
            ref int userID);

        bool GetCustomerInfoByID(
            int customerID,
            ref string accountNumber,
            ref string pinCode,
            ref string firstName,
            ref string lastName,
            ref string phone,
            ref DateTime dateOfBirth,
            ref decimal accountBalance,
            ref string accountStatus,
            ref DateTime createdAt,
            ref int userID);

        DataTable GetAllCustomers();

        DataTable FindCustomer(
            string searchValue,
            string searchBy = "FirstName");

        bool DeleteCustomer(int customerID);

        int AddNewCustomer(
            string accountNumber,
            string pinCode,
            string firstName,
            string lastName,
            string phone,
            DateTime dateOfBirth,
            decimal accountBalance,
            string accountStatus,
            DateTime createdAt,
            int userID);

        bool UpdateCustomer(
            int customerID,
            string firstName,
            string lastName,
            string phone,
            DateTime dateOfBirth,
            string accountStatus);

        bool UpdateAccountBalance(int customerID, decimal newBalance);

        bool DoesCustomerExist(int customerID);

        DataTable GetCustomerByAccountNumber(string accountNumber);
    }
}
