(function ($) {
    var l = abp.localization.getSource('InternProject');
    $(document).on('focusin', function (e) {
        if ($(e.target).closest('.swal2-container').length) {
            e.stopImmediatePropagation();
        }
    });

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
        Swal.fire({
            target: document.getElementById('BorrowDetailModal'),
            customClass: { backdrop: 'blur-backdrop' },
            title: l('Confirm'),
            text: l('ConfirmReturnThisBook'),
            icon: 'question', 
            showCancelButton: true,
            confirmButtonText: l('YesReturn'),
            cancelButtonText: l('Cancel')
        }).then((result) => {
            if (result.isConfirmed) {
                _borrowTicketDetailService.returnDetail({ detailId: detailId }).done(function () {
                    abp.notify.success(l('SuccessfullyReturned'));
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
                backdrop: 'blur-backdrop' 
            },
            position: 'top',
            title: abp.utils.formatString(l('ReportDamagedConfirmTitle'), title),
            text: l('EnterFineAmount'),
            input: 'number',
            inputValue: 50000,
            showCancelButton: true,
            confirmButtonText: l('Confirm'),
            cancelButtonText: l('Cancel'),
            inputValidator: (value) => {
                if (!value || value < 0) {
                    return l('InvalidFineAmount');
                }
            }
        }).then((result) => {
            if (result.isConfirmed) {
                var fineAmount = parseFloat(result.value) || 0;
                _borrowTicketDetailService.reportDamaged(detailId, fineAmount, '').done(function () {
                    abp.notify.warn: abp.utils.formatString(l('ReportDamagedSuccess'), title, fineAmount.toLocaleString());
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
                backdrop: 'blur-backdrop' 
            },
            position:'top',
            title: abp.utils.formatString(l('ReportLostConfirmTitle'), title),
            text: l('EnterFineAmount'),
            input: 'number',
            inputValue: 200000,
            showCancelButton: true,
            confirmButtonText: l('Confirm'),
            cancelButtonText: l('Cancel'),
            inputValidator: (value) => {
                if (!value || value < 0) {
                    return l('InvalidFineAmount');
                }
            }
        }).then((result) => {
            if (result.isConfirmed) {
                var fineAmount = parseFloat(result.value) || 0;
                _borrowTicketDetailService.reportLost(detailId, fineAmount, '').done(function () {
                    abp.notify.warn: abp.utils.formatString(l('ReportLostSuccess'), title, fineAmount.toLocaleString())
                    abp.event.trigger('app.borrowTicketUpdated');
                    reloadModal();
                });
            }
        });
    });

    // Trả tất cả
    $('#BtnReturnAll').on('click', function () {
        abp.message.confirm: l('ConfirmReturnAllPrompt'), l('Confirm'), function (isConfirmed) {
            if (isConfirmed) {
                _borrowTicketService.return({ id: ticketId }).done(function () {
                    abp.notify.success: l('SuccessfullyReturned')
                    $('#BorrowDetailModal').modal('hide');
                    abp.event.trigger('app.borrowTicketUpdated');
                });
            }
        });
    });
})(jQuery);