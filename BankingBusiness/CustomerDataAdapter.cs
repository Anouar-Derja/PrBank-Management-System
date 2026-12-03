
using Banking_DataAccess;
using System;
using System.Data;

namespace BankingBusiness
{
    public class CustomerDataAdapter : ICustomerData
    {
        public bool GetCustomerInfoByAccountNumber(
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
            ref int userID)
        {
            return clsCustomerData.GetCustomerInfoByAccountNumber(
                accountNumber,
                ref customerID,
                ref pinCode,
                ref firstName,
                ref lastName,
                ref phone,
                ref dateOfBirth,
                ref accountBalance,
                ref accountStatus,
                ref createdAt,
                ref userID);
        }

        public bool GetCustomerInfoByID(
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
            ref int userID)
        {
            return clsCustomerData.GetCustomerInfoByID(
                customerID,
                ref accountNumber,
                ref pinCode,
                ref firstName,
                ref lastName,
                ref phone,
                ref dateOfBirth,
                ref accountBalance,
                ref accountStatus,
                ref createdAt,
                ref userID);
        }

        public DataTable GetAllCustomers()
        {
            return clsCustomerData.GetAllCustomers();
        }

        public DataTable FindCustomer(
            string searchValue,
            string searchBy = "FirstName")
        {
            return clsCustomerData.FindCustomer(searchValue, searchBy);
        }

        public bool DeleteCustomer(int customerID)
        {
            return clsCustomerData.DeleteCustomer(customerID);
        }

        public int AddNewCustomer(
            string accountNumber,
            string pinCode,
            string firstName,
            string lastName,
            string phone,
            DateTime dateOfBirth,
            decimal accountBalance,
            string accountStatus,
            DateTime createdAt,
            int userID)
        {
            return clsCustomerData.AddNewCustomer(
                accountNumber,
                pinCode,
                firstName,
                lastName,
                phone,
                dateOfBirth,
                accountBalance,
                accountStatus,
                createdAt,
                userID);
        }

        public bool UpdateCustomer(
            int customerID,
            string firstName,
            string lastName,
            string phone,
            DateTime dateOfBirth,
            string accountStatus)
        {
            return clsCustomerData.UpdateCustomer(
                customerID,
                firstName,
                lastName,
                phone,
                dateOfBirth,
                accountStatus);
        }

        public bool UpdateAccountBalance(int customerID, decimal newBalance)
        {
            return clsCustomerData.UpdateAccountBalance(customerID, newBalance);
        }

        public bool DoesCustomerExist(int customerID)
        {
            return clsCustomerData.DoesCustomerExist(customerID);
        }

        public DataTable GetCustomerByAccountNumber(string accountNumber)
        {
            return clsCustomerData.GetCustomerByAccountNumber(accountNumber);
        }
    }
}
