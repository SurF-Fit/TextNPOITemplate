namespace WebApplication1.Application.DTOs.Responses
{
    public class ReportResponseDto
    {
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; } = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }
}