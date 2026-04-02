(function () {
    $(function () {
        var _notiService = abp.services.app.notification;
        // Khai báo nguồn Localization
        var l = abp.localization.getSource('InternProject');

        var skipCount = 0;
        var maxResultCount = 10;
        var isLoading = false;
        var $container = $('#FullNotificationList');

        function renderNotifications(isLoadMore) {
            if (isLoading) return;
            isLoading = true;

            if (!isLoadMore) {
                skipCount = 0;
                $container.html(`
                    <div class="loading-state text-center p-5">
                        <i class="fas fa-circle-notch fa-spin fa-3x text-primary"></i>
                        <p class="mt-3 text-muted">${l('LoadingNotifications')}</p>
                    </div>
                `);
            }

            _notiService.getMyNotifications({
                maxResultCount: maxResultCount,
                skipCount: skipCount
            }).done(function (result) {
                // Ép kiểu dữ liệu an toàn
                var items = result.items || result || [];
                if (!Array.isArray(items)) items = [];

                if (!isLoadMore) $container.empty();

                if (items.length === 0 && !isLoadMore) {
                    $container.html(`
                        <div class="p-5 text-center text-muted">
                            <h4><i class="fas fa-ghost mb-3 d-block fa-2x"></i>${l('NoNotifications')}</h4>
                        </div>`);
                    $('#BtnLoadMore').hide();
                    return;
                }

                items.forEach(function (n) {
                    var icon = 'fa-info-circle'; var colorClass = 'bg-info-light';
                    if (n.type === 'Success') { icon = 'fa-check-circle'; colorClass = 'bg-success-light'; }
                    if (n.type === 'Warning') { icon = 'fa-exclamation-triangle'; colorClass = 'bg-warning-light'; }
                    if (n.type === 'Danger') { icon = 'fa-times-circle'; colorClass = 'bg-danger-light'; }

                    var unreadClass = n.isRead ? '' : 'unread';
                    var dateStr = n.createdDate ? new Date(n.createdDate).toLocaleString('vi-VN') : '';

                    var html = `
                        <div class="noti-full-item ${unreadClass}" data-id="${n.id}">
                            <div class="noti-img ${colorClass}">
                                <i class="fas ${icon} fa-2x"></i>
                            </div>
                            <div class="noti-info">
                                <h5 class="${n.isRead ? '' : 'font-weight-bold'}">${n.title || ''}</h5>
                                <p class="mb-1">${n.content || ''}</p>
                                <small><i class="far fa-clock mr-1"></i> ${dateStr}</small>
                            </div>
                        </div>`;
                    $container.append(html);
                });

                // Xử lý nút Load More
                var total = result.totalCount ?? items.length;
                if (total > (skipCount + maxResultCount)) {
                    $('#BtnLoadMore').show();
                } else {
                    $('#BtnLoadMore').hide();
                }

            }).always(function () {
                isLoading = false;
            });
        }

        // Lần đầu load trang
        renderNotifications(false);

        // Click xem thêm
        $('#BtnLoadMore').click(function () {
            skipCount += maxResultCount;
            renderNotifications(true);
        });

        // Click đánh dấu đã đọc
        $(document).on('click', '.noti-full-item', function () {
            var $item = $(this);
            var id = $item.data('id');
            if ($item.hasClass('unread')) {
                _notiService.markAsRead(id).done(function () {
                    $item.removeClass('unread');
                    $item.find('h5').removeClass('font-weight-bold');
                });
            }
        });

        // Click đánh dấu tất cả 
        $('#BtnMarkAllRead').click(function (e) {
            e.preventDefault();

            abp.message.confirm(
                l('ConfirmMarkAllRead'),
                l('Confirm'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy($('#FullNotificationList'));

                        _notiService.markAllAsRead().done(function () {
                            $('.noti-full-item').removeClass('unread');
                            $('.noti-full-item h5').removeClass('font-weight-bold');
                            $('.notification-count').text('0').hide();
                            $('.btn-read-noti').removeClass('bg-light');

                            abp.notify.success(l('SuccessfullyMarkedAllRead'));

                        }).always(function () {
                            abp.ui.clearBusy($('#FullNotificationList'));
                        });
                    }
                }
            );
        });
    });
})();