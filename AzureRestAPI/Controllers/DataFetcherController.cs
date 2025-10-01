using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using ServiceLayer.Lib.IDataService;

namespace AzureRestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataFetcherController : ControllerBase
    {
        private readonly IService _dataFetcherService;
        private readonly ILogger<DataFetcherController> _logger;

        public DataFetcherController(IService dataFetcherService, ILogger<DataFetcherController> logger)
        {
            _dataFetcherService = dataFetcherService;
            _logger = logger;
        }

        [HttpPost(nameof(FetchAndStoreData))]
        public async Task<IActionResult> FetchAndStoreData([TimerTrigger("0 */5 * * * *")] TimerInfo myTimer)
        {
            try
            {
                await _dataFetcherService.Run(myTimer, null);

                return Ok("Data fetched and stored successfully!");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to fetch and store data: {ex.Message}");
                return StatusCode(500, "An error occurred while processing the request.");
            }
        }
    }
}
