//(function ($) {
//    var _authorService = abp.services.app.author;
//    var _$modal = $('#AuthorEditModal');
//    var _$form = _$modal.find('form');

//    _$form.find('.save-button').on('click', function (e) {
//        e.preventDefault();
//        if (!_$form.valid()) { return; }
//        var author = _$form.serializeFormToObject();

//        abp.ui.setBusy(_$form);
//        _authorService.update(author).done(function () {
//            bootstrap.Modal.getInstance(_$modal[0]).hide();
//            abp.notify.info('Cập nhật thành công!');
//            $('#AuthorsTable').DataTable().ajax.reload();
//            abp.event.trigger('app.authorUpdated');
//        }).always(() => abp.ui.clearBusy(_$form));
//    });
//})(jQuery);
// _EditModal.js
(function ($) {
    var _authorService = abp.services.app.author;

    $('form[name=authorEditForm]').on('submit', function (e) {
        e.preventDefault();

        var $form = $(this); 

        var input = {
            id: parseInt($form.find('input[name=Id]').val()),
            name: $form.find('input[name=Name]').val(),     
            description: $form.find('textarea[name=Description]').val()
        };

        console.log(input); 

        _authorService.update(input).done(function () {
            abp.notify.success('Đã cập nhật!');
            $('#AuthorEditModal').modal('hide');
            abp.event.trigger('app.authorUpdated');
        });
    });
})(jQuery);