(function ($) {

    abp.message.info = (message, title) => Swal.fire({ title: title || 'Thông báo', text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || 'Thành công', text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || 'Cảnh báo', text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || 'Lỗi!', text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    var L = abp.localization.getSource('InternProject');
    var _bookService = abp.services.app.book;
    var _totalCount = 0;

    var _$body = $('#BookTableBody');
    var _$form = $('#BookCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allBooks = [];
    var _currentSorting = 'Title Desc';

    $(function () {
        $('#CreateCategoryList').select2({
            theme: 'bootstrap-5',
            width: '100%',
            allowClear: true,
            placeholder: L('SelectCategory') || 'Chọn thể loại...',
            dropdownParent: $('#BookCreateModal')
        });

        if (!abp.auth.isGranted('Pages.Books.Create')) {
            $('#BtnOpenCreate').hide();
        }
    });

    var _isLoaded = { author: false, publisher: false, category: false };

    $('#AuthorFilter').on('mousedown focus', function () {
        if (_isLoaded.author) return;
        _isLoaded.author = true;
        var $filter = $(this);
        var originalText = $filter.find('option:first').text();
        $filter.find('option:first').text('-- Đang tải... --');
        abp.services.app.author.getList({ maxResultCount: 1000 }).done(function (result) {
            var items = result.items || result;
            $filter.find('option:first').text(originalText);
            items.forEach(function (item) {
                var id = item.id !== undefined ? item.id : item.Id;
                var name = item.name !== undefined ? item.name : item.Name;
                $filter.append(`<option value="${id}">${name}</option>`);
            });
        });
    });

    $('#PublisherFilter').on('mousedown focus', function () {
        if (_isLoaded.publisher) return;
        _isLoaded.publisher = true;
        var $filter = $(this);
        var originalText = $filter.find('option:first').text();
        $filter.find('option:first').text('-- Đang tải... --');
        abp.services.app.publisher.getList({ maxResultCount: 1000 }).done(function (result) {
            var items = result.items || result;
            $filter.find('option:first').text(originalText);
            items.forEach(function (item) {
                var id = item.id !== undefined ? item.id : item.Id;
                var name = item.name !== undefined ? item.name : item.Name;
                $filter.append(`<option value="${id}">${name}</option>`);
            });
        });
    });

    $('#CategoryFilter').on('mousedown focus', function () {
        if (_isLoaded.category) return;
        _isLoaded.category = true;
        var $filter = $(this);
        var originalText = $filter.find('option:first').text();
        $filter.find('option:first').text('-- Đang tải... --');
        abp.services.app.category.getList({ maxResultCount: 1000 }).done(function (result) {
            var items = result.items || result;
            $filter.find('option:first').text(originalText);
            items.forEach(function (item) {
                var id = item.id !== undefined ? item.id : item.Id;
                var name = item.name !== undefined ? item.name : item.Name;
                $filter.append(`<option value="${id}">${name}</option>`);
            });
        });
    });

    function loadBooks(search = '') {
        var skipCount = (_currentPage - 1) * _pageSize;
        var authId = $('#AuthorFilter').val();
        var pubId = $('#PublisherFilter').val();
        var catId = $('#CategoryFilter').val();
        _bookService.getList({
            search: search,
            sorting: _currentSorting,
            skipCount: skipCount,
            maxResultCount: _pageSize,
            authorId: authId ? parseInt(authId) : undefined,
            publisherId: pubId ? parseInt(pubId) : undefined,
            categoryId: catId ? parseInt(catId) : undefined
        }).done(function (result) {
            _allBooks = result.items || result;
            _totalCount = result.totalCount;
            renderTable();
        });
    }

    function renderTable() {
        $('.popover').remove();
        _$body.empty();

        if (_allBooks.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="7" class="text-center py-5">
                        <div class="text-muted d-flex flex-column align-items-center">
                            <i class="fas fa-inbox fa-3x mb-3" style="color: var(--border-color);"></i>
                            <span>${L('NoBooks')}</span>
                        </div>
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        _allBooks.forEach(function (book) {
            // HTML CHO CỘT ACTIONS NẰM NGANG & ĐA NGÔN NGỮ
            var actions = `<div class="action-group">`;

            if (abp.auth.isGranted('Pages.Books.Edit')) {
                actions += `
                    <button class="btn-action-sm btn-qty-sm update-quantity" data-id="${book.id}" data-title="${book.title}" data-current="${book.totalBooks}">
                        <i class="fas fa-cubes"></i> ${L('UpdateQuantity')}
                    </button>
                    <button class="btn-action-sm btn-edit-sm edit-book" data-id="${book.id}">
                        <i class="fas fa-pen"></i> ${L('Edit')}
                    </button>`;
            }

            if (abp.auth.isGranted('Pages.Books.Delete')) {
                actions += `
                    <button class="btn-action-sm btn-delete-sm delete-book" data-id="${book.id}" data-title="${book.title}">
                        <i class="fas fa-trash-alt"></i> ${L('Delete')}
                    </button>`;
            }
            actions += `</div>`;

            var coverSrc = book.coverImage || '/uploads/books/default.png';
            var coverHtml = book.coverImage
                ? `<img src="${book.coverImage}" class="book-cover">`
                : `<div class="book-cover-placeholder"><i class="fas fa-book"></i></div>`;

            var categoriesHtml = (book.categoryNames || [])
                .map(c => `<span class="category-badge">${c}</span>`)
                .join('');

            var popoverHtml = `
                <div class="d-flex gap-4" style="width: 700px;"> 
                    <img src="${coverSrc}" class="popover-cover-img">
                    <div style="flex: 1; min-width: 0;">
                        <div style="font-size: 1rem; line-height: 1.6;">
                            <div class="text-truncate"><strong style="color: var(--text-main);">${L('Author')}:</strong> <span style="color: var(--text-muted);">${book.authorName || '---'}</span></div>
                            <div class="text-truncate"><strong style="color: var(--text-main);">${L('Publisher')}:</strong> <span style="color: var(--text-muted);">${book.publisherName || '---'}</span></div>
                            <div class="mt-1 mb-2">
                                <strong style="color: var(--text-main);">${L('Category')}:</strong> <br/>
                                <div class="mt-1">${categoriesHtml || '<span class="text-muted">---</span>'}</div>
                            </div>
                            <div class="mt-3 p-2 rounded" style="background: var(--primary-light); color: var(--primary-color);">
                                <i class="fas fa-cubes me-1"></i> <strong>${L('CurrentQuantity')}:</strong> <span class="fw-bold" style="font-size: 1.1rem;">${book.totalBooks || 0}</span> cuốn
                            </div>
                        </div>
                        <div class="popover-description">
                            <strong style="color: var(--text-main);">${L('Description')}:</strong><br/> ${book.description || '<span class="text-muted fst-italic">Chưa có mô tả cho cuốn sách này.</span>'}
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
                                <div class="book-title" 
                                     style="cursor: pointer; transition: color 0.2s;"
                                     onmouseover="this.style.color='var(--primary-color)'"
                                     onmouseout="this.style.color='var(--text-main)'"
                                     data-bs-toggle="popover" 
                                     data-bs-trigger="hover" 
                                     data-bs-placement="right" 
                                     data-bs-html="true" 
                                     data-bs-sanitize="false"
                                     title="<i class='fas fa-book-open me-2 text-primary'></i> ${book.title}" 
                                     data-bs-content='${safePopoverHtml}'>
                                    ${book.title}
                                </div>
                                <div class="book-meta mt-1">ISBN: <span class="fw-medium text-dark">${book.isbn || '---'}</span></div>
                            </div>
                        </div>
                    </td>
                    <td>${book.authorName || '---'}</td>
                    <td>${book.publisherName || '---'}</td>
                    <td>${categoriesHtml || `<span class="text-muted fst-italic">${L('NotAvailable')}</span>`}</td>
                    <td class="text-center">${book.publishYear || '---'}</td>
                    <td class="text-center fw-bold" style="color: var(--primary-color);">${book.totalBooks || 0}</td>
                    <td class="text-center">${actions}</td>
                </tr>`);
        });

        var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
        popoverTriggerList.map(function (popoverTriggerEl) {
            return new bootstrap.Popover(popoverTriggerEl, {
                customClass: 'modern-popover'
            });
        });

        renderPagination();
    }

    function renderPagination() {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _totalCount);

        $('#PaginationInfo').show();
        $('#PaginationText').text(abp.utils.formatString(L('ShowingBooks'), start + 1, end, _totalCount));

        var $btns = $('#PaginationButtons').empty();
        $btns.append(`<button class="page-btn" id="PrevPage" ${_currentPage === 1 ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-left"></i></button>`);

        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }

        $btns.append(`<button class="page-btn" id="NextPage" ${(_currentPage === totalPages || totalPages === 0) ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-right"></i></button>`);
    }

    $(document).on('click', '#PrevPage:not([disabled])', function () {
        if (_currentPage > 1) { _currentPage--; loadBooks($('#SearchInput').val()); }
    });
    $(document).on('click', '#NextPage:not([disabled])', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) { _currentPage++; loadBooks($('#SearchInput').val()); }
    });
    $(document).on('click', '.page-btn[data-page]', function () {
        if (!$(this).hasClass('active')) {
            _currentPage = parseInt($(this).data('page'));
            loadBooks($('#SearchInput').val());
        }
    });

    $(document).on('click', 'th.sortable', function () {
        var sortColumn = $(this).data('sort');
        var isAsc = $(this).hasClass('sort-asc');

        $('th.sortable').removeClass('sort-asc sort-desc');
        $('th.sortable i').removeClass('fa-sort-up fa-sort-down text-primary').addClass('fa-sort text-muted');

        if (!isAsc) {
            $(this).addClass('sort-asc');
            $(this).find('i').removeClass('fa-sort text-muted').addClass('fa-sort-up text-primary');
            _currentSorting = sortColumn + ' Asc';
        } else {
            $(this).addClass('sort-desc');
            $(this).find('i').removeClass('fa-sort-up text-muted').addClass('fa-sort-down text-primary');
            _currentSorting = sortColumn + ' Desc';
        }

        _currentPage = 1;
        loadBooks($('#SearchInput').val());
    });

    $('#CreateCoverInput').on('change', function () {
        var file = this.files[0];
        if (!file) return;
        var reader = new FileReader();
        reader.onload = function (e) {
            $('#CreateCoverPreview').attr('src', e.target.result).show();
        };
        reader.readAsDataURL(file);
    });

    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#BookCreateModal')[0]).show();
    });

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
                var modalInstance = bootstrap.Modal.getInstance($('#BookCreateModal')[0]);
                if (modalInstance) modalInstance.hide();
                _$form[0].reset();
                $('#CreateCoverPreview').attr('src', '/uploads/books/default.png');
                $('#CreateCategoryList').val(null).trigger('change');
                loadBooks();
                abp.notify.success(L('BookAdded') || "Đã thêm sách!");
            });
        }

        var file = $('#CreateCoverInput')[0].files[0];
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
            doCreate(null);
        }
    });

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

    $(document).on('click', '.update-quantity', function () {
        var id = parseInt($(this).data('id'));
        var currentQty = parseInt($(this).data('current')) || 0;
        var title = $(this).data('title');

        Swal.fire({
            title: L('Quantity') || 'Cập nhật số lượng',
            html: `
                <div class="text-start" style="text-align: left;">
                    <p class="mb-2">Sách: <strong class="text-primary">${title}</strong></p>
                    <p class="mb-3">Hiện có: <strong class="fs-5">${currentQty}</strong> cuốn</p>
                    <label class="custom-form-label mb-1">Nhập số thay đổi (+ để thêm, - để giảm):</label>
                    <input type="number" id="swal-qty-change" class="form-control form-control-lg text-center fw-bold" placeholder="...">
                    <div id="swal-qty-preview" class="mt-3 p-2 rounded fw-bold text-center" style="display:none; background: var(--bg-color); border: 1px solid var(--border-color);"></div>
                </div>
            `,
            showCancelButton: true,
            cancelButtonText: L('Cancel') || 'Hủy',
            confirmButtonText: L('Save') || 'Lưu thay đổi',
            confirmButtonColor: 'var(--primary-color)',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            },
            didOpen: () => {
                const input = document.getElementById('swal-qty-change');
                const preview = document.getElementById('swal-qty-preview');
                input.focus();

                input.addEventListener('input', () => {
                    let change = parseInt(input.value);
                    if (isNaN(change)) {
                        preview.style.display = 'none';
                        Swal.disableButtons();
                        return;
                    }

                    let finalQty = currentQty + change;
                    if (finalQty < 0) {
                        preview.innerHTML = `<span class="text-danger"><i class="fas fa-exclamation-triangle"></i> Lỗi: Không thể giảm quá ${currentQty} cuốn!</span>`;
                        preview.style.display = 'block';
                        Swal.disableButtons();
                    } else {
                        let colorClass = change > 0 ? 'text-success' : (change < 0 ? 'text-warning' : 'text-primary');
                        let actionText = change > 0 ? `Thêm ${change}` : `Giảm ${Math.abs(change)}`;
                        preview.innerHTML = `<span class="${colorClass}"><i class="fas fa-check-circle"></i> => ${actionText}. Tổng mới: ${finalQty} cuốn</span>`;
                        preview.style.display = 'block';
                        Swal.enableButtons();
                    }
                });
            },
            preConfirm: () => {
                let change = parseInt(document.getElementById('swal-qty-change').value);
                if (isNaN(change) || change === 0) {
                    Swal.showValidationMessage('Vui lòng nhập số lượng hợp lệ');
                    return false;
                }
                return currentQty + change;
            }
        }).then((result) => {
            if (result.isConfirmed) {
                _bookService.updateTotalBooks({ id: id, totalBooks: result.value }).done(function () {
                    loadBooks();
                    abp.notify.success(L('SuccessfullyUpdated') || 'Thành công!');
                });
            }
        });
    });

    $(document).on('click', '.delete-book', function () {
        var id = parseInt($(this).data('id'));
        var title = $(this).data('title');

        Swal.fire({
            title: L('ConfirmDelete') || 'Xác nhận xóa',
            text: abp.utils.formatString(L('BookDeleteWarningMessage'), title),
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: 'var(--danger-color, #ef4444)',
            cancelButtonColor: '#64748b',
            confirmButtonText: L('Yes') || 'Đồng ý xóa',
            cancelButtonText: L('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _bookService.delete(id).done(function () {
                    Swal.close();
                    loadBooks();
                    abp.notify.warn(L('SuccessfullyDeleted') || 'Đã xóa!');
                }).fail(function () { Swal.close(); });
            }
        });
    });

    let searchTimeout;
    $('#SearchInput').on('input', function () {
        clearTimeout(searchTimeout);
        var value = $(this).val();
        searchTimeout = setTimeout(function () { _currentPage = 1; loadBooks(value); }, 400);
    });

    $('#ResetFilters').on('click', function () {
        $('#SearchInput').val('');
        $('#AuthorFilter').val('');
        $('#PublisherFilter').val('');
        $('#CategoryFilter').val('');
        _currentPage = 1;
        loadBooks();
    });

    $('#AuthorFilter, #PublisherFilter, #CategoryFilter').on('change', function () {
        _currentPage = 1;
        loadBooks($('#SearchInput').val());
    });

    abp.event.on('app.bookUpdated', function () { loadBooks(); });

    loadBooks();
})(jQuery);