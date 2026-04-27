using WebApplication1.Core.Models.Enums;

namespace WebApplication1.Core.Models
{

    /// <summary>
    /// Атрибут для привязки свойства к плейсхолдеру
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class TemplatePlaceholderAttribute : Attribute
    {
        public string Placeholder { get; set; }
        public PlaceholderValueType ValueType { get; set; } = PlaceholderValueType.Text;
        public string? Format { get; set; }
        public TemplatePlaceholderAttribute(string placeholder)
        {
            Placeholder = placeholder;
        }
    }
}