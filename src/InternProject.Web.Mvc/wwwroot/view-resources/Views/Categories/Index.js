(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _categoryService = abp.services.app.category;
    var _$body = $('#CategoryTableBody');
    var _$form = $('#CategoryCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allCategories = [];
    var _totalCount = 0;
    var _currentSorting = 'Name Asc';
    var _categoryIcon = 'fa-layer-group';

    // Ghi đè thông báo ABP chống crash khi dùng chung SweetAlert2
    abp.message.info = (message, title) => Swal.fire({ title: title || l('Information'), text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || l('Success'), text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || l('Warning'), text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || l('Error'), text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    function loadCategories(search = '') {
        var skipCount = (_currentPage - 1) * _pageSize;
        _categoryService.getList({
            search: search,
            sorting: _currentSorting,
            skipCount: skipCount,
            maxResultCount: _pageSize
        }).done(function (result) {
            _allCategories = result.items || result;
            _totalCount = result.totalCount || 0;
            renderTable();
        });
    }

    function renderTable() {
        _$body.empty();

        if (_allCategories.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="4" class="text-center py-5">
                        <div class="text-muted d-flex flex-column align-items-center">
                            <i class="fas fa-inbox fa-3x mb-3" style="color: var(--border-color);"></i>
                            <span>${l('NoCategories')}</span>
                        </div>
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        _allCategories.forEach(function (category) {
            // Cập nhật lại HTML của nút thao tác: thêm chữ đa ngôn ngữ
            var actionButtons = `
                <div class="action-group">
                    <button type="button" class="action-btn edit-category" data-id="${category.id}">
                        <i class="fas fa-pen"></i> ${l('Edit')}
                    </button>
                    <button type="button" class="action-btn delete-category" data-id="${category.id}" data-name="${category.name}">
                        <i class="fas fa-trash-alt"></i> ${l('Delete')}
                    </button>
                </div>
            `;

            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            <div class="category-icon"><i class="fas ${_categoryIcon}"></i></div>
                            <span class="category-name">${category.name}</span>
                        </div>
                    </td>
                    <td>
                        <div class="category-desc">
                            ${category.description || `<span class="text-muted fst-italic">${l('NoDescription')}</span>`}
                        </div>
                    </td>
                    <td>
                        <span class="book-count-badge">
                            <i class="fas fa-book fa-sm"></i> 
                            ${(category.bookCount || 0).toLocaleString()} ${l('Books')}
                        </span>
                    </td>
                    <td class="text-end">${actionButtons}</td>
                </tr>`);
        });

        renderPagination();
    }

    function renderPagination() {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _totalCount);

        $('#PaginationInfo').show();
        $('#PaginationText').text(abp.utils.formatString(l('ShowingCategories'), start + 1, end, _totalCount));

        var $btns = $('#PaginationButtons').empty();
        $btns.append(`<button class="page-btn" id="PrevPage" ${_currentPage === 1 ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-left"></i></button>`);

        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }

        $btns.append(`<button class="page-btn" id="NextPage" ${(_currentPage === totalPages || totalPages === 0) ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-right"></i></button>`);
    }

    $(document).on('click', '#PrevPage:not([disabled])', function () {
        if (_currentPage > 1) { _currentPage--; loadCategories($('#SearchInput').val()); }
    });

    $(document).on('click', '#NextPage:not([disabled])', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) { _currentPage++; loadCategories($('#SearchInput').val()); }
    });

    $(document).on('click', '.page-btn[data-page]', function () {
        if (!$(this).hasClass('active')) {
            _currentPage = parseInt($(this).data('page'));
            loadCategories($('#SearchInput').val());
        }
    });

    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#CategoryCreateModal')[0]).show();
    });

    _$form.on('submit', function (e) {
        e.preventDefault();
        var input = $(this).serializeFormToObject();
        _categoryService.create(input).done(function () {
            bootstrap.Modal.getInstance($('#CategoryCreateModal')[0]).hide();
            _$form[0].reset();
            loadCategories();
            abp.notify.success(l('CategoryAdded'));
        });
    });

    $(document).on('click', '.edit-category', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'Categories/EditModal?id=' + id,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#CategoryEditModal .modal-content').html(content);
                new bootstrap.Modal($('#CategoryEditModal')[0]).show();
            }
        });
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
        loadCategories($('#SearchInput').val());
    });

    // Chức năng Xóa dùng SweetAlert2 (Hỗ trợ đa ngôn ngữ)
    $(document).on('click', '.delete-category', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');

        Swal.fire({
            title: l('ConfirmDelete') || 'Confirm',
            text: abp.utils.formatString(l('CategoryDeleteWarningMessage'), name),
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            confirmButtonText: l('Yes') || 'Yes',
            cancelButtonText: l('Cancel') || 'Cancel',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _categoryService.delete(id).done(function () {
                    Swal.close();
                    loadCategories();
                    abp.notify.info(l('SuccessfullyDeleted'));
                }).fail(function () {
                    Swal.close();
                });
            }
        });
    });

    let searchTimeout;
    $('#SearchInput').on('input', function () {
        clearTimeout(searchTimeout);
        var value = $(this).val();
        searchTimeout = setTimeout(function () {
            _currentPage = 1;
            loadCategories(value);
        }, 400);
    });

    abp.event.on('app.categoryUpdated', function () {
        loadCategories();
    });

    loadCategories();
})(jQuery);