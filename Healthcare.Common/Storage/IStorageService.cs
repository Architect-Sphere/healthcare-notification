using System.IO;
using System.Threading.Tasks;

namespace Healthcare.Common.Storage
{
    public interface IStorageService
    {
        Task<string> UploadAsync(Stream fileStream, string fileName, string containerName);
        Task<Stream> DownloadAsync(string fileUrl);
        Task DeleteAsync(string fileUrl);
    }
}
