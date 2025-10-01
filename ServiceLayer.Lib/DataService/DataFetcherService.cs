using DAL.Lib.IRepository;
using DAL.Lib.Model;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using ServiceLayer.Lib.IDataService;
using System.Text.Json;

namespace ServiceLayer.Lib.DataService
{
    public class DataFetcherService : IService
    {
        private readonly IDataFetcher _repositoryDataFetcher;
        private readonly ILogger _logger;

        public DataFetcherService(IDataFetcher repositoryDataFetcher, ILogger<DataFetcherService> logger)
        {
            _repositoryDataFetcher = repositoryDataFetcher;
            _logger = logger;
        }
        public async Task<FetchedData> FetchDataFromAPI(string apiUrl)
        {
            try
            {
                string jsonData = await _repositoryDataFetcher.FetchDataFromAPI(apiUrl);
                if (string.IsNullOrEmpty(jsonData))
                {
                    _logger.LogWarning("Received empty data from the API.");
                    return null;
                }

                FetchedData fetchedData = JsonSerializer.Deserialize<FetchedData>(jsonData);
                return fetchedData;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to fetch data from the API: {ex.Message}");
                throw;
            }
        }

        public async Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo myTimer, ILogger logger)
        {
            _logger.LogInformation($"DataFetcherService executed at: {DateTime.Now}");

            string apiUrl = "https://api/task/"; // need actual API URL

            try
            {
                FetchedData fetchedData = await FetchDataFromAPI(apiUrl);

                if (fetchedData != null)
                {
                    await StoreDataInBlobStorage(fetchedData);
                }
                else
                {
                    _logger.LogWarning("Failed to fetch data from the API.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to run DataFetcherService: {ex.Message}");
                throw;
            }
        }

        public Task StoreDataInBlobStorage(FetchedData fetchedDataModel)
        {
            try
            {
                return _repositoryDataFetcher.StoreDataInBlobStorage(fetchedDataModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to store data in Blob Storage: {ex.Message}");
                throw;
            }
        }
    }
}
