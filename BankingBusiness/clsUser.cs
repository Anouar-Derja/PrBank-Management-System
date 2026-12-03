
using Banking_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace BankingBusiness
{
    public class clsUser
    {
        private readonly IUserData _userData;
        // Properties
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public bool EmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        // Permissions
        public bool CanAddClient { get; set; }
        public bool CanManageUser { get; set; }
        public bool CanShowClient { get; set; }
        public bool CanUpdateClient { get; set; }
        public bool CanTransaction { get; set; }
        public bool CanFindDeleteClient { get; set; }

        public clsUser()
        {
            _userData = new UserDataAdapter();
            Username = string.Empty;
            Email = string.Empty;
            CreatedAt = DateTime.Now;
            IsActive = true;
            EmailVerified = false;
        }
        public clsUser(IUserData userData)
        {
            _userData = userData
                ?? throw new ArgumentNullException(nameof(userData));

            Username = string.Empty;
            Email = string.Empty;
            CreatedAt = DateTime.Now;
            IsActive = true;
            EmailVerified = false;
        }
        public enum OTPVerificationResult
        {
            Success,
            Invalid,
            Expired,
            Locked,
            Error
        }
        // Retrieve all users
        public List<clsUser> GetAllUsers()
        {
            DataTable table = _userData.GetAllUsers();

            List<clsUser> users = new List<clsUser>();

            foreach (DataRow row in table.Rows)
            {
                users.Add(FromDataRow(row));
            }

            return users;
        }

        // Add user
        public bool AddUser(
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

            if (_userData.IsUsernameExists(username) ||
                _userData.IsEmailExists(email))
            {
                return false;
            }

            return _userData.AddUser(
                username,
                email,
                password,
                canAddClient,
                canManageUser,
                canShowClient,
                canUpdateClient,
                canTransaction,
                canFindDeleteClient);
        }

        // Update user
        public  bool UpdateUser(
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

            if (_userData.IsUsernameExists(username, userID) ||
                _userData.IsEmailExists(email, userID))
            {
                return false;
            }

            return _userData.UpdateUser(
                userID,
                username,
                email,
                canAddClient,
                canManageUser,
                canShowClient,
                canUpdateClient,
                canTransaction,
                canFindDeleteClient);
        }

        // Check username
        public bool IsUsernameExists(
            string username,
            int excludeUserID = 0)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return _userData.IsUsernameExists(
                username.Trim(),
                excludeUserID);
        }

        // Check email
        public  bool IsEmailExists(
            string email,
            int excludeUserID = 0)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return _userData.IsEmailExists(
                email.Trim(),
                excludeUserID);
        }

        // Authenticate user
        public  clsUser Authenticate(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return null;

            DataTable result = _userData.AuthenticateUserByEmail(
                email.Trim(),
                password
            );

            if (result == null || result.Rows.Count == 0)
                return null;

            return FromDataRow(result.Rows[0]);
        }
        // Get user by ID
        public  clsUser GetUserByID(int userID)
        {
            if (userID <= 0)
                return null;

            DataTable result = _userData.GetUserByID(userID);

            if (result.Rows.Count == 0)
                return null;

            return FromDataRow(result.Rows[0]);
        }

        // Delete user
        public  bool DeleteUser(int userID)
        {
            if (userID <= 0)
                return false;

            return _userData.DeleteUser(userID);
        }
        public  bool SaveOTP(
    int userID,
    string otpHash,
    DateTime createdAt,
    DateTime expiresAt)
        { 
           return _userData.SaveOTP(userID, otpHash, createdAt, expiresAt);
        }
        public  DataTable GetLatestOTP(int userID)
        {
            return _userData.GetLatestOTP(userID);
        }
        public bool IncrementOTPAttempts(int otpID)
        { 
          return _userData.IncrementOTPAttempts(otpID);
        }
        public bool InvalidateUserOTPs(int userID)
        {
            return _userData.InvalidateUserOTPs(userID);
        }
        public bool ResetPasswordWithToken(
    string resetTokenHash,
    string newPassword)
        { 
           return _userData.ResetPasswordWithToken(resetTokenHash, newPassword);
        }

        public DataTable GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return new DataTable();

            return _userData.GetUserByEmail(email.Trim());
        }

        public bool MarkOTPAsVerified(int otpID)
        {
            if (otpID <= 0)
                return false;

            return _userData.MarkOTPAsVerified(otpID);
        }

        public bool SaveResetToken(
            int otpID,
            string resetTokenHash,
            DateTime expiresAt)
        {
            if (otpID <= 0 ||
                string.IsNullOrWhiteSpace(resetTokenHash))
            {
                return false;
            }

            return _userData.SaveResetToken(
                otpID,
                resetTokenHash,
                expiresAt);
        }

        public bool IsResetTokenValid(string resetTokenHash)
        {
            if (string.IsNullOrWhiteSpace(resetTokenHash))
                return false;

            return _userData.IsResetTokenValid(resetTokenHash);
        }

        // Convert DataRow to clsUser
        private static clsUser FromDataRow(DataRow row)
        {
            return new clsUser
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = Convert.ToString(row["Username"]),
                Email = Convert.ToString(row["Email"]),

                EmailVerified = row["EmailVerified"] != DBNull.Value
                    && Convert.ToBoolean(row["EmailVerified"]),

                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),

                CanAddClient = Convert.ToBoolean(row["CanAddClient"]),
                CanManageUser = Convert.ToBoolean(row["CanManageUser"]),
                CanShowClient = Convert.ToBoolean(row["CanShowClient"]),
                CanUpdateClient = Convert.ToBoolean(row["CanUpdateClient"]),
                CanTransaction = Convert.ToBoolean(row["CanTransaction"]),
                CanFindDeleteClient = Convert.ToBoolean(row["CanFindDeleteClient"])
            };
        }
        public  string GenerateAndSaveOTP(int userID)
        {
            if (userID <= 0)
                return null;

            // Generate a secure 6-digit OTP.
            byte[] randomBytes = new byte[4];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            int number = BitConverter.ToInt32(randomBytes, 0) & int.MaxValue;
            string otp = (number % 1000000).ToString("D6");

            // Hash OTP before saving it.
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(otp));

                string otpHash = BitConverter.ToString(hashBytes)
                    .Replace("-", "").ToLowerInvariant();

                DateTime createdAt = DateTime.UtcNow;
                DateTime expiresAt = createdAt.AddMinutes(5);

                bool saved = _userData.SaveOTP(
                    userID,
                    otpHash,
                    createdAt,
                    expiresAt
                );

                return saved ? otp : null;
            }
        }
        private static bool FixedTimeEquals(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int result = 0;

            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }

            return result == 0;
        }
        public  OTPVerificationResult VerifyOTP(int userID, string enteredOTP)
        {
            if (userID <= 0 || string.IsNullOrWhiteSpace(enteredOTP))
                return OTPVerificationResult.Invalid;

            if (enteredOTP.Length != 6 || !enteredOTP.All(char.IsDigit))
                return OTPVerificationResult.Invalid;

            try
            {
                DataTable otpTable = _userData.GetLatestOTP(userID);

                if (otpTable.Rows.Count == 0)
                    return OTPVerificationResult.Expired;

                DataRow row = otpTable.Rows[0];

                int otpID = Convert.ToInt32(row["OTPID"]);
                int attempts = Convert.ToInt32(row["Attempts"]);

                if (Convert.ToBoolean(row["IsUsed"]) ||
                    Convert.ToBoolean(row["IsVerified"]))
                    return OTPVerificationResult.Invalid;

                if (attempts >= 5)
                    return OTPVerificationResult.Locked;

                DateTime expiresAt = Convert.ToDateTime(row["ExpiresAt"]);

                if (DateTime.UtcNow >= expiresAt)
                    return OTPVerificationResult.Expired;

                string storedHash = row["OTPHash"].ToString();

                string enteredHash;

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(
                        Encoding.UTF8.GetBytes(enteredOTP));

                    enteredHash = BitConverter.ToString(hashBytes)
                        .Replace("-", "").ToLowerInvariant();
                }

                if (!FixedTimeEquals(storedHash, enteredHash))
                {
                    _userData.IncrementOTPAttempts(otpID);

                    return OTPVerificationResult.Invalid;
                }

                bool verified = _userData.MarkOTPAsVerified(otpID);

                return verified
                    ? OTPVerificationResult.Success
                    : OTPVerificationResult.Error;
            }
            catch
            {
                return OTPVerificationResult.Error;
            }
        }
        public  string GenerateResetToken(int otpID)
        {
            if (otpID <= 0)
                return null;

            try
            {
                // Generate 32 cryptographically random bytes.
                byte[] tokenBytes = new byte[32];

                using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(tokenBytes);
                }

                // Convert token to hexadecimal.
                string resetToken = BitConverter.ToString(tokenBytes)
                    .Replace("-", "").ToLowerInvariant();

                // Hash token before storing it.
                string tokenHash;

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(
                        Encoding.UTF8.GetBytes(resetToken));

                    tokenHash = BitConverter.ToString(hashBytes)
                        .Replace("-", "").ToLowerInvariant();
                }

                DateTime expiresAt = DateTime.UtcNow.AddMinutes(10);

                bool saved = _userData.SaveResetToken(
                    otpID,
                    tokenHash,
                    expiresAt
                );

                return saved ? resetToken : null;
            }
            catch
            {
                return null;
            }
        }
        public  bool CompletePasswordReset( string resetToken, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(resetToken) ||
                string.IsNullOrWhiteSpace(newPassword))
                return false;

            try
            {
                string tokenHash;

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(
                        Encoding.UTF8.GetBytes(resetToken));

                    tokenHash = BitConverter.ToString(hashBytes)
                        .Replace("-", "").ToLowerInvariant();
                }

                return _userData.ResetPasswordWithToken(
                    tokenHash,
                    newPassword
                );
            }
            catch
            {
                return false;
            }
        }
    }
}
