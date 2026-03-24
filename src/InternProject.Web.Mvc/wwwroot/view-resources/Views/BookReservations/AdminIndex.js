(function ($) {
    var _reservationService = abp.services.app.bookReservation;
    var _$body = $('#AdminResTableBody');
    var _pageSize = 8;
    var _currentPage = 1;
    var _allItems = [];

    function getStatusBadge(status) {
        switch (status) {
            case 'Pending': return '<span class="badge" style="background: #fef08a; color: #854d0e; border-radius: 20px; padding: 4px 12px;">Chờ duyệt</span>';
            case 'Approved': return '<span class="badge" style="background: #dbeafe; color: #2563eb; border-radius: 20px; padding: 4px 12px;">Đã duyệt</span>';
            case 'Completed': return '<span class="badge" style="background: #dcfce7; color: #16a34a; border-radius: 20px; padding: 4px 12px;">Hoàn tất</span>';
            case 'Cancelled': return '<span class="badge" style="background: #fee2e2; color: #dc2626; border-radius: 20px; padding: 4px 12px;">Đã hủy</span>';
            case 'Expired': return '<span class="badge" style="background: #e5e7eb; color: #374151; border-radius: 20px; padding: 4px 12px;">Hết hạn</span>';
            default: return status;
        }
    }

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function loadData() {
        _reservationService.getList({
            search: $('#SearchInput').val(),
            status: $('#StatusFilter').val()
        }).done(function (result) {
            _allItems = result;
            _currentPage = 1;
            renderTable();
        });
    }

    function renderTable() {
        _$body.empty();
        if (_allItems.length === 0) {
            _$body.append(`<tr><td colspan="7" class="text-center py-4 text-muted">Không có dữ liệu.</td></tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allItems.length);
        var pageItems = _allItems.slice(start, end);

        pageItems.forEach(function (res) {
            _$body.append(`
                <tr>
                    <td>
                        <div class="fw-bold">${res.readerName || '---'}</div>
                        <div class="text-muted" style="font-size: 0.8rem;">${res.cardNumber || '---'}</div>
                    </td>
                    <td class="fw-bold text-dark">${res.bookTitle || '---'}</td>
                    <td class="text-center fw-bold">${res.quantity}</td>
                    <td>${formatDate(res.reservationDate)}</td>
                    <td class="text-danger fw-bold">${formatDate(res.expectedDate)}</td>
                    <td>${getStatusBadge(res.status)}</td>
                    <td>
                        <div class="d-flex gap-1">
                            ${res.status === 'Pending' ? `
                            <button class="btn btn-sm btn-outline-primary btn-approve" data-id="${res.id}" title="Duyệt phiếu">
                                <i class="fas fa-check"></i>
                            </button>
                            <button class="btn btn-sm btn-outline-danger btn-cancel" data-id="${res.id}" title="Hủy phiếu">
                                <i class="fas fa-times"></i>
                            </button>` : ''}
                            
                            ${(res.status === 'Pending' || res.status === 'Approved') ? `
                            <button class="btn btn-sm btn-success btn-create-ticket" 
                                    data-id="${res.id}" 
                                    data-reader="${res.readerId}" 
                                    data-book="${res.bookId}" title="Tạo phiếu mượn (Khách đến lấy)">
                                <i class="fas fa-file-invoice"></i> Giao sách
                            </button>` : ''}
                        </div>
                    </td>
                </tr>`);
        });
        // (Bạn bê hàm renderPagination từ trang Index cũ sang đây nhé, y hệt luôn)
    }

    // Nút Duyệt
    $(document).on('click', '.btn-approve', function () {
        var id = $(this).data('id');
        _reservationService.updateStatus({ id: id, status: 'Approved' }).done(function () {
            abp.notify.success('Đã duyệt phiếu đặt sách!');
            loadData();
        });
    });

    // Nút Hủy
    $(document).on('click', '.btn-cancel', function () {
        var id = $(this).data('id');
        abp.message.confirm('Bạn muốn hủy yêu cầu đặt sách này?', 'Xác nhận', function (isConfirmed) {
            if (isConfirmed) {
                _reservationService.updateStatus({ id: id, status: 'Cancelled' }).done(function () {
                    abp.notify.warn('Đã hủy phiếu!');
                    loadData();
                });
            }
        });
    });

    // LUỒNG SỐ 2: NÚT TẠO PHIẾU MƯỢN GIAO SÁCH
    $(document).on('click', '.btn-create-ticket', function () {
        var readerId = $(this).data('reader');
        var bookId = $(this).data('book');
        var resId = $(this).data('id');

        // Chuyển hướng sang trang Quản lý Phiếu mượn và đính kèm thông tin lên URL
        window.location.href = `/BorrowTickets?autoCreate=true&readerId=${readerId}&bookId=${bookId}&resId=${resId}`;
    });

    $('#SearchButton').click(loadData);
    $('#StatusFilter').change(loadData);
    loadData();
})(jQuery);