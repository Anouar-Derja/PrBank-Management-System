using System;
using System.Collections.Generic;
using System.Data;

namespace BankingBusiness
{
    public class clsCustomer 
    {
        public int CustomerID { get; set; }
        public string AccountNumber { get; set; } = "";
        public string PinCode { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public decimal AccountBalance { get; set; }
        public string AccountStatus { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public int UserID { get; set; }


        public clsCustomer(int CustomerID, string AccountNumber, string PinCode,
      string FirstName, string LastName, string Phone, DateTime DateOfBirth,
      decimal AccountBalance, string AccountStatus, DateTime CreatedAt, int UserID) : this(new CustomerDataAdapter())
        {
            this.CustomerID = CustomerID;
            this.AccountNumber = AccountNumber;
            this.PinCode = PinCode;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Phone = Phone;
            this.DateOfBirth = DateOfBirth;
            this.AccountBalance = AccountBalance;
            this.AccountStatus = AccountStatus;
            this.CreatedAt = CreatedAt;
            this.UserID = UserID;
        }
        private readonly ICustomerData _customerData;
        //This constructor receives an implementation of ICustomerData.
        public clsCustomer(ICustomerData customerData)
        {
            _customerData = customerData
                ?? throw new ArgumentNullException(nameof(customerData));
        }
        
        public bool GetCustomerInfoByAccountNumber(
     string AccountNumber,
     ref int CustomerID,
     ref string PinCode,
     ref string FirstName,
     ref string LastName,
     ref string Phone,
     ref DateTime DateOfBirth,
     ref decimal AccountBalance,
     ref string AccountStatus,
     ref DateTime CreatedAt,
     ref int UserID)
        {
            clsCurrentUser.RequirePermission("CanShowClient");

            return _customerData.GetCustomerInfoByAccountNumber(
                AccountNumber, ref CustomerID, ref PinCode,
                ref FirstName, ref LastName, ref Phone,
                ref DateOfBirth, ref AccountBalance,
                ref AccountStatus, ref CreatedAt, ref UserID);
        }
        public bool GetCustomerInfoByID(
     int CustomerID,
     ref string AccountNumber,
     ref string PinCode,
     ref string FirstName,
     ref string LastName,
     ref string Phone,
     ref DateTime DateOfBirth,
     ref decimal AccountBalance,
     ref string AccountStatus,
     ref DateTime CreatedAt,
     ref int UserID)
        {
            clsCurrentUser.RequirePermission("CanShowClient");

            return _customerData.GetCustomerInfoByID(
                CustomerID, ref AccountNumber, ref PinCode,
                ref FirstName, ref LastName, ref Phone,
                ref DateOfBirth, ref AccountBalance,
                ref AccountStatus, ref CreatedAt, ref UserID);
        }

        public  DataTable GetAllCustomers()
        {
            clsCurrentUser.RequirePermission("CanShowClient");
            return _customerData.GetAllCustomers();
        }
        public  DataTable FindCustomer(string searchValue, string searchBy = "FirstName")
        {
            clsCurrentUser.RequirePermission("CanFindDeleteClient");
            return _customerData.FindCustomer(searchValue, searchBy);
        }
        public bool DeleteCustomer(int customerID)
        {
            clsCurrentUser.RequirePermission("CanFindDeleteClient");
            return _customerData.DeleteCustomer(customerID);
        }
        public  int AddNewCustomer(string AccountNumber, string PinCode,
    string FirstName, string LastName, string Phone, DateTime DateOfBirth,
    decimal AccountBalance, string AccountStatus, DateTime CreatedAt, int UserID)
        {
            clsCurrentUser.RequirePermission("CanAddClient");
            return _customerData.AddNewCustomer(AccountNumber, PinCode, FirstName, LastName, Phone, DateOfBirth, AccountBalance, AccountStatus, CreatedAt, UserID);
        }
        public  bool UpdateCustomer(int CustomerID, string FirstName, string LastName,
      string Phone, DateTime DateOfBirth, string AccountStatus)
        {
            clsCurrentUser.RequirePermission("CanUpdateClient");
            return _customerData.UpdateCustomer(CustomerID,FirstName,LastName,Phone,DateOfBirth,AccountStatus);
        }
        public  bool UpdateAccountBalance(int CustomerID, decimal NewBalance)
        {

            clsCurrentUser.RequirePermission("CanTransaction");
            return _customerData.UpdateAccountBalance(CustomerID,NewBalance);
        }
        public  bool DoesCustomerExist(int CustomerID)
        {
            clsCurrentUser.RequirePermission("CanShowClient");

            return _customerData.DoesCustomerExist(CustomerID);
        }
        public  DataTable GetCustomerByAccountNumber(string accountNumber)
        {
            clsCurrentUser.RequirePermission("CanShowClient");
            return _customerData.GetCustomerByAccountNumber(accountNumber);
        }
    }
}
