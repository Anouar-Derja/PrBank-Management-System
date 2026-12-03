using BankingBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Banking.Tests.PermissionTests
{
    public class PermissionTests : IDisposable
    {
        public PermissionTests()
        {
            clsCurrentUser.Logout();
        }
        public void Dispose()
        {
            clsCurrentUser.Logout();
        }
        [Theory]
        [InlineData("CanAddClient", true)]
        [InlineData("CanManageUser", true)]
        [InlineData("CanShowClient", true)]
        [InlineData("CanUpdateClient", true)]
        [InlineData("CanTransaction", true)]
        [InlineData("CanFindDeleteClient", true)]
        public void HasPermission_WhenUserHasPermission_ReturnsTrue( string permission,bool expected)
        {
            // Arrange
            clsUser user = new clsUser
            {
                CanAddClient = true,
                CanManageUser = true,
                CanShowClient = true,
                CanUpdateClient = true,
                CanTransaction = true,
                CanFindDeleteClient = true
            };
            clsCurrentUser.Login(user);
            // Act
            bool result = clsCurrentUser.HasPermission(permission);
            // Assert
            Assert.Equal(expected,result);
        }
        [Theory]
        [InlineData("CanAddClient", false)]
        [InlineData("CanManageUser", false)]
        [InlineData("CanShowClient", false)]
        [InlineData("CanUpdateClient", false)]
        [InlineData("CanTransaction", false)]
        [InlineData("CanFindDeleteClient", false)]
        public void HasPermission_WhenUserDoesNotHavePermission_ReturnsFalse( string permission, bool expected)
        {
            // Arrange
            clsUser user = new clsUser
            {
                CanAddClient = false,
                CanManageUser = false,
                CanShowClient = false,
                CanUpdateClient = false,
                CanTransaction = false,
                CanFindDeleteClient = false
            };

            clsCurrentUser.Login(user);

            // Act
            bool result = clsCurrentUser.HasPermission(permission);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
