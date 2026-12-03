using BankingBusiness;
using System;
using Xunit;


namespace Banking.Tests.CurrentUserTests
{
    public class CurrentUserTests : IDisposable
    {
        // Reset static user state before every test.
        public CurrentUserTests()
        {
            clsCurrentUser.Logout();
        }
        // Clean up after every test.
        public void Dispose()
        {
            clsCurrentUser.Logout();
        }
        [Fact]
        public void IsLoggedIn_WhenNoUserLoggedIn_ReturnsFalse()
        {
            // Arrange
            clsCurrentUser.Logout();
            // Act
            bool result = clsCurrentUser.IsLoggedIn;
            // Assert
            Assert.False(result);
        }
        [Fact]
        public void Login_NullUser_ThrowsArgumentNullException()
        {
            // Arrange
            clsUser user = null;
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>  clsCurrentUser.Login(user));
        }
        [Fact]
        public void Logout_WhenUserLoggedIn_SetsIsLoggedInToFalse()
        {
            // Arrange
            clsUser user = new clsUser
            {
                UserID = 1,
                Username = "Anouar",
                Email = "anouarbackend@gmail.com",
                IsActive = true
            };
            clsCurrentUser.Login(user);
            // Act
            clsCurrentUser.Logout();
            // Assert
            Assert.False(clsCurrentUser.IsLoggedIn);
            Assert.Null(clsCurrentUser.User);
        }
    }
}