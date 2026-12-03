
using BankingBusiness;
using Moq;
using System;
using System.Data;
using Xunit;

namespace Banking.Tests.TransactionTests
{
    public class clsBankTransactionTests
    {
        private readonly Mock<IBankTransactionData> _mockBankTransactionData;
        private readonly clsBankTransaction _bankTransactionService;

        public clsBankTransactionTests()
        {
            _mockBankTransactionData = new Mock<IBankTransactionData>();

            _bankTransactionService = new clsBankTransaction(
                _mockBankTransactionData.Object);
        }

        // =========================================
        // GetAllBankTransaction Tests
        // =========================================

        [Fact]
        public void GetAllBankTransaction_ReturnsDataTable()
        {
            // Arrange
            DataTable expected = CreateTransactionDataTable();

            _mockBankTransactionData
                .Setup(x => x.GetAllBankTransaction())
                .Returns(expected);

            // Act
            DataTable result =
                _bankTransactionService.GetAllBankTransaction();

            // Assert
            Assert.Same(expected, result);

            _mockBankTransactionData.Verify(
                x => x.GetAllBankTransaction(),
                Times.Once);
        }

        // =========================================
        // GetTransactionsByUserID Tests
        // =========================================

        [Fact]
        public void GetTransactionsByUserID_ReturnsDataTable()
        {
            // Arrange
            DataTable expected = CreateTransactionDataTable();

            _mockBankTransactionData
                .Setup(x => x.GetTransactionsByUserID(1))
                .Returns(expected);

            // Act
            DataTable result =
                _bankTransactionService.GetTransactionsByUserID(1);

            // Assert
            Assert.Same(expected, result);

            _mockBankTransactionData.Verify(
                x => x.GetTransactionsByUserID(1),
                Times.Once);
        }

        // =========================================
        // GetTransactionsByAccount Tests
        // =========================================

        [Fact]
        public void GetTransactionsByAccount_ReturnsDataTable()
        {
            // Arrange
            DataTable expected = CreateTransactionDataTable();

            _mockBankTransactionData
                .Setup(x => x.GetTransactionsByAccount("ACC001"))
                .Returns(expected);

            // Act
            DataTable result =
                _bankTransactionService.GetTransactionsByAccount("ACC001");

            // Assert
            Assert.Same(expected, result);

            _mockBankTransactionData.Verify(
                x => x.GetTransactionsByAccount("ACC001"),
                Times.Once);
        }

        // =========================================
        // AddNewTransaction Tests
        // =========================================

        [Theory]
        [InlineData(1)]
        [InlineData(25)]
        [InlineData(-1)]
        public void AddNewTransaction_ReturnsDataAccessResult(int expected)
        {
            // Arrange
            DateTime transactionDate = DateTime.Now;

            _mockBankTransactionData
                .Setup(x => x.AddNewTransaction(
                    1,
                    500m,
                    1500m,
                    transactionDate,
                    "Test transaction",
                    "ACC001",
                    "ACC002",
                    1))
                .Returns(expected);

            // Act
            int result = _bankTransactionService.AddNewTransaction(
                1,
                500m,
                1500m,
                transactionDate,
                "Test transaction",
                "ACC001",
                "ACC002",
                1);

            // Assert
            Assert.Equal(expected, result);

            _mockBankTransactionData.Verify(
                x => x.AddNewTransaction(
                    1,
                    500m,
                    1500m,
                    transactionDate,
                    "Test transaction",
                    "ACC001",
                    "ACC002",
                    1),
                Times.Once);
        }

        // =========================================
        // GetTransactionInfoByID Tests
        // =========================================

