using BankingBusiness;
using System;
using Xunit;

namespace Banking.Tests.PermissionTests
{
    public class RequirePermissionTests
    {
        public RequirePermissionTests()
        {
            clsCurrentUser.Logout();
        }
        public void Dispose()
        {
            clsCurrentUser.Logout();
        }

        [Fact]
        public void RequirePermission_WhenUserHasPermission_DoesNotThrowException()
        {
            // Arrange
            clsUser user = new clsUser
            {
                CanAddClient = true
            };

            clsCurrentUser.Login(user);

            // Act
            clsCurrentUser.RequirePermission("CanAddClient");

            // Assert
            Assert.True(clsCurrentUser.IsLoggedIn);
        }
        [Fact]
        public void RequirePermission_WhenUserDoesNotHavePermission_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            clsUser user = new clsUser
            {
                CanAddClient = false
            };
            clsCurrentUser.Login(user);

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => clsCurrentUser.RequirePermission("CanAddClient"));

        }
        [Fact]
        public void RequirePermission_WhenNoUserLoggedIn_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            clsCurrentUser.Logout();

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => clsCurrentUser.RequirePermission("CanAddClient"));

        }

        [Fact]
        public void RequirePermission_WhenPermissionIsUnknown_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            clsUser user = new clsUser();

            clsCurrentUser.Login(user);

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(
                () => clsCurrentUser.RequirePermission("UnknownPermission")
            );
        }
    }
}
