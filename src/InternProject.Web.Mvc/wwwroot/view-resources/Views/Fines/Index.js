(function ($) {
    var _fineService = abp.services.app.libraryFine;
    var _$body = $('#FineTableBody');
    var l = abp.localization.getSource('InternProject');

    var _pageSize = 8;
    var _currentPage = 1;
    var _totalCount = 0;

    abp.message.info = (message, title) => Swal.fire({ title: title || l('Information'), text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || l('Success'), text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || l('Warning'), text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || l('Error'), text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    function loadFines() {
        var status = $('#StatusFilter').val();
        var reason = $('#ReasonFilter').val();
        var cardNumber = $('#CardNumberFilter').val();
        var skipCount = (_currentPage - 1) * _pageSize;

        _$body.html(`<tr><td colspan="9" class="text-center py-4 text-muted"><i class="fas fa-spinner fa-spin me-2"></i> ${l('LoadingData') || 'Đang tải...'}</td></tr>`);

        _fineService.getList({
            status: status,
            reason: reason,
            cardNumber: cardNumber,
            search: cardNumber,
            skipCount: skipCount,
            maxResultCount: _pageSize
        }).done(function (result) {
            _$body.empty();

            var items = result.items || result;
            _totalCount = result.totalCount || items.length;

            if (items.length === 0) {
                _$body.append(`<tr><td colspan="9" class="text-center text-muted py-4">${l('NoFineData') || 'Không có dữ liệu'}</td></tr>`);
                $('#PaginationInfo').hide();
                return;
            }

            items.forEach(function (fine) {
                var formattedAmount = new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(fine.amount);
                var creationDate = new Date(fine.creationTime).toLocaleDateString('vi-VN');
                var paidDate = fine.paidDate ? new Date(fine.paidDate).toLocaleDateString('vi-VN') : '---';

                var btnHtml = fine.status === 'Unpaid'
                    ? `<button type="button" class="btn-action-sm btn-pay-sm mark-paid-btn" data-id="${fine.id}" data-amount="${formattedAmount}" data-reader="${fine.readerId}">
                           <i class="fas fa-hand-holding-usd"></i> ${l('CollectMoney') || 'Thu tiền'}
                       </button>`
                    : `<button type="button" class="btn-action-sm btn-disabled-sm" disabled>
                           <i class="fas fa-check"></i> ${l('Collected') || 'Đã thu'}
                       </button>`;

                var statusBadge = fine.status === 'Unpaid'
                    ? `<span class="badge-modern badge-unpaid">${l('Unpaid') || 'Chưa thanh toán'}</span>`
                    : `<span class="badge-modern badge-paid">${l('Paid') || 'Đã thanh toán'}</span>`;

                _$body.append(`
                    <tr>
                        <td class="fw-bold text-primary">#${fine.borrowTicketDetailId}</td>
                        <td class="text-truncate fw-bold" style="max-width: 200px;" title="${fine.bookTitle}">${fine.bookTitle || '---'}</td> 
                        <td class="fw-bold text-muted">${fine.cardNumber || '---'}</td>
                        <td class="fw-bold text-muted">${fine.reason}</td>
                        <td class="text-end fw-bold text-danger">${formattedAmount}</td>
                        <td class="text-center">${creationDate}</td>
                        <td class="text-center">${statusBadge}</td>
                        <td class="text-center text-muted">${paidDate}</td>
                        <td class="text-center">${btnHtml}</td>
                    </tr>
                `);
            });

            renderPagination();
        });
    }

    function renderPagination() {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _totalCount);

        $('#PaginationInfo').show();
        $('#PaginationText').text(`Hiển thị ${start + 1}-${end} trong tổng số ${_totalCount} khoản phạt`);

        var $btns = $('#PaginationButtons').empty();

        $btns.append(`<button class="page-btn" id="PrevPage" ${_currentPage === 1 ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-left"></i></button>`);

        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }

        $btns.append(`<button class="page-btn" id="NextPage" ${(_currentPage === totalPages || totalPages === 0) ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-right"></i></button>`);
    }

    $(document).on('click', '#PrevPage:not([disabled])', function () {
        if (_currentPage > 1) { _currentPage--; loadFines(); }
    });

    $(document).on('click', '#NextPage:not([disabled])', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) { _currentPage++; loadFines(); }
    });

    $(document).on('click', '.page-btn[data-page]', function () {
        if (!$(this).hasClass('active')) {
            _currentPage = parseInt($(this).data('page'));
            loadFines();
        }
    });

    $(document).on('click', '.mark-paid-btn', function () {
        var fineId = $(this).data('id');
        var amount = $(this).data('amount');
        var readerId = $(this).data('reader');

        Swal.fire({
            title: 'Chọn phương thức thu',
            html: `Xác nhận xử lý khoản tiền: <b class="text-danger">${amount}</b><br/><br/>
                   <small class="text-muted">Lưu ý: Nếu tạo mã MoMo, hệ thống sẽ gộp <b>TẤT CẢ</b> các khoản dư nợ của thẻ này thành 1 mã quét duy nhất.</small>`,
            icon: 'question',
            showDenyButton: true,
            showCancelButton: true,
            confirmButtonText: '<i class="fas fa-money-bill-wave"></i> Thu Tiền Mặt',
            confirmButtonColor: '#10b981',
            denyButtonText: '<i class="fas fa-qrcode"></i> Tạo mã MoMo (Gộp nợ)',
            denyButtonColor: '#a50064',
            cancelButtonText: l('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-3 py-2 rounded shadow-sm border-0 m-1',
                denyButton: 'px-3 py-2 rounded shadow-sm border-0 m-1',
                cancelButton: 'px-3 py-2 rounded border-0 m-1'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _fineService.markAsPaid({ id: fineId }).done(function () {
                    Swal.close();
                    abp.notify.success(l('SuccessfullyCollected') || 'Đã thu tiền mặt thành công!');
                    loadFines();
                }).fail(function () {
                    Swal.close();
                });
            }
            else if (result.isDenied) {
                Swal.showLoading();
                $.ajax({
                    url: abp.appPath + 'Fines/GetMoMoUrl',
                    type: 'POST',
                    data: { fineId: fineId },
                    success: function (res) {
                        Swal.close();

                        if (res.result && res.result.success && res.result.url) {
                            window.open(res.result.url, '_blank');

                            Swal.fire({
                                title: 'Đang chờ thanh toán...',
                                text: 'Đã mở cổng thanh toán MoMo ở Tab mới. Yêu cầu độc giả quét mã...',
                                icon: 'info',
                                confirmButtonText: '<i class="fas fa-sync"></i> Đã quét xong / Tải lại bảng',
                                confirmButtonColor: '#2563eb'
                            }).then(() => {
                                loadFines();
                            });

                        } else {
                            var errorMsg = (res.result && res.result.message) ? res.result.message : 'Không thể tạo mã MoMo!';
                            abp.message.error(errorMsg);
                        }
                    },
                    error: function () {
                        Swal.close();
                        abp.message.error('Lỗi khi kết nối đến máy chủ thanh toán MoMo!');
                    }
                });
            }
        });
    });

    $('#StatusFilter, #ReasonFilter').on('change', function () {
        _currentPage = 1;
        loadFines();
    });

    $('#CardNumberFilter').on('keypress', function (e) {
        if (e.which === 13) {
            _currentPage = 1;
            loadFines();
        }
    });

    $('#BtnFilter').on('click', function () {
        _currentPage = 1;
        loadFines();
    });
    $('#BtnResetFilter').on('click', function () {
        $('#CardNumberFilter').val('');
        $('#ReasonFilter').val('');
        $('#StatusFilter').val('Unpaid');
        _currentPage = 1;
        loadFines();
    });

    loadFines();
})(jQuery);