(function ($) {
    var _roleService = abp.services.app.role,
        l = abp.localization.getSource("InternProject"),
        _$modal = $("#RoleCreateModal"),
        _$form = _$modal.find("form"),
        _$table = $("#RolesTable");

    // Fix lỗi crash thông báo của ABP khi dùng chung SweetAlert2
    abp.message.info = (message, title) => Swal.fire({ title: title || l('Information'), text: message, icon: 'info' });
    abp.message.success = (message, title) => Swal.fire({ title: title || l('Success'), text: message, icon: 'success' });
    abp.message.warn = (message, title) => Swal.fire({ title: title || l('Warning'), text: message, icon: 'warning' });
    abp.message.error = (message, title) => Swal.fire({ title: title || l('Error'), text: message, icon: 'error', confirmButtonColor: '#ef4444' });

    var _$rolesTable = _$table.DataTable({
        paging: true,
        serverSide: true,
        processing: true,
        listAction: {
            ajaxFunction: _roleService.getAll,
            inputFilter: function () {
                return $("#RolesSearchForm").serializeFormToObject(true);
            },
        },
        buttons: [
            {
                name: "refresh",
                text: '<i class="fas fa-redo-alt"></i>',
                action: () => _$rolesTable.draw(false),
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
                data: "name",
            },
            {
                targets: 2,
                data: "displayName",
            },
            {
                targets: 3,
                data: null,
                orderable: false,
                autoWidth: false,
                className: "text-center",
                render: (data, type, row, meta) => {
                    // Ép 2 nút cùng nằm ngang
                    return `
            <div class="action-btns-wrapper">
                <button type="button" class="btn-action-sm btn-edit-sm edit-role" data-role-id="${row.id}" data-bs-toggle="modal" data-bs-target="#RoleEditModal">
                    <i class="fas fa-pen"></i> ${l("Edit")}
                </button>
                <button type="button" class="btn-action-sm btn-delete-sm delete-role" data-role-id="${row.id}" data-role-name="${row.name}">
                    <i class="fas fa-trash-alt"></i> ${l("Delete")}
                </button>
            </div>
          `;
                },
            },
        ],
    });

    _$form.find(".save-button").on("click", (e) => {
        e.preventDefault();

        if (!_$form.valid()) {
            return;
        }

        var role = _$form.serializeFormToObject();
        role.grantedPermissions = [];
        var _$permissionCheckboxes = _$form[0].querySelectorAll(
            "input[name='permission']:checked",
        );
        if (_$permissionCheckboxes) {
            for (
                var permissionIndex = 0;
                permissionIndex < _$permissionCheckboxes.length;
                permissionIndex++
            ) {
                var _$permissionCheckbox = $(_$permissionCheckboxes[permissionIndex]);
                role.grantedPermissions.push(_$permissionCheckbox.val());
            }
        }

        abp.ui.setBusy(_$modal);
        _roleService
            .create(role)
            .done(function () {
                _$modal.modal("hide");
                _$form[0].reset();
                abp.notify.info(l("SavedSuccessfully"));
                _$rolesTable.ajax.reload();
            })
            .always(function () {
                abp.ui.clearBusy(_$modal);
            });
    });

    $(document).on("click", ".delete-role", function () {
        var roleId = $(this).attr("data-role-id");
        var roleName = $(this).attr("data-role-name");

        deleteRole(roleId, roleName);
    });

    $(document).on("click", ".edit-role", function (e) {
        var roleId = $(this).attr("data-role-id");

        e.preventDefault();
        abp.ajax({
            url: abp.appPath + "Roles/EditModal?roleId=" + roleId,
            type: "POST",
            dataType: "html",
            success: function (content) {
                $("#RoleEditModal div.modal-content").html(content);
            },
            error: function (e) { },
        });
    });

    abp.event.on("role.edited", (data) => {
        _$rolesTable.ajax.reload();
    });

    // Chức năng Xóa dùng SweetAlert2 (Hỗ trợ đa ngôn ngữ)
    function deleteRole(roleId, roleName) {
        Swal.fire({
            title: l('AreYouSure') || 'Xác nhận?',
            text: abp.utils.formatString(l("AreYouSureWantToDelete"), roleName),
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
                _roleService.delete({
                    id: roleId
                }).done(() => {
                    Swal.close();
                    abp.notify.info(l("SuccessfullyDeleted"));
                    _$rolesTable.ajax.reload();
                }).fail(function () {
                    Swal.close();
                });
            }
        });
    }

    _$modal
        .on("shown.bs.modal", () => {
            _$modal.find("input:not([type=hidden]):first").focus();
        })
        .on("hidden.bs.modal", () => {
            _$form.clearForm();
        });

    // Tìm kiếm khi ấn Enter (chống crash reload page)
    $("#RolesSearchForm").on("submit", function (e) {
        e.preventDefault();
        _$rolesTable.ajax.reload();
    });
})(jQuery);