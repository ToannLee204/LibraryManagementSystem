(function ($) {
    var L = abp.localization.getSource('InternProject');
    var _readerService = abp.services.app.reader;

    $('form[name=readerRenewForm]').on('submit', function (e) {
        e.preventDefault();
        var $form = $(this);
        var input = {
            id: parseInt($form.find('input[name=Id]').val()),
            cardExpiryDate: $form.find('input[name=CardExpiryDate]').val()
        };

        _readerService.renewCard(input).done(function () {
            abp.notify.success(L('CardRenewedSuccessfully'));
            $('#ReaderRenewModal').modal('hide');
            abp.event.trigger('app.readerUpdated');
        });
    });
})(jQuery);