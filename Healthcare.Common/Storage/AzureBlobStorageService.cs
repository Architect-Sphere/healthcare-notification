using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Healthcare.Common.Storage
{
    public class AzureBlobStorageService : IStorageService
    {
        private readonly string _connectionString;

        public AzureBlobStorageService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, string containerName)
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Azure Storage connection string is not configured.");
            }

            var blobServiceClient = new BlobServiceClient(_connectionString);
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName.ToLowerInvariant());
            await blobContainerClient.CreateIfNotExistsAsync(PublicAccessType.None);

            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var blobClient = blobContainerClient.GetBlobClient(uniqueFileName);

            await blobClient.UploadAsync(fileStream, overwrite: true);

            return blobClient.Uri.ToString();
        }

        public async Task<Stream> DownloadAsync(string fileUrl)
        {
            var uri = new Uri(fileUrl);
            var blobClient = new BlobClient(uri);
            
            var response = await blobClient.DownloadStreamingAsync();
            return response.Value.Content;
        }

        public async Task DeleteAsync(string fileUrl)
        {
            var uri = new Uri(fileUrl);
            var blobClient = new BlobClient(uri);
            await blobClient.DeleteIfExistsAsync();
        }
    }
}
