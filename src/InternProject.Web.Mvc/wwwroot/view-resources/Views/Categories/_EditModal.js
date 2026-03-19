(function ($) {
    var _categoryService = abp.services.app.category;

    $('form[name=categoryEditForm]').on('submit', function (e) {
        e.preventDefault();

        var $form = $(this);
        var input = {
            id: parseInt($form.find('input[name=Id]').val()),
            name: $form.find('input[name=Name]').val(),
            description: $form.find('textarea[name=Description]').val()
        };

        _categoryService.update(input).done(function () {
            abp.notify.success('Cập nhật thành công!');
            $('#CategoryEditModal').modal('hide');
            abp.event.trigger('app.categoryUpdated'); 
        });
    });
})(jQuery);