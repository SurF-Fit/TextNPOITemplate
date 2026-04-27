using WebApplication1.Core.Models.Enums;

namespace WebApplication1.Core.Models
{
    public class PlaceholderResult
    {

        /// <summary>
        /// Результат обработки плейсхолдера (может быть текст или коллекция документов)
        /// </summary>
        public string PlaceholderKey { get; set; } = string.Empty;
        public string TextValue { get; set; } = string.Empty;
        public List<DocumentValue> Documents { get; set; } = new();
        public PlaceholderValueType Type { get; set; }

        public bool IsText => Type == PlaceholderValueType.Text ||
                            Type == PlaceholderValueType.Date ||
                            Type == PlaceholderValueType.Number;
        public bool HasDocuments => Documents.Any();
    }
}