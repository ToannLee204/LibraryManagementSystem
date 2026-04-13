(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _categoryService = abp.services.app.category;

    // Ghi đè thông báo ABP chống crash khi dùng chung SweetAlert2
    abp.message.info = (message, title) => Swal.fire({ title: title || l('Information'), text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || l('Success'), text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || l('Warning'), text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || l('Error'), text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    $('form[name=categoryEditForm]').on('submit', function (e) {
        e.preventDefault();

        var $form = $(this);
        var input = {
            id: parseInt($form.find('input[name=Id]').val()),
            name: $form.find('input[name=Name]').val(),
            description: $form.find('textarea[name=Description]').val()
        };

        _categoryService.update(input).done(function () {
            abp.notify.success(l('SuccessfullyUpdated'));

            // Đóng modal chuẩn Bootstrap 5
            var modalEl = document.getElementById('CategoryEditModal');
            if (modalEl) {
                var modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) modalInstance.hide();
                else $('#CategoryEditModal').modal('hide');
            }

            abp.event.trigger('app.categoryUpdated');
        });
    });
})(jQuery);