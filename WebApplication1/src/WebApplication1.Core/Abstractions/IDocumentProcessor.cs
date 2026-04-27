using WebApplication1.Core.Models;

namespace WebApplication1.Core.Abstractions
{
    public interface IDocumentProcessor
    {
        DocumentValue ExtractSingleDocument(IFormFile file);
        List<DocumentValue> ExtractMultipleDocuments(List<IFormFile> files);
        byte[] MergeDocuments(List<DocumentValue> documents);
    }
}