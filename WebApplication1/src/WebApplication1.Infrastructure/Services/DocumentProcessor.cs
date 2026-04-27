using System.Reflection.Metadata;
using Microsoft.AspNetCore.Http;
using NPOI.Util.Optional;
using NPOI.XWPF.UserModel;
using WebApplication1.Core.Abstractions;
using WebApplication1.Core.Models;

namespace WebApplication1.Infrastructure.Services
{
    /// <summary>
    /// Класс-обработчик документов с методами для извлечения и объединения
    /// </summary>
    public class DocumentProcessor : IDocumentProcessor
    {

        /// <summary>
        /// Извлекает содержимое одного файла
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public DocumentValue ExtractSingleDocument(IFormFile file)
        {
            if (file == null)
            {
                return null;
            }

            using var ms = new MemoryStream();
            file.CopyTo(ms);
            return new DocumentValue(ms.ToArray(), file.FileName);

        }

        /// <summary>
        /// Извлекает несколько документов
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        public List<DocumentValue> ExtractMultipleDocuments(List<IFormFile> files)
        {
            var documents = new List<DocumentValue>();
            if (files == null)
            {
                return documents;
            }

            foreach (var file in files)
            {
                using var ms = new MemoryStream();
                file.CopyTo(ms);
                documents.Add(new DocumentValue(ms.ToArray(), file.FileName));
            }

            return documents;
        }

        public byte[] MergeDocuments(List<DocumentValue> documents)
        {
            if (documents == null || documents.Count == 0)
            {
                return null;
            }

            if (documents.Count == 1)
            {
                return documents[0].Content;
            }

            using var mergeStream = new MemoryStream();

            foreach (var doc in documents)
            {
                using var docStream = new MemoryStream(doc.Content);
                var currentDoc = new XWPFDocument(docStream);

                if (mergeStream.Length == 0)
                {
                    currentDoc.Write(mergeStream);
                }
                else
                {
                    var resultDoc = new XWPFDocument(mergeStream);
                    mergeStream.SetLength(0);

                    var separatorParagraph = resultDoc.CreateParagraph();

                    ///separatorParagraph.SetPageBreak(true);

                    var newDocParagraph = currentDoc.Paragraphs;
                    foreach (var paragraph in newDocParagraph)
                    {
                        var newParagraph = resultDoc.CreateParagraph();
                        foreach (var run in paragraph.Runs)
                        {
                            var newRun = newParagraph.CreateRun();
                            newRun.SetText(run.Text);
                        }
                    }

                    resultDoc.Write(mergeStream);
                }
                mergeStream.Position = 0;
            }
            return mergeStream.ToArray();
        }

        /// <summary>
        /// Можно сделать текстовое представление списка документов
        /// </summary>
        /// <param name="documents"></param>
        /// <returns></returns>
        // public string GetDocumentsDescription(List<DocumentValue> documents)
        // {
        //     // ... реализация
        // }
    }
}