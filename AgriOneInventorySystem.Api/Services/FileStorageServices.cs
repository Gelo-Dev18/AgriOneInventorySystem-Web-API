using AgriOneInventorySystem.Application.Common.Interfaces;

namespace AgriOneInventorySystem.Api.Services
{
    public class FileStorageServices : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        public FileStorageServices(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string folderName, CancellationToken cancellationToken)
        {
            //In this code, it creates a unique file name for the image using date and time
            string newFile = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(file.FileName);
            string folderPath = Path.Combine(_environment.WebRootPath, folderName);

            //Prevents a crash if the profilepic folder gets accidentally deleted
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, newFile);

            //Sine - save yung actual image file sa wwwroot/ ProfilePic / folder
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            return $"/{folderName}/{newFile}";
        }
    }
}
