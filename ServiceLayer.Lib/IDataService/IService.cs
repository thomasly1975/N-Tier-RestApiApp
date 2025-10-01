using DAL.Lib.Model;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;

namespace ServiceLayer.Lib.IDataService
{
    public interface IService
    {
        Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo myTimer, ILogger? log);
        Task<FetchedData> FetchDataFromAPI(string apiUrl);
        Task StoreDataInBlobStorage(FetchedData fetchedDataModel);
    }
}
