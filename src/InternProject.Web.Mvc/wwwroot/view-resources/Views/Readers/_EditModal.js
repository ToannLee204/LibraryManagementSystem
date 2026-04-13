(function ($) {
    var L = abp.localization.getSource('InternProject');
    var _readerService = abp.services.app.reader;

    // Set giá trị mặc định cho dropdown Giới tính
    var gender = $('#GenderSelect').data('gender');
    $('#GenderSelect').val(gender);

    $('form[name=readerEditForm]').on('submit', function (e) {
        e.preventDefault();

        var $form = $(this);

        var input = {
            id: parseInt($form.find('input[name=Id]').val()),
            fullName: $form.find('input[name=FullName]').val(),
            dateOfBirth: $form.find('input[name=DateOfBirth]').val(),
            gender: $form.find('select[name=Gender]').val(),
            phoneNumber: $form.find('input[name=PhoneNumber]').val(),
            email: $form.find('input[name=Email]').val(),
            idCard: $form.find('input[name=IdCard]').val(),
            address: $form.find('input[name=Address]').val()
        };

        _readerService.updateInfo(input).done(function () {
            abp.notify.success(L('SuccessfullyUpdated') || 'Cập nhật thành công!');

            // Fix tắt modal chuẩn Bootstrap 5 để không bị lỗi kẹt màn hình
            var modalEl = document.getElementById('ReaderEditModal');
            if (modalEl) {
                var modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) modalInstance.hide();
                else $('#ReaderEditModal').modal('hide'); // Fallback nếu instance đéo tồn tại
            }

            abp.event.trigger('app.readerUpdated');
        });
    });
})(jQuery);