using ClosedXML.Excel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;
using PdfSharpCore.Utils;
using Sdelka.Application;
using Sdelka.Domain.Entities;
using Sdelka.Domain.Enums;

namespace Sdelka.Infrastructure;

public class ReportService : IReportService
{
    private string GetReportsFolder()
    {
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string folder = Path.Combine(desktopPath, "SdelkaReports");

        if (Directory.Exists(folder) == false)
        {
            Directory.CreateDirectory(folder);
        }

        return folder;
    }

    public string CreateWaybillPdf(Deal deal, Product product, User buyer, User seller)
    {
        if (GlobalFontSettings.FontResolver == null)
        {
            GlobalFontSettings.FontResolver = new FontResolver();
        }

        string folder = GetReportsFolder();
        string filePath = Path.Combine(folder, "nakladnaya_" + deal.TrackNumber + ".pdf");

        using (PdfDocument doc = new PdfDocument())
        {
            PdfPage page = doc.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont titleFont = new XFont("Arial", 18, XFontStyle.Bold);
            XFont boldFont = new XFont("Arial", 12, XFontStyle.Bold);
            XFont textFont = new XFont("Arial", 11, XFontStyle.Regular);

            double y = 50;

            gfx.DrawString("Транспортная Накладная", titleFont, XBrushes.Black, 40, y);
            y = y + 28;

            gfx.DrawString("Платформа безопасных сделок «Сделка»", textFont, XBrushes.Gray, 40, y);
            y = y + 20;

            gfx.DrawLine(XPens.Black, 40, y, 555, y);
            y = y + 28;

            gfx.DrawRectangle(XPens.Black, 40, y - 16, 260, 32);
            gfx.DrawString("Трек-номер: " + deal.TrackNumber, boldFont, XBrushes.Black, 50, y + 4);
            gfx.DrawString("Дата заказа: " + deal.CreatedAt.ToString("dd.MM.yyyy HH:mm"), textFont, XBrushes.Black, 320, y + 4);
            y = y + 44;

            gfx.DrawString("Статус сделки: " + deal.Status.ToString(), boldFont, XBrushes.Black, 40, y);
            y = y + 20;
            gfx.DrawString("Способ получения: " + GetDeliveryText(deal.DeliveryType), textFont, XBrushes.Black, 40, y);
            y = y + 28;

            gfx.DrawLine(XPens.LightGray, 40, y, 555, y);
            y = y + 24;

            gfx.DrawString("Отправитель (Продавец):", boldFont, XBrushes.Black, 40, y);
            y = y + 18;
            gfx.DrawString(seller.FullName + " | г. " + seller.City + " | " + seller.Email, textFont, XBrushes.Black, 40, y);
            y = y + 28;

            gfx.DrawString("Получатель (Покупатель):", boldFont, XBrushes.Black, 40, y);
            y = y + 18;
            gfx.DrawString(buyer.FullName + " | г. " + buyer.City + " | " + buyer.Email, textFont, XBrushes.Black, 40, y);
            y = y + 28;

            gfx.DrawLine(XPens.LightGray, 40, y, 555, y);
            y = y + 24;

            gfx.DrawString("Сведения о товаре:", boldFont, XBrushes.Black, 40, y);
            y = y + 20;
            gfx.DrawString("Название: " + product.Title, textFont, XBrushes.Black, 40, y);
            y = y + 18;
            gfx.DrawString("Вес отправления: " + product.WeightKg.ToString() + " кг", textFont, XBrushes.Black, 40, y);
            y = y + 28;

            gfx.DrawLine(XPens.LightGray, 40, y, 555, y);
            y = y + 24;

            gfx.DrawString("Расчёт стоимости:", boldFont, XBrushes.Black, 40, y);
            y = y + 20;
            gfx.DrawString("Цена товара: " + deal.ItemPrice.ToString("N2") + " руб.", textFont, XBrushes.Black, 40, y);
            y = y + 18;
            gfx.DrawString("Доставка: " + deal.DeliveryFee.ToString("N2") + " руб.", textFont, XBrushes.Black, 40, y);
            y = y + 18;
            gfx.DrawString("Сбор за безопасность (3%): " + deal.EscrowFee.ToString("N2") + " руб.", textFont, XBrushes.Black, 40, y);
            y = y + 24;
            gfx.DrawString("Итого: " + deal.TotalAmount.ToString("N2") + " руб.", boldFont, XBrushes.Black, 40, y);
            y = y + 55;

            gfx.DrawLine(XPens.Black, 40, y, 555, y);
            y = y + 30;
            gfx.DrawString("Отправитель: ___________________", textFont, XBrushes.Black, 40, y);
            gfx.DrawString("Получатель: ___________________", textFont, XBrushes.Black, 320, y);

            doc.Save(filePath);
        }

        return filePath;
    }

