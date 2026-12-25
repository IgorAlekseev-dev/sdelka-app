using Sdelka.Domain.Entities;

namespace Sdelka.Application;

public interface IReportService
{
    string CreateWaybillPdf(Deal deal, Product product, User buyer, User seller);
    string CreateFinancialReportExcel(List<Deal> allDeals, List<Product> allProducts, List<User> allUsers);
}