(function ($) {
    abp.message.info = (message, title) => Swal.fire({ title: title || 'Thông báo', text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || 'Thành công', text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || 'Cảnh báo', text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || 'Lỗi!', text: message, icon: 'error', confirmButtonColor: '#ef4444' });
    var L = abp.localization.getSource('InternProject');
    var _bookService = abp.services.app.book;
    var _authorService = abp.services.app.author;
    var _publisherService = abp.services.app.publisher;
    var _categoryService = abp.services.app.category;

    if (!abp.auth.isGranted('Pages.Books.Edit')) {
        $('form[name=bookEditForm] :input').prop('disabled', true);
    }
    if (!abp.auth.isGranted('Pages.Books.Edit')) {
        $('button[type="submit"]').hide();
    }
    function loadDropdowns() {
        var currentAuthorId = parseInt($('#CurrentAuthorId').val());
        var currentPublisherId = parseInt($('#CurrentPublisherId').val());
        var currentCategoryNames = $('#CurrentCategoryNames').val() ? $('#CurrentCategoryNames').val().split(',').map(n => n.trim()) : [];

        _authorService.getList({
            search: '',
            sorting: 'Name',
            skipCount: 0,
            maxResultCount: 1000 // Lấy nhiều để đủ danh sách chọn
        }).done(function (result) {
            var authors = result.items || result; // Lấy từ .items
            $('#EditAuthorId').empty().append(`<option value="">${L('SelectAuthor')}</option>`);
            authors.forEach(function (a) {
                var selected = a.id === currentAuthorId ? 'selected' : '';
                $('#EditAuthorId').append(`<option value="${a.id}" ${selected}>${a.name}</option>`);
            });
        });

        _publisherService.getList({
            search: '',
            sorting: 'Name',
            skipCount: 0,
            maxResultCount: 1000
        }).done(function (result) {
            var publishers = result.items || result; // Lấy từ .items
            $('#EditPublisherId').empty().append(`<option value="">${L('SelectPublisher')}</option>`);
            publishers.forEach(function (p) {
                var selected = p.id === currentPublisherId ? 'selected' : '';
                $('#EditPublisherId').append(`<option value="${p.id}" ${selected}>${p.name}</option>`);
            });
        });


        _categoryService.getList({
            search: '',
            sorting: 'Name',
            skipCount: 0,
            maxResultCount: 1000
        }).done(function (result) {
            var categories = result.items || result; // Lấy từ .items
            $('#EditCategoryList').empty();
            categories.forEach(function (c) {
                var isSelected = currentCategoryNames.includes(c.name) ? 'selected' : '';
                $('#EditCategoryList').append(`<option value="${c.id}" ${isSelected}>${c.name}</option>`);
            });

            // Khởi tạo lại Select2 sau khi đã append xong data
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
        Swal.fire({
            title: L('ConfirmRemoveCover') || 'Bạn có chắc muốn gỡ ảnh bìa này?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            confirmButtonText: 'Đồng ý gỡ',
            cancelButtonText: L('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                var id = parseInt($('input[name=Id]').val());
                Swal.showLoading(); // Hiện loading mượt mà

                _bookService.removeCover(id).done(function () {
                    Swal.close();
                    $('#EditCoverPreview').attr('src', '/uploads/books/default.png');
                    $('#EditCoverImage').val('');
                    $('#BtnRemoveCover').hide();
                    abp.notify.success(L('CoverRemoved') || 'Đã gỡ ảnh bìa!');
                }).fail(function () {
                    Swal.close();
                });
            }
        });
    });

    // Submit form Edit
    $('form[name=bookEditForm]').on('submit', function (e) {
        if (!abp.auth.isGranted('Pages.Books.Edit')) return;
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

    //$('#QuantityChange').on('input', function () {
    //    var current = parseInt($('#CurrentQuantity').val()) || 0;
    //    var change = parseInt($(this).val()) || 0;
    //    var finalQty = Math.max(0, current + change);

    //    $('#FinalTotalBooks').val(finalQty);

    //    if (change !== 0) {
    //        $('#QuantityPreview')
    //            .text(L('TotalAfterUpdate') + ' ' + finalQty)
    //            .removeClass('text-danger text-success')
    //            .addClass(change > 0 ? 'text-success' : 'text-danger')
    //            .show();
    //    } else {
    //        $('#QuantityPreview').hide();
    //    }
    //});

    loadDropdowns();
})(jQuery);