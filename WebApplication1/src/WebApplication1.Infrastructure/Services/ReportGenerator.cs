using WebApplication1.Core.Abstractions;
using NPOI.XWPF.UserModel;
using WebApplication1.Core.Models;

namespace WebApplication1.Infrastructure.Services
{
    public class ReportGenerator : IReportGenerator
    {
        private readonly IDocumentProcessor _documentProcessor;
        private readonly IPlaceholderMapper _mapper;

        public ReportGenerator(IDocumentProcessor documentProcessor, IPlaceholderMapper mapper)
        {
            _documentProcessor = documentProcessor;
            _mapper = mapper;
        }

        /// <summary>
        /// Генерация отчета из DTO с атрибутами
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <param name="templatePath"></param>
        /// <returns></returns>

        public async Task<byte[]> GenerateFromDtoAsync<T>(T data, string templatePath)
        {
            var placeholderResults = _mapper.MapToPlaceholderResults(data);

            using var templateStream = new FileStream(templatePath, FileMode.Open, FileAccess.Read);
            var document = new XWPFDocument(templateStream);

            await ApplyPlaceholderAsync(document, placeholderResults);

            using var resultStream = new MemoryStream();
            document.Write(resultStream);
            return resultStream.ToArray();
        }

        private async Task ApplyPlaceholderAsync(XWPFDocument document, Dictionary<string, PlaceholderResult> placeholders)
        {
            foreach (var placeholder in placeholders)
            {
                if (placeholder.Value.IsText)
                {
                    ReplaceTextPlaceholder(document, placeholder.Key, placeholder.Value.TextValue);
                }
                else if (placeholder.Value.HasDocuments)
                {
                    await InsertDocumentsPlaceholderAsync(document, placeholder.Key, placeholder.Value.Documents);
                }
            }
        }

        /// <summary>
        /// Замена текстового placeholder
        /// </summary>
        /// <param name="document"></param>
        /// <param name="placeholder"></param>
        /// <param name="newText"></param>
        private void ReplaceTextPlaceholder(XWPFDocument document, string placeholder, string newText)
        {
            foreach (var paragraph in GetAllParagraphs(document))
            {
                if (paragraph.ParagraphText.Contains(placeholder))
                {
                    ReplaceInParagraph(paragraph, placeholder, newText);
                }
            }
        }


        /// <summary>
        /// Вставка одного или нескольких документов в placeholder
        /// </summary>
        /// <param name="document"></param>
        /// <param name="placeholder"></param>
        /// <param name="documents"></param>
        /// <returns></returns>
        private async Task InsertDocumentsPlaceholderAsync(XWPFDocument document, string placeholder, List<DocumentValue> documents)
        {
            if (document.ColumnCount == 0)
            {
                return;
            }

            var targetParagraph = FindParagraphWithPlaceholder(document, placeholder);
            if (targetParagraph == null)
            {
                return;
            }

            byte[] contentToInsert;
            if (documents.Count == 1)
            {
                contentToInsert = documents[0].Content;
            }
            else
            {
                contentToInsert = _documentProcessor.MergeDocuments(documents);
            }

            await InsertDocumentContentAsync(document, targetParagraph, placeholder, contentToInsert);
        }

        /// <summary>
        /// Вставляет содержимое документа вместо placeholder
        /// </summary>
        /// <param name="targetDoc"></param>
        /// <param name="placeholderParagraph"></param>
        /// <param name="placeholder"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        private async Task InsertDocumentContentAsync(XWPFDocument targetDoc, XWPFParagraph placeholderParagraph, string placeholder, byte[] content)
        {
            using var ms = new MemoryStream(content);
            var insertedDoc = new XWPFDocument(ms);

            RemovePlaceholderFromParagraph(placeholderParagraph, placeholder);

            var body = placeholderParagraph.Body;
            var insertPosition = body.GetParagraph(placeholderParagraph);

            foreach (var paragraph in insertedDoc.Paragraphs)
            {
                var newParagraph = body.InsertNewParagraph(++insertPosition);
                CopyParagraphStyle(paragraph, newParagraph);

                foreach (var run in paragraph.Runs)
                {
                    var newRun = newParagraph.CreateRun();
                    CopyRunStyle(run, newRun);
                    newRun.SetText(run.Text);
                }
            }
        }

        private IEnumerable<XWPFParagraph> GetAllParagraphs(XWPFDocument doc)
        {
            foreach (var para in doc.Paragraphs)
            {
                yield return para;
            }
        }

        private XWPFParagraph FindParagraphWithPlaceholder(XWPFDocument doc, string placeholder)
        {
            return GetAllParagraphs(doc).FirstOrDefault(p => p.ParagraphText.Contains(placeholder));
        }

        private void ReplaceInParagraph(XWPFParagraph paragraph, string placeholder, string newText)
        {
            var fullText = string.Concat(paragraph.Runs.Select(r => r.Text));
            var newFullText = fullText.Replace(placeholder, newText);

            for (int i = paragraph.Runs.Count - 1; i >= 0; i--)
            {
                paragraph.RemoveRun(i);
            }

            var newRun = paragraph.CreateRun();
            newRun.SetText(newFullText);
        }

        private void RemovePlaceholderFromParagraph(XWPFParagraph paragraph, string placeholder)
        {
            var fullText = string.Concat(paragraph.Runs.Select(r => r.Text));
            var newText = fullText.Replace(placeholder, "");

            for (int i = paragraph.Runs.Count - 1; i >= 0; i--)
            {
                paragraph.RemoveRun(i);
            }

            if (!string.IsNullOrWhiteSpace(newText))
            {
                var newRun = paragraph.CreateRun();
                newRun.SetText(newText);
            }
        }

        private void CopyParagraphStyle(XWPFParagraph source, XWPFParagraph target)
        {
            target.Alignment = source.Alignment;
            target.Style = source.Style;
        }

        private void CopyRunStyle(XWPFRun source, XWPFRun target)
        {
            target.IsBold = source.IsBold;
            target.IsItalic = source.IsItalic;
            target.FontSize = source.FontSize;
            target.FontFamily = source.FontFamily;
        }
    }
}