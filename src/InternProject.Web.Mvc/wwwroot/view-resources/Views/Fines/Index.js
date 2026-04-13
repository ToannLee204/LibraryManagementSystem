(function ($) {
    var _fineService = abp.services.app.libraryFine;
    var _$body = $('#FineTableBody');
    var l = abp.localization.getSource('InternProject');

    // Fix lỗi crash thông báo của ABP khi dùng chung SweetAlert2
    abp.message.info = (message, title) => Swal.fire({ title: title || l('Information'), text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || l('Success'), text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || l('Warning'), text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || l('Error'), text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    function loadFines() {
        var status = $('#StatusFilter').val();

        _$body.html(`<tr><td colspan="9" class="text-center py-4 text-muted"><i class="fas fa-spinner fa-spin me-2"></i> ${l('LoadingData')}</td></tr>`);

        // Gọi API lấy danh sách
        _fineService.getList({ status: status }).done(function (result) {
            _$body.empty();

            if (result.length === 0) {
                _$body.append(`<tr><td colspan="9" class="text-center text-muted py-4">${l('NoFineData')}</td></tr>`);
                return;
            }

            result.forEach(function (fine) {
                // Format tiền tệ VNĐ
                var formattedAmount = new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(fine.amount);

                // Format ngày tháng
                var creationDate = new Date(fine.creationTime).toLocaleDateString('vi-VN');
                var paidDate = fine.paidDate ? new Date(fine.paidDate).toLocaleDateString('vi-VN') : '---';

                // Nút thu tiền chỉ bật khi Unpaid (dùng CSS class mới)
                var btnHtml = fine.status === 'Unpaid'
                    ? `<button type="button" class="btn-action-sm btn-pay-sm mark-paid-btn" data-id="${fine.id}" data-amount="${formattedAmount}">
                           <i class="fas fa-hand-holding-usd"></i> ${l('CollectMoney')}
                       </button>`
                    : `<button type="button" class="btn-action-sm btn-disabled-sm" disabled>
                           <i class="fas fa-check"></i> ${l('Collected')}
                       </button>`;

                // Badge trạng thái mới
                var statusBadge = fine.status === 'Unpaid'
                    ? `<span class="badge-modern badge-unpaid">${l('Unpaid')}</span>`
                    : `<span class="badge-modern badge-paid">${l('Paid')}</span>`;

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
        });
    }

    // Sử dụng SweetAlert2 cho chức năng Thu Tiền
    $(document).on('click', '.mark-paid-btn', function () {
        var fineId = $(this).data('id');
        var amount = $(this).data('amount');

        Swal.fire({
            title: l('ConfirmPayment') || 'Xác nhận thu tiền',
            text: abp.utils.formatString(l('ConfirmPaymentAmount'), amount) || `Xác nhận thu số tiền: ${amount}?`,
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#2563eb', // Màu xanh da trời
            cancelButtonColor: '#64748b',
            confirmButtonText: l('Yes') || 'Đồng ý',
            cancelButtonText: l('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _fineService.markAsPaid({ id: fineId }).done(function () {
                    Swal.close();
                    abp.notify.success(l('SuccessfullyCollected') || 'Đã thu tiền thành công!');
                    loadFines();
                }).fail(function () {
                    Swal.close();
                });
            }
        });
    });

    // Load lại dữ liệu khi đổi bộ lọc hoặc bấm nút Lọc
    $('#StatusFilter').on('change', function () {
        loadFines();
    });

    $('#BtnFilter').on('click', function () {
        loadFines();
    });

    // Tải dữ liệu lần đầu
    loadFines();
})(jQuery);