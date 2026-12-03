using BankingBusiness;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Banking.Tests.UserTests
{
    public class UserTests
    {
        private readonly Mock<IUserData> _mockUserData;
        private readonly clsUser _userService;

        public UserTests()
        {
            _mockUserData = new Mock<IUserData>();
            _userService = new clsUser(_mockUserData.Object);
        }
        private DataTable CreateUserDataTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Username", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("EmailVerified", typeof(bool));
            table.Columns.Add("CreatedAt", typeof(DateTime));
            table.Columns.Add("IsActive", typeof(bool));

            table.Columns.Add("CanAddClient", typeof(bool));
            table.Columns.Add("CanManageUser", typeof(bool));
            table.Columns.Add("CanShowClient", typeof(bool));
            table.Columns.Add("CanUpdateClient", typeof(bool));
            table.Columns.Add("CanTransaction", typeof(bool));
            table.Columns.Add("CanFindDeleteClient", typeof(bool));

            return table;
        }
        [Fact]
        public void GetAllUsers_ReturnsUsers_WhenDataExists()
        {
            // Arrange
            DataTable table = CreateUserDataTable();

            table.Rows.Add(
                1, "TestUser", "test@example.com",
                true, DateTime.Now, true,
                true, false, true, false, true, false
            );

            _mockUserData
                .Setup(x => x.GetAllUsers())
                .Returns(table);

            // Act
            var result = _userService.GetAllUsers();

            // Assert
            Assert.Single(result);
            Assert.Equal(1, result[0].UserID);
            Assert.Equal("TestUser", result[0].Username);
            Assert.Equal("test@example.com", result[0].Email);
        }

        [Fact]
        public void GetAllUsers_ReturnsEmptyList_WhenNoUsersExist()
        {
            // Arrange
            _mockUserData
                .Setup(x => x.GetAllUsers())
                .Returns(CreateUserDataTable());

            // Act
            var result = _userService.GetAllUsers();

            // Assert
            Assert.Empty(result);
        }

        [Theory]
        [InlineData("", "password")]
        [InlineData(" ", "password")]
        [InlineData(null, "password")]
        [InlineData("test@example.com", "")]
        [InlineData("test@example.com", " ")]
        [InlineData("test@example.com", null)]
        public void Authenticate_ReturnsNull_WhenCredentialsAreInvalid(
            string email, string password)
        {
            // Act
            var result = _userService.Authenticate(email, password);

            // Assert
            Assert.Null(result);

            _mockUserData.Verify(
                x => x.AuthenticateUserByEmail(
                    It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public void Authenticate_ReturnsNull_WhenUserDoesNotExist()
        {
            // Arrange
            _mockUserData
                .Setup(x => x.AuthenticateUserByEmail(
                    "test@example.com", "password"))
                .Returns(CreateUserDataTable());

            // Act
            var result = _userService.Authenticate(
                "test@example.com", "password");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Authenticate_TrimsEmail_AndReturnsUser_WhenCredentialsAreValid()
        {
            // Arrange
            DataTable table = CreateUserDataTable();

            table.Rows.Add(
                1, "TestUser", "test@example.com",
                true, DateTime.Now, true,
                true, false, true, false, true, false
            );

            _mockUserData
                .Setup(x => x.AuthenticateUserByEmail(
                    "test@example.com", "password"))
                .Returns(table);

            // Act
            var result = _userService.Authenticate(
                " test@example.com ", "password");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.UserID);
            Assert.Equal("TestUser", result.Username);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GetUserByID_ReturnsNull_WhenIDIsInvalid(int userID)
        {
            // Act
            var result = _userService.GetUserByID(userID);

            // Assert
            Assert.Null(result);

            _mockUserData.Verify(
                x => x.GetUserByID(It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void GetUserByID_ReturnsNull_WhenUserDoesNotExist()
        {
            // Arrange
            _mockUserData
                .Setup(x => x.GetUserByID(1))
                .Returns(CreateUserDataTable());

            // Act
            var result = _userService.GetUserByID(1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserByID_ReturnsUser_WhenUserExists()
        {
            // Arrange
            DataTable table = CreateUserDataTable();

            table.Rows.Add(
                1, "TestUser", "test@example.com",
                true, DateTime.Now, true,
                true, false, true, false, true, false
            );

            _mockUserData
                .Setup(x => x.GetUserByID(1))
                .Returns(table);

            // Act
            var result = _userService.GetUserByID(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.UserID);
            Assert.Equal("TestUser", result.Username);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteUser_ReturnsFalse_WhenIDIsInvalid(int userID)
        {
            // Act
            bool result = _userService.DeleteUser(userID);

            // Assert
            Assert.False(result);

            _mockUserData.Verify(
                x => x.DeleteUser(It.IsAny<int>()),
                Times.Never);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void DeleteUser_ReturnsDataAccessResult(bool expected)
        {
            // Arrange
            _mockUserData
                .Setup(x => x.DeleteUser(1))
                .Returns(expected);

            // Act
            bool result = _userService.DeleteUser(1);

            // Assert
            Assert.Equal(expected, result);
            _mockUserData.Verify(x => x.DeleteUser(1), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void GetUserByEmail_ReturnsEmptyTable_WhenEmailIsInvalid(
            string email)
        {
            // Act
            DataTable result = _userService.GetUserByEmail(email);

            // Assert
            Assert.Empty(result.Rows);

            _mockUserData.Verify(
                x => x.GetUserByEmail(It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public void GetUserByEmail_TrimsEmail_BeforeCallingDataAccess()
        {
            // Arrange
            DataTable expected = CreateUserDataTable();

            _mockUserData
                .Setup(x => x.GetUserByEmail("test@example.com"))
                .Returns(expected);

            // Act
            DataTable result = _userService.GetUserByEmail(
                " test@example.com ");

            // Assert
            Assert.Same(expected, result);
            _mockUserData.Verify(
                x => x.GetUserByEmail("test@example.com"),
                Times.Once);
        }

    }
}
