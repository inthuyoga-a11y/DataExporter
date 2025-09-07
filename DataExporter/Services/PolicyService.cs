using DataExporter.Dtos;
using DataExporter.Model;
using Microsoft.EntityFrameworkCore;


namespace DataExporter.Services
{
    public class PolicyService
    {
        private ExporterDbContext _dbContext;

        public PolicyService(ExporterDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbContext.Database.EnsureCreated();
        }

        public async Task<bool> IsPolicyNumberUnique(string policyNumber)
        {
            return !await _dbContext.Policies.AnyAsync(p => p.PolicyNumber == policyNumber);
        }

       

        /// <summary>
        /// Creates a new policy from the DTO after validating policy number uniqueness and format.
        /// </summary>
        /// <param name="policy"></param>
        /// <returns>Returns a ReadPolicyDto representing the new policy, if succeeded. Returns null, otherwise.</returns>
        public async Task<ReadPolicyDto?> CreatePolicyAsync(CreatePolicyDto createPolicyDto)
        {
                try
                {                   

                    var policy = new Policy
                    {
                        PolicyNumber = createPolicyDto.PolicyNumber,
                        Premium = createPolicyDto.Premium,
                        StartDate = createPolicyDto.StartDate
                    };

                    _dbContext.Policies.Add(policy);
                    await _dbContext.SaveChangesAsync(); // Persist new policy

                    return new ReadPolicyDto
                    {
                        Id = policy.Id,
                        PolicyNumber = policy.PolicyNumber,
                        Premium = policy.Premium,
                        StartDate = policy.StartDate
                    };
                }
                catch (Exception ex)
                {
                    // Log exception 
                    Console.WriteLine($"Error in {nameof(CreatePolicyAsync)}: {ex.Message}");
                    return null; // Return null on failure
                }
            }

            /// <summary>
            /// Retrieves all policies.
            /// </summary>
            /// <returns>Returns a list of ReadPoliciesDto.</returns>
            public async Task<IList<ReadPolicyDto>> ReadPoliciesAsync()
            {
                //This will return empty list
                // return await Task.FromResult(new List<ReadPolicyDto>());
                //
                // which is better LinQ or Lamda => DefaultIfEmpty
                try
                {
                    var policyList = await _dbContext.Policies
                        .Select(x => new ReadPolicyDto
                        {
                            Id = x.Id,
                            PolicyNumber = x.PolicyNumber,
                            Premium = x.Premium,
                            StartDate = x.StartDate,
                        })
                        .ToListAsync();

                    return policyList; // Returns empty list if no records exist
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in {nameof(ReadPoliciesAsync)}: {ex.Message}");
                    return new List<ReadPolicyDto>(); // Return empty list on failure
                }

        }

        /// <summary>
        /// Retrieves a policy by id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Returns a ReadPolicyDto, or null if not found.</returns>
        public async Task<ReadPolicyDto?> ReadPolicyAsync(int id)
        {
            //var policy = await _dbContext.Policies.SingleAsync(x => x.Id == id);

            //if (policy == null) // throw error
            //{
            //    return null;
            //}

            //var policyDto = new ReadPolicyDto()
            //{
            //    Id = policy.Id,
            //    PolicyNumber = policy.PolicyNumber,
            //    Premium = policy.Premium,
            //    StartDate = policy.StartDate
            //};

            //FirstOrDefaultAsync  return null when no matching data found

            try
            {
                var policyDto = await _dbContext.Policies
                    .Where(x => x.Id == id)
                    .Select(x => new ReadPolicyDto
                    {
                        Id = x.Id,
                        PolicyNumber = x.PolicyNumber,
                        Premium = x.Premium,
                        StartDate = x.StartDate
                    })
                    .FirstOrDefaultAsync();

                return policyDto; // Returns null if not found
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in {nameof(ReadPolicyAsync)}: {ex.Message}");
                return null; // Return null on failure
            }
        }

        /// <summary>
        /// Retrieves policies between the specified dates, including their notes, and maps to ExportDto.
        /// </summary>
        /// <param name="startDate">Start date filter.</param>
        /// <param name="endDate">End date filter.</param>
        /// <returns>List of ExportDto objects.</returns>
        public async Task<List<ExportDto>> GetPoliciesWithNotesAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Get 
                var exportData = await _dbContext.Policies
                    .Where(p => p.StartDate >= startDate && p.StartDate <= endDate)
                    .Select(p => new ExportDto
                    {
                        PolicyNumber = p.PolicyNumber,
                        Premium = p.Premium,
                        StartDate = p.StartDate,
                        Notes = p.Notes.Select(n => n.Text) // gets only the Text field
                    })
                    .ToListAsync();

                return exportData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in {nameof(GetPoliciesWithNotesAsync)}: {ex.Message}");
                return new List<ExportDto>();
            }
        }


    }
}
