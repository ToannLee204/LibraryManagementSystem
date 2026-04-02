(function ($) {
    var _dashboardService = abp.services.app.dashboard;
    // Khai báo nguồn đa ngôn ngữ
    var l = abp.localization.getSource('InternProject');

    var borrowChart = null;
    var categoryChart = null;

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function formatTime(dateStr) {
        if (!dateStr) return '';
        var d = new Date(dateStr);
        return `${d.getHours().toString().padStart(2, '0')}:${d.getMinutes().toString().padStart(2, '0')} ${formatDate(dateStr)}`;
    }

    function loadDashboard() {
        _dashboardService.getDashboard().done(function (data) {
            // Stat cards
            $('#TotalBooks').text(data.totalBooks.toLocaleString());
            $('#TotalReaders').text(data.totalReaders.toLocaleString());
            $('#TotalBorrowing').text(data.totalBorrowing.toLocaleString());
            $('#TotalOverdue').text(data.totalOverdue.toLocaleString());

            renderBorrowByMonthChart(data.borrowsByMonth);
            renderBookByCategoryChart(data.booksByCategory);
            renderTopBooks(data.topBooks);
            renderRecentActivities(data.recentActivities);
            renderOverdueTickets(data.overdueTickets);
            renderExpiringReaders(data.expiringReaders);
            renderLowStockBooks(data.lowStockBooks);
        });
    }

    // Biểu đồ mượn theo tháng
    function renderBorrowByMonthChart(data) {
        if (borrowChart) borrowChart.destroy();
        var ctx = document.getElementById('BorrowByMonthChart').getContext('2d');
        borrowChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: data.map(d => d.month),
                datasets: [{
                    label: l('BorrowTicketCount'),
                    data: data.map(d => d.count),
                    backgroundColor: '#93c5fd',
                    borderColor: '#2563eb',
                    borderWidth: 2,
                    borderRadius: 6
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { display: false } },
                scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } }
            }
        });
    }

    // Biểu đồ sách theo thể loại
    function renderBookByCategoryChart(data) {
        if (categoryChart) categoryChart.destroy();
        var ctx = document.getElementById('BookByCategoryChart').getContext('2d');
        var colors = ['#3b82f6', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6', '#ec4899', '#14b8a6', '#f97316'];
        categoryChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: data.map(d => d.categoryName),
                datasets: [{
                    data: data.map(d => d.count),
                    backgroundColor: colors.slice(0, data.length),
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { position: 'bottom', labels: { font: { size: 11 } } } }
            }
        });
    }

    // Top sách
    function renderTopBooks(data) {
        var $list = $('#TopBooksList').empty();
        if (data.length === 0) {
            $list.append(`<p class="text-muted fst-italic">${l('NoData')}</p>`);
            return;
        }
        data.forEach(function (book, index) {
            var coverHtml = book.coverImage
                ? `<img src="${book.coverImage}" class="book-cover-sm">`
                : `<div class="book-cover-placeholder-sm"><i class="fas fa-book"></i></div>`;

            $list.append(`
                <div class="d-flex align-items-center gap-3 py-2 border-bottom">
                    <span class="fw-bold text-muted" style="width:20px;">${index + 1}</span>
                    ${coverHtml}
                    <div class="flex-grow-1">
                        <div class="fw-bold" style="font-size:0.9rem;">${book.bookTitle || '---'}</div>
                    </div>
                    <span class="badge-overdue">${abp.utils.formatString(l('TimesBorrowed'), book.borrowCount)}</span>
                </div>`);
        });
    }

    // Hoạt động gần đây
    function renderRecentActivities(data) {
        var $list = $('#RecentActivitiesList').empty();
        if (data.length === 0) {
            $list.append(`<p class="text-muted fst-italic">${l('NoActivities')}</p>`);
            return;
        }
        data.forEach(function (activity) {
            $list.append(`
                <div class="activity-item">
                    <div class="activity-icon">
                        <i class="fas fa-book-open"></i>
                    </div>
                    <div class="flex-grow-1">
                        <div style="font-size:0.9rem;">${activity.description}</div>
                        <div class="activity-time">${formatTime(activity.time)}</div>
                    </div>
                </div>`);
        });
    }

    // Phiếu quá hạn
    function renderOverdueTickets(data) {
        var $list = $('#OverdueTicketsList').empty();
        if (data.length === 0) {
            $list.append(`<p class="text-muted fst-italic">${l('NoOverdueTickets')}</p>`);
            return;
        }
        data.forEach(function (ticket) {
            $list.append(`
                <div class="d-flex justify-content-between align-items-center py-2 border-bottom">
                    <div>
                        <div class="fw-bold" style="font-size:0.9rem;">${ticket.readerName}</div>
                        <div class="text-muted" style="font-size:0.8rem;">${ticket.cardNumber} · ${ticket.bookCount} ${l('CopiesAbbr')}</div>
                        <div class="text-muted" style="font-size:0.8rem;">${l('ExpiryDateAbbr')} ${formatDate(ticket.dueDate)}</div>
                    </div>
                    <span class="badge-overdue">${abp.utils.formatString(l('DaysOverdue'), ticket.overdueDays)}</span>
                </div>`);
        });
    }

    // Thẻ sắp hết hạn
    function renderExpiringReaders(data) {
        var $list = $('#ExpiringReadersList').empty();
        if (data.length === 0) {
            $list.append(`<p class="text-muted fst-italic">${l('NoExpiringCards')}</p>`);
            return;
        }
        data.forEach(function (reader) {
            $list.append(`
                <div class="d-flex justify-content-between align-items-center py-2 border-bottom">
                    <div>
                        <div class="fw-bold" style="font-size:0.9rem;">${reader.fullName}</div>
                        <div class="text-muted" style="font-size:0.8rem;">${reader.cardNumber}</div>
                        <div class="text-muted" style="font-size:0.8rem;">${l('ExpiryDateAbbr')} ${formatDate(reader.cardExpiryDate)}</div>
                    </div>
                    <span class="badge-expiring">${abp.utils.formatString(l('DaysLeft'), reader.daysLeft)}</span>
                </div>`);
        });
    }

    // Sách sắp hết
    function renderLowStockBooks(data) {
        var $list = $('#LowStockBooksList').empty();
        if (data.length === 0) {
            $list.append(`<p class="text-muted fst-italic">${l('NoLowStockBooks')}</p>`);
            return;
        }
        data.forEach(function (book) {
            var coverHtml = book.coverImage
                ? `<img src="${book.coverImage}" class="book-cover-sm">`
                : `<div class="book-cover-placeholder-sm"><i class="fas fa-book"></i></div>`;

            $list.append(`
                <div class="d-flex justify-content-between align-items-center py-2 border-bottom">
                    <div class="d-flex align-items-center gap-2">
                        ${coverHtml}
                        <div class="fw-bold" style="font-size:0.9rem;">${book.title}</div>
                    </div>
                    <span class="badge-low">${abp.utils.formatString(l('RemainingAmount'), book.totalBooks)}</span>
                </div>`);
        });
    }

    loadDashboard();
})(jQuery);