(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _$body = $('#BorrowTableBody');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allTickets = [];

    function getStatusBadge(status) {
        switch (status) {
            case 'Borrowing': return `<span class="badge-borrowing"><i class="fas fa-book-reader"></i> ${l('Borrowing') || 'Đang mượn'}</span>`;
            case 'Returned': return `<span class="badge-returned"><i class="fas fa-check-circle"></i> ${l('Returned') || 'Đã trả'}</span>`;
            case 'ReturnedLate': return `<span class="badge-returnedlate"><i class="fas fa-exclamation-triangle"></i> ${l('ReturnedLate') || 'Trả trễ'}</span>`;
            case 'Overdue': return `<span class="badge-overdue"><i class="fas fa-clock"></i> ${l('Overdue') || 'Quá hạn'}</span>`;
            case 'Damaged': return `<span class="badge-damaged"><i class="fas fa-heart-broken"></i> ${l('Damaged') || 'Hư hỏng'}</span>`;
            case 'Lost': return `<span class="badge-lost"><i class="fas fa-times-circle"></i> ${l('Lost') || 'Làm mất'}</span>`;
            default: return status;
        }
    }

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function loadTickets(search = '') {
        _borrowTicketService.updateOverdue().always(function () {
            _borrowTicketService.getList({
                search: search,
                status: $('#StatusFilter').val(),
                skipCount: 0,
            }).done(function (result) {

                var items = result.items || [];

                var sortValue = $('#SortFilter').val();

                items.sort(function (a, b) {
                    var dateA = new Date(a.borrowDate).getTime();
                    var dateB = new Date(b.borrowDate).getTime();
                    return sortValue === 'desc' ? (dateB - dateA) : (dateA - dateB);
                });

                _allTickets = items;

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
                    <td colspan="7" class="text-center py-5">
                        <div class="text-muted d-flex flex-column align-items-center">
                            <i class="fas fa-inbox fa-3x mb-3" style="color: var(--border-color);"></i>
                            <span>${l('NoBorrowTickets') || 'Chưa có phiếu mượn nào'}</span>
                        </div>
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allTickets.length);
        var pageItems = _allTickets.slice(start, end);

        pageItems.forEach(function (ticket) {
            // NÚT THAO TÁC NẰM NGANG CHUẨN FORM
            var actions = `<div class="action-group">
                <button class="btn-action-sm btn-edit-sm detail-ticket" data-id="${ticket.id}">
                    <i class="fas fa-eye"></i> ${l('Detail')}
                </button>`;

            if (ticket.status === 'Borrowing' || ticket.status === 'Overdue') {
                actions += `
                <button class="btn-action-sm btn-qty-sm return-ticket" data-id="${ticket.id}">
                    <i class="fas fa-undo"></i> ${l('Return')}
                </button>`;
            }

            //if (ticket.status === 'Returned' || ticket.status === 'ReturnedLate') {
            //    actions += `
            //    <button class="btn-action-sm btn-delete-sm delete-ticket" data-id="${ticket.id}">
            //        <i class="fas fa-trash-alt"></i> ${l('Delete') || 'Xóa'}
            //    </button>`;
            //}
            actions += `</div>`;

            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-2">
                            <i class="fas fa-ticket-alt text-primary" style="opacity: 0.7;"></i>
                            <span class="fw-bold" style="color: var(--text-main);">${ticket.fullName || '---'}</span>
                        </div>
                    </td>
                    <td class="fw-medium">${ticket.cardNumber || '---'}</td>
                    <td>${formatDate(ticket.borrowDate)}</td>
                    <td>${formatDate(ticket.dueDate)}</td>
                    <td class="text-center fw-bold" style="color: var(--primary-color);">
                        ${ticket.details ? ticket.details.reduce((sum, d) => sum + d.quantity, 0) : 0}
                    </td>
                    <td>${getStatusBadge(ticket.status)}</td>
                    <td class="text-center">${actions}</td>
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

        $btns.append(`<button class="page-btn" id="PrevPage" ${_currentPage === 1 ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-left"></i></button>`);
        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }
        $btns.append(`<button class="page-btn" id="NextPage" ${(_currentPage === totalPages || totalPages === 0) ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-right"></i></button>`);
    }

    // Sự kiện Phân trang
    $(document).on('click', '#PrevPage:not([disabled])', function () {
        if (_currentPage > 1) { _currentPage--; renderTable(); }
    });
    $(document).on('click', '#NextPage:not([disabled])', function () {
        if (_currentPage < Math.ceil(_allTickets.length / _pageSize)) { _currentPage++; renderTable(); }
    });
    $(document).on('click', '.page-btn[data-page]', function () {
        if (!$(this).hasClass('active')) {
            _currentPage = parseInt($(this).data('page'));
            renderTable();
        }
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
            title: l('ConfirmReturnBook') || 'Xác nhận trả',
            text: l('ConfirmReturnAllBooks') || 'Bạn có chắc muốn trả toàn bộ sách trong phiếu này?',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#10b981',
            cancelButtonColor: '#64748b',
            confirmButtonText: l('YesReturn') || 'Đồng ý trả',
            cancelButtonText: l('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _borrowTicketService.return({ id: id }).done(function () {
                    Swal.close();
                    loadTickets();
                    abp.notify.success(l('SuccessfullyReturned') || 'Đã trả sách thành công!');
                }).fail(function () { Swal.close(); });
            }
        });
    });

    // Xóa phiếu mượn 
    $(document).on('click', '.delete-ticket', function () {
        var id = parseInt($(this).data('id'));

        Swal.fire({
            title: l('ConfirmDelete') || 'Xác nhận xóa',
            text: l('BorrowTicketDeleteWarningMessage') || 'Bạn có chắc chắn muốn xóa phiếu mượn này không?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: 'var(--danger-color, #ef4444)',
            cancelButtonColor: '#64748b',
            confirmButtonText: l('Yes') || 'Đồng ý xóa',
            cancelButtonText: l('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _borrowTicketService.delete(id).done(function () {
                    Swal.close();
                    loadTickets();
                    abp.notify.warn(l('SuccessfullyDeleted') || 'Đã xóa phiếu mượn thành công!');
                }).fail(function () {
                    Swal.close();
                });
            }
        });
    });

    // Tìm kiếm & Lọc (Debounce)
    let searchTimeout;
    $('#SearchInput').on('input', function () {
        clearTimeout(searchTimeout);
        var value = $(this).val();
        searchTimeout = setTimeout(function () {
            loadTickets(value);
        }, 400);
    });

    $('#StatusFilter, #SortFilter').on('change', function () {
        loadTickets($('#SearchInput').val());
    });

    // Auto Create Logic giữ nguyên
    var urlParams = new URLSearchParams(window.location.search);
    if (urlParams.get('autoCreate') === 'true') {
        var reqReaderId = urlParams.get('readerId');
        var reqBookId = urlParams.get('bookId');
        var reqResId = urlParams.get('resId');

        $('#BtnOpenCreate').click();

        setTimeout(function () {
            $('#ReaderId').val(reqReaderId).trigger('change');
            $('#BookSelect').val(reqBookId).trigger('change');

            setTimeout(function () {
                $('#AddBookBtn').click();
                abp.notify.info(l('AutoLoadInfo'));
            }, 300);

            $('body').append(`<input type="hidden" id="CompletedResId" value="${reqResId}" />`);
        }, 1000);
    }

    abp.event.on('app.borrowTicketUpdated', function () { loadTickets(); });

    loadTickets();
})(jQuery);