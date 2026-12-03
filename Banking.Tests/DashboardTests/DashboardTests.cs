
using BankingBusiness;
using Moq;
using System;
using System.Data;
using Xunit;

namespace Banking.Tests.DashboardTests
{
    public class DashboardTests
    {
        private readonly Mock<IDashboardData> _mockDashboardData;
        private readonly clsDashboard _dashboardService;

        public DashboardTests()
        {
            _mockDashboardData = new Mock<IDashboardData>();

            _dashboardService = new clsDashboard(
                _mockDashboardData.Object);
        }

        // =========================================
        // GetTotalUsers Tests
        // =========================================

        [Theory]
        [InlineData(0)]
        [InlineData(10)]
        [InlineData(100)]
        public void GetTotalUsers_ReturnsDataAccessResult(int expected)
        {
            // Arrange
            _mockDashboardData
                .Setup(x => x.GetTotalUsers())
                .Returns(expected);

            // Act
            int result = _dashboardService.GetTotalUsers();

            // Assert
            Assert.Equal(expected, result);

            _mockDashboardData.Verify(
                x => x.GetTotalUsers(),
                Times.Once);
        }

        // =========================================
        // GetTotalClients Tests
        // =========================================

        [Theory]
        [InlineData(0)]
        [InlineData(25)]
        [InlineData(150)]
        public void GetTotalClients_ReturnsDataAccessResult(int expected)
        {
            // Arrange
            _mockDashboardData
                .Setup(x => x.GetTotalClients())
                .Returns(expected);

            // Act
            int result = _dashboardService.GetTotalClients();

            // Assert
            Assert.Equal(expected, result);

            _mockDashboardData.Verify(
                x => x.GetTotalClients(),
                Times.Once);
        }

        // =========================================
        // GetTotalTransactions Tests
        // =========================================

        [Theory]
        [InlineData(0)]
        [InlineData(50)]
        [InlineData(500)]
        public void GetTotalTransactions_ReturnsDataAccessResult(int expected)
        {
            // Arrange
            _mockDashboardData
                .Setup(x => x.GetTotalTransactions())
                .Returns(expected);

            // Act
            int result = _dashboardService.GetTotalTransactions();

            // Assert
            Assert.Equal(expected, result);

            _mockDashboardData.Verify(
                x => x.GetTotalTransactions(),
                Times.Once);
        }

        // =========================================
        // GetTotalBalance Tests
        // =========================================

        [Theory]
        [InlineData(0.00)]
        [InlineData(1500.50)]
        [InlineData(25000.75)]
        public void GetTotalBalance_ReturnsDataAccessResult(decimal expected)
        {
            // Arrange
            _mockDashboardData
                .Setup(x => x.GetTotalBalance())
                .Returns(expected);

            // Act
            decimal result = _dashboardService.GetTotalBalance();

            // Assert
            Assert.Equal(expected, result);

            _mockDashboardData.Verify(
                x => x.GetTotalBalance(),
                Times.Once);
        }

        // =========================================
        // GetRecentTransactions Tests
        // =========================================

        [Fact]
        public void GetRecentTransactions_ReturnsDataTable()
        {
            // Arrange
            DataTable expected = CreateRecentTransactionsTable();

            _mockDashboardData
                .Setup(x => x.GetRecentTransactions())
                .Returns(expected);

            // Act
            DataTable result = _dashboardService.GetRecentTransactions();

            // Assert
            Assert.Same(expected, result);

            _mockDashboardData.Verify(
                x => x.GetRecentTransactions(),
                Times.Once);
        }

        // =========================================
        // GetTransactionSummary Tests
        // =========================================

        [Fact]
        public void GetTransactionSummary_ReturnsDataTable()
        {
            // Arrange
            DataTable expected = CreateTransactionSummaryTable();

            _mockDashboardData
                .Setup(x => x.GetTransactionSummary())
                .Returns(expected);

            // Act
            DataTable result = _dashboardService.GetTransactionSummary();

            // Assert
            Assert.Same(expected, result);

            _mockDashboardData.Verify(
                x => x.GetTransactionSummary(),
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
                () => new clsDashboard(null));
        }

        // =========================================
        // Helpers
        // =========================================

        private DataTable CreateRecentTransactionsTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Client", typeof(string));
            table.Columns.Add("Transaction", typeof(string));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("Date", typeof(DateTime));

            table.Rows.Add(
                "Test Client",
                "Deposit",
                500m,
                DateTime.Now);

            return table;
        }

        private DataTable CreateTransactionSummaryTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("TypeName", typeof(string));
            table.Columns.Add("TransactionCount", typeof(int));

            table.Rows.Add("Deposit", 10);
            table.Rows.Add("Withdrawal", 5);

            return table;
        }
    }
}
