using Microsoft.AspNetCore.Http;
using WebApplication1.Core.Models;
using WebApplication1.Core.Models.Enums;

namespace WebApplication1.Application.DTOs.Requests
{
    public class ReportRequestDto
    {
        [TemplatePlaceholder("{UserName}", ValueType = PlaceholderValueType.Text)]
        public string UserName { get; set; }

        [TemplatePlaceholder("{ReportDate}", ValueType = PlaceholderValueType.Date, Format = "dd.MM.yyyy")]
        public DateTime ReportDate { get; set; }

        [TemplatePlaceholder("{TotalAmount}", ValueType = PlaceholderValueType.Number, Format = "C2")]
        public decimal TotalAmount { get; set; }

        [TemplatePlaceholder("{ContractDocument}", ValueType = PlaceholderValueType.SingleDocument)]
        public IFormFile? ContractDocument { get; set; }

        [TemplatePlaceholder("{AdditionalDocuments}", ValueType = PlaceholderValueType.MultipleDocuments)]
        public List<IFormFile>? AdditionalDocuments { get; set; }
    }
}