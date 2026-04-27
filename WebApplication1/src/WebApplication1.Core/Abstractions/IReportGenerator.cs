namespace WebApplication1.Core.Models
{
    public interface IReportGenerator
    {
        Task<byte[]> GenerateFromDtoAsync<T>(T data, string templatePath);
    }
}