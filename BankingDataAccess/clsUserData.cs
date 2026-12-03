using Banking_DataAccess;

using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;

public static class clsUserData
{

    private static string ConnectionString = clsDataAccessSettings.ConnectionString;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 600000;
    private static string HashPassword(string password)
    {
        byte[] salt= new byte[SaltSize];
        using (var random = RandomNumberGenerator.Create()) 
        {
            random.GetBytes(salt);
        
        }
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
        {
            byte[] hash = pbkdf2.GetBytes(HashSize);
            return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }
        
    }
    private static bool VerifyPassword(string password, string storedHash)
    {
        string[] parts = storedHash.Split('$');

        if (parts.Length != 4 || parts[0]!="PBKDF2")
            return false ;

        if(!int.TryParse(parts[1], out int iterations)||iterations<=0||iterations>10000000)
            return false ;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] originalHash = Convert.FromBase64String(parts[3]);
            if (salt.Length != SaltSize || originalHash.Length != HashSize)
                return false;

            using(var pbkdf2 = new Rfc2898DeriveBytes(password,salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] computedHash = pbkdf2.GetBytes(HashSize);
                return CryptographicOperations.FixedTimeEquals(
                computedHash, originalHash);
            }
        }
        catch (FormatException)
        {
            return false;
        }

    }

    public static DataTable AuthenticateUser(string username, string password)
    {
        string hashedPassword = HashPassword(password);

        // First, try the hashed password.
        DataTable result = AuthenticateWithPassword(username, hashedPassword);

        if (result.Rows.Count == 0)
        {
            // Temporary backward compatibility for existing plaintext passwords.
            result = AuthenticateWithPassword(username, password);

            if (result.Rows.Count > 0)
            {
                int userID = Convert.ToInt32(result.Rows[0]["UserID"]);

                HashUserPassword(userID, password);

                result.Rows[0]["Password"] = hashedPassword;
            }
        }
        return result;
    }
    private static DataTable AuthenticateWithPassword(
    string username,
    string passwordToTry)
    {
        DataTable table = new DataTable();
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
                  SELECT UserID, UserName, Password, CreatedAt, IsActive, CanAddClient, CanManageUser, CanShowClient,
                   CanUpdateClient, CanTransaction, CanFindDeleteClient
                   FROM Users
                  WHERE Username = @Username AND Password = @Password
                  AND IsActive = 1";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue ("@Password", passwordToTry);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader()) { 
                   table.Load(reader);
                
                }

            }
        }
        return table;
    }

    private static void HashUserPassword(int userID, string plainPassword)
    {
        string hashedPassword = HashPassword(plainPassword);

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = "UPDATE Users SET Password = @Password WHERE UserID = @UserID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Password", hashedPassword);
                command.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    Console.WriteLine($"Password hashed for user ID: {userID}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error hashing password: {ex.Message}");
                }
            }
        }
    }




    // Optional: Add a method to get user by ID for permission checking
    public static DataTable GetUserByID(int userID)
    {
        DataTable table = new DataTable();

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"SELECT UserID, Username, Password, CreatedAt, IsActive,
                                   CanAddClient, CanManageUser, CanShowClient, 
                                   CanUpdateClient, CanTransaction, CanFindDeleteClient
                            FROM Users 
                            WHERE UserID = @UserID AND IsActive = 1";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving user: {ex.Message}");
                }
            }
        }

        return table;
    }



    public static bool IsUsernameExists(string username, int excludeUserID = 0)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";

            if (excludeUserID > 0)
            {
                query += " AND UserID != @ExcludeUserID";
            }

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);

                if (excludeUserID > 0)
                {
                    command.Parameters.AddWithValue("@ExcludeUserID", excludeUserID);
                }

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return (count > 0);
                }
                catch (Exception ex)
                {
                    //    MessageBox.Show("Error checking username: " + ex.Message, "Error",
                    //                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return true; // Assume exists to prevent duplicates
                }
            }
        }
    }



   public static bool AddUser(string username, string password,
                         bool canAddClient, bool canManageUser, bool canShowClient,
                         bool canUpdateClient, bool canTransaction, bool canFindDeleteClient)
{
    if (IsUsernameExists(username))
    {
        return false;
    }

    // Hash the password before storing
    string hashedPassword = HashPassword(password);
    
    int rowsAffected = 0;

    using (SqlConnection connection = new SqlConnection(ConnectionString))
    {
        string query = @"INSERT INTO Users 
                        (Username, Password, CreatedAt, IsActive,
                         CanAddClient, CanManageUser, CanShowClient, 
                         CanUpdateClient, CanTransaction, CanFindDeleteClient)
                        VALUES 
                        (@Username, @Password, @CreatedAt, @IsActive,
                         @CanAddClient, @CanManageUser, @CanShowClient,
                         @CanUpdateClient, @CanTransaction, @CanFindDeleteClient)";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            // Add parameters - use hashedPassword instead of plain password
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Password", hashedPassword);
            command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
            command.Parameters.AddWithValue("@IsActive", true);
            command.Parameters.AddWithValue("@CanAddClient", canAddClient);
            command.Parameters.AddWithValue("@CanManageUser", canManageUser);
            command.Parameters.AddWithValue("@CanShowClient", canShowClient);
            command.Parameters.AddWithValue("@CanUpdateClient", canUpdateClient);
            command.Parameters.AddWithValue("@CanTransaction", canTransaction);
            command.Parameters.AddWithValue("@CanFindDeleteClient", canFindDeleteClient);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }

    return (rowsAffected > 0);
}

