(function ($) {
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
                // Checkbox thể loại trong form tạo mới
                $('#CreateCategoryList').append(`
                    <div class="form-check">
                        <input class="form-check-input create-category-check" type="checkbox"
                               value="${c.id}" id="cat_${c.id}">
                        <label class="form-check-label" for="cat_${c.id}">${c.name}</label>
                    </div>`);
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
        _$body.empty();

        if (_allBooks.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="7" class="text-center py-4 text-muted">
                        Không có sách nào.
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allBooks.length);
        var pageItems = _allBooks.slice(start, end);

        pageItems.forEach(function (book) {
            var coverHtml = book.coverImage
                ? `<img src="${book.coverImage}" class="book-cover">`
                : `<div class="book-cover-placeholder"><i class="fas fa-book"></i></div>`;

            var categoriesHtml = (book.categoryNames || [])
                .map(c => `<span class="category-badge">${c}</span>`)
                .join('');

            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            ${coverHtml}
                            <div>
                                <div class="book-title">${book.title}</div>
                                <div class="book-meta">${book.isbn || ''}</div>
                            </div>
                        </div>
                    </td>
                    <td>${book.authorName || '---'}</td>
                    <td>${book.publisherName || '---'}</td>
                    <td>${categoriesHtml || '<span class="text-muted fst-italic">Chưa có</span>'}</td>
                    <td class="text-center">${book.publishYear || '---'}</td>
                    <td class="text-center fw-bold">${book.totalBooks || 0}</td>
                    <td>
                        <div class="d-flex align-items-center gap-1">
                            <button class="action-btn edit-book border-0 bg-transparent" data-id="${book.id}" title="Sửa">
                                <i class="fas fa-pencil-alt"></i>
                            </button>
                            <button class="action-btn delete-book border-0 bg-transparent" data-id="${book.id}" data-title="${book.title}" title="Xóa">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                    </td>
                </tr>`);
        });

        renderPagination(start, end);
    }

    function renderPagination(start, end) {
        var total = _allBooks.length;
        var totalPages = Math.ceil(total / _pageSize);

        $('#PaginationInfo').show();
        $('#PaginationText').text(`Hiển thị ${start + 1} - ${end} trong số ${total} sách`);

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

        var categoryIds = [];
        $('.create-category-check:checked').each(function () {
            categoryIds.push(parseInt($(this).val()));
        });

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
                $('.create-category-check').prop('checked', false);
                loadBooks();
                abp.notify.success('Đã thêm sách!');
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
            `Xóa sách "${title}" sẽ xóa theo:\n- Tất cả thể loại liên quan\n- Tất cả đặt sách trước liên quan`,
            'Xác nhận xóa',
            function (isConfirmed) {
                if (isConfirmed) {
                    _bookService.delete(id).done(function () {
                        loadBooks();
                        abp.notify.warn('Đã xóa!');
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