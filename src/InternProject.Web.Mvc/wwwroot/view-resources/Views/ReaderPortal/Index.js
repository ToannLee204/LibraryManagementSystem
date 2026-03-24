(function ($) {
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _bookService = abp.services.app.book;

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function getStatusBadge(status) {
        switch (status) {
            case 'Borrowing': return '<span class="badge-borrowing">Đang mượn</span>';
            case 'Returned': return '<span class="badge-returned">Đã trả</span>';
            case 'ReturnedLate': return '<span class="badge-returnedlate">Trả muộn</span>';
            case 'Overdue': return '<span class="badge-overdue">Quá hạn</span>';
            default: return status;
        }
    }

    function loadTickets() {
        _borrowTicketService.getList({
            readerId: currentReaderId,
            skipCount: 0
        }).done(function (tickets) {
            var $body = $('#TicketTableBody').empty();

            if (tickets.length === 0) {
                $body.append(`<tr><td colspan="5" class="text-center text-muted fst-italic">Chưa có phiếu mượn nào</td></tr>`);
                return;
            }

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
                                <i class="fas fa-eye"></i> Chi tiết
                            </button>
                        </td>
                    </tr>`);
            });
        });
    }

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

    function loadBooks(search = '') {
        _bookService.getList({
            search: search,
            sorting: 'Title',
            skipCount: 0
        }).done(function (books) {
            var $list = $('#BookList').empty();

            if (books.length === 0) {
                $list.append(`<p class="text-muted fst-italic">Không tìm thấy sách nào</p>`);
                return;
            }

            books.forEach(function (book) {
                var coverHtml = book.coverImage
                    ? `<img src="${book.coverImage}" style="width:60px; height:80px; object-fit:cover; border-radius:6px;">`
                    : `<div style="width:60px; height:80px; background:#eff6ff; border-radius:6px; display:flex; align-items:center; justify-content:center; color:#2563eb;"><i class="fas fa-book"></i></div>`;

                $list.append(`
                    <div class="col-md-3">
                        <div class="d-flex gap-3 p-3 bg-white rounded-3 shadow-sm h-100">
                            ${coverHtml}
                            <div>
                                <div class="fw-bold" style="font-size:0.9rem;">${book.title}</div>
                                <div class="text-muted" style="font-size:0.8rem;">${book.authorName || ''}</div>
                                <div class="mt-1">
                                    <span class="badge-active" style="font-size:0.78rem;">
                                        Còn ${book.totalBooks} cuốn
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>`);
            });
        });
    }

    let searchTimeout;
    $('#BookSearchInput').on('input', function () {
        clearTimeout(searchTimeout);

        var value = $(this).val();

        searchTimeout = setTimeout(function () {
            loadBooks(value);
        }, 300);
    });

    loadTickets();
    loadBooks();
})(jQuery);