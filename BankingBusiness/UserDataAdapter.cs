
using Banking_DataAccess;
using System;
using System.Data;

namespace BankingBusiness
{
    public class UserDataAdapter : IUserData
    {
        public DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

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
            return clsUserData.AddUser(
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

        public bool UpdateUser(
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
            return clsUserData.UpdateUser(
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

        public bool IsUsernameExists(string username, int excludeUserID = 0)
        {
            return clsUserData.IsUsernameExists(username, excludeUserID);
        }

        public bool IsEmailExists(string email, int excludeUserID = 0)
        {
            return clsUserData.IsEmailExists(email, excludeUserID);
        }

        public DataTable AuthenticateUserByEmail(string email, string password)
        {
            return clsUserData.AuthenticateUserByEmail(email, password);
        }

        public DataTable GetUserByID(int userID)
        {
            return clsUserData.GetUserByID(userID);
        }

        public DataTable GetUserByEmail(string email)
        {
            return clsUserData.GetUserByEmail(email);
        }

        public bool DeleteUser(int userID)
        {
            return clsUserData.DeleteUser(userID);
        }

        public bool SaveOTP(
            int userID,
            string otpHash,
            DateTime createdAt,
            DateTime expiresAt)
        {
            return clsUserData.SaveOTP(
                userID, otpHash, createdAt, expiresAt);
        }

        public DataTable GetLatestOTP(int userID)
        {
            return clsUserData.GetLatestOTP(userID);
        }

        public bool IncrementOTPAttempts(int otpID)
        {
            return clsUserData.IncrementOTPAttempts(otpID);
        }

        public bool InvalidateUserOTPs(int userID)
        {
            return clsUserData.InvalidateUserOTPs(userID);
        }

        public bool MarkOTPAsVerified(int otpID)
        {
            return clsUserData.MarkOTPAsVerified(otpID);
        }

        public bool ResetPasswordWithToken(
            string resetTokenHash,
            string newPassword)
        {
            return clsUserData.ResetPasswordWithToken(
                resetTokenHash, newPassword);
        }

        public bool SaveResetToken(
            int otpID,
            string resetTokenHash,
            DateTime expiresAt)
        {
            return clsUserData.SaveResetToken(
                otpID, resetTokenHash, expiresAt);
        }

        public bool IsResetTokenValid(string resetTokenHash)
        {
            return clsUserData.IsResetTokenValid(resetTokenHash);
        }
    }
}
