using WebApplication.Core.Models;
using WebApplication1.Core.Abstractions;
using WebApplication1.Core.Models;
using WebApplication1.Core.Models.Enums;

namespace WebApplication1.Infrastructure.Services
{
    public class ReflectionMapper : IPlaceholderMapper
    {
        private readonly IDocumentProcessor _documentProcessor;

        public ReflectionMapper(IDocumentProcessor documentProcessor)
        {
            _documentProcessor = documentProcessor;
        }

        public Dictionary<string, PlaceholderResult> MapToPlaceholderResult(object dto)
        {
            // ... Реализация
        }

        public PlaceholderResult ProcessPropertyValue(TemplatePlaceholderAttribute attr, object value)
        {
            // ... Реализация
        }
    }
}