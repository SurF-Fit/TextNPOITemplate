using System.Reflection;
using Microsoft.AspNetCore.Http;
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

        /// <summary>
        /// Основной метод маппинга
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public Dictionary<string, PlaceholderResult> MapToPlaceholderResults(object dto)
        {
            var results = new Dictionary<string, PlaceholderResult>();
            var properties = dto.GetType().GetProperties(BindingFlags || BindingFlags.Instance);

            foreach (var prop in properties)
            {
                var attribute = prop.GetCustomAttribute<TemplatePlaceholderAttribute>();
                if (attribute == null)
                {
                    continue;
                }
                var value = prop.GetValue(dto);
                var result = ProcessPropertyValue(attribute, value);

                if (result != null)
                {
                    results[attribute.Placeholder] = result;
                }
            }
            return results;
        }

        /// <summary>
        /// Обрабатывает значения свойства в зависимости от его типа
        /// </summary>
        /// <param name="attr"></param>
        /// <param name="value"></param>
        /// <returns></returns>

        public PlaceholderResult ProcessPropertyValue(TemplatePlaceholderAttribute attr, object? value)
        {
            var result = new PlaceholderResult
            {
                PlaceholderKey = attr.Placeholder,
                Type = attr.ValueType
            };

            if (value == null)
            {
                return result;
            }

            switch (attr.ValueType)
            {
                case PlaceholderValueType.Text:
                    result.TextValue = value.ToString() ?? string.Empty;
                    break;

                case PlaceholderValueType.Date:
                    if (value is DateTime date)
                    {
                        result.TextValue = string.IsNullOrEmpty(attr.Format) ? date.ToString("dd.MM.yyyy") : date.ToString(attr.Format);
                    }
                    break;

                case PlaceholderValueType.Number:
                    if (value is decimal dec)
                    {
                        result.TextValue = string.IsNullOrEmpty(attr.Format) ? dec.ToString("N2") : dec.ToString(attr.Format);
                    }
                    break;

                case PlaceholderValueType.SingleDocument:
                    if (value is IFormFile formFile)
                    {
                        using var ms = new MemoryStream();
                        formFile.CopyTo(ms);
                        var doc = _documentProcessor.ExtractSingleDocument(ms.ToArray(), formFile.FileName);
                        result.Documents.Add(doc);
                    }
                    else if (value is byte[] bytes)
                    {
                        var doc = _documentProcessor.ExtractSingleDocument(bytes);
                        result.Documents.Add(doc);
                    }
                    break;

                case PlaceholderValueType.MultipleDocuments:
                    if (value is List<IFormFile> formFiles)
                    {
                        var files = formFiles.Select(f =>
                        {
                            using var ms = new MemoryStream();
                            f.CopyTo(ms);
                            return (ms.ToArray(), f.FileName);
                        }).ToList();
                        var docs = _documentProcessor.ExtractMultipleDocuments(files);
                        result.Documents.AddRange(docs);
                    }
                    break;
            }
            return result;
        }
    }
}