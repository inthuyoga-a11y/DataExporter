using DataExporter;
using DataExporter.Dtos;
using DataExporter.Model;
using DataExporter.Services;
using Microsoft.EntityFrameworkCore;

namespace DataExporterTest.Tests
{
    public class PolicyServiceTests : IDisposable
    {
        private readonly ExporterDbContext _context;
        private readonly PolicyService _service;

        public PolicyServiceTests()
        {
            var options = new DbContextOptionsBuilder<ExporterDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ExporterDbContext(options);
            _service = new PolicyService(_context);
        }

        [Fact]
        public async Task CreatePolicyAsync_WithValidData_ReturnsReadPolicyDto()
        {
            // Arrange
            var createDto = new CreatePolicyDto
            {
                PolicyNumber = "HSCX1010",
                Premium = 100.50m,
                StartDate = DateTime.Today
            };

            // Act
            var result = await _service.CreatePolicyAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createDto.PolicyNumber, result.PolicyNumber);
            Assert.Equal(createDto.Premium, result.Premium);
            Assert.Equal(createDto.StartDate, result.StartDate);
        }

        [Fact]
        public async Task ReadPoliciesAsync_WhenPoliciesExist_ReturnsList()
        {
            
            await ClearDatabaseAsync();
            await AddTestPolicyAsync("HSCX1010");

           
            var result = await _service.ReadPoliciesAsync();

            
            var policy = Assert.Single(result);
            Assert.Equal("HSCX1010", policy.PolicyNumber);
        }

        [Fact]
        public async Task ReadPoliciesAsync_WhenDatabaseEmpty_ReturnsEmptyList()
        {
            // To Clear Table
           await ClearDatabaseAsync();


            var result = await _service.ReadPoliciesAsync();
           
            Assert.Empty(result);
        }

        [Fact]
        public async Task ReadPolicyAsync_WhenIdExists_ReturnsPolicyDto()
        {
            
            var policy = await AddTestPolicyAsync("HSCX1010");

            
            var result = await _service.ReadPolicyAsync(policy.Id);

            
            Assert.NotNull(result);
            Assert.Equal(policy.PolicyNumber, result.PolicyNumber);
        }

        [Fact]
        public async Task ReadPolicyAsync_WhenIdDoesNotExist_ReturnsNull()
        {
           
            var result = await _service.ReadPolicyAsync(999);

           
            Assert.Null(result);
        }

        [Fact]
        public async Task GetPoliciesWithNotesAsync_WhenWithinDateRange_ReturnsPoliciesAndNotes()
        {
           
            await ClearDatabaseAsync();
            
            var startDate = DateTime.Today;
            var endDate = DateTime.Today.AddDays(1).AddMilliseconds(-1);
            
            var policy = new Policy
            {
                PolicyNumber = "HSCX1010",
                Premium = 100,
                StartDate = DateTime.Today,
                Notes = new List<Note>
                {
                    new Note { Text = "Test Note 1" },
                    new Note { Text = "Test Note 2" }
                }
            };

            _context.Policies.Add(policy);
            await _context.SaveChangesAsync();

            var result = await _service.GetPoliciesWithNotesAsync(startDate, endDate);

           
            var exportDto = Assert.Single(result);
            Assert.Equal("HSCX1010", exportDto.PolicyNumber);
            Assert.Equal(2, exportDto.Notes?.Count() ?? 0);
            Assert.Contains("Test Note 1", exportDto.Notes);
            Assert.Contains("Test Note 2", exportDto.Notes);
        }

        [Fact]
        public async Task GetPoliciesWithNotesAsync_WhenOutsideDateRange_ReturnsEmptyList()
        {

            var startDate = DateTime.Today.AddDays(-10);
            var endDate = DateTime.Today.AddDays(-5);

            await AddTestPolicyAsync("HSCX1010", DateTime.Today);

            // Act
            var result = await _service.GetPoliciesWithNotesAsync(startDate, endDate);

            // Assert
            Assert.Empty(result);
        }

        #region Helpers

        private async Task ClearDatabaseAsync()
        {
            _context.Notes.RemoveRange(_context.Notes);
            _context.Policies.RemoveRange(_context.Policies);
            await _context.SaveChangesAsync();
        }

        private async Task<Policy> AddTestPolicyAsync(string policyNumber, DateTime? startDate = null)
        {
            var policy = new Policy
            {
                PolicyNumber = policyNumber,
                Premium = 100.50m,
                StartDate = startDate ?? DateTime.Today
            };

            _context.Policies.Add(policy);
            await _context.SaveChangesAsync();
            return policy;
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        #endregion
    }
}