        [Fact]
        public void GetTransactionInfoByID_ReturnsTrue_AndUpdatesRefParameters()
        {
            // Arrange
            int transactionTypeID = 0;
            decimal amount = 0m;
            decimal balanceAfter = 0m;
            DateTime transactionDate = DateTime.MinValue;
            string description = null;
            string fromAccount = null;
            string toAccount = null;
            int userID = 0;

            DateTime expectedDate = new DateTime(2026, 1, 15);

            _mockBankTransactionData
                .Setup(x => x.GetTransactionInfoByID(
                    1,
                    ref It.Ref<int>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<DateTime>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<int>.IsAny))
                .Callback(new GetTransactionInfoCallback(
                    (int id,
                    ref int typeID,
                    ref decimal transactionAmount,
                    ref decimal balance,
                    ref DateTime date,
                    ref string transactionDescription,
                    ref string sender,
                    ref string receiver,
                    ref int transactionUserID) =>
                    {
                        typeID = 1;
                        transactionAmount = 500m;
                        balance = 1500m;
                        date = expectedDate;
                        transactionDescription = "Test transaction";
                        sender = "ACC001";
                        receiver = "ACC002";
                        transactionUserID = 1;
                    }))
                .Returns(true);

            // Act
            bool result = _bankTransactionService.GetTransactionInfoByID(
                1,
                ref transactionTypeID,
                ref amount,
                ref balanceAfter,
                ref transactionDate,
                ref description,
                ref fromAccount,
                ref toAccount,
                ref userID);

            // Assert
            Assert.True(result);

            Assert.Equal(1, transactionTypeID);
            Assert.Equal(500m, amount);
            Assert.Equal(1500m, balanceAfter);
            Assert.Equal(expectedDate, transactionDate);
            Assert.Equal("Test transaction", description);
            Assert.Equal("ACC001", fromAccount);
            Assert.Equal("ACC002", toAccount);
            Assert.Equal(1, userID);

            _mockBankTransactionData.Verify(
                x => x.GetTransactionInfoByID(
                    1,
                    ref It.Ref<int>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<DateTime>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<int>.IsAny),
                Times.Once);
        }

        [Fact]
        public void GetTransactionInfoByID_ReturnsFalse_WhenTransactionDoesNotExist()
        {
            // Arrange
            int transactionTypeID = 0;
            decimal amount = 0m;
            decimal balanceAfter = 0m;
            DateTime transactionDate = DateTime.MinValue;
            string description = null;
            string fromAccount = null;
            string toAccount = null;
            int userID = 0;

            _mockBankTransactionData
                .Setup(x => x.GetTransactionInfoByID(
                    999,
                    ref It.Ref<int>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<DateTime>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<int>.IsAny))
                .Returns(false);

            // Act
            bool result = _bankTransactionService.GetTransactionInfoByID(
                999,
                ref transactionTypeID,
                ref amount,
                ref balanceAfter,
                ref transactionDate,
                ref description,
                ref fromAccount,
                ref toAccount,
                ref userID);

            // Assert
            Assert.False(result);

            _mockBankTransactionData.Verify(
                x => x.GetTransactionInfoByID(
                    999,
                    ref It.Ref<int>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<decimal>.IsAny,
                    ref It.Ref<DateTime>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<string>.IsAny,
                    ref It.Ref<int>.IsAny),
                Times.Once);
        }

        // =========================================
        // Constructor Tests
        // =========================================

        [Fact]
        public void Constructor_ThrowsArgumentNullException_WhenDependencyIsNull()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(
                () => new clsBankTransaction(null));
        }

        // =========================================
        // Helper
        // =========================================

        private DataTable CreateTransactionDataTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("TransactionID", typeof(int));
            table.Columns.Add("TransactionTypeID", typeof(int));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("BalanceAfter", typeof(decimal));
            table.Columns.Add("TransactionDate", typeof(DateTime));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("FromAccount", typeof(string));
            table.Columns.Add("ToAccount", typeof(string));
            table.Columns.Add("UserID", typeof(int));

            return table;
        }

        // Custom delegate required for Moq callbacks with ref parameters.
        private delegate void GetTransactionInfoCallback(
            int transactionID,
            ref int transactionTypeID,
            ref decimal amount,
            ref decimal balanceAfter,
            ref DateTime transactionDate,
            ref string description,
            ref string fromAccount,
            ref string toAccount,
            ref int userID);
    }
}