public static bool UpdateUser(int userID, string username, string password,
                            bool canAddClient, bool canManageUser, bool canShowClient,
                            bool canUpdateClient, bool canTransaction, bool canFindDeleteClient)
{
    if (IsUsernameExists(username, userID))
    {
        return false;
    }

    // Hash the password before updating
    string hashedPassword = HashPassword(password);
    
    int rowsAffected = 0;

    using (SqlConnection connection = new SqlConnection(ConnectionString))
    {
        string query = @"UPDATE Users 
                        SET Username = @Username, 
                            Password = @Password,
                            CanAddClient = @CanAddClient,
                            CanManageUser = @CanManageUser,
                            CanShowClient = @CanShowClient,
                            CanUpdateClient = @CanUpdateClient,
                            CanTransaction = @CanTransaction,
                            CanFindDeleteClient = @CanFindDeleteClient
                        WHERE UserID = @UserID";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@UserID", userID);
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Password", hashedPassword); // Use hashed password
            command.Parameters.AddWithValue("@CanAddClient", canAddClient);
            command.Parameters.AddWithValue("@CanManageUser", canManageUser);
            command.Parameters.AddWithValue("@CanShowClient", canShowClient);
            command.Parameters.AddWithValue("@CanUpdateClient", canUpdateClient);
            command.Parameters.AddWithValue("@CanTransaction", canTransaction);
            command.Parameters.AddWithValue("@CanFindDeleteClient", canFindDeleteClient);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }

    return (rowsAffected > 0);
}
    public static bool DeleteUser(int userID)
    {
        int rowsAffected = 0;

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = "DELETE FROM Users WHERE UserID = @UserID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("Error deleting user: " + ex.Message, "Error",
                    //              MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        return (rowsAffected > 0);
    }

    public static DataTable GetAllUsers()
    {
        DataTable usersTable = new DataTable();

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"SELECT UserID, Username, Password, CreatedAt, IsActive,
                            CanAddClient, CanManageUser, CanShowClient,
                            CanUpdateClient, CanTransaction, CanFindDeleteClient
                            FROM Users ORDER BY Username";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    usersTable.Load(reader);
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("Error retrieving users: " + ex.Message, "Error",
                    //              MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        return usersTable;
    }

    
}