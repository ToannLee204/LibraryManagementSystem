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
                abp.event.trigger('app.borrowTicketUpdated');
            }
        });
    }

    // --- HÀM TÍNH NGÀY TRỄ HẠN VÀ PHÍ PHẠT (ĐÃ FIX LỖI DATE FORMAT) ---
    function checkLateFee(dueDateIsoString, totalBooks = 1) {
        if (!dueDateIsoString) return { isLate: false, days: 0, fee: 0 };

        // Ép kiểu trực tiếp từ ISO string của C#
        var dueDate = new Date(dueDateIsoString);
        var today = new Date();

        // Xóa sạch giờ/phút/giây để so sánh thuần túy theo ngày
        dueDate.setHours(0, 0, 0, 0);
        today.setHours(0, 0, 0, 0);

        var timeDiff = today.getTime() - dueDate.getTime();
        var daysLate = Math.ceil(timeDiff / (1000 * 3600 * 24));

        if (daysLate > 0) {
            return {
                isLate: true,
                days: daysLate,
                fee: daysLate * 5000 * totalBooks // 5000đ/ngày/cuốn
            };
        }
        return { isLate: false, days: 0, fee: 0 };
    }

    // Trả từng cuốn
    $(document).on('click', '.return-detail', function () {
        var detailId = parseInt($(this).data('id'));

        // Lấy ngày chuẩn ISO từ thẻ input ẩn
        var dueDateIsoStr = $('#TicketDueDateISO').val();
        var lateInfo = checkLateFee(dueDateIsoStr, 1);

        var alertTitle = l('Confirm') || 'Xác nhận trả sách';
        var alertText = l('ConfirmReturnThisBook') || 'Bạn có chắc chắn muốn trả cuốn sách này?';
        var confirmColor = '#10b981';

        if (lateInfo.isLate) {
            alertTitle = '⚠️ Sách Trễ Hạn!';
            alertText = `Cuốn sách này đã trễ hạn ${lateInfo.days} ngày.\nPhí phạt: ${lateInfo.fee.toLocaleString()} VNĐ.\nBạn có đồng ý trả sách và thu phí?`;
            confirmColor = '#f59e0b';
        }

        Swal.fire({
            target: document.getElementById('BorrowDetailModal'),
            customClass: {
                backdrop: 'blur-backdrop',
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            },
            title: alertTitle,
            text: alertText,
            icon: lateInfo.isLate ? 'warning' : 'question',
            showCancelButton: true,
            confirmButtonColor: confirmColor,
            cancelButtonColor: '#64748b',
            confirmButtonText: l('YesReturn') || 'Đồng ý trả',
            cancelButtonText: l('Cancel') || 'Hủy'
        }).then((result) => {
            if (result.isConfirmed) {
                _borrowTicketService.returnDetail({ detailId: detailId, lateFee: lateInfo.fee }).done(function () {
                    abp.notify.success(l('SuccessfullyReturned') || 'Đã trả sách thành công!');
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
            confirmButtonColor: '#f59e0b',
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
            text: l('EnterFineAmount') || 'Nhập số tiền phạt đền bù (VNĐ)',
            input: 'number',
            inputValue: 200000,
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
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
                    reloadModal();
                });
            }
        });
    });

    // Trả tất cả 
    $('#BtnReturnAll').on('click', function () {
        var unreturnedBooksCount = $('.return-detail').length || 1;

        // Lấy ngày chuẩn ISO từ thẻ input ẩn
        var dueDateIsoStr = $('#TicketDueDateISO').val();
        var lateInfo = checkLateFee(dueDateIsoStr, unreturnedBooksCount);

        var alertTitle = l('Confirm') || 'Xác nhận trả toàn bộ';
        var alertText = l('ConfirmReturnAllPrompt') || 'Bạn có chắc chắn muốn trả tất cả sách trong phiếu này?';
        var confirmColor = 'var(--primary-color)';

        if (lateInfo.isLate) {
            alertTitle = '⚠️ Phiếu Mượn Trễ Hạn!';
            alertText = `Phiếu này đã trễ hạn ${lateInfo.days} ngày với ${unreturnedBooksCount} cuốn sách chưa trả.\nTổng phí phạt dự kiến: ${lateInfo.fee.toLocaleString()} VNĐ.\nBạn có đồng ý trả toàn bộ?`;
            confirmColor = '#f59e0b';
        }

        Swal.fire({
            target: document.getElementById('BorrowDetailModal'),
            customClass: {
                backdrop: 'blur-backdrop',
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            },
            title: alertTitle,
            text: alertText,
            icon: lateInfo.isLate ? 'warning' : 'question',
            showCancelButton: true,
            confirmButtonColor: confirmColor,
            cancelButtonColor: '#64748b',
            confirmButtonText: l('YesReturn') || 'Đồng ý trả',
            cancelButtonText: l('Cancel') || 'Hủy'
        }).then((result) => {
            if (result.isConfirmed) {
                _borrowTicketService.return({ id: ticketId, lateFee: lateInfo.fee }).done(function () {
                    abp.notify.success(l('SuccessfullyReturned') || 'Đã trả thành công!');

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