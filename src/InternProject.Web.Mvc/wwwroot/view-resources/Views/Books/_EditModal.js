(function ($) {
    var _bookService = abp.services.app.book;
    var _authorService = abp.services.app.author;
    var _publisherService = abp.services.app.publisher;
    var _categoryService = abp.services.app.category;

    function loadDropdowns() {
        var currentAuthorId = parseInt($('#CurrentAuthorId').val());
        var currentPublisherId = parseInt($('#CurrentPublisherId').val());
        var currentCategoryNames = $('#CurrentCategoryNames').val().split(',');

        _authorService.getList({ search: '', sorting: 'Name', skipCount: 0 }).done(function (authors) {
            authors.forEach(function (a) {
                var selected = a.id === currentAuthorId ? 'selected' : '';
                $('#EditAuthorId').append(`<option value="${a.id}" ${selected}>${a.name}</option>`);
            });
        });

        _publisherService.getList({ search: '', sorting: 'Name', skipCount: 0 }).done(function (publishers) {
            publishers.forEach(function (p) {
                var selected = p.id === currentPublisherId ? 'selected' : '';
                $('#EditPublisherId').append(`<option value="${p.id}" ${selected}>${p.name}</option>`);
            });
        });

        _categoryService.getList({ search: '', sorting: 'Name', skipCount: 0 }).done(function (categories) {
            categories.forEach(function (c) {
                var checked = currentCategoryNames.indexOf(c.name) >= 0 ? 'checked' : '';
                $('#EditCategoryList').append(`
                    <div class="form-check">
                        <input class="form-check-input edit-category-check" type="checkbox"
                               value="${c.id}" id="edit_cat_${c.id}" ${checked}>
                        <label class="form-check-label" for="edit_cat_${c.id}">${c.name}</label>
                    </div>`);
            });
        });
    }

    // Upload ảnh bìa
    $('#EditCoverInput').on('change', function () {
        var file = this.files[0];
        if (!file) return;
        var reader = new FileReader();
        reader.onload = function (e) {
            $('#EditCoverPreview').attr('src', e.target.result);
        };
        reader.readAsDataURL(file);
    });

    // Gỡ ảnh bìa
    $('#BtnRemoveCover').on('click', function () {
        abp.message.confirm('Gỡ ảnh bìa sách này?', 'Xác nhận', function (isConfirmed) {
            if (isConfirmed) {
                var id = parseInt($('input[name=Id]').val());
                _bookService.removeCover(id).done(function () {
                    $('#EditCoverPreview').attr('src', '/uploads/books/default.png');
                    $('#EditCoverImage').val('');
                    $('#BtnRemoveCover').hide();
                    abp.notify.success('Đã gỡ ảnh bìa!');
                });
            }
        });
    });

    // Submit
    $('form[name=bookEditForm]').on('submit', function (e) {
        e.preventDefault();
        var $form = $(this);
        var id = parseInt($form.find('input[name=Id]').val());

        var categoryIds = [];
        $('.edit-category-check:checked').each(function () {
            categoryIds.push(parseInt($(this).val()));
        });

        var infoInput = {
            id: id,
            title: $form.find('input[name=Title]').val(),
            description: $form.find('textarea[name=Description]').val(),
            isbn: $form.find('input[name=ISBN]').val(),
            authorId: parseInt($form.find('select[name=AuthorId]').val()),
            publisherId: parseInt($form.find('select[name=PublisherId]').val()),
            publishYear: parseInt($form.find('input[name=PublishYear]').val()),
            totalBooks: parseInt($form.find('input[name=TotalBooks]').val()),
        };

        var file = $('#EditCoverInput')[0].files[0];

        function doUpdate(coverImagePath) {
            _bookService.updateInfo(infoInput).done(function () {
                _bookService.updateCategories({
                    id: id,
                    categoryIds: categoryIds
                }).done(function () {
                    _bookService.updateCover({
                        id: id,
                        coverImage: coverImagePath
                    }).done(function () {
                        abp.notify.success('Cập nhật thành công!');
                        $('#BookEditModal').modal('hide');
                        abp.event.trigger('app.bookUpdated');
                    });
                });
            });
        }

        if (file) {
            var formData = new FormData();
            formData.append('file', file);
            $.ajax({
                url: abp.appPath + 'Books/UploadCover',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (result) {
                    if (result.result.success) {
                        doUpdate(result.result.path);
                    } else {
                        abp.notify.error(result.result.message);
                    }
                }
            });
        } else {
            doUpdate($('#EditCoverImage').val());
        }
    });

    loadDropdowns();
})(jQuery);