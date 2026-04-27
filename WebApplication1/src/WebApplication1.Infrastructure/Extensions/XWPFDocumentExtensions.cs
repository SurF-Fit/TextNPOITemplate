using NPOI.HSSF.Record.Chart;
using NPOI.XWPF.UserModel;

namespace WebApplication1.Infrastructure.Extensions
{
    public static class XWPFDocumentExtensions
    {
        public static IEnumerable<XWPFParagraph> GetAllParagraphs(this XWPFDocument document)
        {
            foreach (var para in document.Paragraphs)
                yield return para;

        }

        public static XWPFParagraph FindParagraphWithPlaceholder(this XWPFDocument document, string placeholder)
        {
            return document.GetAllParagraphs().FirstOrDefault(p => p.ParagraphText.Contains(placeholder));
        }

        public static void ReplaceInParagraph(this XWPFParagraph paragraph, string placeholder, string newText)
        {
            //реализация
        }
    }
}