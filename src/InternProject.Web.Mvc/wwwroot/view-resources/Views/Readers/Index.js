(function ($) {
    var _readerService = abp.services.app.reader;
    var _$body = $('#ReaderTableBody');
    var _$form = $('#ReaderCreateForm');

    var _pageSize = 8;
    var _currentPage = 1;
    var _allReaders = [];

    function getStatusBadge(reader) {
        if (!reader.isActive) {
            return '<span class="badge-inactive"><i class="fas fa-lock me-1"></i>Đã khóa</span>';
        }
        var expiry = new Date(reader.cardExpiryDate);
        var now = new Date();
        var diffDays = Math.ceil((expiry - now) / (1000 * 60 * 60 * 24));

        if (diffDays < 0) {
            return '<span class="badge-inactive"><i class="fas fa-times-circle me-1"></i>Hết hạn</span>';
        } else if (diffDays < 1) {
            return `<span class="badge-expiring"><i class="fas fa-exclamation-circle me-1"></i>Còn <1 ngày</span>`;
        } else if (diffDays <= 30) {
        return `<span class="badge-expiring"><i class="fas fa-exclamation-circle me-1"></i>Còn ${diffDays} ngày</span>`;
        }
        return '<span class="badge-active"><i class="fas fa-check-circle me-1"></i>Hoạt động</span>';
    }

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function loadReaders(search = '') {
        _readerService.getList({
            search: search,
            sorting: 'FullName Desc',
            skipCount: 0,
            status: $('#StatusFilter').val()
        }).done(function (result) {
            _allReaders = result;
            _currentPage = 1;
            renderTable();
        });
    }

    function renderTable() {
        _$body.empty();

        if (_allReaders.length === 0) {
            _$body.append(`
                <tr>
                    <td colspan="6" class="text-center py-4 text-muted">
                        Không có độc giả nào.
                    </td>
                </tr>`);
            $('#PaginationInfo').hide();
            return;
        }

        var start = (_currentPage - 1) * _pageSize;
        var end = Math.min(start + _pageSize, _allReaders.length);
        var pageItems = _allReaders.slice(start, end);

        pageItems.forEach(function (reader) {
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
                            <button class="action-btn edit-reader border-0 bg-transparent" data-id="${reader.id}" title="Sửa thông tin">
                                <i class="fas fa-pencil-alt"></i>
                            </button>
                            <button class="action-btn renew-reader border-0 bg-transparent" data-id="${reader.id}" title="Gia hạn thẻ">
                                <i class="fas fa-calendar-plus"></i>
                            </button>
                            <button class="action-btn toggle-status border-0 bg-transparent" data-id="${reader.id}" data-active="${reader.isActive}" title="${reader.isActive ? 'Khóa thẻ' : 'Mở thẻ'}">
                                <i class="fas ${reader.isActive ? 'fa-lock' : 'fa-lock-open'}"></i>
                            </button>
                            <button class="action-btn delete-reader border-0 bg-transparent" data-id="${reader.id}" data-name="${reader.fullName}" title="Xóa">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                    </td>
                </tr>`);
        });

        renderPagination(start, end);
    }

    function renderPagination(start, end) {
        var total = _allReaders.length;
        var totalPages = Math.ceil(total / _pageSize);

        $('#PaginationInfo').show();
        $('#PaginationText').text(`Hiển thị ${start + 1} - ${end} trong số ${total} độc giả`);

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
        if (_currentPage < Math.ceil(_allReaders.length / _pageSize)) { _currentPage++; renderTable(); }
    });
    $(document).on('click', '.page-btn[data-page]', function () {
        _currentPage = parseInt($(this).data('page'));
        renderTable();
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
            abp.notify.success('Đã thêm độc giả!');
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
        var action = isActive ? 'Khóa' : 'Mở';

        abp.message.confirm(`${action} thẻ độc giả này?`, 'Xác nhận', function (isConfirmed) {
            if (isConfirmed) {
                _readerService.changeStatus({ id: id, isActive: !isActive }).done(function () {
                    loadReaders();
                    abp.notify.info(`Đã ${action.toLowerCase()} thẻ!`);
                });
            }
        });
    });

    // Xóa
    $(document).on('click', '.delete-reader', function () {
        var id = parseInt($(this).data('id'));
        var name = $(this).data('name');
        abp.message.confirm(
            `Xóa độc giả "${name}" sẽ xóa theo:\n- Tất cả phiếu mượn/trả\n- Tất cả chi tiết phiếu mượn\n- Tất cả tiền phạt liên quan\n- Tất cả đặt sách trước\n- Tất cả thông báo`,
            'Xác nhận xóa',
            function (isConfirmed) {
                if (isConfirmed) {
                    _readerService.delete(id).done(function () {
                        loadReaders();
                        abp.notify.warn('Đã xóa!');
                    });
                }
            }
        );
    });

    // Tìm kiếm
    $('#SearchButton').on('click', function () {
        loadReaders($('#SearchInput').val());
    });
    $('#StatusFilter').on('change', function () {
        loadReaders($('#SearchInput').val());
    });
    $('#SearchInput').on('keypress', function (e) {
        if (e.which === 13) loadReaders($(this).val());
    });
    $('#SearchInput').on('input', function () {
        if ($(this).val() === '') loadReaders('');
    });

    abp.event.on('app.readerUpdated', function () { loadReaders(); });

    loadReaders();
})(jQuery);