using iTextSharp.text;
using iTextSharp.text.pdf;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using WinFormsApp2.Models;

namespace WinFormsApp2.Services
{
    public class ReportService : IReportService
    {
        public async Task<byte[]> GeneratePdfReportAsync(IEnumerable<Contract> contracts, DateTime reportDate)
        {
            using var memoryStream = new MemoryStream();
            var document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 20, 20, 20, 20);
            var writer = PdfWriter.GetInstance(document, memoryStream);

            document.Open();

            // Заголовок отчёта
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var title = new iTextSharp.text.Paragraph($"Список незакрытых договоров на: {reportDate:dd.MM.yyyy}", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new iTextSharp.text.Paragraph("\n"));

            // Таблица с данными
            var table = new PdfPTable(9);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 1.5f, 2f, 1.2f, 1.2f, 1.2f, 1f, 1f, 2f, 1f });

            // Заголовки колонок
            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var headers = new[] { "Номер договора", "Наименование договора", "Дата договора", "Дата окончания", "Цена", "Валюта", "Контрагент", "УНП", "Дней просрочки" };
            
            foreach (var header in headers)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont));
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }

            // Строки с данными
            var dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            foreach (var contract in contracts)
            {
                var daysOverdue = (DateTime.Now - contract.Contract_End_Date).Days;
                daysOverdue = Math.Max(0, daysOverdue);

                table.AddCell(new PdfPCell(new Phrase(contract.Contract_No, dataFont)));
                table.AddCell(new PdfPCell(new Phrase(contract.Contract_Name, dataFont)));
                table.AddCell(new PdfPCell(new Phrase(contract.Contract_Begin_Date.ToString("dd.MM.yyyy"), dataFont)));
                table.AddCell(new PdfPCell(new Phrase(contract.Contract_End_Date.ToString("dd.MM.yyyy"), dataFont)));
                table.AddCell(new PdfPCell(new Phrase(contract.Contract_Price.ToString("N2"), dataFont)));
                table.AddCell(new PdfPCell(new Phrase(contract.Currency.Currency_Name, dataFont)));
                table.AddCell(new PdfPCell(new Phrase(contract.Counterparty.Counterparty_Name, dataFont)));
                table.AddCell(new PdfPCell(new Phrase(contract.Counterparty.Counterparty_Unp ?? "", dataFont)));
                table.AddCell(new PdfPCell(new Phrase(daysOverdue.ToString(), dataFont)));
            }

            document.Add(table);
            document.Close();

            return memoryStream.ToArray();
        }

        public async Task<byte[]> GenerateWordReportAsync(IEnumerable<Contract> contracts, DateTime reportDate)
        {
            using var memoryStream = new MemoryStream();
            using var wordDocument = WordprocessingDocument.Create(memoryStream, WordprocessingDocumentType.Document);
            
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
            var body = mainPart.Document.AppendChild(new Body());

            // Landscape orientation for the section (A4 landscape)
            var sectionProps = new SectionProperties();
            var pageSize = new DocumentFormat.OpenXml.Wordprocessing.PageSize() { Orient = PageOrientationValues.Landscape, Width = (UInt32Value)16840U, Height = (UInt32Value)11900U };
            sectionProps.Append(pageSize);
            body.Append(sectionProps);

            // Заголовок отчёта
            var titleParagraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
            var titleRun = new Run();
            var titleText = new Text($"Список незакрытых договоров на: {reportDate:dd.MM.yyyy}");
            titleRun.Append(titleText);
            titleRun.RunProperties = new RunProperties();
            titleRun.RunProperties.Bold = new Bold();
            titleRun.RunProperties.FontSize = new FontSize() { Val = "24" };
            titleParagraph.Append(titleRun);
            titleParagraph.ParagraphProperties = new ParagraphProperties();
            titleParagraph.ParagraphProperties.Justification = new Justification() { Val = JustificationValues.Center };
            body.Append(titleParagraph);

            // Пустая строка
            body.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph());

            // Таблица с данными
            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableWidth() { Type = TableWidthUnitValues.Pct, Width = "100%" },
                new TableBorders(
                    new TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single) }
                )
            ));

            // Заголовок таблицы
            var headerRow = new TableRow();
            var headers = new[] { "Номер договора", "Наименование договора", "Дата договора", "Дата окончания", "Цена", "Валюта", "Контрагент", "УНП", "Дней просрочки" };
            
            foreach (var header in headers)
            {
                var cell = new TableCell();
                var paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                var run = new Run();
                run.Append(new Text(header));
                run.RunProperties = new RunProperties();
                run.RunProperties.Bold = new Bold();
                paragraph.Append(run);
                cell.Append(paragraph);
                headerRow.Append(cell);
            }
            table.Append(headerRow);

            // Строки с данными
            foreach (var contract in contracts)
            {
                var row = new TableRow();
                var daysOverdue = (DateTime.Now - contract.Contract_End_Date).Days;
                daysOverdue = Math.Max(0, daysOverdue);

                var data = new[]
                {
                    contract.Contract_No,
                    contract.Contract_Name,
                    contract.Contract_Begin_Date.ToString("dd.MM.yyyy"),
                    contract.Contract_End_Date.ToString("dd.MM.yyyy"),
                    contract.Contract_Price.ToString("N2"),
                    contract.Currency.Currency_Name,
                    contract.Counterparty.Counterparty_Name,
                    contract.Counterparty.Counterparty_Unp ?? "",
                    daysOverdue.ToString()
                };

                foreach (var item in data)
                {
                    var cell = new TableCell();
                    var paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                    var run = new Run();
                    run.Append(new Text(item));
                    paragraph.Append(run);
                    cell.Append(paragraph);
                    row.Append(cell);
                }
                table.Append(row);
            }

            body.Append(table);
            wordDocument.Save();

            return memoryStream.ToArray();
        }
    }
}
