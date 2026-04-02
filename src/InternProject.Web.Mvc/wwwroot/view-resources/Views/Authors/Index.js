(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _authorService = abp.services.app.author;
    var _$body = $('#AuthorTableBody');
    var _$form = $('#AuthorCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allAuthors = [];

    var icons = 'fa-user';


    function loadAuthors(search = '') {
        _authorService.getList({
            search: search,
            sorting: 'Name Desc',
            skipCount: 0
        }).done(function (result) {
            _allAuthors = result;
            _currentPage = 1;
            renderTable();
        });
    }

    function renderTable() {
        _$body.empty();

        if (_allAuthors.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="4" class="text-center py-4 text-muted">
                        ${l('NoAuthors')}
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allAuthors.length);
        var pageItems = _allAuthors.slice(start, end);

        pageItems.forEach(function (author, index) {
            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            <div class="author-icon">
                                <i class="fas ${icons}"></i>
                            </div>
                            <span class="author-name">${author.name}</span>
                        </div>
                    </td>
                    <td class="author-desc">${author.description || `<span class="text-muted fst-italic">${l('NoBiography')}</span>`}</td>
                    <td>
                        <span class="book-count-badge">
                            ${(author.bookCount || 0).toLocaleString()} ${l('Books')}
                        </span>
                    </td>
                    <td>
                        <div class="d-flex align-items-center gap-1">
                            <button class="action-btn edit-author border-0 bg-transparent" data-id="${author.id}" title="${l('Edit')}">
                                <i class="fas fa-pencil-alt"></i>
                            </button>
                            <button class="action-btn delete-author border-0 bg-transparent" data-id="${author.id}" data-name="${author.name}" title="${l('Delete')}">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                    </td>
                </tr>`);
        });

        renderPagination(start, end);
    }

    function renderPagination(start, end) {
        var total = _allAuthors.length;
        var totalPages = Math.ceil(total / _pageSize);

        $('#PaginationInfo').show();
        $('#PaginationText').text(abp.utils.formatString(l('ShowingAuthors'), start + 1, end, total));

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
        var totalPages = Math.ceil(_allAuthors.length / _pageSize);
        if (_currentPage < totalPages) { _currentPage++; renderTable(); }
    });
    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        renderTable();
    });

    // Mở modal tạo mới
    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#AuthorCreateModal')[0]).show();
    });

    // Thêm mới
    _$form.on('submit', function (e) {
        e.preventDefault();
        var input = $(this).serializeFormToObject();
        _authorService.create(input).done(function () {
            bootstrap.Modal.getInstance($('#AuthorCreateModal')[0]).hide();
            _$form[0].reset();
            loadAuthors();
            abp.notify.success(l('AuthorAdded'));
        });
    });

    // Mở modal sửa
    $(document).on('click', '.edit-author', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'Authors/EditModal?id=' + id,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#AuthorEditModal .modal-content').html(content);
                new bootstrap.Modal($('#AuthorEditModal')[0]).show();
            }
        });
    });

    // Xóa
    $(document).on('click', '.delete-author', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');

        abp.message.confirm(
            abp.utils.formatString(l('AuthorDeleteWarningMessage'), name),
            l('ConfirmDelete'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _authorService.delete(id).done(function () {
                        loadAuthors();
                        abp.notify.warn(l('AuthorDeleted'));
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
            loadAuthors(value);
        }, 300); 
    });

    abp.event.on('app.authorUpdated', function () {
        loadAuthors();
    });

    loadAuthors();
})(jQuery);