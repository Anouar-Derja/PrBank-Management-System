using Banking_DataAccess;

using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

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
    private static bool FixedTimeEquals(byte[] a, byte[] b)
    {
        if (a == null || b == null || a.Length != b.Length)
            return false;

        int difference = 0;

        for (int i = 0; i < a.Length; i++)
        {
            difference |= a[i] ^ b[i];
        }

        return difference == 0;
    }
    private static bool VerifyPassword(string password, string storedHash)
    {
        
        // Step 1: Validate inputs
        if (string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(storedHash))
        {
            return false;
        }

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
                return FixedTimeEquals(
                computedHash, originalHash);
            }
        }
        catch (FormatException)
        {
            return false;
        }

    }


    public static bool ResetPasswordWithToken(
        string resetTokenHash,
        string newPassword)
    {
        if (string.IsNullOrWhiteSpace(resetTokenHash) ||
            string.IsNullOrEmpty(newPassword))
        {
            return false;
        }

        string hashedPassword = HashPassword(newPassword);

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();

            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    string query = @"
                    DECLARE @UserID INT;
                    DECLARE @OTPID INT;

                    SELECT
                        @UserID = UserID,
                        @OTPID = OTPID
                    FROM PasswordResetOTPs WITH (UPDLOCK, HOLDLOCK)
                    WHERE ResetTokenHash = @ResetTokenHash
                      AND ResetTokenExpiresAt > @CurrentTime
                      AND IsVerified = 1
                      AND IsUsed = 0
                      AND Attempts < 5;

                    IF @UserID IS NOT NULL
                    BEGIN
                        UPDATE Users
                        SET Password = @Password
                        WHERE UserID = @UserID
                          AND IsActive = 1;

                        IF @@ROWCOUNT = 1
                        BEGIN
                            UPDATE PasswordResetOTPs
                            SET IsUsed = 1,
                                ResetTokenHash = NULL,
                                ResetTokenExpiresAt = NULL
                            WHERE OTPID = @OTPID;

                            SELECT 1;
                        END
                        ELSE
                        BEGIN
                            SELECT 0;
                        END
                    END
                    ELSE
                    BEGIN
                        SELECT 0;
                    END";

                    using (SqlCommand command =
                        new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.Add("@Password",
                            SqlDbType.NVarChar, 255).Value = hashedPassword;

                        command.Parameters.Add("@ResetTokenHash",
                            SqlDbType.NVarChar, 256).Value = resetTokenHash;

                        command.Parameters.Add("@CurrentTime",
                            SqlDbType.DateTime).Value = DateTime.UtcNow;

                        int result = Convert.ToInt32(command.ExecuteScalar());

                        if (result == 1)
                        {
                            transaction.Commit();
                            return true;
                        }

                        transaction.Rollback();
                        return false;
                    }
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }


    public static bool IsResetTokenValid(string resetTokenHash)
    {
        if (string.IsNullOrWhiteSpace(resetTokenHash))
            return false;

        using (SqlConnection connection =
            new SqlConnection(ConnectionString))
        {
            string query = @"
            SELECT COUNT(*)
            FROM PasswordResetOTPs
            WHERE ResetTokenHash = @ResetTokenHash
              AND ResetTokenExpiresAt > @CurrentTime
              AND IsVerified = 1
              AND IsUsed = 0
              AND Attempts < 5";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ResetTokenHash",
                    SqlDbType.NVarChar, 256).Value = resetTokenHash;

                command.Parameters.Add("@CurrentTime",
                    SqlDbType.DateTime).Value = DateTime.UtcNow;

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }
    }

    public static bool SaveResetToken(
        int otpID,
        string resetTokenHash,
        DateTime expiresAt)
    {
        if (otpID <= 0 ||
            string.IsNullOrWhiteSpace(resetTokenHash) ||
            expiresAt <= DateTime.UtcNow)
        {
            return false;
        }

        using (SqlConnection connection =
            new SqlConnection(ConnectionString))
        {
            string query = @"
            UPDATE PasswordResetOTPs
            SET ResetTokenHash = @ResetTokenHash,
                ResetTokenExpiresAt = @ExpiresAt
            WHERE OTPID = @OTPID
              AND IsVerified = 1
              AND IsUsed = 0
              AND Attempts < 5
              AND ExpiresAt > @CurrentTime";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add("@OTPID",
                    SqlDbType.Int).Value = otpID;

                command.Parameters.Add("@ResetTokenHash",
                    SqlDbType.NVarChar, 256).Value = resetTokenHash;

                command.Parameters.Add("@ExpiresAt",
                    SqlDbType.DateTime).Value = expiresAt;

                command.Parameters.Add("@CurrentTime",
                    SqlDbType.DateTime).Value = DateTime.UtcNow;

                connection.Open();

                return command.ExecuteNonQuery() == 1;
            }
        }
    }

    public static bool MarkOTPAsVerified(int otpID)
    {
        if (otpID <= 0)
            return false;

        using (SqlConnection connection =
            new SqlConnection(ConnectionString))
        {
            string query = @"
            UPDATE PasswordResetOTPs
            SET IsVerified = 1
            WHERE OTPID = @OTPID
              AND IsUsed = 0
              AND IsVerified = 0
              AND Attempts < 5
              AND ExpiresAt > @CurrentTime";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add("@OTPID",
                    SqlDbType.Int).Value = otpID;

                command.Parameters.Add("@CurrentTime",
                    SqlDbType.DateTime).Value = DateTime.UtcNow;

                connection.Open();

                return command.ExecuteNonQuery() == 1;
            }
        }
    }

    public static bool IncrementOTPAttempts(int otpID)
    {
        if (otpID <= 0)
            return false;

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
            UPDATE PasswordResetOTPs
            SET
                Attempts = Attempts + 1,
                IsUsed = CASE
                    WHEN Attempts + 1 >= 5 THEN 1
                    ELSE IsUsed
                END
            WHERE OTPID = @OTPID
              AND IsUsed = 0
              AND IsVerified = 0
              AND Attempts < 5
              AND ExpiresAt > @CurrentTime";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@OTPID", SqlDbType.Int).Value = otpID;
                command.Parameters.Add("@CurrentTime", SqlDbType.DateTime)
                    .Value = DateTime.UtcNow;

                connection.Open();

                return command.ExecuteNonQuery() == 1;
            }
        }
    }



    public static bool InvalidateUserOTPs(int userID)
    {
        if (userID <= 0)
            return false;

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
            UPDATE PasswordResetOTPs
            SET IsUsed = 1,
                ResetTokenHash = NULL,
                ResetTokenExpiresAt = NULL
            WHERE UserID = @UserID
              AND (IsUsed = 0 OR ResetTokenHash IS NOT NULL)";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                connection.Open();

                command.ExecuteNonQuery();

                return true;
            }
        }
    }

    public static DataTable GetLatestOTP(int userID)
    {
        DataTable table = new DataTable();

        if (userID <= 0)
            return table;

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
            SELECT TOP 1
                OTPID,
                UserID,
                OTPHash,
                CreatedAt,
                ExpiresAt,
                Attempts,
                IsUsed,
                IsVerified
            FROM PasswordResetOTPs
            WHERE UserID = @UserID
              AND IsUsed = 0
            ORDER BY CreatedAt DESC, OTPID DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }
            }
        }

        return table;
    }


    public static bool SaveOTP(
        int userID,
        string otpHash,
        DateTime createdAt,
        DateTime expiresAt)
    {
        if (userID <= 0 ||
            string.IsNullOrWhiteSpace(otpHash) ||
            expiresAt <= createdAt)
        {
            return false;
        }

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();

            using (SqlTransaction transaction =
                connection.BeginTransaction())
            {
                try
                {
                    string query = @"
                          DECLARE @RequestCount INT;
                          DECLARE @UserExists BIT = 0;
        
                          SELECT @UserExists = 1
                          FROM Users WITH (UPDLOCK, HOLDLOCK)
                          WHERE UserID = @UserID
                          AND IsActive = 1
                          AND EmailVerified = 1;

                          SELECT @RequestCount = COUNT(*)
                           FROM PasswordResetOTPs
                            WHERE UserID = @UserID
                           AND CreatedAt >= DATEADD(MINUTE, -15, @CurrentTime);

                           IF  @UserExists = 1 AND @RequestCount < 3
                             BEGIN
                           UPDATE PasswordResetOTPs
                          SET IsUsed = 1,
                                 ResetTokenHash = NULL,
                              ResetTokenExpiresAt = NULL
                              WHERE UserID = @UserID
                                 AND IsUsed = 0;

                            INSERT INTO PasswordResetOTPs
                          (
                               UserID,  OTPHash,  CreatedAt, ExpiresAt, Attempts,  IsUsed, IsVerified
                          )
                          VALUES
                          (   @UserID, @OTPHash, @CreatedAt, @ExpiresAt,  0,  0, 0 );

                           SELECT 1;
                          END
                          ELSE
                           BEGIN
                           SELECT 0;
                              END";
                    using (SqlCommand command =
                        new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = userID;

                        command.Parameters.Add("@OTPHash", SqlDbType.NVarChar, 256)
                            .Value = otpHash;

                        command.Parameters.Add("@CreatedAt", SqlDbType.DateTime)
                            .Value = createdAt;

                        command.Parameters.Add("@ExpiresAt", SqlDbType.DateTime)
                            .Value = expiresAt;

                        command.Parameters.Add("@CurrentTime", SqlDbType.DateTime)
                            .Value = DateTime.UtcNow;

                        int result = Convert.ToInt32(command.ExecuteScalar());

                        if (result == 1)
                        {
                            transaction.Commit();
                            return true;
                        }

                        transaction.Rollback();
                        return false;
                    }
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }


    public static DataTable GetUserByEmail(string email)
    {
        DataTable table = new DataTable();

        if (string.IsNullOrWhiteSpace(email))
            return table;

        using (SqlConnection connection =
            new SqlConnection(ConnectionString))
        {
            string query = @"
            SELECT UserID, Username, Email, EmailVerified
            FROM Users
            WHERE Email = @Email
              AND EmailVerified = 1
              AND IsActive = 1";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Email",
                    SqlDbType.NVarChar, 254).Value = email.Trim();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }
            }
        }

        return table;
    }

   
    private static DataTable GetUserByEmailForAuthentication(string email)
    {
        DataTable table = new DataTable();

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
            SELECT
                UserID,
                Username,
                Email,
                EmailVerified,
                Password,
                CreatedAt,
                IsActive,
                CanAddClient,
                CanManageUser,
                CanShowClient,
                CanUpdateClient,
                CanTransaction,
                CanFindDeleteClient
            FROM Users
            WHERE Email = @Email
              AND EmailVerified = 1
              AND IsActive = 1";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 254)
                    .Value = email.Trim();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }
            }
        }

        return table;
    }

    public static DataTable AuthenticateUserByEmail(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrEmpty(password))
        {
            return new DataTable();
        }

        DataTable result = GetUserByEmailForAuthentication(email);

        if (result.Rows.Count == 0)
            return result;

        DataRow user = result.Rows[0];

        string storedPassword = user["Password"].ToString();

        if (storedPassword.StartsWith("PBKDF2$") &&
            VerifyPassword(password, storedPassword))
        {
            return result;
        }

        return new DataTable();
    }


    // Add a method to get user by ID for permission checking
    public static DataTable GetUserByID(int userID)
    {
        DataTable table = new DataTable();

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
                SELECT
                UserID,
                   Username,
                    Email,
                   EmailVerified,
                CreatedAt,
                  IsActive,
                CanAddClient,
               CanManageUser,
              CanShowClient,
               CanUpdateClient,
              CanTransaction,
                CanFindDeleteClient
              FROM Users
                WHERE UserID = @UserID
                AND IsActive = 1";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }
            }
        }

        return table;
    }

    public static string GeneratePasswordHash(string password)
    {
        return HashPassword(password);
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
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 255)
                                  .Value = username;
 
                if (excludeUserID > 0)
                {
                    command.Parameters.Add("@ExcludeUserID", SqlDbType.Int)
                                      .Value = excludeUserID;
                }
                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
               
            }
        }
    }


    public static bool AddUser(
        string username,
        string email,
        string password,
        bool canAddClient,
        bool canManageUser,
        bool canShowClient,
        bool canUpdateClient,
        bool canTransaction,
        bool canFindDeleteClient)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrEmpty(password))
        {
            return false;
        }

        username = username.Trim();
        email = email.Trim();

        if (IsUsernameExists(username) || IsEmailExists(email))
            return false;

        string hashedPassword = HashPassword(password);

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
            INSERT INTO Users
            (
                Username, Email, EmailVerified, Password,
                CreatedAt, IsActive,
                CanAddClient, CanManageUser, CanShowClient,
                CanUpdateClient, CanTransaction, CanFindDeleteClient
            )
            VALUES
            (
                @Username, @Email, 1, @Password,
                @CreatedAt, 1,
                @CanAddClient, @CanManageUser, @CanShowClient,
                @CanUpdateClient, @CanTransaction, @CanFindDeleteClient
            )";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 255).Value = username;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email;
                command.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = hashedPassword;
                command.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = DateTime.Now;

                command.Parameters.Add("@CanAddClient", SqlDbType.Bit).Value = canAddClient;
                command.Parameters.Add("@CanManageUser", SqlDbType.Bit).Value = canManageUser;
                command.Parameters.Add("@CanShowClient", SqlDbType.Bit).Value = canShowClient;
                command.Parameters.Add("@CanUpdateClient", SqlDbType.Bit).Value = canUpdateClient;
                command.Parameters.Add("@CanTransaction", SqlDbType.Bit).Value = canTransaction;
                command.Parameters.Add("@CanFindDeleteClient", SqlDbType.Bit).Value = canFindDeleteClient;

                connection.Open();

                return command.ExecuteNonQuery() == 1;
            }
        }
    }


    public static bool UpdateUser(
        int userID,
        string username,
        string email,
        bool canAddClient,
        bool canManageUser,
        bool canShowClient,
        bool canUpdateClient,
        bool canTransaction,
        bool canFindDeleteClient)
    {
        if (userID <= 0 ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        username = username.Trim();
        email = email.Trim();

        if (IsUsernameExists(username, userID) ||
            IsEmailExists(email, userID))
        {
            return false;
        }

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
            UPDATE Users
            SET
                Username = @Username,
                   EmailVerified = 1,
                Email = @Email,
                CanAddClient = @CanAddClient,
                CanManageUser = @CanManageUser,
                CanShowClient = @CanShowClient,
                CanUpdateClient = @CanUpdateClient,
                CanTransaction = @CanTransaction,
                CanFindDeleteClient = @CanFindDeleteClient
            WHERE UserID = @UserID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 255).Value = username;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email;

                command.Parameters.Add("@CanAddClient", SqlDbType.Bit).Value = canAddClient;
                command.Parameters.Add("@CanManageUser", SqlDbType.Bit).Value = canManageUser;
                command.Parameters.Add("@CanShowClient", SqlDbType.Bit).Value = canShowClient;
                command.Parameters.Add("@CanUpdateClient", SqlDbType.Bit).Value = canUpdateClient;
                command.Parameters.Add("@CanTransaction", SqlDbType.Bit).Value = canTransaction;
                command.Parameters.Add("@CanFindDeleteClient", SqlDbType.Bit).Value = canFindDeleteClient;

                connection.Open();

                return command.ExecuteNonQuery() == 1;
            }
        }
    }



    public static bool DeleteUser(int userID)
    {
        if (userID <= 0)
            return false;

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();

            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    string deleteOTPsQuery = @"
                    DELETE FROM PasswordResetOTPs
                    WHERE UserID = @UserID";

                    using (SqlCommand command =
                        new SqlCommand(deleteOTPsQuery, connection, transaction))
                    {
                        command.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = userID;

                        command.ExecuteNonQuery();
                    }

                    string deleteUserQuery = @"
                    DELETE FROM Users
                    WHERE UserID = @UserID";

                    using (SqlCommand command =
                        new SqlCommand(deleteUserQuery, connection, transaction))
                    {
                        command.Parameters.Add("@UserID", SqlDbType.Int)
                            .Value = userID;

                        bool deleted = command.ExecuteNonQuery() == 1;

                        if (!deleted)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }


    public static DataTable GetAllUsers()
    {
        DataTable usersTable = new DataTable();

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"SELECT UserID, Username, Email, EmailVerified, CreatedAt, IsActive,
            CanAddClient, CanManageUser, CanShowClient,
           CanUpdateClient, CanTransaction, CanFindDeleteClient
          FROM Users
           ORDER BY Username";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                    connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    usersTable.Load(reader);
                }

            }
        }

        return usersTable;
    }


    public static bool IsEmailExists(string email, int excludeUserID = 0)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            string query = @"
            SELECT COUNT(*)
            FROM Users
            WHERE Email = @Email";

            if (excludeUserID > 0)
                query += " AND UserID <> @ExcludeUserID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 254)
                    .Value = email.Trim();

                if (excludeUserID > 0)
                {
                    command.Parameters.Add("@ExcludeUserID", SqlDbType.Int)
                        .Value = excludeUserID;
                }

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }
    }


}