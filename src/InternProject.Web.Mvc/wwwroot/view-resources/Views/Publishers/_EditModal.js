(function ($) {
    var L = abp.localization.getSource('InternProject');
    var _publisherService = abp.services.app.publisher;

    $('form[name=publisherEditForm]').on('submit', function (e) {
        e.preventDefault();
        var $form = $(this);
        var input = {
            id: parseInt($form.find('input[name=Id]').val()),
            name: $form.find('input[name=Name]').val(),
            phoneNumber: $form.find('input[name=PhoneNumber]').val(),
            address: $form.find('textarea[name=Address]').val()
        };

        _publisherService.update(input).done(function () {
            abp.notify.success(L('SuccessfullyUpdated'));

            // Fix tắt modal Bootstrap 5
            var modalEl = document.getElementById('PublisherEditModal');
            if (modalEl) {
                var modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) modalInstance.hide();
                else $('#PublisherEditModal').modal('hide');
            }

            abp.event.trigger('app.publisherUpdated');
        });
    });
})(jQuery);