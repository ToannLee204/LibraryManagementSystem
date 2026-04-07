(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _categoryService = abp.services.app.category;
    var _$body = $('#CategoryTableBody');
    var _$form = $('#CategoryCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allCategories = [];
    var _totalCount = 0;

    // Icons ngẫu nhiên cho thể loại
    var icons = ['fa-book', 'fa-flask', 'fa-landmark', 'fa-lightbulb',
        'fa-heart', 'fa-globe', 'fa-music', 'fa-paint-brush'];

    function getIcon(index) {
        return icons[index % icons.length];
    }

    // Load danh sách
    function loadCategories(search = '') {
        var skipCount = (_currentPage - 1) * _pageSize;
        _categoryService.getList({
            search: search,
            sorting: 'Name Desc',
            skipCount: skipCount,       
            maxResultCount: _pageSize
        }).done(function (result) {
            _allCategories = result.items || result;
            _totalCount = result.totalCount || 0;
            renderTable();
        });
    }

    // Render bảng có phân trang
    function renderTable() {
        _$body.empty();

        if (_allCategories.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="4" class="text-center py-4 text-muted">
                        ${l('NoCategories')}
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;

        _allCategories.forEach(function (category, index) {
            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            <div class="category-icon">
                                <i class="fas ${getIcon(start + index)}"></i>
                            </div>
                            <span class="category-name">${category.name}</span>
                        </div>
                    </td>
                    <td class="category-desc">${category.description || `<span class="text-muted fst-italic">${l('NoDescription')}</span>`}</td>
                    <td>
                        <span class="book-count-badge">
                            ${(category.bookCount || 0).toLocaleString()} ${l('Books')}
                        </span>
                    </td>
                    <td class="d-flex align-items-center gap-2">
                        <button class="action-btn edit-category" data-id="${category.id}" title="${l('Edit')}">
                            <i class="fas fa-pencil-alt"></i>
                        </button>
                        <button class="action-btn delete-category" data-id="${category.id}" data-name="${category.name}" title="${l('Delete')}">
                            <i class="fas fa-trash"></i>
                        </button>
                    </td>
                </tr>`);
        });

        // Phân trang
        renderPagination();
    }

    function renderPagination() {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _totalCount);

        $('#PaginationInfo').show();
        $('#PaginationText').text(abp.utils.formatString(l('ShowingCategories'), start + 1, end, _totalCount));

        var $btns = $('#PaginationButtons').empty();
        $btns.append(`<button class="page-btn" id="PrevPage"><i class="fas fa-chevron-left"></i></button>`);
        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }
        $btns.append(`<button class="page-btn" id="NextPage"><i class="fas fa-chevron-right"></i></button>`);
    }

    $(document).on('click', '#PrevPage', function () {
        if (_currentPage > 1) {
            _currentPage--;
            loadCategories($('#SearchInput').val());
        }
    });

    $(document).on('click', '#NextPage', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) {
            _currentPage++;
            loadCategories($('#SearchInput').val());
        }
    });

    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        loadCategories($('#SearchInput').val());
    });

    // Mở modal tạo mới
    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#CategoryCreateModal')[0]).show();
    });

    // Thêm mới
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

    // Mở modal sửa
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

    // Xóa
    $(document).on('click', '.delete-category', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');
        abp.message.confirm(
            abp.utils.formatString(l('CategoryDeleteWarningMessage'), name),
            l('ConfirmDelete'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _categoryService.delete(id).done(function () {
                        loadCategories();
                        abp.notify.warn(l('SuccessfullyDeleted'));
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
            _currentPage = 1;
            loadCategories(value);
        }, 300);
    });
    // Reload sau cập nhật
    abp.event.on('app.categoryUpdated', function () {
        loadCategories();
    });

    loadCategories();
})(jQuery);