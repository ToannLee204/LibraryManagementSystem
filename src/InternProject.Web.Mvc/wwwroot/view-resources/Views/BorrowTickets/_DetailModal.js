(function ($) {
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _borrowTicketDetailService = abp.services.app.borrowTicketDetail;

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
        abp.message.confirm('Trả cuốn sách này?', 'Xác nhận', function (isConfirmed) {
            if (isConfirmed) {
                _borrowTicketDetailService.returnDetail({ detailId: detailId }).done(function () {
                    abp.notify.success('Trả sách thành công!');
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

        abp.message.confirm(
            `Báo hỏng sách "${title}"?\nNhập số tiền phạt:`,
            'Xác nhận',
            function (isConfirmed) {
                if (isConfirmed) {
                    var fineAmount = prompt('Nhập số tiền phạt (VNĐ):', '50000');
                    if (fineAmount === null) return;
                    fineAmount = parseFloat(fineAmount) || 0;

                    _borrowTicketDetailService.reportDamaged(detailId, fineAmount, '').done(function () {
                        abp.notify.warn(`Đã báo hỏng sách "${title}", tiền phạt: ${fineAmount.toLocaleString()} VNĐ`);
                        abp.event.trigger('app.borrowTicketUpdated');
                        reloadModal();
                    });
                }
            }
        );
    });

    // Báo mất sách
    $(document).on('click', '.lost-detail', function () {
        var detailId = parseInt($(this).data('id'));
        var title = $(this).data('title');

        abp.message.confirm(
            `Báo mất sách "${title}"?`,
            'Xác nhận',
            function (isConfirmed) {
                if (isConfirmed) {
                    var fineAmount = prompt('Nhập số tiền phạt (VNĐ):', '200000');
                    if (fineAmount === null) return;
                    fineAmount = parseFloat(fineAmount) || 0;

                    _borrowTicketDetailService.reportLost(detailId, fineAmount, '').done(function () {
                        abp.notify.warn(`Đã báo mất sách "${title}", tiền phạt: ${fineAmount.toLocaleString()} VNĐ`);
                        abp.event.trigger('app.borrowTicketUpdated');
                        reloadModal();
                    });
                }
            }
        );
    });

    // Trả tất cả
    $('#BtnReturnAll').on('click', function () {
        abp.message.confirm('Trả toàn bộ sách trong phiếu này?', 'Xác nhận', function (isConfirmed) {
            if (isConfirmed) {
                _borrowTicketService.return({ id: ticketId }).done(function () {
                    abp.notify.success('Trả sách thành công!');
                    $('#BorrowDetailModal').modal('hide');
                    abp.event.trigger('app.borrowTicketUpdated');
                });
            }
        });
    });
})(jQuery);