(function ($) {
    abp.message.info = (message, title) => Swal.fire({ title: title || 'Thông báo', text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || 'Thành công', text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || 'Cảnh báo', text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || 'Lỗi!', text: message, icon: 'error', confirmButtonColor: '#ef4444' });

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
            return `<span class="badge-inactive"><i class="fas fa-lock"></i> ${L("Locked") || "Đã khóa"}</span>`;
        }
        var expiry = new Date(reader.cardExpiryDate);
        var now = new Date();
        var diffDays = Math.ceil((expiry - now) / (1000 * 60 * 60 * 24));

        if (diffDays < 0) {
            return `<span class="badge-inactive"><i class="fas fa-times-circle"></i> ${L("Expired") || "Hết hạn"}</span>`;
        } else if (diffDays < 1) {
            return `<span class="badge-expiring"><i class="fas fa-exclamation-circle"></i> ${L("LessThanOneDayLeft") || "< 1 ngày"}</span>`;
        } else if (diffDays <= 7) {
            return `<span class="badge-expiring"><i class="fas fa-exclamation-circle"></i> ${abp.utils.formatString(L('DaysLeft'), diffDays) || `Còn ${diffDays} ngày`}</span>`;
        }
        return `<span class="badge-active"><i class="fas fa-check-circle"></i> ${L('Active') || "Hoạt động"}</span>`;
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
                    <td colspan="6" class="text-center py-5">
                        <div class="text-muted d-flex flex-column align-items-center">
                            <i class="fas fa-inbox fa-3x mb-3" style="color: var(--border-color);"></i>
                            <span>${L('NoReaders') || "Chưa có độc giả nào"}</span>
                        </div>
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        _allReaders.forEach(function (reader) {
            // NÚT THAO TÁC NẰM NGANG CÓ CHỮ ĐA NGÔN NGỮ
            let toggleIcon = reader.isActive ? 'fa-lock' : 'fa-unlock-alt';
            let toggleText = reader.isActive ? (L('Lock') || 'Khóa') : (L('Unlock') || 'Mở khóa');

            var actions = `<div class="action-group">
                <button class="btn-action-sm btn-edit-sm edit-reader" data-id="${reader.id}">
                    <i class="fas fa-pen"></i> ${L('Edit') || 'Sửa'}
                </button>
                <button class="btn-action-sm btn-qty-sm renew-reader" data-id="${reader.id}" data-expiry="${reader.cardExpiryDate}">
                    <i class="fas fa-calendar-plus"></i> ${L('Renew') || 'Gia hạn'}
                </button>
                <button class="btn-action-sm btn-warning-sm toggle-status" data-id="${reader.id}" data-active="${reader.isActive}">
                    <i class="fas ${toggleIcon}"></i> ${toggleText}
                </button>
                <button class="btn-action-sm btn-delete-sm delete-reader" data-id="${reader.id}" data-name="${reader.fullName}">
                    <i class="fas fa-trash-alt"></i> ${L('Delete') || 'Xóa'}
                </button>
            </div>`;

            _$body.append(`
                <tr>
                    <td>
                        <div class="d-flex align-items-center gap-3">
                            <div class="reader-icon"><i class="fas fa-user-graduate"></i></div>
                            <div>
                                <div class="reader-name">${reader.fullName}</div>
                                <div class="text-muted" style="font-size:0.85rem;">${reader.email || '---'}</div>
                            </div>
                        </div>
                    </td>
                    <td class="fw-medium">${reader.cardNumber || '---'}</td>
                    <td>${reader.phoneNumber || '---'}</td>
                    <td>${formatDate(reader.cardExpiryDate)}</td>
                    <td>${getStatusBadge(reader)}</td>
                    <td class="text-center">${actions}</td>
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
        $btns.append(`<button class="page-btn" id="PrevPage" ${_currentPage === 1 ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-left"></i></button>`);

        for (var i = 1; i <= totalPages; i++) {
            $btns.append(`<button class="page-btn ${i === _currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`);
        }

        $btns.append(`<button class="page-btn" id="NextPage" ${(_currentPage === totalPages || totalPages === 0) ? 'disabled style="opacity:0.5;cursor:not-allowed"' : ''}><i class="fas fa-chevron-right"></i></button>`);
    }

    $(document).on('click', '#PrevPage:not([disabled])', function () {
        if (_currentPage > 1) { _currentPage--; loadReaders($('#SearchInput').val()); }
    });

    $(document).on('click', '#NextPage:not([disabled])', function () {
        var totalPages = Math.ceil(_totalCount / _pageSize);
        if (_currentPage < totalPages) { _currentPage++; loadReaders($('#SearchInput').val()); }
    });

    $(document).on('click', '.page-btn[data-page]', function () {
        if (!$(this).hasClass('active')) {
            _currentPage = parseInt($(this).data('page'));
            loadReaders($('#SearchInput').val());
        }
    });

    $('#BtnOpenCreate').on('click', function () {
        new bootstrap.Modal($('#ReaderCreateModal')[0]).show();
    });

    _$form.on('submit', function (e) {
        e.preventDefault();
        var input = $(this).serializeFormToObject();
        _readerService.create(input).done(function () {
            var modalInstance = bootstrap.Modal.getInstance($('#ReaderCreateModal')[0]);
            if (modalInstance) modalInstance.hide();
            _$form[0].reset();
            loadReaders();
            abp.notify.success(L('ReaderAdded') || "Thêm độc giả thành công");
        });
    });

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

    // Gia hạn thẻ dùng SweetAlert2
    $(document).on('click', '.renew-reader', function (e) {
        e.preventDefault();
        var id = $(this).data('id');
        var currentExpiryStr = $(this).data('expiry');

        Swal.fire({
            title: L('ConfirmRenew') || "Xác nhận gia hạn",
            text: "Bạn có chắc chắn muốn gia hạn thẻ này tự động thêm 1 tháng không?",
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: 'var(--primary-color)',
            cancelButtonColor: '#64748b',
            confirmButtonText: L('Yes') || 'Đồng ý',
            cancelButtonText: L('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                var currentDate = new Date();
                var expiryDate = currentExpiryStr ? new Date(currentExpiryStr) : currentDate;
                var baseDate = expiryDate > currentDate ? expiryDate : currentDate;

                baseDate.setMonth(baseDate.getMonth() + 1);
                var yyyy = baseDate.getFullYear();
                var mm = (baseDate.getMonth() + 1).toString().padStart(2, '0');
                var dd = baseDate.getDate().toString().padStart(2, '0');
                var newExpiryDate = `${yyyy}-${mm}-${dd}`;

                Swal.showLoading();
                _readerService.renewCard({ id: id, cardExpiryDate: newExpiryDate }).done(function () {
                    Swal.close();
                    abp.notify.success(L('CardRenewedSuccessfully') || "Gia hạn thẻ thành công!");
                    loadReaders();
                }).fail(function () { Swal.close(); });
            }
        });
    });

    // Khóa / Mở thẻ dùng SweetAlert2
    $(document).on('click', '.toggle-status', function () {
        var id = parseInt($(this).data('id'));
        var isActive = $(this).data('active');
        var action = isActive ? (L('ConfirmLockCard') || 'Khóa thẻ này?') : (L('ConfirmUnlockCard') || 'Mở khóa thẻ này?');

        Swal.fire({
            title: L('Confirm') || 'Xác nhận',
            text: action,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: isActive ? '#ef4444' : '#10b981',
            cancelButtonColor: '#64748b',
            confirmButtonText: L('Yes') || 'Đồng ý',
            cancelButtonText: L('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _readerService.changeStatus({ id: id, isActive: !isActive }).done(function () {
                    Swal.close();
                    loadReaders();
                    abp.notify.info(isActive ? (L('CardLockedSuccessfully') || 'Đã khóa') : (L('CardUnlockedSuccessfully') || 'Đã mở khóa'));
                }).fail(function () { Swal.close(); });
            }
        });
    });

    // Xóa dùng SweetAlert2
    $(document).on('click', '.delete-reader', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');

        Swal.fire({
            title: L('ConfirmDelete') || 'Xác nhận xóa',
            text: abp.utils.formatString(L('ReaderDeleteWarningMessage'), name) || `Bạn có chắc chắn xóa ${name}?`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            confirmButtonText: L('Yes') || 'Đồng ý',
            cancelButtonText: L('Cancel') || 'Hủy',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _readerService.delete(id).done(function () {
                    Swal.close();
                    loadReaders();
                    abp.notify.warn(L('SuccessfullyDeleted') || 'Đã xóa!');
                }).fail(function () { Swal.close(); });
            }
        });
    });

    let searchTimeout;
    $('#SearchInput').on('input', function () {
        clearTimeout(searchTimeout);
        var value = $(this).val();
        searchTimeout = setTimeout(function () { _currentPage = 1; loadReaders(value); }, 400);
    });

    $('#StatusFilter').on('change', function () {
        _currentPage = 1;
        loadReaders($('#SearchInput').val());
    });

    abp.event.on('app.readerUpdated', function () { loadReaders(); });

    loadReaders();
})(jQuery);