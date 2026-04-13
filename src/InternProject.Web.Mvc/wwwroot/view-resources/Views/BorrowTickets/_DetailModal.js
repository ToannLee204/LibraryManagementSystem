(function ($) {
    var l = abp.localization.getSource('InternProject');

    $(document).on('focusin', function (e) {
        if ($(e.target).closest('.swal2-container').length) {
            e.stopImmediatePropagation();
        }
    });

    var _borrowTicketService = abp.services.app.borrowTicket;
    var ticketId = parseInt($('#TicketId').val());

    function reloadModal() {
        abp.ajax({
            url: abp.appPath + 'BorrowTickets/DetailModal?id=' + ticketId,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#BorrowDetailModal .modal-content').html(content);
            }
        });
    }

    // Trả từng cuốn
    $(document).on('click', '.return-detail', function () {
        var detailId = parseInt($(this).data('id'));
        Swal.fire({
            target: document.getElementById('BorrowDetailModal'),
            customClass: {
                backdrop: 'blur-backdrop',
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            },
            title: l('Confirm') || 'Xác nhận',
            text: l('ConfirmReturnThisBook') || 'Bạn có chắc chắn muốn trả cuốn sách này?',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#10b981', // Màu xanh
            cancelButtonColor: '#64748b',
            confirmButtonText: l('YesReturn') || 'Đồng ý',
            cancelButtonText: l('Cancel') || 'Hủy'
        }).then((result) => {
            if (result.isConfirmed) {
                _borrowTicketService.returnDetail({ detailId: detailId }).done(function () {
                    abp.notify.success(l('SuccessfullyReturned') || 'Đã trả sách thành công!');
                    abp.event.trigger('app.borrowTicketUpdated');
                    reloadModal();
                });
            }
        });
    });

    // Báo hỏng sách
    $(document).on('click', '.damaged-detail', function () {
        var detailId = parseInt($(this).data('id'));
        var title = $(this).data('title');

        Swal.fire({
            target: document.getElementById('BorrowDetailModal'),
            customClass: {
                backdrop: 'blur-backdrop',
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            },
            position: 'top',
            title: abp.utils.formatString(l('ReportDamagedConfirmTitle'), title) || 'Báo hỏng sách',
            text: l('EnterFineAmount') || 'Nhập số tiền phạt (VNĐ)',
            input: 'number',
            inputValue: 50000,
            showCancelButton: true,
            confirmButtonColor: '#f59e0b', // Màu vàng/cam
            cancelButtonColor: '#64748b',
            confirmButtonText: l('Confirm') || 'Xác nhận',
            cancelButtonText: l('Cancel') || 'Hủy',
            inputValidator: (value) => {
                if (!value || value < 0) {
                    return l('InvalidFineAmount') || 'Số tiền phạt không hợp lệ!';
                }
            }
        }).then((result) => {
            if (result.isConfirmed) {
                var fineAmount = parseFloat(result.value) || 0;
                _borrowTicketService.reportDamaged(detailId, fineAmount, '').done(function () {
                    abp.notify.warn(abp.utils.formatString(l('ReportDamagedSuccess'), title, fineAmount.toLocaleString()));
                    abp.event.trigger('app.borrowTicketUpdated');
                    reloadModal();
                });
            }
        });
    });

    // Báo mất sách
    $(document).on('click', '.lost-detail', function () {
        var detailId = parseInt($(this).data('id'));
        var title = $(this).data('title');

        Swal.fire({
            target: document.getElementById('BorrowDetailModal'),
            customClass: {
                backdrop: 'blur-backdrop',
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            },
            position: 'top',
            title: abp.utils.formatString(l('ReportLostConfirmTitle'), title) || 'Báo mất sách',
            text: l('EnterFineAmount') || 'Nhập số tiền phạt (VNĐ)',
            input: 'number',
            inputValue: 200000,
            showCancelButton: true,
            confirmButtonColor: '#ef4444', // Màu đỏ
            cancelButtonColor: '#64748b',
            confirmButtonText: l('Confirm') || 'Xác nhận',
            cancelButtonText: l('Cancel') || 'Hủy',
            inputValidator: (value) => {
                if (!value || value < 0) {
                    return l('InvalidFineAmount') || 'Số tiền phạt không hợp lệ!';
                }
            }
        }).then((result) => {
            if (result.isConfirmed) {
                var fineAmount = parseFloat(result.value) || 0;
                _borrowTicketService.reportLost(detailId, fineAmount, '').done(function () {
                    abp.notify.warn(abp.utils.formatString(l('ReportLostSuccess'), title, fineAmount.toLocaleString()));
                    abp.event.trigger('app.borrowTicketUpdated');
                    reloadModal();
                });
            }
        });
    });

    // Trả tất cả 
    $('#BtnReturnAll').on('click', function () {
        Swal.fire({
            target: document.getElementById('BorrowDetailModal'),
            customClass: {
                backdrop: 'blur-backdrop',
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            },
            title: l('Confirm') || 'Xác nhận',
            text: l('ConfirmReturnAllPrompt') || 'Bạn có chắc chắn muốn trả tất cả sách?',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: 'var(--primary-color)',
            cancelButtonColor: '#64748b',
            confirmButtonText: l('YesReturn') || 'Đồng ý',
            cancelButtonText: l('Cancel') || 'Hủy'
        }).then((result) => {
            if (result.isConfirmed) {
                _borrowTicketService.return({ id: ticketId }).done(function () {
                    abp.notify.success(l('SuccessfullyReturned') || 'Đã trả thành công!');

                    // Logic tắt Modal chuẩn BS5
                    var modalEl = document.getElementById('BorrowDetailModal');
                    if (modalEl) {
                        var modalInstance = bootstrap.Modal.getInstance(modalEl);
                        if (modalInstance) modalInstance.hide();
                        else $('#BorrowDetailModal').modal('hide');
                    }

                    abp.event.trigger('app.borrowTicketUpdated');
                });
            }
        });
    });
})(jQuery);