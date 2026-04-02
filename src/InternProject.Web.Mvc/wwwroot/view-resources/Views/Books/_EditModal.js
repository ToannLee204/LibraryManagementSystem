(function ($) {
    var _bookService = abp.services.app.book;
    var _authorService = abp.services.app.author;
    var _publisherService = abp.services.app.publisher;
    var _categoryService = abp.services.app.category;

    function loadDropdowns() {
        var currentAuthorId = parseInt($('#CurrentAuthorId').val());
        var currentPublisherId = parseInt($('#CurrentPublisherId').val());
        var currentCategoryNames = $('#CurrentCategoryNames').val() ? $('#CurrentCategoryNames').val().split(',').map(n => n.trim()) : [];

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
                var isSelected = currentCategoryNames.includes(c.name) ? 'selected' : '';
                $('#EditCategoryList').append(`<option value="${c.id}" ${isSelected}>${c.name}</option>`);
            });

            $('#EditCategoryList').select2({
                theme: 'bootstrap-5',
                width: '100%',
                allowClear: true,
                dropdownParent: $('#BookEditModal') 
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
        abp.message.confirm(L('ConfirmRemoveCover'), L('Confirm'), function (isConfirmed) {
            if (isConfirmed) {
                var id = parseInt($('input[name=Id]').val());
                _bookService.removeCover(id).done(function () {
                    $('#EditCoverPreview').attr('src', '/uploads/books/default.png');
                    $('#EditCoverImage').val('');
                    $('#BtnRemoveCover').hide();
                    abp.notify.success(L('CoverRemoved'));
                });
            }
        });
    });

    // Submit form Edit
    $('form[name=bookEditForm]').on('submit', function (e) {
        e.preventDefault();
        var $form = $(this);
        var id = parseInt($form.find('input[name=Id]').val());

        var selectedCats = $('#EditCategoryList').val() || [];
        var categoryIds = selectedCats.map(cid => parseInt(cid));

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
                        abp.notify.success(L('SuccessfullyUpdated'));

                        var modalEl = document.getElementById('BookEditModal');
                        if (modalEl) {
                            var modalInstance = bootstrap.Modal.getInstance(modalEl);
                            if (modalInstance) modalInstance.hide();
                            else $('#BookEditModal').modal('hide');
                        }

                        abp.event.trigger('app.bookUpdated');
                    });
                });
            });
        }

        // Logic upload ảnh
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

    $('#QuantityChange').on('input', function () {
        var current = parseInt($('#CurrentQuantity').val()) || 0;
        var change = parseInt($(this).val()) || 0;

        var finalQty = current + change;

        if (finalQty < 0) {
            finalQty = 0;
        }

        // Cập nhật giá trị vào thẻ ẩn để Submit
        $('#FinalTotalBooks').val(finalQty);

        if (change !== 0) {
            $('#QuantityPreview')
                .text(L('TotalAfterUpdate') + ' ' + finalQty)
                .removeClass('text-danger text-success')
                .addClass(change > 0 ? 'text-success' : 'text-danger') 
                .show();
        } else {
            $('#QuantityPreview').hide();
        }
    });

    loadDropdowns();
})(jQuery);