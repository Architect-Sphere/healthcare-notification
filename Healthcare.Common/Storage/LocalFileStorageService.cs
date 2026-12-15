using System;
using System.IO;
using System.Threading.Tasks;

namespace Healthcare.Common.Storage
{
    public class LocalFileStorageService : IStorageService
    {
        private readonly string _baseStoragePath;

        public LocalFileStorageService(string baseStoragePath = "Uploads")
        {
            _baseStoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, baseStoragePath);
            if (!Directory.Exists(_baseStoragePath))
            {
                Directory.CreateDirectory(_baseStoragePath);
            }
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, string containerName)
        {
            var containerPath = Path.Combine(_baseStoragePath, containerName);
            if (!Directory.Exists(containerPath))
            {
                Directory.CreateDirectory(containerPath);
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var fullPath = Path.Combine(containerPath, uniqueFileName);

            using (var destinationStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true))
            {
                await fileStream.CopyToAsync(destinationStream);
            }

            // Return relative or file path url
            return $"/files/{containerName}/{uniqueFileName}";
        }

        public Task<Stream> DownloadAsync(string fileUrl)
        {
            var relativePath = fileUrl.Replace("/files/", "").Replace("/", "\\");
            var fullPath = Path.Combine(_baseStoragePath, relativePath);

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException("File not found on local storage.", fullPath);
            }

            return Task.FromResult<Stream>(new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read));
        }

        public Task DeleteAsync(string fileUrl)
        {
            var relativePath = fileUrl.Replace("/files/", "").Replace("/", "\\");
            var fullPath = Path.Combine(_baseStoragePath, relativePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }
    }
}
