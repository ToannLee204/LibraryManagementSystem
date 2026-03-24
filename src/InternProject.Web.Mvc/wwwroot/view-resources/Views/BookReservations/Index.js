(function ($) {
    var _reservationService = abp.services.app.bookReservation;
    var _bookService = abp.services.app.book; // Lấy sách đổ vào dropdown

    // UI Elements
    var _$historyBody = $('#HistoryTableBody');
    var _$cartBody = $('#CartTableBody');
    var _$bookSelect = $('#BookSelect');

    // Variables for Cart & History
    var _cartItems = [];
    var _allReservations = [];
    var _pageSize = 6;
    var _currentPage = 1;

    // ----- KHU VỰC 1: QUẢN LÝ GIỎ HÀNG -----

    // Load danh sách sách vào thẻ Select
    function loadBooksForSelect() {
        _bookService.getList({
            maxResultCount: 1000 // Tạm thời lấy hết để đưa vào dropdown
        }).done(function (result) {
            var options = '<option value="">-- Chọn sách bạn muốn mượn --</option>';
            result.forEach(function (book) {
                // Chỉ hiển thị sách còn số lượng
                if (book.totalBooks > 0) {
                    options += `<option value="${book.id}" data-name="${book.title}">
                                  ${book.title} (Còn: ${book.totalBooks})
                                </option>`;
                }
            });
            _$bookSelect.html(options);
        });
    }

    // Render Bảng giỏ hàng
    function renderCart() {
        _$cartBody.empty();
        if (_cartItems.length === 0) {
            _$cartBody.append(`
                <tr id="EmptyCartRow">
                    <td colspan="3" class="text-center py-4 text-muted" style="font-size: 0.9rem;">
                        Giỏ sách đang trống
                    </td>
                </tr>`);
            return;
        }

        _cartItems.forEach(function (item) {
            _$cartBody.append(`
                <tr>
                    <td class="fw-bold text-dark">${item.bookTitle}</td>
                    <td class="text-center">${item.quantity}</td>
                    <td class="text-center">
                        <button type="button" class="action-btn btn-danger remove-cart-btn" data-id="${item.bookId}">
                            <i class="fas fa-times"></i>
                        </button>
                    </td>
                </tr>
            `);
        });
    }

    // Nút Thêm sách
    $('#AddBookBtn').on('click', function () {
        var bookId = _$bookSelect.val();
        if (!bookId) {
            abp.notify.warn('Vui lòng chọn một cuốn sách!');
            return;
        }

        var bookTitle = _$bookSelect.find('option:selected').data('name');

        if (_cartItems.find(b => b.bookId == bookId)) {
            abp.notify.warn('Sách này đã có trong giỏ!');
            return;
        }

        if (_cartItems.length >= 5) {
            abp.notify.error('Bạn chỉ được đặt tối đa 5 cuốn sách!');
            return;
        }

        _cartItems.push({
            bookId: parseInt(bookId),
            bookTitle: bookTitle,
            quantity: 1 // Mặc định mỗi cuốn số lượng 1
        });

        renderCart();
        _$bookSelect.val(''); // Reset select
    });

    // Nút Xóa sách khỏi giỏ
    $(document).on('click', '.remove-cart-btn', function () {
        var bookId = $(this).data('id');
        _cartItems = _cartItems.filter(b => b.bookId != bookId);
        renderCart();
    });

    // Submit Yêu cầu
    $('#SubmitBtn').on('click', function () {
        if (_cartItems.length === 0) {
            abp.notify.error('Chưa có sách nào trong giỏ!');
            return;
        }

        // Lấy ReaderId từ thẻ hidden
        var readerId = $('#CurrentReaderId').val();
        if (!readerId || readerId == "0") {
            abp.notify.error('Lỗi: Không tìm thấy thông tin tài khoản Độc giả của bạn!');
            return;
        }

        var expectedDate = $('#ExpectedDate').val();
        abp.ui.setBusy($('.reservation-page'));

        // Vì Backend chỉ nhận 1 sách mỗi lần tạo, ta tạo mảng các lời gọi API (Promises)
        var promises = _cartItems.map(function (item) {
            var inputData = {
                readerId: parseInt(readerId),
                bookId: item.bookId,
                quantity: item.quantity,
                expectedDate: expectedDate,
                note: ""
            };
            return _reservationService.create(inputData);
        });

        // Đợi tất cả API chạy xong cùng lúc
        Promise.all(promises).then(function () {
            abp.notify.success('Tạo phiếu đặt sách thành công!');
            _cartItems = []; // Làm trống giỏ hàng
            renderCart();
            loadHistory(); // Load lại bảng lịch sử bên phải
        }).catch(function () {
            abp.notify.error('Có lỗi xảy ra khi tạo phiếu đặt sách!');
        }).finally(function () {
            abp.ui.clearBusy($('.reservation-page'));
        });
    });


    // ----- KHU VỰC 2: QUẢN LÝ LỊCH SỬ ĐẶT SÁCH -----

    function getStatusBadge(status) {
        switch (status) {
            case 'Pending': return '<span class="badge-pending">Chờ duyệt</span>';
            case 'Approved': return '<span class="badge-approved">Đã duyệt</span>';
            case 'Completed': return '<span class="badge-completed">Hoàn tất</span>';
            case 'Cancelled': return '<span class="badge-cancelled">Đã hủy</span>';
            default: return status;
        }
    }

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function loadHistory() {
        _reservationService.getList({
            // AppService backend sẽ tự lấy UserId của phiên hiện tại nên không cần truyền ReaderId
        }).done(function (result) {
            _allReservations = result;
            _currentPage = 1;
            renderHistoryTable();
        });
    }

    function renderHistoryTable() {
        _$historyBody.empty();

        if (_allReservations.length === 0) {
            _$historyBody.append(`
                <tr>
                    <td colspan="5" class="text-center py-4 text-muted">
                        Bạn chưa có lịch sử đặt sách nào.
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allReservations.length);
        var pageItems = _allReservations.slice(start, end);

        pageItems.forEach(function (res) {
            _$historyBody.append(`
                <tr>
                    <td class="fw-bold">${res.bookTitle || '---'}</td>
                    <td>${formatDate(res.reservationDate)}</td>
                    <td class="fw-bold">${formatDate(res.expectedDate)}</td>
                    <td>${getStatusBadge(res.status)}</td>
                    <td class="text-end">
                        ${res.status === 'Pending' ? `
                        <button class="action-btn btn-danger cancel-res border-0" data-id="${res.id}" title="Hủy phiếu">
                            <i class="fas fa-times"></i> Hủy
                        </button>` : ''}
                    </td>
                </tr>`);
        });

        renderPagination(start, end);
    }

    function renderPagination(start, end) {
        var total = _allReservations.length;
        var totalPages = Math.ceil(total / _pageSize);

        $('#PaginationInfo').show();
        $('#PaginationText').text(`Hiển thị ${start + 1} - ${end} / ${total}`);

        var $btns = $('#PaginationButtons').empty();
        $btns.append(`<button class="page-btn" id="PrevPage"><i class="fas fa-chevron-left"></i></button>`);
        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }
        $btns.append(`<button class="page-btn" id="NextPage"><i class="fas fa-chevron-right"></i></button>`);
    }

    // Phân trang
    $(document).on('click', '#PrevPage', function () {
        if (_currentPage > 1) { _currentPage--; renderHistoryTable(); }
    });
    $(document).on('click', '#NextPage', function () {
        if (_currentPage < Math.ceil(_allReservations.length / _pageSize)) { _currentPage++; renderHistoryTable(); }
    });
    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        renderHistoryTable();
    });

    // Nút Hủy phiếu
    $(document).on('click', '.cancel-res', function () {
        var id = parseInt($(this).data('id'));
        abp.message.confirm('Bạn có chắc chắn muốn hủy phiếu đặt trước cuốn sách này?', 'Xác nhận hủy', function (isConfirmed) {
            if (isConfirmed) {
                _reservationService.cancelReservation(id).done(function () {
                    abp.notify.success('Hủy phiếu thành công!');
                    loadHistory();
                });
            }
        });
    });

    // Khởi chạy khi load trang
    loadBooksForSelect();
    loadHistory();

})(jQuery);