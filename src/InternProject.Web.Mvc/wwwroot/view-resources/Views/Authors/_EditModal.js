(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _authorService = abp.services.app.author;

    $('form[name=authorEditForm]').on('submit', function (e) {
        e.preventDefault();
        if (!abp.auth.isGranted('Pages.Authors.Edit')) {
            return abp.notify.error('No permission');
        }
        var $form = $(this); 

        var input = {
            id: parseInt($form.find('input[name=Id]').val()),
            name: $form.find('input[name=Name]').val(),     
            description: $form.find('textarea[name=Description]').val()
        };

        console.log(input); 

        _authorService.update(input).done(function () {
            abp.notify.success(l('SuccessfullyUpdated'));
            $('#AuthorEditModal').modal('hide');
            abp.event.trigger('app.authorUpdated');
        });
    });
})(jQuery);