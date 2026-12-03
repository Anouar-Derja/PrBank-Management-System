
using BankingBusiness;
using Moq;
using System;
using System.Data;
using Xunit;

namespace Banking.Tests.TransactionTests
{
    public class TransactionTypeTests
    {
        private readonly Mock<ITransactionData> _mockTransactionData;
        private readonly clsTransactionType _transactionService;

        public TransactionTypeTests()
        {
            _mockTransactionData = new Mock<ITransactionData>();

            _transactionService = new clsTransactionType(
                _mockTransactionData.Object);
        }

        // ==============================
        // ProcessDeposit Tests
        // ==============================

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ProcessDeposit_ReturnsDataAccessResult(bool expected)
        {
            // Arrange
            _mockTransactionData
                .Setup(x => x.ProcessDeposit(
                    "ACC001", 500m, "Test deposit", 1))
                .Returns(expected);

            // Act
            bool result = _transactionService.ProcessDeposit(
                "ACC001", 500m, "Test deposit", 1);

            // Assert
            Assert.Equal(expected, result);

            _mockTransactionData.Verify(
                x => x.ProcessDeposit(
                    "ACC001", 500m, "Test deposit", 1),
                Times.Once);
        }

        // ==============================
        // ProcessWithdrawal Tests
        // ==============================

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ProcessWithdrawal_ReturnsDataAccessResult(bool expected)
        {
            // Arrange
            _mockTransactionData
                .Setup(x => x.ProcessWithdrawal(
                    "ACC001", 200m, "Test withdrawal", 1))
                .Returns(expected);

            // Act
            bool result = _transactionService.ProcessWithdrawal(
                "ACC001", 200m, "Test withdrawal", 1);

            // Assert
            Assert.Equal(expected, result);

            _mockTransactionData.Verify(
                x => x.ProcessWithdrawal(
                    "ACC001", 200m, "Test withdrawal", 1),
                Times.Once);
        }

        // ==============================
        // TransferFunds Tests
        // ==============================

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void TransferFunds_ReturnsDataAccessResult(bool expected)
        {
            // Arrange
            _mockTransactionData
                .Setup(x => x.TransferFunds(
                    "ACC001",
                    "ACC002",
                    300m,
                    "Test transfer",
                    1,
                    3,
                    4))
                .Returns(expected);

            // Act
            bool result = _transactionService.TransferFunds(
                "ACC001",
                "ACC002",
                300m,
                "Test transfer",
                1);

            // Assert
            Assert.Equal(expected, result);

            _mockTransactionData.Verify(
                x => x.TransferFunds(
                    "ACC001",
                    "ACC002",
                    300m,
                    "Test transfer",
                    1,
                    3,
                    4),
                Times.Once);
        }

        // ==============================
        // GetTransactionByID Tests
        // ==============================

        [Fact]
        public void GetTransactionByID_ReturnsTransaction_WhenFound()
        {
            // Arrange
            DataTable table = new DataTable();
            table.Columns.Add("TransactionID", typeof(int));
            table.Rows.Add(1);

            DataRow expected = table.Rows[0];

            _mockTransactionData
                .Setup(x => x.GetTransactionByID(1))
                .Returns(expected);

            // Act
            DataRow result = _transactionService.GetTransactionByID(1);

            // Assert
            Assert.NotNull(result);
            Assert.Same(expected, result);
            Assert.Equal(1, result["TransactionID"]);

            _mockTransactionData.Verify(
                x => x.GetTransactionByID(1),
                Times.Once);
        }

        [Fact]
        public void GetTransactionByID_ReturnsNull_WhenNotFound()
        {
            // Arrange
            _mockTransactionData
                .Setup(x => x.GetTransactionByID(999))
                .Returns((DataRow)null);

            // Act
            DataRow result = _transactionService.GetTransactionByID(999);

            // Assert
            Assert.Null(result);

            _mockTransactionData.Verify(
                x => x.GetTransactionByID(999),
                Times.Once);
        }

        // ==============================
        // Constructor Tests
        // ==============================

        [Fact]
        public void Constructor_ThrowsArgumentNullException_WhenDependencyIsNull()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(
                () => new clsTransactionType(null));
        }
    }
}
