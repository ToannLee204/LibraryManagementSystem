(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _$body = $('#BorrowTableBody');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allTickets = [];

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

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function loadTickets(search = '') {
        // Cập nhật quá hạn trước
        _borrowTicketService.updateOverdue().always(function () {
            _borrowTicketService.getList({
                search: search,
                status: $('#StatusFilter').val(),
                fromDate: $('#FromDate').val() || null,
                toDate: $('#ToDate').val() || null,
                skipCount: 0,
                
            }).done(function (result) {
                var sortValue = $('#SortFilter').val();
                result.sort(function (a, b) {
                    var dateA = new Date(a.borrowDate).getTime();
                    var dateB = new Date(b.borrowDate).getTime();
                    return sortValue === 'desc' ? (dateB - dateA) : (dateA - dateB);
                });
                _allTickets = result;
                _currentPage = 1;
                renderTable();
            });
        });
    }

    function renderTable() {
        _$body.empty();

        if (_allTickets.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="7" class="text-center py-4 text-muted">
                        ${l('NoBorrowTickets')}
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allTickets.length);
        var pageItems = _allTickets.slice(start, end);

        pageItems.forEach(function (ticket) {
            _$body.append(`
                <tr>
                    <td class="fw-bold">${ticket.fullName || '---'}</td>
                    <td>${ticket.cardNumber || '---'}</td>
                    <td>${formatDate(ticket.borrowDate)}</td>
                    <td>${formatDate(ticket.dueDate)}</td>
                    <td class="fw-bold">${ticket.details ? ticket.details.reduce((sum, d) => sum + d.quantity, 0) : 0}</td>
                    <td>${getStatusBadge(ticket.status)}</td>
                    <td>
                        <div class="d-flex align-items-center gap-1">
                            <button class="action-btn detail-ticket border-0 bg-transparent" data-id="${ticket.id}" title="${l('ViewDetail')}">
                                <i class="fas fa-eye"></i>
                            </button>
                            ${ticket.status === 'Borrowing' || ticket.status === 'Overdue' ? `
                            <button class="action-btn return-ticket border-0 bg-transparent" data-id="${ticket.id}" title="${l('ReturnBookAction')}">
                                <i class="fas fa-undo"></i>
                            </button>` : ''}
                            ${ticket.status === 'Returned' || ticket.status === 'ReturnedLate' ? `
                            <button class="action-btn delete-ticket border-0 bg-transparent" data-id="${ticket.id}" title="${l('Delete')}">
                                <i class="fas fa-trash"></i>
                            </button>` : ''}
                        </div>
                    </td>
                </tr>`);
        });

        renderPagination(start, end);
    }

    function renderPagination(start, end) {
        var total = _allTickets.length;
        var totalPages = Math.ceil(total / _pageSize);

        $('#PaginationInfo').show();
        $('#PaginationText').text(abp.utils.formatString(l('ShowingTickets'), start + 1, end, total));

        var $btns = $('#PaginationButtons').empty();
        $btns.append(`<button class="page-btn" id="PrevPage"><i class="fas fa-chevron-left"></i></button>`);
        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }
        $btns.append(`<button class="page-btn" id="NextPage"><i class="fas fa-chevron-right"></i></button>`);
    }

    // Phân trang
    $(document).on('click', '#PrevPage', function () {
        if (_currentPage > 1) { _currentPage--; renderTable(); }
    });
    $(document).on('click', '#NextPage', function () {
        if (_currentPage < Math.ceil(_allTickets.length / _pageSize)) { _currentPage++; renderTable(); }
    });
    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        renderTable();
    });

    // Mở modal tạo phiếu
    $('#BtnOpenCreate').on('click', function () {
        abp.ajax({
            url: abp.appPath + 'BorrowTickets/CreateModal',
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#BorrowCreateModal .modal-content').html(content);
                new bootstrap.Modal($('#BorrowCreateModal')[0]).show();
            }
        });
    });

    // Xem chi tiết
    $(document).on('click', '.detail-ticket', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'BorrowTickets/DetailModal?id=' + id,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#BorrowDetailModal .modal-content').html(content);
                new bootstrap.Modal($('#BorrowDetailModal')[0]).show();
            }
        });
    });

    // Trả toàn bộ 
    $(document).on('click', '.return-ticket', function () {
        var id = parseInt($(this).data('id'));
        Swal.fire({
            title: l('ConfirmReturnBook'),
            text: l('ConfirmReturnAllBooks'),
            icon: 'question', 
            showCancelButton: true,
            confirmButtonColor: '#2563eb', 
            confirmButtonText: l('YesReturn'),
            cancelButtonText: l('Cancel')
        }).then((result) => {
            if (result.isConfirmed) {
                _borrowTicketService.return({ id: id }).done(function () {
                    loadTickets(); 
                    abp.notify.success(l('SuccessfullyReturned'));
                });
            }
        });
    });

    // Xóa
    $(document).on('click', '.delete-ticket', function () {
        var id = parseInt($(this).data('id'));
        abp.message.confirm(
            l('BorrowTicketDeleteWarningMessage'),
            L('ConfirmDelete'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _borrowTicketService.delete(id).done(function () {
                        loadTickets();
                        abp.notify.warn(l('SuccessfullyDeleted'));
                    });
                }
            }
        );
    });

    // Tìm kiếm
    //$('#SearchButton').on('click', function () { loadTickets($('#SearchInput').val()); });
    //$('#SearchInput').on('keypress', function (e) { if (e.which === 13) loadTickets($(this).val()); });
    //$('#SearchInput').on('input', function () { if ($(this).val() === '') loadTickets(''); });
    // Tìm kiếm
    let searchTimeout;
    $('#SearchInput').on('input', function () {
        clearTimeout(searchTimeout);

        var value = $(this).val();

        searchTimeout = setTimeout(function () {
            loadTickets(value);
        }, 300);
    });
    // Lọc
    $('#StatusFilter, #FromDate, #ToDate, #SortFilter').on('change', function () {
        loadTickets($('#SearchInput').val());
    });

    var urlParams = new URLSearchParams(window.location.search);
    if (urlParams.get('autoCreate') === 'true') {
        var reqReaderId = urlParams.get('readerId');
        var reqBookId = urlParams.get('bookId');
        var reqResId = urlParams.get('resId');

        // Bấm mở Modal tạo phiếu mượn
        $('#BtnOpenCreate').click();

        // Chờ 1 giây để Modal load xong AJAX rồi điền dữ liệu
        setTimeout(function () {
            // Giả sử thẻ select chọn độc giả của bạn có id là ReaderId
            $('#ReaderId').val(reqReaderId).trigger('change');

            // Giả sử thẻ select chọn sách của bạn có id là BookSelect và nút thêm là AddBookBtn
            $('#BookSelect').val(reqBookId).trigger('change');

            // Tự động bấm nút "+" để thêm sách vào lưới
            setTimeout(function () {
                $('#AddBookBtn').click();
                abp.notify.info(l('AutoLoadInfo'));
            }, 300);

            // Ghi nhớ cái ReservationId này (có thể nhét vào 1 thẻ hidden tạm)
            // Để lát nữa khi bạn bấm "Lưu Phiếu Mượn", bạn gọi thêm API chuyển trạng thái phiếu đặt thành Completed
            $('body').append(`<input type="hidden" id="CompletedResId" value="${reqResId}" />`);

        }, 1000);
    }

    abp.event.on('app.borrowTicketUpdated', function () { loadTickets(); });

    loadTickets();
})(jQuery);