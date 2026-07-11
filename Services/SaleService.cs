using MiniBookstoreCatalogMVC.Data;
using MiniBookstoreCatalogMVC.Models;
using MiniBookstoreCatalogMVC.Repositories;
using MiniBookstoreCatalogMVC.ViewModels;

namespace MiniBookstoreCatalogMVC.Services
{
    // Business logic bán sách + quản lý Transaction.
    //
    // Ghi chú kiến trúc: Transaction (BeginTransactionAsync/CommitAsync/RollbackAsync) là API
    // của DbContext, không phải của Repository. Vì nghiệp vụ "Create Sale" cần đảm bảo
    // TÍNH NGUYÊN TỬ (atomicity) trên NHIỀU thao tác trải dài qua 2 repository khác nhau
    // (ISaleRepository.AddAsync + IBookRepository.GetByIdForUpdateAsync/Update), Service là nơi
    // duy nhất biết được ranh giới của 1 nghiệp vụ nên Service được phép giữ tham chiếu tới
    // BookStoreDbContext CHỈ để mở/đóng transaction - mọi truy vấn dữ liệu thực sự vẫn đi qua
    // Repository như kiến trúc yêu cầu.
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IBookRepository _bookRepository;
        private readonly BookStoreDbContext _context;

        public SaleService(
            ISaleRepository saleRepository,
            IBookRepository bookRepository,
            BookStoreDbContext context)
        {
            _saleRepository = saleRepository;
            _bookRepository = bookRepository;
            _context = context;
        }

        public async Task CreateSaleAsync(SaleCreateViewModel model)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Book Edit / Stock Update -> lấy bản có Tracking để EF theo dõi thay đổi
                var book = await _bookRepository.GetByIdForUpdateAsync(model.BookId)
                    ?? throw new InvalidOperationException("Sách không tồn tại.");

                // Business rule: không cho bán vượt quá tồn kho -> Rollback nếu vi phạm
                if (book.QuantityInStock < model.Quantity)
                    throw new InvalidOperationException(
                        $"Không đủ tồn kho cho sách '{book.Title}'. Còn lại: {book.QuantityInStock}, yêu cầu: {model.Quantity}.");

                var sale = new Sale
                {
                    SaleDate = DateTime.Now,
                    CustomerName = model.CustomerName,
                    TotalAmount = book.Price * model.Quantity,
                    SaleItems = new List<SaleItem>
                    {
                        new SaleItem
                        {
                            BookId = book.Id,
                            Quantity = model.Quantity,
                            UnitPrice = book.Price
                        }
                    }
                };

                await _saleRepository.AddAsync(sale);

                // Decrease QuantityInStock
                book.QuantityInStock -= model.Quantity;
                _bookRepository.Update(book);

                // Cả 2 thay đổi (Sale mới + Book giảm tồn kho) được lưu trong cùng 1 lần
                // SaveChangesAsync vì dùng chung 1 DbContext (Scoped) -> đảm bảo cùng 1 transaction.
                await _bookRepository.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Sale History -> AsNoTracking (đã cấu hình ở SaleRepository)
        public async Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync()
        {
            var sales = await _saleRepository.GetAllWithItemsAsync();

            return sales.Select(s => new SaleHistoryViewModel
            {
                SaleId = s.Id,
                SaleDate = s.SaleDate,
                CustomerName = s.CustomerName,
                TotalAmount = s.TotalAmount,
                Items = s.SaleItems.Select(si => new SaleHistoryLineViewModel
                {
                    BookTitle = si.Book?.Title ?? string.Empty,
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice
                }).ToList()
            }).ToList();
        }
    }
}
