using BankingBusiness;
using Moq;
using System;
using System.Data;
using Xunit;

namespace Banking.Tests.CustomerTests
{
    public class CustomerTests
    {
        private readonly Mock<ICustomerData> _mockCustomerData;
        private readonly clsCustomer _customerService;

        public CustomerTests()
        {
            _mockCustomerData = new Mock<ICustomerData>();
            _customerService = new clsCustomer(_mockCustomerData.Object);
            clsCurrentUser.Logout();
        }
        public void Dispose()
        {
            clsCurrentUser.Logout();
        }

        // Test 1: User has permission
        [Fact]
        public void GetAllCustomers_WhenUserHasPermission_ReturnsData()
        {
            // Arrange
            clsCurrentUser.Login(new clsUser
            {
                CanShowClient = true
            });

            DataTable expectedData = new DataTable();

            _mockCustomerData
                .Setup(x => x.GetAllCustomers())
                .Returns(expectedData);

            // Act
            DataTable result = _customerService.GetAllCustomers();

            // Assert
            Assert.Same(expectedData, result);

            _mockCustomerData.Verify(
                x => x.GetAllCustomers(),
                Times.Once());
        }

        // Test 2: User does not have permission
        [Fact]
        public void GetAllCustomers_WhenUserDoesNotHavePermission_ThrowsException()
        {
            // Arrange
            clsCurrentUser.Login(new clsUser
            {
                CanShowClient = false
            });

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.GetAllCustomers());

            _mockCustomerData.Verify(
                x => x.GetAllCustomers(),
                Times.Never());
        }
        [Fact]
        public void FindCustomer_WhenUserHasPermission_ReturnsData()
        {
            // Arrange
            clsCurrentUser.Login(new clsUser
            {
                CanFindDeleteClient = true
            });

            DataTable expectedData = new DataTable();

            _mockCustomerData
                .Setup(x => x.FindCustomer("TestName", "FirstName"))
                .Returns(expectedData);

            // Act
            DataTable result = _customerService.FindCustomer("TestName", "FirstName");

            // Assert
            Assert.Same(expectedData, result);

            _mockCustomerData.Verify(
                x => x.FindCustomer("TestName", "FirstName"),
                Times.Once());
        }

        [Fact]
        public void FindCustomer_WhenUserDoesNotHavePermission_ThrowsException()
        {
            // Arrange
            clsCurrentUser.Login(new clsUser
            {
                CanFindDeleteClient = false
            });

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.FindCustomer("TestName", "FirstName"));

            _mockCustomerData.Verify(
                x => x.FindCustomer(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never());
        }
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void DeleteCustomer_WhenUserHasPermission_ReturnsExpectedResult(
    bool expectedResult)
        {
            // Arrange
            clsCurrentUser.Login(new clsUser
            {
                CanFindDeleteClient = true
            });

            int customerID = 10;

            _mockCustomerData
                .Setup(x => x.DeleteCustomer(customerID))
                .Returns(expectedResult);

            // Act
            bool result = _customerService.DeleteCustomer(customerID);

            // Assert
            Assert.Equal(expectedResult, result);

            _mockCustomerData.Verify(
                x => x.DeleteCustomer(customerID),
                Times.Once());
        }

        [Fact]
        public void DeleteCustomer_WhenUserDoesNotHavePermission_ThrowsException()
        {
            // Arrange
            clsCurrentUser.Login(new clsUser
            {
                CanFindDeleteClient = false
            });

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.DeleteCustomer(10));

