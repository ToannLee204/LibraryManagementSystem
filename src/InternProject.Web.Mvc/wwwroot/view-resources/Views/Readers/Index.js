(function ($) {
    var L = abp.localization.getSource('InternProject');
    var _readerService = abp.services.app.reader;
    var _$body = $('#ReaderTableBody');
    var _$form = $('#ReaderCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allReaders = [];
    var _totalCount = 0;

    function getStatusBadge(reader) {
        if (!reader.isActive) {
            return `<span class="badge-inactive"><i class="fas fa-lock me-1"></i>${L("Locked")}</span>`;
        }
        var expiry = new Date(reader.cardExpiryDate);
        var now = new Date();
        var diffDays = Math.ceil((expiry - now) / (1000 * 60 * 60 * 24));

        if (diffDays < 0) {
            return `<span class="badge-inactive"><i class="fas fa-times-circle me-1"></i>${L("Expired")}</span>`;
        } else if (diffDays < 1) {
            return `<span class="badge-expiring"><i class="fas fa-exclamation-circle me-1"></i>${L("LessThanOneDayLeft")}</span>`;
        } else if (diffDays <= 7) {
            return `<span class="badge-expiring"><i class="fas fa-exclamation-circle me-1"></i>${abp.utils.formatString(L('DaysLeft'), diffDays)}</span>`;
        }
        return `<span class="badge-active"><i class="fas fa-check-circle me-1"></i>${L('Active')}</span>`;
    }

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function loadReaders(search = '') {
        var skipCount = (_currentPage - 1) * _pageSize;
        _readerService.getList({
            search: search,
            sorting: 'FullName Desc',
            skipCount: skipCount,     
            maxResultCount: _pageSize,
            status: $('#StatusFilter').val()
        }).done(function (result) {
            _allReaders = result.items || result;
            _totalCount = result.totalCount || 0;
            renderTable();
        });
    }

    function renderTable() {
        _$body.empty();

        if (_allReaders.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="6" class="text-center py-4 text-muted">
                        ${L('NoReaders')}
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;

        _allReaders.forEach(function (reader) {
            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            <div class="reader-icon">
                                <i class="fas fa-user"></i>
                            </div>
                            <div>
                                <div class="reader-name">${reader.fullName}</div>
                                <div class="text-muted" style="font-size:0.8rem;">${reader.email || ''}</div>
                            </div>
                        </div>
                    </td>
                    <td>${reader.cardNumber || '---'}</td>
                    <td>${reader.phoneNumber || '---'}</td>
                    <td>${formatDate(reader.cardExpiryDate)}</td>
                    <td>${getStatusBadge(reader)}</td>
                    <td>
                        <div class="d-flex align-items-center gap-1">
                            <button class="action-btn edit-reader border-0 bg-transparent" data-id="${reader.id}" title="${L('EditInformation')}">
                                <i class="fas fa-pencil-alt"></i>
                            </button>
                            <button class="action-btn renew-reader border-0 bg-transparent" data-id="${reader.id}" title="${L('RenewCard')}">
                                <i class="fas fa-calendar-plus"></i>
                            </button>
                            <button class="action-btn toggle-status border-0 bg-transparent" data-id="${reader.id}" data-active="${reader.isActive}" title="${reader.isActive ? L('LockCard') : L('UnlockCard')}">
                                <i class="fas ${reader.isActive ? 'fa-lock' : 'fa-lock-open'}"></i>
                            </button>
                            <button class="action-btn delete-reader border-0 bg-transparent" data-id="${reader.id}" data-name="${reader.fullName}" title="${'Delete'}">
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
        $('#PaginationText').text(abp.utils.formatString(L('ShowingReaders'), start + 1, end, _totalCount));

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
            loadReaders($('#SearchInput').val());
        }
    });

    $(document).on('click', '#NextPage', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) {
            _currentPage++;
            loadReaders($('#SearchInput').val());
        }
    });

    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        loadReaders($('#SearchInput').val());
    });

    // Mở modal tạo mới
    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#ReaderCreateModal')[0]).show();
    });

    // Thêm mới
    _$form.on('submit', function (e) {
        e.preventDefault();
        var input = $(this).serializeFormToObject();
        _readerService.create(input).done(function () {
            bootstrap.Modal.getInstance($('#ReaderCreateModal')[0]).hide();
            _$form[0].reset();
            loadReaders();
            abp.notify.success(L('ReaderAdded'));
        });
    });

    // Mở modal sửa thông tin
    $(document).on('click', '.edit-reader', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'Readers/EditModal?id=' + id,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#ReaderEditModal .modal-content').html(content);
                new bootstrap.Modal($('#ReaderEditModal')[0]).show();
            }
        });
    });

    // Mở modal gia hạn thẻ
    $(document).on('click', '.renew-reader', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'Readers/RenewModal?id=' + id,
            type: 'GET', dataType: 'html',
            success: function (content) {
                $('#ReaderRenewModal .modal-content').html(content);
                new bootstrap.Modal($('#ReaderRenewModal')[0]).show();
            }
        });
    });

    // Khóa / Mở thẻ
    $(document).on('click', '.toggle-status', function () {
        var id = parseInt($(this).data('id'));
        var isActive = $(this).data('active');
        var action = isActive ? L('ConfirmLockCard') : L('ConfirmUnlockCard');

        abp.message.confirm(`${action}`, L('Confirm'), function (isConfirmed) {
            if (isConfirmed) {
                _readerService.changeStatus({ id: id, isActive: !isActive }).done(function () {
                    loadReaders();
                    abp.notify.info(isActive ? L('CardLockedSuccessfully') : L('CardUnlockedSuccessfully'));
                });
            }
        });
    });

    // Xóa
    $(document).on('click', '.delete-reader', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');
        abp.message.confirm(
            abp.utils.formatString(L('ReaderDeleteWarningMessage'), name),
            L('ConfirmDelete'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _readerService.delete(id).done(function () {
                        loadReaders();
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
            loadReaders(value);
        }, 300);
    });

    $('#StatusFilter').on('change', function () {
        _currentPage = 1; 
        loadReaders($('#SearchInput').val());
    });

    abp.event.on('app.readerUpdated', function () { loadReaders(); });

    loadReaders();
})(jQuery);