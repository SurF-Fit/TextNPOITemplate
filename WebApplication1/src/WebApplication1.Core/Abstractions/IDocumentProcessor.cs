using WebApplication1.Core.Models;

namespace WebApplication1.Core.Abstractions
{
    public interface IDocumentProcessor
    {
        DocumentValue ExtractSingleDocument(byte[] fileContent, string fileName = null);
        List<DocumentValue> ExtractMultipleDocuments(List<(byte[] Content, string FileName)> files);
        byte[] MergeDocuments(List<DocumentValue> documents);
    }
}