            _mockCustomerData.Verify(
                x => x.DeleteCustomer(It.IsAny<int>()),
                Times.Never());
        }
        [Theory]
        [InlineData(1)]
        [InlineData(0)]
        public void AddNewCustomer_WhenUserHasPermission_ReturnsExpectedID(int expectedID)
        {
            // Arrange
            clsCurrentUser.Login(new clsUser { CanAddClient = true });

            _mockCustomerData
                .Setup(x => x.AddNewCustomer(
                    "ACC001", "1234", "Test", "User", "0600000000",
                    new DateTime(2000, 1, 1), 1000m, "Active",
                    new DateTime(2026, 1, 1), 1))
                .Returns(expectedID);

            // Act
            int result = _customerService.AddNewCustomer(
                "ACC001", "1234", "Test", "User", "0600000000",
                new DateTime(2000, 1, 1), 1000m, "Active",
                new DateTime(2026, 1, 1), 1);

            // Assert
            Assert.Equal(expectedID, result);
            _mockCustomerData.Verify(
                x => x.AddNewCustomer(
                    "ACC001", "1234", "Test", "User", "0600000000",
                    new DateTime(2000, 1, 1), 1000m, "Active",
                    new DateTime(2026, 1, 1), 1),
                Times.Once());
        }

        [Fact]
        public void AddNewCustomer_WhenUserDoesNotHavePermission_ThrowsException()
        {
            clsCurrentUser.Login(new clsUser { CanAddClient = false });

            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.AddNewCustomer(
                    "ACC001", "1234", "Test", "User", "0600000000",
                    new DateTime(2000, 1, 1), 1000m, "Active",
                    new DateTime(2026, 1, 1), 1));

            _mockCustomerData.Verify(
                x => x.AddNewCustomer(
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<DateTime>(),
                    It.IsAny<decimal>(), It.IsAny<string>(),
                    It.IsAny<DateTime>(), It.IsAny<int>()),
                Times.Never());
        }
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void UpdateCustomer_WhenUserHasPermission_ReturnsExpectedResult(bool expected)
        {
            // Arrange
            clsCurrentUser.Login(new clsUser { CanUpdateClient = true });

            _mockCustomerData
                .Setup(x => x.UpdateCustomer(
                    1, "Test", "User", "0600000000",
                    new DateTime(2000, 1, 1), "Active"))
                .Returns(expected);

            // Act
            bool result = _customerService.UpdateCustomer(
                1, "Test", "User", "0600000000",
                new DateTime(2000, 1, 1), "Active");

            // Assert
            Assert.Equal(expected, result);

            _mockCustomerData.Verify(
                x => x.UpdateCustomer(
                    1, "Test", "User", "0600000000",
                    new DateTime(2000, 1, 1), "Active"),
                Times.Once());
        }

        [Fact]
        public void UpdateCustomer_WhenUserDoesNotHavePermission_ThrowsException()
        {
            clsCurrentUser.Login(new clsUser { CanUpdateClient = false });

            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.UpdateCustomer(
                    1, "Test", "User", "0600000000",
                    new DateTime(2000, 1, 1), "Active"));

            _mockCustomerData.Verify(
                x => x.UpdateCustomer(
                    It.IsAny<int>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<DateTime>(), It.IsAny<string>()),
                Times.Never());
        }
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void UpdateAccountBalance_WhenUserHasPermission_ReturnsExpectedResult(bool expected)
        {
            clsCurrentUser.Login(new clsUser { CanTransaction = true });

            _mockCustomerData
                .Setup(x => x.UpdateAccountBalance(1, 5000m))
                .Returns(expected);

            bool result = _customerService.UpdateAccountBalance(1, 5000m);

            Assert.Equal(expected, result);

            _mockCustomerData.Verify(
                x => x.UpdateAccountBalance(1, 5000m),
                Times.Once());
        }

        [Fact]
        public void UpdateAccountBalance_WhenUserDoesNotHavePermission_ThrowsException()
        {
            clsCurrentUser.Login(new clsUser { CanTransaction = false });

            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.UpdateAccountBalance(1, 5000m));

            _mockCustomerData.Verify(
                x => x.UpdateAccountBalance(It.IsAny<int>(), It.IsAny<decimal>()),
                Times.Never());
        }
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void DoesCustomerExist_WhenUserHasPermission_ReturnsExpectedResult(bool expected)
        {
            clsCurrentUser.Login(new clsUser { CanShowClient = true });

            _mockCustomerData
                .Setup(x => x.DoesCustomerExist(1))
                .Returns(expected);

            bool result = _customerService.DoesCustomerExist(1);

            Assert.Equal(expected, result);

            _mockCustomerData.Verify(
                x => x.DoesCustomerExist(1),
                Times.Once());
        }

        [Fact]
        public void DoesCustomerExist_WhenUserDoesNotHavePermission_ThrowsException()
        {
            clsCurrentUser.Login(new clsUser { CanShowClient = false });

            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.DoesCustomerExist(1));

            _mockCustomerData.Verify(
                x => x.DoesCustomerExist(It.IsAny<int>()),
                Times.Never());
        }
        [Fact]
        public void GetCustomerByAccountNumber_WhenUserHasPermission_ReturnsData()
        {
            clsCurrentUser.Login(new clsUser { CanShowClient = true });

            DataTable expectedData = new DataTable();

            _mockCustomerData
                .Setup(x => x.GetCustomerByAccountNumber("ACC001"))
                .Returns(expectedData);

            DataTable result =
                _customerService.GetCustomerByAccountNumber("ACC001");

            Assert.Same(expectedData, result);

            _mockCustomerData.Verify(
                x => x.GetCustomerByAccountNumber("ACC001"),
                Times.Once());
        }

        [Fact]
        public void GetCustomerByAccountNumber_WhenUserDoesNotHavePermission_ThrowsException()
        {
            clsCurrentUser.Login(new clsUser { CanShowClient = false });

            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.GetCustomerByAccountNumber("ACC001"));

            _mockCustomerData.Verify(
                x => x.GetCustomerByAccountNumber(It.IsAny<string>()),
                Times.Never());
        }
        [Fact]
        public void GetCustomerInfoByID_WhenUserDoesNotHavePermission_ThrowsException()
        {
            clsCurrentUser.Login(new clsUser { CanShowClient = false });

            string accountNumber = "";
            string pinCode = "";
            string firstName = "";
            string lastName = "";
            string phone = "";
            DateTime dateOfBirth = DateTime.MinValue;
            decimal balance = 0;
            string status = "";
            DateTime createdAt = DateTime.MinValue;
            int userID = 0;

            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.GetCustomerInfoByID(
                    1, ref accountNumber, ref pinCode, ref firstName,
                    ref lastName, ref phone, ref dateOfBirth,
                    ref balance, ref status, ref createdAt, ref userID));

            _mockCustomerData.Verify(
                x => x.GetCustomerInfoByID(
                    It.IsAny<int>(), ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny, ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny, ref It.Ref<string>.IsAny,
                    ref It.Ref<DateTime>.IsAny, ref It.Ref<decimal>.IsAny,
                    ref It.Ref<string>.IsAny, ref It.Ref<DateTime>.IsAny,
                    ref It.Ref<int>.IsAny),
                Times.Never());
        }

        [Fact]
        public void GetCustomerInfoByAccountNumber_WhenUserDoesNotHavePermission_ThrowsException()
        {
            clsCurrentUser.Login(new clsUser { CanShowClient = false });

            int customerID = 0;
            string pinCode = "";
            string firstName = "";
            string lastName = "";
            string phone = "";
            DateTime dateOfBirth = DateTime.MinValue;
            decimal balance = 0;
            string status = "";
            DateTime createdAt = DateTime.MinValue;
            int userID = 0;

            Assert.Throws<UnauthorizedAccessException>(
                () => _customerService.GetCustomerInfoByAccountNumber(
                    "ACC001", ref customerID, ref pinCode, ref firstName,
                    ref lastName, ref phone, ref dateOfBirth,
                    ref balance, ref status, ref createdAt, ref userID));

            _mockCustomerData.Verify(
                x => x.GetCustomerInfoByAccountNumber(
                    It.IsAny<string>(), ref It.Ref<int>.IsAny,
                    ref It.Ref<string>.IsAny, ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny, ref It.Ref<string>.IsAny,
                    ref It.Ref<DateTime>.IsAny, ref It.Ref<decimal>.IsAny,
                    ref It.Ref<string>.IsAny, ref It.Ref<DateTime>.IsAny,
                    ref It.Ref<int>.IsAny),
                Times.Never());
        }
    }
}
