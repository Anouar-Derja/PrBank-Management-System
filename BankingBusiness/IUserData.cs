
using System;
using System.Data;

namespace BankingBusiness
{
    public interface IUserData
    {
        // Retrieve users
        DataTable GetAllUsers();

        // Add user
        bool AddUser(
            string username,
            string email,
            string password,
            bool canAddClient,
            bool canManageUser,
            bool canShowClient,
            bool canUpdateClient,
            bool canTransaction,
            bool canFindDeleteClient);

        // Update user
        bool UpdateUser(
            int userID,
            string username,
            string email,
            bool canAddClient,
            bool canManageUser,
            bool canShowClient,
            bool canUpdateClient,
            bool canTransaction,
            bool canFindDeleteClient);

        // Check username and email
        bool IsUsernameExists(string username, int excludeUserID = 0);

        bool IsEmailExists(string email, int excludeUserID = 0);

        // Authentication
        DataTable AuthenticateUserByEmail(
            string email,
            string password);

        // Get user
        DataTable GetUserByID(int userID);

        DataTable GetUserByEmail(string email);

        // Delete user
        bool DeleteUser(int userID);

        // OTP operations
        bool SaveOTP(
            int userID,
            string otpHash,
            DateTime createdAt,
            DateTime expiresAt);

        DataTable GetLatestOTP(int userID);

        bool IncrementOTPAttempts(int otpID);

        bool InvalidateUserOTPs(int userID);

        bool MarkOTPAsVerified(int otpID);

        // Password reset
        bool ResetPasswordWithToken(
            string resetTokenHash,
            string newPassword);

        bool SaveResetToken(
            int otpID,
            string resetTokenHash,
            DateTime expiresAt);

        bool IsResetTokenValid(string resetTokenHash);
    }
}
