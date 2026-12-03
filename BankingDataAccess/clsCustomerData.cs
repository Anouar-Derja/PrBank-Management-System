using Banking_DataAccess;
using System;
using System.Data;
using System.Data.SqlClient;


public static class clsCustomerData
{
    public static bool GetCustomerInfoByID(int CustomerID,
        ref string AccountNumber, ref string PinCode, ref string FirstName,
        ref string LastName, ref string Phone, ref DateTime DateOfBirth,
        ref decimal AccountBalance, ref string AccountStatus, ref DateTime CreatedAt,
        ref int UserID)
    {
        
        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {


            string query = @"SELECT AccountNumber, PinCode, FirstName, LastName, Phone, DateOfBirth, AccountBalance, AccountStatus,
                CreatedAt, UserID  FROM Customer
                WHERE CustomerID = @CustomerID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@CustomerID",SqlDbType.Int).Value = CustomerID;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {

                    if (!reader.Read())
                        return false;

                    AccountNumber = Convert.ToString(reader["AccountNumber"]);
                    PinCode = Convert.ToString(reader["PinCode"]);
                    FirstName = Convert.ToString(reader["FirstName"]);
                    LastName = Convert.ToString(reader["LastName"]);
                    Phone = Convert.ToString(reader["Phone"]);
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    AccountBalance = Convert.ToDecimal(reader["AccountBalance"]);
                    AccountStatus = Convert.ToString(reader["AccountStatus"]);
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                    UserID = Convert.ToInt32(reader["UserID"]);

                    return true;

                }
            }
        }

       
    }

    public static bool GetCustomerInfoByAccountNumber(string AccountNumber,
        ref int CustomerID, ref string PinCode, ref string FirstName,
        ref string LastName, ref string Phone, ref DateTime DateOfBirth,
        ref decimal AccountBalance, ref string AccountStatus, ref DateTime CreatedAt,
        ref int UserID)
    {


        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {

             string query = @"SELECT CustomerID, PinCode, FirstName, LastName,
                    Phone, DateOfBirth, AccountBalance, AccountStatus,AccountNumber,
                   CreatedAt, UserID FROM Customer WHERE AccountNumber = @AccountNumber";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@AccountNumber", SqlDbType.VarChar,20).Value = AccountNumber;


                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {

                    if (!reader.Read())
                        return false;


                    CustomerID = Convert.ToInt32(reader["CustomerID"]);
                    PinCode = Convert.ToString(reader["PinCode"]);
                    FirstName = Convert.ToString(reader["FirstName"]);
                    LastName = Convert.ToString(reader["LastName"]);
                    Phone = Convert.ToString(reader["Phone"]);
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    AccountBalance = Convert.ToDecimal(reader["AccountBalance"]);
                    AccountNumber = Convert.ToString(reader["AccountNumber"]);
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                    UserID = Convert.ToInt32(reader["UserID"]);
                    return true;
                }
            }
        }
    }

    public static DataTable GetAllCustomers()
    {
        DataTable dataTable = new DataTable();
        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query =
                @"SELECT c.CustomerID, c.AccountNumber, c.PinCode, c.FirstName, c.LastName, 
                     c.Phone, c.DateOfBirth, c.AccountBalance, c.AccountStatus, 
                     c.CreatedAt, c.UserID, u.Username
              FROM Customer c
              INNER JOIN Users u ON c.UserID = u.UserID
              ORDER BY c.FirstName, c.LastName";

            using (SqlCommand command = new SqlCommand(query, connection))
            {

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {

                    dataTable.Load(reader);
                    
                }
                
            }

        }
        return dataTable;
    }

    public static int AddNewCustomer(string AccountNumber, string PinCode,
    string FirstName, string LastName, string Phone, DateTime DateOfBirth,
    decimal AccountBalance, string AccountStatus, DateTime CreatedAt, int UserID)
    {
        int CustomerID = -1;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query = @"
            INSERT INTO Customer
            (
                AccountNumber, PinCode, FirstName, LastName, Phone,
                DateOfBirth, AccountBalance, AccountStatus, CreatedAt, UserID
            )
            VALUES
            (
                @AccountNumber, @PinCode, @FirstName, @LastName, @Phone,
                @DateOfBirth, @AccountBalance, @AccountStatus, @CreatedAt, @UserID
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";


            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@AccountNumber", SqlDbType.VarChar, 20)
                  .Value = AccountNumber;
                command.Parameters.Add("@PinCode", SqlDbType.VarChar)
                                  .Value = PinCode;
                command.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstName;
                command.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastName;
                
                command.Parameters.Add("@Phone", SqlDbType.VarChar,20).Value = Phone;
                command.Parameters.Add("@DateOfBirth", SqlDbType.DateTime).Value = DateOfBirth;
                SqlParameter balanceParameter = command.Parameters.Add("@AccountBalance", SqlDbType.Decimal);

                balanceParameter.Precision = 18;
                balanceParameter.Scale = 2;
                balanceParameter.Value = AccountBalance;
                command.Parameters.Add("@AccountStatus", SqlDbType.VarChar).Value = AccountStatus;
                command.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = CreatedAt;

                command.Parameters.Add("@UserID", SqlDbType.Int)
                                  .Value = UserID;

                connection.Open();
                object result = command.ExecuteScalar();


                if (result != null && result != DBNull.Value)
                {
                    CustomerID = Convert.ToInt32(result);
                }
            }
        
           
        }

        return CustomerID;

    }



    // Additional method: Get Customer by Account Number (returns DataTable)
    public static DataTable GetCustomerByAccountNumber(string accountNumber)
    {
        DataTable dataTable = new DataTable();
        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query =
                @"SELECT c.CustomerID, c.AccountNumber, c.PinCode, c.FirstName, c.LastName, 
                     c.Phone, c.DateOfBirth, c.AccountBalance, c.AccountStatus, 
                     c.CreatedAt, c.UserID, u.Username
              FROM Customer c
              INNER JOIN Users u ON c.UserID = u.UserID
              WHERE c.AccountNumber = @AccountNumber";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@AccountNumber", SqlDbType.VarChar, 20).Value = accountNumber;


                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    dataTable.Load(reader);
                }


            }
          
        }
        return dataTable;
    }

    // Additional method: Get Customer by UserID
    public static DataTable GetCustomerByUserID(int userID)
    {
        DataTable dataTable = new DataTable();
        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query =
                @"SELECT c.CustomerID, c.AccountNumber, c.PinCode, c.FirstName, c.LastName, 
                     c.Phone, c.DateOfBirth, c.AccountBalance, c.AccountStatus, 
                     c.CreatedAt, c.UserID, u.Username
              FROM Customer c
              INNER JOIN Users u ON c.UserID = u.UserID
              WHERE c.UserID = @UserID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;


                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    
                    dataTable.Load(reader);
                    

                }
            }
        }

        return dataTable;
    }

    // Additional method: Update Customer Information
    public static bool UpdateCustomer(int CustomerID, string FirstName, string LastName,
      string Phone, DateTime DateOfBirth, string AccountStatus)
    {
        
        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query = @"UPDATE Customer 
                        SET FirstName = @FirstName, LastName = @LastName, 
                            Phone = @Phone, DateOfBirth = @DateOfBirth, 
                            AccountStatus = @AccountStatus
                        WHERE CustomerID = @CustomerID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstName;
                command.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastName;

                command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = Phone;
                command.Parameters.Add("@DateOfBirth", SqlDbType.DateTime).Value = DateOfBirth;
                command.Parameters.Add("@AccountStatus", SqlDbType.VarChar, 20).Value = AccountStatus;
                command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;

                
                    connection.Open();
                  int rowsAffected = command.ExecuteNonQuery();
                return (rowsAffected > 0);
            }
        }
        
    }

    public static bool UpdateAccountBalance(int CustomerID, decimal NewBalance)
    {
 
        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query = "UPDATE Customer SET AccountBalance = @NewBalance WHERE CustomerID = @CustomerID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter balanceParameter = command.Parameters.Add("@NewBalance", SqlDbType.Decimal);

                balanceParameter.Precision = 18;
                balanceParameter.Scale = 2;
                balanceParameter.Value = NewBalance;
                command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;

               
                    connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return (rowsAffected > 0);

            }
        }
       
    }
    // Add this method to your clsCustomerData class
    public static DataTable FindCustomer(string searchValue, string searchBy = "FirstName")
    {
        DataTable dataTable = new DataTable();
        string searchCriteria = (searchBy ?? "FirstName").ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(searchValue))
            return dataTable;

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query = @"
            SELECT c.CustomerID, c.AccountNumber, c.PinCode,
                   c.FirstName, c.LastName, c.Phone, c.DateOfBirth,
                   c.AccountBalance, c.AccountStatus, c.CreatedAt,
                   c.UserID, u.Username
            FROM Customer c
            INNER JOIN Users u ON c.UserID = u.UserID
            WHERE ";
            switch(searchCriteria)
            {
                case "accountnumber":
                    query += "c.AccountNumber LIKE @SearchValue";
                    break;
                case "firstname":
                    query += "c.FirstName LIKE @SearchValue";
                    break;

                case "lastname":
                    query += "c.LastName LIKE @SearchValue";
                    break;

                case "phone":
                    query += "c.Phone LIKE @SearchValue";
                    break;

                case "customerid":
                    query += "c.CustomerID = @SearchValue";
                    break;

                default:
                    query += @"c.FirstName LIKE @SearchValue
                           OR c.LastName LIKE @SearchValue";
                    break;
            }
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (searchCriteria == "customerid")
                {
                    if (!int.TryParse(searchValue, out int customerID))
                    {

                        command.Parameters.Add("@SearchValue", SqlDbType.Int)
                                          .Value = customerID;
                    }
                    else
                    {
                        return dataTable;
                    }
                }
                else
                {
                    command.Parameters.Add("@SearchValue", SqlDbType.VarChar, 50)
                  .Value = "%" + searchValue + "%";
                }
                 connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    dataTable.Load(reader);
                }

            }
        }
        return dataTable;
    }
   

    // Additional method: Delete Customer
    public static bool DeleteCustomer(int CustomerID)
    {
        

        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query = "DELETE FROM Customer WHERE CustomerID = @CustomerID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return (rowsAffected > 0);
            }

        }
       
    }
    public static bool DoesCustomerExist(int customerID)
    {
        using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        {
            string query = "SELECT COUNT(*) FROM Customer WHERE CustomerID = @CustomerID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;

                connection.Open();
                int count = (int)command.ExecuteScalar();
                return (count > 0);
            }
        }
    }
}