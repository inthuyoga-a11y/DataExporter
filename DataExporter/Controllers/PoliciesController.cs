using DataExporter.Dtos;
using DataExporter.Services;
using Microsoft.AspNetCore.Mvc;

namespace DataExporter.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PoliciesController : ControllerBase
    {
        private PolicyService _policyService;

        private readonly ILogger<PoliciesController> _logger; // Declare Log

        // Inject the logger and the service via constructor
        public PoliciesController(PolicyService policyService, ILogger<PoliciesController> logger)
        {
            _policyService = policyService;
            _logger = logger; //Initiate logger
        }


        /// <summary>
        /// Creates a new policy based on the provided DTO.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> PostPolicies([FromBody] CreatePolicyDto createPolicyDto)
        {
            // Check Model Validation
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {

                // Check uniqueness
                if (!await _policyService.IsPolicyNumberUnique(createPolicyDto.PolicyNumber))
                {
                    return StatusCode(500, $"Policy number already exists: {createPolicyDto.PolicyNumber}");
                }

                var readPolicyDto = await _policyService.CreatePolicyAsync(createPolicyDto);

                if (readPolicyDto == null)
                {
                    _logger.LogError("Failed to create policy with PolicyNumber: {PolicyNumber}", createPolicyDto.PolicyNumber);
                    return StatusCode(500, "Failed to create policy.");
                }

                _logger.LogInformation("Policy created successfully with ID: {PolicyId}", readPolicyDto.Id);

                // Return  get specify policyId parameter name to match GetPolicy route
                return CreatedAtAction(nameof(GetPolicy), new { policyId = readPolicyDto.Id }, readPolicyDto);
            }
            catch (Exception ex)// Exception handled and add in Log
            {
                _logger.LogError(ex, "Error occurred while creating policy with PolicyNumber: {PolicyNumber}", createPolicyDto.PolicyNumber);
                return StatusCode(500, "Internal server error while creating policy.");
            }
        }

        /// <summary>
        /// Retrieves a list of all policies.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPolicies()
        {
            try
            {
                var policies = await _policyService.ReadPoliciesAsync();
                return Ok(policies);
            }
            catch (Exception ex)// Exception handled and add in Log
            {
                _logger.LogError(ex, "Error occurred while retrieving all policies.");
                return StatusCode(500, "Internal server error while retrieving policies.");
            }
        }

        /// <summary>
        /// Retrieves a single policy by ID.
        /// </summary>
        [HttpGet("{policyId}")]
        public async Task<IActionResult> GetPolicy(int policyId)
        {
            // Validate ID
            if (policyId <= 0)
            {
                _logger.LogWarning("GetPolicy called with invalid policyId: {PolicyId}", policyId);
                return BadRequest("Invalid policy ID.");
            }

            try
            {
                var response = await _policyService.ReadPolicyAsync(policyId);

                // Return 404 if policy not found
                if (response == null)
                {
                    _logger.LogInformation("Policy not found with ID: {PolicyId}", policyId);
                    return NotFound();
                }

                return Ok(response);
            }
            catch (Exception ex)// Exception handled and add in Log
            {
                _logger.LogError(ex, "Error occurred while retrieving policy with ID: {PolicyId}", policyId);
                return StatusCode(500, "Internal server error while retrieving policy.");
            }
        }

        /// <summary>
        /// Exports policies and their notes between the specified dates.
        /// </summary>
        [HttpPost("ExportPolicies")]
        public async Task<IActionResult> ExportData([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            // Validate the input dates
            if (startDate > endDate)
            {
                _logger.LogWarning("ExportData called with startDate > endDate: {StartDate} - {EndDate}", startDate, endDate);
                return BadRequest("StartDate cannot be later than EndDate.");
            }

            try
            {
                // Adjust endDate to handles same-day queries
                endDate = endDate.Date.AddDays(1).AddMilliseconds(-1);


                var exportData = await _policyService.GetPoliciesWithNotesAsync(startDate, endDate);

                _logger.LogInformation("Exported {Count} policies from {StartDate} to {EndDate}", exportData.Count, startDate, endDate);

                // Return the data
                return Ok(exportData);
            }
            catch (Exception ex)// Exception handled and add in Log
            {

                _logger.LogError(ex, "Error occurred while exporting policies between {StartDate} and {EndDate}", startDate, endDate);
                return StatusCode(500, "Internal server error while exporting policies.");
            }
        }
    }
}
