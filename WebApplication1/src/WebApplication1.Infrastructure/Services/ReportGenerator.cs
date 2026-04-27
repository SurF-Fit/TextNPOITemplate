using WebApplication1.Core.Abstractions;
using NPOI.XWPF.UserModel;
using WebApplication1.Core.Models;

namespace WebApplication1.Infrastructure.Services
{
    public class ReportGenerator : IReportGeneratot
    {
        private readonly IDocumentProcessor _documentProcessor;
        private readonly IPlaceholderMapper _mapper;

        public ReportGenerator(IDocumentProcessor documentProcessor, IPlaceholderMapper mapper)
        {
            _documentProcessor = documentProcessor;
            _mapper = mapper;
        }

        public async Task<byte[]> GenerateFromDtoAsync<T>(T data, string templatePath)
        {
            // ...реализация
        }

        private void ApplyPlaceholderAsync(XWPFDocument document, Dictionary<string, PlaceholderResult> placeholders)
        {
            //реализация
        }

        // остальные приватные методы
    }
}