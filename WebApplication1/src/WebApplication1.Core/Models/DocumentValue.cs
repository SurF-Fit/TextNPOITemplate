namespace WebApplication1.Core.Models
{

    /// <summary>
    /// Представляет один документ с метаданными
    /// </summary>
    public class DocumentValue
    {
        public byte[] Content { get; set; }
        public string FileName { get; set; }
        public DateTime UploadedAd { get; set; }
        public DocumentValue(byte[] content, string fileName = null!)
        {
            Content = content;
            FileName = fileName ?? $"document_{Guid.NewGuid()}.docx";
            UploadedAd = DateTime.Now;
        }
    }
}