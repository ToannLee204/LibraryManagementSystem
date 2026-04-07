(function ($) {
    var L = abp.localization.getSource('InternProject');
    var _publisherService = abp.services.app.publisher;
    var _$body = $('#PublisherTableBody');
    var _$form = $('#PublisherCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allPublishers = [];
    var _totalCount = 0;

    var icons = ['fa-building', 'fa-print', 'fa-book-open', 'fa-newspaper',
        'fa-bookmark', 'fa-archive', 'fa-library', 'fa-pen'];

    function getIcon(index) {
        return icons[index % icons.length];
    }

    function loadPublishers(search = '') {
        var skipCount = (_currentPage - 1) * _pageSize;

        _publisherService.getList({
            search: search,
            sorting: 'Name Desc',
            skipCount: skipCount,       
            maxResultCount: _pageSize    
        }).done(function (result) {
            _allPublishers = result.items || result;
            _totalCount = result.totalCount || 0;
            renderTable();
        });
    }

    function renderTable() {
        _$body.empty();

        if (_allPublishers.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="5" class="text-center py-4 text-muted">
                        ${L('NoPublishers')}
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;

        _allPublishers.forEach(function (publisher, index) {
            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            <div class="publisher-icon">
                                <i class="fas ${getIcon(start + index)}"></i>
                            </div>
                            <span class="publisher-name">${publisher.name}</span>
                        </div>
                    </td>
                    <td>${publisher.phoneNumber || `<span class="text-muted fst-italic">${L('NotAvailable')}</span>`}</td>
                    <td>${publisher.address || `<span class="text-muted fst-italic">${L('NotAvailable')}</span>`}</td>
                    <td>
                        <span class="book-count-badge">
                            ${(publisher.bookCount || 0).toLocaleString()} ${L('Books')}
                        </span>
                    </td>
                    <td>
                        <div class="d-flex align-items-center gap-1">
                            <button class="action-btn edit-publisher border-0 bg-transparent" data-id="${publisher.id}" title="${L('Edit')}">
                                <i class="fas fa-pencil-alt"></i>
                            </button>
                            <button class="action-btn delete-publisher border-0 bg-transparent" data-id="${publisher.id}" data-name="${publisher.name}" title="${L('Delete')}">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                    </td>
                </tr>`);
        });

        renderPagination();
    }

    function renderPagination() {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _totalCount);

        $('#PaginationInfo').show();
        $('#PaginationText').text(abp.utils.formatString(L('ShowingPublishers'), start + 1, end, _totalCount));

        var $btns = $('#PaginationButtons').empty();
        $btns.append(`<button class="page-btn" id="PrevPage"><i class="fas fa-chevron-left"></i></button>`);
        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }
        $btns.append(`<button class="page-btn" id="NextPage"><i class="fas fa-chevron-right"></i></button>`);
    }

    // Phân trang
    $(document).on('click', '#PrevPage', function () {
        if (_currentPage > 1) {
            _currentPage--;
            loadPublishers($('#SearchInput').val());
        }
    });

    $(document).on('click', '#NextPage', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) {
            _currentPage++;
            loadPublishers($('#SearchInput').val());
        }
    });

    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        loadPublishers($('#SearchInput').val());
    });

    // Mở modal tạo mới
    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#PublisherCreateModal')[0]).show();
    });

    // Thêm mới
    _$form.on('submit', function (e) {
        e.preventDefault();
        var input = $(this).serializeFormToObject();
        _publisherService.create(input).done(function () {
            bootstrap.Modal.getInstance($('#PublisherCreateModal')[0]).hide();
            _$form[0].reset();
            loadPublishers();
            abp.notify.success(L('PublisherAdded'));
        });
    });

    // Mở modal sửa
    $(document).on('click', '.edit-publisher', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'Publishers/EditModal?id=' + id,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#PublisherEditModal .modal-content').html(content);
                new bootstrap.Modal($('#PublisherEditModal')[0]).show();
            }
        });
    });

    // Xóa
    $(document).on('click', '.delete-publisher', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');
        abp.message.confirm(
            abp.utils.formatString(L('PublisherDeleteWarningMessage'), name),
            L('ConfirmDelete'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _publisherService.delete(id).done(function () {
                        loadPublishers();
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
            _currentPage = 1; 
            loadPublishers(value);
        }, 300);
    });

    abp.event.on('app.publisherUpdated', function () {
        loadPublishers();
    });

    loadPublishers();
})(jQuery);