    public string CreateFinancialReportExcel(List<Deal> allDeals, List<Product> allProducts, List<User> allUsers)
    {
        string folder = GetReportsFolder();
        string fileName = "finance_report_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".xlsx";
        string filePath = Path.Combine(folder, fileName);

        using (XLWorkbook wb = new XLWorkbook())
        {
            IXLWorksheet ws = wb.Worksheets.Add("Финансовый отчёт");

            ws.Cell(1, 1).Value = "Финансовый отчёт платформы «Сделка» (завершённые сделки)";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;

            ws.Cell(2, 1).Value = "Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            ws.Cell(4, 1).Value = "Трек-номер";
            ws.Cell(4, 2).Value = "Дата";
            ws.Cell(4, 3).Value = "Товар";
            ws.Cell(4, 4).Value = "Покупатель";
            ws.Cell(4, 5).Value = "Продавец";
            ws.Cell(4, 6).Value = "Цена товара (руб.)";
            ws.Cell(4, 7).Value = "Доставка (руб.)";
            ws.Cell(4, 8).Value = "Комиссия 3% (руб.)";
            ws.Cell(4, 9).Value = "Итого (руб.)";

            for (int col = 1; col <= 9; col++)
            {
                ws.Cell(4, col).Style.Font.Bold = true;
                ws.Cell(4, col).Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            int row = 5;
            decimal sumItem = 0;
            decimal sumDelivery = 0;
            decimal sumEscrow = 0;
            decimal sumTotal = 0;

            foreach (Deal deal in allDeals)
            {
                if (deal.Status != DealStatus.Completed)
                {
                    continue;
                }

                Product? product = FindProductById(allProducts, deal.ProductId);
                User? buyer = FindUserById(allUsers, deal.BuyerId);
                User? seller = null;
                string productTitle = "";

                if (product != null)
                {
                    productTitle = product.Title;
                    seller = FindUserById(allUsers, product.SellerId);
                }

                string buyerName = "";
                if (buyer != null)
                {
                    buyerName = buyer.FullName;
                }

                string sellerName = "";
                if (seller != null)
                {
                    sellerName = seller.FullName;
                }

                ws.Cell(row, 1).Value = deal.TrackNumber;
                ws.Cell(row, 2).Value = deal.CreatedAt.ToString("dd.MM.yyyy HH:mm");
                ws.Cell(row, 3).Value = productTitle;
                ws.Cell(row, 4).Value = buyerName;
                ws.Cell(row, 5).Value = sellerName;
                ws.Cell(row, 6).Value = deal.ItemPrice;
                ws.Cell(row, 7).Value = deal.DeliveryFee;
                ws.Cell(row, 8).Value = deal.EscrowFee;
                ws.Cell(row, 9).Value = deal.TotalAmount;

                sumItem = sumItem + deal.ItemPrice;
                sumDelivery = sumDelivery + deal.DeliveryFee;
                sumEscrow = sumEscrow + deal.EscrowFee;
                sumTotal = sumTotal + deal.TotalAmount;

                row = row + 1;
            }

            ws.Cell(row, 5).Value = "Итого:";
            ws.Cell(row, 6).Value = sumItem;
            ws.Cell(row, 7).Value = sumDelivery;
            ws.Cell(row, 8).Value = sumEscrow;
            ws.Cell(row, 9).Value = sumTotal;

            for (int col = 5; col <= 9; col++)
            {
                ws.Cell(row, col).Style.Font.Bold = true;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(filePath);
        }

        return filePath;
    }

    private string GetDeliveryText(DeliveryType type)
    {
        if (type == DeliveryType.Courier)
        {
            return "Курьерская доставка";
        }
        return "Самовывоз";
    }

    private Product? FindProductById(List<Product> list, Guid id)
    {
        foreach (Product p in list)
        {
            if (p.Id == id)
            {
                return p;
            }
        }
        return null;
    }

    private User? FindUserById(List<User> list, Guid id)
    {
        foreach (User u in list)
        {
            if (u.Id == id)
            {
                return u;
            }
        }
        return null;
    }
}