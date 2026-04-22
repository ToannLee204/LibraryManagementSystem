(function ($) {
    var l = abp.localization.getSource('InternProject');
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _readerService = abp.services.app.reader;
    var _bookService = abp.services.app.book;

    var _selectedBooks = [];

    abp.message.error = function (message, title) {
        Swal.fire({
            icon: 'error',
            title: title || l('Error') || 'Có lỗi xảy ra',
            text: message,
            confirmButtonColor: '#ef4444',
            confirmButtonText: l('Close') || 'Đóng'
        });
    };

    // Tìm độc giả
    function searchReaders(keyword) {
        _readerService.getList({
            search: keyword,
            sorting: 'FullName',
            skipCount: 0,
            maxResultCount: 1000, 
            status: 'active'
        }).done(function (result) {
            var $select = $('#ReaderSelect').empty().append(`<option value="">${l('SelectReader')}</option>`);

            var readers = result.items || result;

            readers.forEach(function (r) {
                $select.append(`<option value="${r.id}">${r.fullName} - ${r.cardNumber}</option>`);
            });
        });
    }

    // Tìm sách
    function searchBooks(keyword) {
        _bookService.getList({
            search: keyword,
            sorting: 'Title',
            skipCount: 0,
            maxResultCount: 1000 
        }).done(function (result) {
            var $select = $('#BookSelect').empty().append(`<option value="">${l('SelectBook')}</option>`);

            var books = result.items || result;

            books.forEach(function (b) {
                $select.append(
                    `<option value="${b.id}"
                         data-title="${b.title}"
                         data-total="${b.totalBooks}">
                    ${b.title} - ${b.authorName} (${abp.utils.formatString(l('AvailableCopies'), b.totalBooks)})
                </option>`
                );
            });
        });
    }

    // Tìm độc giả khi gõ
    $('#ReaderSearch').on('input', function () {
        searchReaders($(this).val());
    });

    // Tìm sách khi gõ
    $('#BookSearch').on('input', function () {
        searchBooks($(this).val());
    });

    // Thêm sách vào danh sách
    $('#BtnAddBook').on('click', function () {
        var $option = $('#BookSelect option:selected');
        var bookId = parseInt($('#BookSelect').val());
        var bookTitle = $option.data('title');
        var totalBooks = parseInt($option.data('total'));
        var quantity = 1;

        if (!bookId) { abp.notify.warn(l('PleaseSelectBook')); return; }
        if (quantity < 1) { abp.notify.warn(l('QuantityGreaterThanZero')); return; }
        if (quantity > totalBooks) { abp.notify.warn(abp.utils.formatString(l('OnlyBooksLeft'), totalBooks)); return; }

        var existing = _selectedBooks.find(b => b.bookId === bookId);
        if (existing) { abp.notify.warn(l('BookAlreadyAdded')); return; }

        _selectedBooks.push({ bookId, bookTitle, quantity });
        renderSelectedBooks();
        $('#BookSelect').val('');
        //$('#BookQuantity').val(1);
    });

    function renderSelectedBooks() {
        var $body = $('#SelectedBooksBody');
        $body.empty();

        if (_selectedBooks.length === 0) {
            $body.append(`<tr><td colspan="3" class="text-center text-muted fst-italic">${l('NoBooksAdded')}</td></tr>`);
            return;
        }

        _selectedBooks.forEach(function (book, index) {
            $body.append(`
                <tr>
                    <td>${book.bookTitle}</td>
                    <td class="text-center">${book.quantity}</td>
                    <td class="text-center">
                        <button type="button" class="btn btn-sm btn-danger border-0 remove-book" data-index="${index}">
                            <i class="fas fa-times"></i>
                        </button>
                    </td>
                </tr>`);
        });
    }

    $(document).on('click', '.remove-book', function () {
        var index = parseInt($(this).data('index'));
        _selectedBooks.splice(index, 1);
        renderSelectedBooks();
    });

    $('form[name=borrowCreateForm]').on('submit', function (e) {
        e.preventDefault();

        if (!$('#ReaderSelect').val()) { abp.notify.warn(l('PleaseSelectReader')); return; }
        if (!$('#DueDate').val()) { abp.notify.warn(l('PleaseSelectDueDate')); return; }
        if (_selectedBooks.length === 0) { abp.notify.warn(l('PleaseAddAtLeastOneBook')); return; }

        var input = {
            readerId: parseInt($('#ReaderSelect').val()),
            dueDate: $('#DueDate').val(),
            note: $('#Note').val(),
            details: _selectedBooks.map(b => ({
                bookId: b.bookId,
                quantity: b.quantity
            }))
        };

        _borrowTicketService.create(input).done(function () {
            bootstrap.Modal.getInstance($('#BorrowCreateModal')[0]).hide();
            abp.notify.success(l('TicketCreatedSuccessfully'));
            abp.event.trigger('app.borrowTicketUpdated');
        });
    });

    // Load mặc định khi mở modal
    searchReaders('');
    searchBooks('');
})(jQuery);