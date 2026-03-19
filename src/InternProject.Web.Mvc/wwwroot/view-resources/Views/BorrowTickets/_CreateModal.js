(function ($) {
    var _borrowTicketService = abp.services.app.borrowTicket;
    var _readerService = abp.services.app.reader;
    var _bookService = abp.services.app.book;

    var _selectedBooks = [];

    // Tìm độc giả
    function searchReaders(keyword) {
        _readerService.getList({
            search: keyword,
            sorting: 'FullName',
            skipCount: 0,
            status: 'active'
        }).done(function (readers) {
            $('#ReaderSelect').empty().append('<option value="">-- Chọn độc giả --</option>');
            readers.forEach(function (r) {
                $('#ReaderSelect').append(`<option value="${r.id}">${r.fullName} - ${r.cardNumber}</option>`);
            });
        });
    }

    // Tìm sách
    function searchBooks(keyword) {
        _bookService.getList({
            search: keyword,
            sorting: 'Title',
            skipCount: 0
        }).done(function (books) {
            $('#BookSelect').empty().append('<option value="">-- Chọn sách --</option>');
            books.forEach(function (b) {
                $('#BookSelect').append(
                    `<option value="${b.id}"
                             data-title="${b.title}"
                             data-total="${b.totalBooks}">
                        ${b.title} - ${b.authorName} (còn ${b.totalBooks})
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
        var quantity = parseInt($('#BookQuantity').val());

        if (!bookId) { abp.notify.warn('Vui lòng chọn sách!'); return; }
        if (quantity < 1) { abp.notify.warn('Số lượng phải lớn hơn 0!'); return; }
        if (quantity > totalBooks) { abp.notify.warn(`Sách chỉ còn ${totalBooks} cuốn!`); return; }

        var existing = _selectedBooks.find(b => b.bookId === bookId);
        if (existing) { abp.notify.warn('Sách này đã được thêm!'); return; }

        _selectedBooks.push({ bookId, bookTitle, quantity });
        renderSelectedBooks();
        $('#BookSelect').val('');
        $('#BookQuantity').val(1);
    });

    function renderSelectedBooks() {
        var $body = $('#SelectedBooksBody');
        $body.empty();

        if (_selectedBooks.length === 0) {
            $body.append(`<tr><td colspan="3" class="text-center text-muted fst-italic">Chưa có sách nào</td></tr>`);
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

        if (!$('#ReaderSelect').val()) { abp.notify.warn('Vui lòng chọn độc giả!'); return; }
        if (!$('#DueDate').val()) { abp.notify.warn('Vui lòng chọn hạn trả!'); return; }
        if (_selectedBooks.length === 0) { abp.notify.warn('Vui lòng thêm ít nhất 1 cuốn sách!'); return; }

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
            abp.notify.success('Tạo phiếu mượn thành công!');
            abp.event.trigger('app.borrowTicketUpdated');
        });
    });

    // Load mặc định khi mở modal
    searchReaders('');
    searchBooks('');
})(jQuery);