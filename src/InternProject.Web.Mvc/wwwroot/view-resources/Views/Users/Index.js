(function ($) {
    var _userService = abp.services.app.user,
        l = abp.localization.getSource("InternProject"),
        _$modal = $("#UserCreateModal"),
        _$form = _$modal.find("form"),
        _$table = $("#UsersTable");

    // Fix lỗi crash thông báo của ABP khi dùng chung SweetAlert2
    abp.message.info = (message, title) => Swal.fire({ title: title || l('Information'), text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || l('Success'), text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || l('Warning'), text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || l('Error'), text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    var _$usersTable = _$table.DataTable({
        paging: true,
        serverSide: true,
        processing: true,
        listAction: {
            ajaxFunction: _userService.getAll,
            inputFilter: function () {
                return $("#UsersSearchForm").serializeFormToObject(true);
            },
        },
        buttons: [
            {
                name: "refresh",
                text: '<i class="fas fa-redo-alt"></i>',
                action: () => _$usersTable.draw(false),
            },
        ],
        responsive: {
            details: {
                type: "column",
            },
        },
        columnDefs: [
            {
                targets: 0,
                className: "control",
                defaultContent: "",
                orderable: false,
            },
            {
                targets: 1,
                data: "userName",
            },
            {
                targets: 2,
                data: "fullName",
                orderable: false,
            },
            {
                targets: 3,
                data: "emailAddress",
            },
            {
                targets: 4,
                data: "isActive",
                orderable: false,
                className: "text-center",
                render: (data) =>
                    `<input type="checkbox" disabled ${data ? "checked" : ""}>`,
            },
            {
                targets: 5,
                data: null,
                orderable: false,
                autoWidth: false,
                className: "text-center",
                render: (data, type, row, meta) => {
                    // Bọc 2 nút vào thẻ action-btns-wrapper để ép nó nằm ngang
                    return `
            <div class="action-btns-wrapper">
                <button type="button" class="btn-action-sm btn-edit-sm edit-user" data-user-id="${row.id}" data-bs-toggle="modal" data-bs-target="#UserEditModal">
                    <i class="fas fa-pen"></i> ${l("Edit")}
                </button>
                <button type="button" class="btn-action-sm btn-delete-sm delete-user" data-user-id="${row.id}" data-user-name="${row.userName}">
                    <i class="fas fa-trash-alt"></i> ${l("Delete")}
                </button>
            </div>
          `;
                },
            },
        ],
    });

    _$form.validate({
        rules: {
            Password: "required",
            ConfirmPassword: {
                equalTo: "#Password",
            },
        },
    });

    _$form.find(".save-button").on("click", (e) => {
        e.preventDefault();

        if (!_$form.valid()) {
            return;
        }

        var user = _$form.serializeFormToObject();
        user.roleNames = [];
        var _$roleCheckboxes = _$form[0].querySelectorAll(
            "input[name='role']:checked",
        );
        if (_$roleCheckboxes) {
            for (
                var roleIndex = 0;
                roleIndex < _$roleCheckboxes.length;
                roleIndex++
            ) {
                var _$roleCheckbox = $(_$roleCheckboxes[roleIndex]);
                user.roleNames.push(_$roleCheckbox.val());
            }
        }

        abp.ui.setBusy(_$modal);
        _userService
            .create(user)
            .done(function () {
                _$modal.modal("hide");
                _$form[0].reset();
                abp.notify.info(l("SavedSuccessfully"));
                _$usersTable.ajax.reload();
            })
            .always(function () {
                abp.ui.clearBusy(_$modal);
            });
    });

    $(document).on("click", ".delete-user", function () {
        var userId = $(this).attr("data-user-id");
        var userName = $(this).attr("data-user-name");

        deleteUser(userId, userName);
    });

    // Chức năng Xóa dùng SweetAlert2 (Hỗ trợ đa ngôn ngữ)
    function deleteUser(userId, userName) {
        Swal.fire({
            title: l('AreYouSure') || 'Xác nhận?',
            text: abp.utils.formatString(l("AreYouSureWantToDelete"), userName),
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            confirmButtonText: l('Yes') || 'Yes',
            cancelButtonText: l('Cancel') || 'Cancel',
            customClass: {
                confirmButton: 'px-4 py-2 rounded shadow-sm border-0',
                cancelButton: 'px-4 py-2 rounded border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.showLoading();
                _userService.delete({
                    id: userId
                }).done(() => {
                    Swal.close();
                    abp.notify.info(l("SuccessfullyDeleted"));
                    _$usersTable.ajax.reload();
                }).fail(function () {
                    Swal.close();
                });
            }
        });
    }

    $(document).on("click", ".edit-user", function (e) {
        var userId = $(this).attr("data-user-id");

        e.preventDefault();
        abp.ajax({
            url: abp.appPath + "Users/EditModal?userId=" + userId,
            type: "POST",
            dataType: "html",
            success: function (content) {
                $("#UserEditModal div.modal-content").html(content);
            },
            error: function (e) { },
        });
    });

    $(document).on("click", 'a[data-bs-target="#UserCreateModal"]', (e) => {
        $('.nav-tabs a[href="#user-details"]').tab("show");
    });

    abp.event.on("user.edited", (data) => {
        _$usersTable.ajax.reload();
    });

    _$modal
        .on("shown.bs.modal", () => {
            _$modal.find("input:not([type=hidden]):first").focus();
        })
        .on("hidden.bs.modal", () => {
            _$form.clearForm();
        });

    // Tìm kiếm khi ấn Enter
    $("#UsersSearchForm").on("submit", function (e) {
        e.preventDefault();
        _$usersTable.ajax.reload();
    });
})(jQuery);