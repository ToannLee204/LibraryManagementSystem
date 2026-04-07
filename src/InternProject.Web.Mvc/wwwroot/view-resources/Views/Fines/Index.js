(function ($) {
    var _fineService = abp.services.app.libraryFine; // Tên AppService của bạn
    var _$body = $('#FineTableBody');
    var l = abp.localization.getSource('InternProject');

    function loadFines() {
        var status = $('#StatusFilter').val();

        _$body.html(`<tr><td colspan="8" class="text-center py-4"><i class="fas fa-spinner fa-spin"></i> ${l('LoadingData')}</td></tr>`);

        // Gọi API lấy danh sách
        _fineService.getList({ status: status }).done(function (result) {
            _$body.empty();

            if (result.length === 0) {
                _$body.append(`<tr><td colspan="8" class="text-center text-muted py-4">${l('NoFineData')}</td></tr>`);
                return;
            }

            result.forEach(function (fine) {
                // Format tiền tệ VNĐ
                var formattedAmount = new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(fine.amount);

                // Format ngày tháng
                var creationDate = new Date(fine.creationTime).toLocaleDateString('vi-VN');
                var paidDate = fine.paidDate ? new Date(fine.paidDate).toLocaleDateString('vi-VN') : '---';

                // Nút thu tiền chỉ bật khi Unpaid
                var btnHtml = fine.status === 'Unpaid'
                    ? `<button class="btn-pay mark-paid-btn" data-id="${fine.id}" data-amount="${formattedAmount}"><i class="fas fa-check-circle me-1"></i> ${l('CollectMoney')}</button>`
                    : `<button class="btn-pay" disabled><i class="fas fa-check"></i> ${l('Collected')}</button>`;

                var statusBadge = fine.status === 'Unpaid'
                    ? `<span class="badge-unpaid">${l('Unpaid')}</span>`
                    : `<span class="badge-paid">${l('Paid')}</span>`;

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

    // Sự kiện khi bấm nút THU TIỀN
    $(document).on('click', '.mark-paid-btn', function () {
        var fineId = $(this).data('id');
        var amount = $(this).data('amount');

        abp.message.confirm(
            abp.utils.formatString(l('ConfirmPaymentAmount'), amount),
            l('ConfirmPayment'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _fineService.markAsPaid({ id: fineId }).done(function () {
                        abp.notify.success(l('SuccessfullyCollected'));
                        loadFines();
                    });
                }
            }
        );
    });

    $('#BtnFilter, #StatusFilter').on('change click', function () {
        loadFines();
    });

    loadFines();
})(jQuery);