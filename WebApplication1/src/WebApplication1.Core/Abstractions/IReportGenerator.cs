namespace WebApplication1.Core.Abstractions
{
    public interface IReportGenerator
    {
        Task<byte[]> GenerateFromDtoAsync<T>(T data, string templatePath);
    }
}