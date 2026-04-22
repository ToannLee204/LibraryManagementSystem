(function ($) {
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _bookService = abp.services.app.book;
    var l = abp.localization.getSource('InternProject');

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function getStatusBadge(status) {
        switch (status) {
            case 'Borrowing': return `<span class="badge-borrowing">${l('Borrowing')}</span>`;
            case 'Returned': return `<span class="badge-returned">${l('Returned')}</span>`;
            case 'ReturnedLate': return `<span class="badge-returnedlate">${l('ReturnedLate')}</span>`;
            case 'Overdue': return `<span class="badge-overdue">${l('Overdue')}</span>`;
            case 'Damaged': return `<span class="badge-damaged">${l('Damaged')}</span>`;
            case 'Lost': return `<span class="badge-lost">${l('Lost')}</span>`;
            default: return status;
        }
    }

    function loadTickets() {
        // Lấy giá trị sắp xếp từ thẻ select (mặc định là desc - Mới nhất trước)
        var sortOrder = $('#TicketSortOrder').val() || 'desc';

        _borrowTicketService.getList({
            readerId: currentReaderId,
            skipCount: 0,
            maxResultCount: 1000 // Đảm bảo lấy đủ danh sách để sort ở client (nếu chưa có phân trang backend)
        }).done(function (result) {
            var $body = $('#TicketTableBody').empty();
            var tickets = result.items || result;

            if (!tickets || tickets.length === 0) {
                $body.append(`<tr><td colspan="5" class="text-center text-muted fst-italic">${l('NoBorrowTickets')}</td></tr>`);
                return;
            }

            // Logic sắp xếp mảng theo BorrowDate
            tickets.sort(function (a, b) {
                var dateA = new Date(a.borrowDate).getTime();
                var dateB = new Date(b.borrowDate).getTime();
                return sortOrder === 'desc' ? dateB - dateA : dateA - dateB;
            });

            // Render dữ liệu sau khi đã sắp xếp
            tickets.forEach(function (ticket) {
                var bookCount = ticket.details
                    ? ticket.details.reduce((sum, d) => sum + d.quantity, 0) : 0;

                $body.append(`
                    <tr>
                        <td>${formatDate(ticket.borrowDate)}</td>
                        <td class="${ticket.status === 'Overdue' ? 'text-danger fw-bold' : ''}">
                            ${formatDate(ticket.dueDate)}
                        </td>
                        <td class="text-center fw-bold">${bookCount}</td>
                        <td>${getStatusBadge(ticket.status)}</td>
                        <td>
                            <button class="btn btn-sm btn-outline-primary border-0 view-ticket"
                                    data-id="${ticket.id}">
                                <i class="fas fa-eye"></i> ${l('ViewDetails')}
                            </button>
                        </td>
                    </tr>`);
            });
        });
    }

    // Bắt sự kiện khi thay đổi lựa chọn sắp xếp
    $('#TicketSortOrder').on('change', function () {
        // Hiển thị trạng thái loading tạm thời
        $('#TicketTableBody').html(`<tr><td colspan="5" class="text-center text-muted py-3"><i class="fas fa-spinner fa-spin"></i> ${l('LoadingData')}</td></tr>`);
        loadTickets();
    });

    // Mở chi tiết phiếu mượn
    $(document).on('click', '.view-ticket', function () {
        var id = $(this).data('id');

        abp.ajax({
            url: abp.appPath + 'ReaderPortal/TicketDetailModal?id=' + id,
            type: 'GET',
            dataType: 'html',
            success: function (content) {
                $('#TicketDetailModal .modal-content').html(content);
                new bootstrap.Modal($('#TicketDetailModal')[0]).show();
            }
        });
    });

    // Gọi lần đầu khi load trang
    loadTickets();

})(jQuery);