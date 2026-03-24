//(function ($) {

//    $('#ChangePassword').click(function () {

//        var currentPassword = $('#CurrentPassword').val();
//        var newPassword = $('#NewPassword').val();
//        var confirmPassword = $('#ConfirmPassword').val();

//        if (!currentPassword || !newPassword) {
//            abp.notify.error("Nhập đầy đủ thông tin");
//            return;
//        }

//        if (newPassword !== confirmPassword) {
//            abp.notify.error("Mật khẩu không khớp");
//            return;
//        }

//        abp.ui.setBusy();

//        abp.services.app.user.changePassword({
//            currentPassword: currentPassword,
//            newPassword: newPassword
//        }).done(function () {
//            abp.notify.success("Đổi mật khẩu thành công");
//        }).fail(function (err) {
//            abp.notify.error(err.message);
//        }).always(function () {
//            abp.ui.clearBusy();
//        });

//    });

//})(jQuery);
(function ($) {
    var _userService = abp.services.app.user,
        l = abp.localization.getSource("InternProject"),
        _$form = $("#ChangePassword");

    $.validator.addMethod(
        "regex",
        function (value, element, regexpr) {
            return regexpr.test(value);
        },
        l("PasswordsMustBeAtLeast8CharactersContainLowercaseUppercaseNumber"),
    );

    _$form.validate({
        rules: {
            NewPassword: {
                regex:
                    /(?=^.{8,}$)(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?!.*\s)[0-9a-zA-Z!@#$%^&*()]*$/,
            },
            ConfirmNewPassword: {
                equalTo: "#NewPassword",
            },
        },
        messages: {
            ConfirmNewPassword: {
                equalTo: l("PasswordsDoNotMatch"),
            },
        },
    });

    function save() {
        if (!_$form.valid()) {
            return;
        }

        var changePasswordDto = _$form.serializeFormToObject();

        abp.ui.setBusy(_$form);
        var skipClearBusy = false;
        _userService
            .changePassword(changePasswordDto)
            .done((success) => {
                if (success) {
                    skipClearBusy = true;
                    abp.notify.info(l("SavedSuccessfully"));
                    setTimeout(() => {
                        window.location.href = "/";
                    }, 1200);
                }
            })
            .always(function () {
                if (!skipClearBusy) {
                    abp.ui.clearBusy(_$form);
                }
            });
    }

    _$form.submit(function (e) {
        e.preventDefault();
        save();
    });
})(jQuery);
