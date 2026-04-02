namespace MVC07.Services
{
    public class Attachment_Service
    {
        #region Attachment Service

        public string Upload(IFormFile file)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine("wwwMoamen/files", fileName);

            Directory.CreateDirectory("wwwMoamen/files");

            using var stream = new FileStream(path, FileMode.Create);
            file.CopyTo(stream);

            return fileName;
        }
        #endregion
    }
}
