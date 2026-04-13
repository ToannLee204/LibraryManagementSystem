(function ($) {
    var L = abp.localization.getSource('InternProject');
    var _publisherService = abp.services.app.publisher;
    var _$body = $('#PublisherTableBody');
    var _$form = $('#PublisherCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allPublishers = [];
    var _totalCount = 0;
    var _publisherIcon = 'fa-building';

    // Ghi đè thông báo ABP chống crash khi dùng chung SweetAlert2
    abp.message.info = (message, title) => Swal.fire({ title: title || L('Information'), text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || L('Success'), text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || L('Warning'), text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || L('Error'), text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    function loadPublishers(search = '') {
        var skipCount = (_currentPage - 1) * _pageSize;

        _publisherService.getList({
            search: search,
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
                    <td colspan="5" class="text-center py-5">
                        <div class="text-muted d-flex flex-column align-items-center">
                            <i class="fas fa-inbox fa-3x mb-3" style="color: var(--border-color);"></i>
                            <span>${L('NoPublishers')}</span>
                        </div>
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        _allPublishers.forEach(function (publisher) {
            // HTML nút thao tác nằm ngang
            var actionButtons = `
                <div class="action-group">
                    <button type="button" class="action-btn edit-publisher" data-id="${publisher.id}">
                        <i class="fas fa-pen"></i> ${L('Edit')}
                    </button>
                    <button type="button" class="action-btn delete-publisher" data-id="${publisher.id}" data-name="${publisher.name}">
                        <i class="fas fa-trash-alt"></i> ${L('Delete')}
                    </button>
                </div>
            `;

            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            <div class="publisher-icon"><i class="fas ${_publisherIcon}"></i></div>
                            <span class="publisher-name">${publisher.name}</span>
                        </div>
                    </td>
                    <td>${publisher.phoneNumber || `<span class="text-muted fst-italic">${L('NotAvailable')}</span>`}</td>
                    <td>${publisher.address || `<span class="text-muted fst-italic">${L('NotAvailable')}</span>`}</td>
                    <td>
                        <span class="book-count-badge">
                            <i class="fas fa-book fa-sm"></i> 
                            ${(publisher.bookCount || 0).toLocaleString()} ${L('Books')}
                        </span>
                    </td>
                    <td class="text-center">${actionButtons}</td>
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
        $btns.append(`<button class="page-btn" id="PrevPage" ${_currentPage === 1 ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-left"></i></button>`);

        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }

        $btns.append(`<button class="page-btn" id="NextPage" ${(_currentPage === totalPages || totalPages === 0) ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-right"></i></button>`);
    }

    $(document).on('click', '#PrevPage:not([disabled])', function () {
        if (_currentPage > 1) { _currentPage--; loadPublishers($('#SearchInput').val()); }
    });

    $(document).on('click', '#NextPage:not([disabled])', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) { _currentPage++; loadPublishers($('#SearchInput').val()); }
    });

    $(document).on('click', '.page-btn[data-page]', function () {
        if (!$(this).hasClass('active')) {
            _currentPage = parseInt($(this).data('page'));
            loadPublishers($('#SearchInput').val());
        }
    });

    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#PublisherCreateModal')[0]).show();
    });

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

    // Xóa bằng SweetAlert2
    $(document).on('click', '.delete-publisher', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');

        Swal.fire({
            title: L('ConfirmDelete') || 'Confirm',
            text: abp.utils.formatString(L('PublisherDeleteWarningMessage'), name),
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            confirmButtonText: L('Yes') || 'Yes',
            cancelButtonText: L('Cancel') || 'Cancel',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _publisherService.delete(id).done(function () {
                    Swal.close();
                    loadPublishers();
                    abp.notify.info(L('SuccessfullyDeleted'));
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
            loadPublishers(value);
        }, 400);
    });

    abp.event.on('app.publisherUpdated', function () {
        loadPublishers();
    });

    loadPublishers();
})(jQuery);