(function ($) {
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _borrowTicketDetailService = abp.services.app.borrowTicketDetail;

    var ticketId = parseInt($('#TicketId').val());

    function getStatusBadge(status) {
        switch (status) {
            case 'Borrowing': return '<span class="badge-borrowing">Đang mượn</span>';
            case 'Returned': return '<span class="badge-returned">Đã trả</span>';
            case 'ReturnedLate': return '<span class="badge-returnedlate">Trả muộn</span>';
            case 'Overdue': return '<span class="badge-overdue">Quá hạn</span>';
            default: return status;
        }
    }

    // Trả từng cuốn
    $(document).on('click', '.return-detail', function () {
        var detailId = parseInt($(this).data('id'));
        abp.message.confirm('Trả cuốn sách này?', 'Xác nhận', function (isConfirmed) {
            if (isConfirmed) {
                _borrowTicketDetailService.returnDetail({ detailId: detailId }).done(function () {
                    abp.notify.success('Trả sách thành công!');
                    abp.event.trigger('app.borrowTicketUpdated');
                    // Reload lại modal
                    abp.ajax({
                        url: abp.appPath + 'BorrowTickets/DetailModal?id=' + ticketId,
                        type: 'GET', dataType: 'html',
                        success: function (content) {
                            $('#BorrowDetailModal .modal-content').html(content);
                        }
                    });
                });
            }
        });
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