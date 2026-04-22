using System.Collections.Generic;
using System.Linq;

namespace InternProject.Library.BorrowTickets
{
    public static class BorrowTicketHelper
    {
        public static string CalculateTicketStatus(List<BorrowTicketDetail> details)
        {
            if (details == null || !details.Any())
                return BorrowStatus.Returned;

            // 1. ƯU TIÊN KIỂM TRA TRẠNG THÁI "ĐANG DIỄN RA"
            // Nếu còn ít nhất 1 cuốn đang mượn mà quá hạn -> Cả phiếu là Quá hạn
            if (details.Any(d => d.Status == BorrowStatus.Overdue))
                return BorrowStatus.Overdue;

            // Nếu không quá hạn nhưng vẫn còn cuốn đang mượn -> Cả phiếu là Đang mượn
            if (details.Any(d => d.Status == BorrowStatus.Borrowing))
                return BorrowStatus.Borrowing;

            // 2. KHI TẤT CẢ SÁCH ĐÃ ĐƯỢC XỬ LÝ (TRẢ/MẤT/HỎNG)
            // Lúc này mới xét đến kết quả cuối cùng của phiếu.

            // Nếu có cuốn bị mất -> Phiếu ghi nhận vi phạm nặng nhất là Mất
            if (details.Any(d => d.Status == BorrowStatus.Lost))
                return BorrowStatus.Lost;

            // Nếu có cuốn bị hỏng -> Phiếu ghi nhận vi phạm Hỏng
            if (details.Any(d => d.Status == BorrowStatus.Damaged))
                return BorrowStatus.Damaged;

            // Nếu trả hết nhưng có cuốn trả muộn -> Cả phiếu là Trả muộn
            if (details.Any(d => d.Status == BorrowStatus.ReturnedLate))
                return BorrowStatus.ReturnedLate;

            // Cuối cùng: Trả hết đúng hạn, không hỏng mất gì
            return BorrowStatus.Returned;
        }
    }
}
