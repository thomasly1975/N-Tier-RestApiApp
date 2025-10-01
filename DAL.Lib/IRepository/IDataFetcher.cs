using DAL.Lib.Model;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;

namespace DAL.Lib.IRepository
{
    public interface IDataFetcher
    {
        Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo myTimer, ILogger log);
        Task<string> FetchDataFromAPI(string apiUrl);
        Task StoreDataInBlobStorage(FetchedData fetchedDataModel);
    }
}
