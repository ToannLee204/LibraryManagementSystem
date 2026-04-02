(function ($) {
    var L = abp.localization.getSource('InternProject');
    var _bookService = abp.services.app.book;
    var _authorService = abp.services.app.author;
    var _publisherService = abp.services.app.publisher;
    var _categoryService = abp.services.app.category;

    var _$body = $('#BookTableBody');
    var _$form = $('#BookCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allBooks = [];
    var _selectedCategoryIds = [];

    // Load dropdown tác giả, NXB, thể loại
    function loadDropdowns() {
        _authorService.getList({ search: '', sorting: 'Name', skipCount: 0 }).done(function (authors) {
            authors.forEach(function (a) {
                $('#AuthorFilter, #CreateAuthorId').append(`<option value="${a.id}">${a.name}</option>`);
            });
        });

        _publisherService.getList({ search: '', sorting: 'Name', skipCount: 0 }).done(function (publishers) {
            publishers.forEach(function (p) {
                $('#PublisherFilter, #CreatePublisherId').append(`<option value="${p.id}">${p.name}</option>`);
            });
        });

        _categoryService.getList({ search: '', sorting: 'Name', skipCount: 0 }).done(function (categories) {
            categories.forEach(function (c) {
                $('#CategoryFilter').append(`<option value="${c.id}">${c.name}</option>`);
                $('#CreateCategoryList').append(`<option value="${c.id}">${c.name}</option>`);
            });

            $('#CreateCategoryList').select2({
                theme: 'bootstrap-5',
                width: '100%',
                allowClear: true,
                dropdownParent: $('#BookCreateModal')
            });
        });
    }

    // Load danh sách sách
    function loadBooks(search = '') {
        _bookService.getList({
            search: search,
            sorting: 'Title Desc',
            skipCount: 0,
            authorId: $('#AuthorFilter').val() || null,
            publisherId: $('#PublisherFilter').val() || null,
            categoryId: $('#CategoryFilter').val() || null
        }).done(function (result) {
            _allBooks = result;
            _currentPage = 1;
            renderTable();
        });
    }

    function renderTable() {
        $('.popover').remove();

        _$body.empty();

        if (_allBooks.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="7" class="text-center py-4 text-muted">
                        ${L('NoBooks')}
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allBooks.length);
        var pageItems = _allBooks.slice(start, end);

        pageItems.forEach(function (book) {
            var coverSrc = book.coverImage || '/uploads/books/default.png';
            var coverHtml = book.coverImage
                ? `<img src="${book.coverImage}" class="book-cover">`
                : `<div class="book-cover-placeholder"><i class="fas fa-book"></i></div>`;

            var categoriesHtml = (book.categoryNames || [])
                .map(c => `<span class="category-badge">${c}</span>`)
                .join('');

            var popoverHtml = `
                <div class="d-flex gap-4" style="width: 850px;"> <img src="${coverSrc}" class="popover-cover-img">
                    
                    <div style="flex: 1; min-width: 0;">
                        <div style="font-size: 1.2rem; line-height: 1.8;">
                            <div class="text-truncate"><strong>${L('Author')}:</strong> ${book.authorName || '---'}</div>
                            <div class="text-truncate"><strong>${L('Publisher')}:</strong> ${book.publisherName || '---'}</div>
                            <div class="text-truncate"><strong>${L('Category')}:</strong> ${(book.categoryNames || []).join(', ') || '---'}</div>
                            <div class="text-success mt-2">
                                <strong>${L('CurrentQuantity')}:</strong> <span class="badge bg-success" style="font-size: 1.1rem;">${book.totalBooks || 0}</span> cuốn
                            </div>
                        </div>

                        <div class="popover-description">
                            <strong>${L('Description')}:</strong> ${book.description || '<span class="text-muted fst-italic">Chưa có mô tả cho cuốn sách này.</span>'}
                        </div>
                    </div>
                </div>
            `;
            var safePopoverHtml = popoverHtml.replace(/'/g, "&#39;");

            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            ${coverHtml}
                            <div>
                                <div class="book-title text-primary" 
                                     style="cursor: pointer; text-decoration: underline; text-underline-offset: 3px;"
                                     data-bs-toggle="popover" 
                                     data-bs-trigger="hover" 
                                     data-bs-placement="right" 
                                     data-bs-html="true" 
                                     data-bs-sanitize="false"
                                     title="<i class='fas fa-info-circle me-1'></i> ${book.title}" 
                                     data-bs-content='${safePopoverHtml}'>
                                    ${book.title}
                                </div>
                                <div class="book-meta mt-1">ISBN: <span class="fw-bold">${book.isbn || '---'}</span></div>
                            </div>
                        </div>
                    </td>
                    <td>${book.authorName || '---'}</td>
                    <td>${book.publisherName || '---'}</td>
                    <td>${categoriesHtml || `<span class="text-muted fst-italic">${L('NotAvailable')}</span>`}</td>
                    <td class="text-center">${book.publishYear || '---'}</td>
                    <td class="text-center fw-bold text-primary">${book.totalBooks || 0}</td>
                    <td>
                        <div class="d-flex align-items-center gap-1">
                            <button class="action-btn edit-book border-0 bg-transparent" data-id="${book.id}" title="${L('Edit')}">
                                <i class="fas fa-pencil-alt"></i>
                            </button>
                            <button class="action-btn delete-book border-0 bg-transparent" data-id="${book.id}" data-title="${book.title}" title="${L('Delete')}">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                    </td>
                </tr>`);
        });

        var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
        popoverTriggerList.map(function (popoverTriggerEl) {
            return new bootstrap.Popover(popoverTriggerEl);
        });

        renderPagination(start, end);
    }

    function renderPagination(start, end) {
        var total = _allBooks.length;
        var totalPages = Math.ceil(total / _pageSize);

        $('#PaginationInfo').show();
        $('#PaginationText').text(abp.utils.formatString(L('ShowingBooks'), start + 1, end, total));

        var $btns = $('#PaginationButtons').empty();
        $btns.append(`<button class="page-btn" id="PrevPage"><i class="fas fa-chevron-left"></i></button>`);
        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }
        $btns.append(`<button class="page-btn" id="NextPage"><i class="fas fa-chevron-right"></i></button>`);
    }

    // Phân trang
    $(document).on('click', '#PrevPage', function () {
        if (_currentPage > 1) { _currentPage--; renderTable(); }
    });
    $(document).on('click', '#NextPage', function () {
        if (_currentPage < Math.ceil(_allBooks.length / _pageSize)) { _currentPage++; renderTable(); }
    });
    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        renderTable();
    });

    // Upload ảnh bìa
    $('#CreateCoverInput').on('change', function () {
        var file = this.files[0];
        if (!file) return;

        var reader = new FileReader();
        reader.onload = function (e) {
            $('#CreateCoverPreview').attr('src', e.target.result).show();
        };
        reader.readAsDataURL(file);
    });

    // Mở modal tạo mới
    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#BookCreateModal')[0]).show();
    });

    // Thêm mới
    _$form.on('submit', function (e) {
        e.preventDefault();
        var input = $(this).serializeFormToObject();

        var selectedCats = $('#CreateCategoryList').val() || [];
        var categoryIds = selectedCats.map(id => parseInt(id));

        function doCreate(coverImagePath) {
            _bookService.create({
                title: input.Title,
                description: input.Description,
                isbn: input.ISBN,
                authorId: parseInt(input.AuthorId),
                publisherId: parseInt(input.PublisherId),
                publishYear: parseInt(input.PublishYear),
                totalBooks: parseInt(input.TotalBooks),
                coverImage: coverImagePath,
                categoryIds: categoryIds
            }).done(function () {
                bootstrap.Modal.getInstance($('#BookCreateModal')[0]).hide();
                _$form[0].reset();
                $('#CreateCoverPreview').attr('src', '').hide();
                $('#CreateCategoryList').val(null).trigger('change');
                loadBooks();
                abp.notify.success(L('BookAdded'));
            });
        }

        var file = $('#CreateCoverInput')[0].files[0];

        // Nếu có chọn ảnh thì upload trước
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
                        doCreate(result.result.path);
                    } else {
                        abp.notify.error(result.result.message);
                    }
                }
            });
        } else {
            // Không có ảnh thì create luôn
            doCreate(null);
        }
    });

    // Mở modal sửa
    $(document).on('click', '.edit-book', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'Books/EditModal?id=' + id,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#BookEditModal .modal-content').html(content);
                new bootstrap.Modal($('#BookEditModal')[0]).show();
            }
        });
    });

    // Xóa
    $(document).on('click', '.delete-book', function () {
        var id = parseInt($(this).data('id'));
        var title = $(this).data('title');
        abp.message.confirm(
            abp.utils.formatString(L('BookDeleteWarningMessage'), title),
            L('ConfirmDelete'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _bookService.delete(id).done(function () {
                        loadBooks();
                        abp.notify.warn(L('SuccessfullyDeleted'));
                    });
                }
            }
        );
    });

    // Tìm kiếm
    let searchTimeout;
    $('#SearchInput').on('input', function () {
        clearTimeout(searchTimeout);

        var value = $(this).val();

        searchTimeout = setTimeout(function () {
            loadBooks(value);
        }, 300);
    });
    // Lọc
    $('#AuthorFilter, #PublisherFilter, #CategoryFilter').on('change', function () {
        loadBooks($('#SearchInput').val());
    });

    abp.event.on('app.bookUpdated', function () { loadBooks(); });

    loadDropdowns();
    loadBooks();
})(jQuery);