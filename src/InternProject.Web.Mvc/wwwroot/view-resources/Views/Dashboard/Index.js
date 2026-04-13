(function ($) {
    var _dashboardService = abp.services.app.dashboard;
    var l = abp.localization.getSource('InternProject');

    var borrowChart = null;
    var categoryChart = null;

    function setupGreeting() {
        var hour = new Date().getHours();
        var greeting = "";

        if (hour < 12) greeting = l('GoodMorning');
        else if (hour < 18) greeting = l('GoodAfternoon');
        else greeting = l('GoodEvening');

        $('#GreetingText').text(`${greeting}, Toan! 👋`);

        var options = { weekday: 'long', year: 'numeric', month: '2-digit', day: '2-digit' };

        var currentLocale = abp.localization.currentLanguage.name || 'vi-VN';
        $('#CurrentDateDisplay').text(new Date().toLocaleDateString(currentLocale, options));
    }

    function formatDate(dateStr) {
        if (!dateStr) return '---';
        var d = new Date(dateStr);
        return `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
    }

    function formatTime(dateStr) {
        if (!dateStr) return '';
        var d = new Date(dateStr);
        return `${d.getHours().toString().padStart(2, '0')}:${d.getMinutes().toString().padStart(2, '0')} - ${formatDate(dateStr)}`;
    }

    function loadDashboard() {
        // Animation đếm số đẹp mắt
        function animateValue(id, start, end, duration) {
            var obj = document.getElementById(id);
            if (start === end) {
                obj.innerHTML = end.toLocaleString();
                return;
            }

            var startTime = null;

            const easeInOutQuart = t => t < 0.5 ? 8 * t * t * t * t : 1 - Math.pow(-2 * t + 2, 4) / 2;

            const step = (timestamp) => {
                if (!startTime) startTime = timestamp;
                const progress = Math.min((timestamp - startTime) / duration, 1);

                const easeProgress = easeInOutQuart(progress);
                const current = Math.floor(easeProgress * (end - start) + start);

                obj.innerHTML = current.toLocaleString();

                if (progress < 1) {
                    window.requestAnimationFrame(step);
                } else {
                    obj.innerHTML = end.toLocaleString();
                }
            };

            window.requestAnimationFrame(step);
        }

        _dashboardService.getDashboard().done(function (data) {
            animateValue("TotalBooks", 0, data.totalBooks, 1500);
            animateValue("TotalReaders", 0, data.totalReaders, 1500);
            animateValue("TotalBorrowing", 0, data.totalBorrowing, 1500);
            animateValue("TotalOverdue", 0, data.totalOverdue, 1500);

            renderBorrowByMonthChart(data.borrowsByMonth);
            renderBookByCategoryChart(data.booksByCategory);
            renderTopBooks(data.topBooks);
            renderRecentActivities(data.recentActivities);
            renderOverdueTickets(data.overdueTickets);
            renderExpiringReaders(data.expiringReaders);
            renderLowStockBooks(data.lowStockBooks);
        });
    }

    // Biểu đồ mượn theo tháng (Làm cong góc cột, chỉnh tooltip)
    function renderBorrowByMonthChart(data) {
        if (borrowChart) borrowChart.destroy();
        var ctx = document.getElementById('BorrowByMonthChart').getContext('2d');

        // Gradient mượt mà cho cột
        var gradient = ctx.createLinearGradient(0, 0, 0, 400);
        gradient.addColorStop(0, 'rgba(79, 70, 229, 0.8)'); // Primary color
        gradient.addColorStop(1, 'rgba(79, 70, 229, 0.2)');

        borrowChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: data.map(d => d.month),
                datasets: [{
                    label: l('BorrowTicketCount'),
                    data: data.map(d => d.count),
                    backgroundColor: gradient,
                    borderColor: '#4f46e5',
                    borderWidth: 1,
                    borderRadius: 8, // Bo cong trên đỉnh
                    borderSkipped: false,
                    barPercentage: 0.6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: 'rgba(15, 23, 42, 0.9)',
                        padding: 12,
                        titleFont: { size: 14, family: 'Inter' },
                        bodyFont: { size: 13, family: 'Inter' }
                    }
                },
                scales: {
                    y: { beginAtZero: true, ticks: { stepSize: 1 }, grid: { borderDash: [4, 4] } },
                    x: { grid: { display: false } }
                }
            }
        });
    }

    // Biểu đồ sách theo thể loại (Doughnut viền mỏng hiện đại)
    function renderBookByCategoryChart(data) {
        if (categoryChart) categoryChart.destroy();
        var ctx = document.getElementById('BookByCategoryChart').getContext('2d');

        // Bảng màu kẹo ngọt pastel hiện đại
        var colors = ['#6366f1', '#10b981', '#f59e0b', '#ec4899', '#8b5cf6', '#14b8a6', '#f43f5e', '#3b82f6'];

        categoryChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: data.map(d => d.categoryName),
                datasets: [{
                    data: data.map(d => d.count),
                    backgroundColor: colors.slice(0, data.length),
                    borderWidth: 2,
                    hoverOffset: 4
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '70%', // Làm mỏng vòng tròn
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: { padding: 20, usePointStyle: true, pointStyle: 'circle', font: { family: 'Inter' } }
                    }
                }
            }
        });
    }

    // Top sách
    function renderTopBooks(data) {
        var $list = $('#TopBooksList').empty();
        if (data.length === 0) {
            $list.append(`<div class="text-center py-4 text-muted fst-italic"><i class="fas fa-inbox fa-2x mb-2 opacity-50"></i><br>${l('NoData')}</div>`);
            return;
        }
        data.forEach(function (book, index) {
            var coverHtml = book.coverImage
                ? `<img src="${book.coverImage}" class="book-cover-sm">`
                : `<div class="book-cover-placeholder-sm"><i class="fas fa-book"></i></div>`;

            var rankColor = index === 0 ? 'text-warning' : (index === 1 ? 'text-secondary' : (index === 2 ? 'text-danger' : 'text-muted'));

            $list.append(`
                <div class="list-item-row">
                    <div class="d-flex align-items-center gap-3">
                        <span class="fw-bold ${rankColor} fs-5" style="width:24px; text-align:center;">#${index + 1}</span>
                        ${coverHtml}
                        <div>
                            <div class="fw-bold" style="font-size:0.95rem; color: var(--text-main);">${book.bookTitle || '---'}</div>
                        </div>
                    </div>
                    <span class="badge bg-light text-primary border border-primary-subtle px-3 py-1 rounded-pill fw-bold">
                        ${book.borrowCount} lượt mượn
                    </span>
                </div>`);
        });
    }

    // Hoạt động gần đây
    function renderRecentActivities(data) {
        var $list = $('#RecentActivitiesList').empty();
        if (data.length === 0) {
            $list.append(`<div class="text-center py-4 text-muted fst-italic"><i class="fas fa-inbox fa-2x mb-2 opacity-50"></i><br>${l('NoActivities')}</div>`);
            return;
        }
        data.forEach(function (activity) {
            $list.append(`
                <div class="activity-item">
                    <div class="activity-icon shadow-sm">
                        <i class="fas fa-bolt"></i>
                    </div>
                    <div class="flex-grow-1 pt-1">
                        <div style="font-size:0.95rem; color: var(--text-main); line-height: 1.4;">${activity.description}</div>
                        <div class="activity-time"><i class="far fa-clock me-1"></i>${formatTime(activity.time)}</div>
                    </div>
                </div>`);
        });
    }

    // Phiếu quá hạn
    function renderOverdueTickets(data) {
        var $list = $('#OverdueTicketsList').empty();
        if (data.length === 0) {
            $list.append(`<div class="text-center py-4 text-muted fst-italic"><i class="fas fa-check-circle fa-2x mb-2 text-success opacity-50"></i><br>${l('NoOverdueTickets')}</div>`);
            return;
        }
        data.forEach(function (ticket) {
            $list.append(`
                <div class="list-item-row">
                    <div>
                        <div class="fw-bold" style="font-size:0.9rem; color: var(--text-main);">${ticket.readerName}</div>
                        <div class="text-muted mt-1" style="font-size:0.8rem;"><i class="fas fa-id-card me-1"></i>${ticket.cardNumber} · ${ticket.bookCount} ${l('CopiesAbbr')}</div>
                        <div class="text-muted" style="font-size:0.8rem;"><i class="far fa-calendar-times me-1"></i>Hạn: ${formatDate(ticket.dueDate)}</div>
                    </div>
                    <span class="badge-overdue shadow-sm">${abp.utils.formatString(l('DaysOverdue'), ticket.overdueDays)}</span>
                </div>`);
        });
    }

    // Thẻ sắp hết hạn
    function renderExpiringReaders(data) {
        var $list = $('#ExpiringReadersList').empty();
        if (data.length === 0) {
            $list.append(`<div class="text-center py-4 text-muted fst-italic"><i class="fas fa-check-circle fa-2x mb-2 text-success opacity-50"></i><br>${l('NoExpiringCards')}</div>`);
            return;
        }
        data.forEach(function (reader) {
            $list.append(`
                <div class="list-item-row">
                    <div>
                        <div class="fw-bold" style="font-size:0.9rem; color: var(--text-main);">${reader.fullName}</div>
                        <div class="text-muted mt-1" style="font-size:0.8rem;"><i class="fas fa-id-card me-1"></i>${reader.cardNumber}</div>
                        <div class="text-muted" style="font-size:0.8rem;"><i class="far fa-calendar-times me-1"></i>Hết hạn: ${formatDate(reader.cardExpiryDate)}</div>
                    </div>
                    <span class="badge-expiring shadow-sm">${abp.utils.formatString(l('DaysLeft'), reader.daysLeft)}</span>
                </div>`);
        });
    }

    // Sách sắp hết
    function renderLowStockBooks(data) {
        var $list = $('#LowStockBooksList').empty();
        if (data.length === 0) {
            $list.append(`<div class="text-center py-4 text-muted fst-italic"><i class="fas fa-check-circle fa-2x mb-2 text-success opacity-50"></i><br>${l('NoLowStockBooks')}</div>`);
            return;
        }
        data.forEach(function (book) {
            var coverHtml = book.coverImage
                ? `<img src="${book.coverImage}" class="book-cover-sm">`
                : `<div class="book-cover-placeholder-sm"><i class="fas fa-book"></i></div>`;

            $list.append(`
                <div class="list-item-row">
                    <div class="d-flex align-items-center gap-3">
                        ${coverHtml}
                        <div class="fw-bold text-truncate" style="font-size:0.9rem; color: var(--text-main); max-width: 150px;">${book.title}</div>
                    </div>
                    <span class="badge-low shadow-sm">Còn ${book.totalBooks} cuốn</span>
                </div>`);
        });
    }

    setupGreeting();
    loadDashboard();

})(jQuery);