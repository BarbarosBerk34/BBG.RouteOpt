(function (window, document, $) {
    "use strict";

    function initActionDropdowns() {
        if (!window.bootstrap || !window.bootstrap.Dropdown) {
            return;
        }

        var toggles = document.querySelectorAll('.action-dropdown-toggle[data-bs-toggle="dropdown"]');
        toggles.forEach(function (toggleEl) {
            window.bootstrap.Dropdown.getOrCreateInstance(toggleEl, {
                autoClose: true,
                popperConfig: function (defaultBsPopperConfig) {
                    return Object.assign({}, defaultBsPopperConfig, {
                        strategy: "fixed"
                    });
                }
            });
        });
    }

    function bindSweetAlertDelete(options) {
        var inFlightIds = {};

        $(document).on("click", options.selector, function (e) {
            e.preventDefault();

            var $btn = $(this);
            var id = String($btn.attr("data-id") || "");
            var deleteUrl = $btn.attr("data-delete-url");

            if (!id || !deleteUrl || inFlightIds[id]) {
                return;
            }

            var token = $(options.tokenSelector).val();
            var confirmConfig = options.buildConfirm($btn);

            if (typeof window.swal !== "function") {
                return;
            }

            window.swal({
                title: confirmConfig.title,
                text: confirmConfig.text,
                icon: "warning",
                buttons: {
                    cancel: {
                        text: "Vazgeç",
                        value: false,
                        visible: true,
                        closeModal: true
                    },
                    confirm: {
                        text: "Evet, Sil",
                        value: true,
                        visible: true,
                        className: "btn-danger",
                        closeModal: true
                    }
                },
                dangerMode: true
            }).then(function (willDelete) {
                if (!willDelete || inFlightIds[id]) {
                    return;
                }

                inFlightIds[id] = true;
                $btn.prop("disabled", true);

                var $dropdownToggle = $btn.closest(".action-dropdown").find(".action-dropdown-toggle");
                $dropdownToggle.prop("disabled", true);

                var postData = {
                    __RequestVerificationToken: token
                };

                if (typeof options.extraData === "function") {
                    Object.assign(postData, options.extraData($btn));
                }

                $.ajax({
                    url: deleteUrl,
                    type: "POST",
                    headers: {
                        "RequestVerificationToken": token,
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    data: postData,
                    success: function (response) {
                        if (response && response.success) {
                            window.swal({
                                title: "Başarılı",
                                text: response.message || options.defaultSuccessMessage,
                                icon: "success",
                                button: "Tamam"
                            }).then(function () {
                                window.location.reload();
                            });
                        } else {
                            delete inFlightIds[id];
                            $btn.prop("disabled", false);
                            $dropdownToggle.prop("disabled", false);

                            window.swal({
                                title: "Silme İşlemi Engellendi",
                                text: (response && response.message) || options.defaultErrorMessage,
                                icon: "error",
                                button: "Tamam"
                            });
                        }
                    },
                    error: function (xhr) {
                        delete inFlightIds[id];
                        $btn.prop("disabled", false);
                        $dropdownToggle.prop("disabled", false);

                        var errorMessage = options.defaultNetworkErrorMessage || "Silme işlemi sırasında sunucu ile iletişim kurulamadı.";
                        if (xhr.status === 403) {
                            errorMessage = "Bu işlem için yetkiniz bulunmamaktadır.";
                        } else if (xhr.status === 401) {
                            errorMessage = "Oturumunuz sona ermiş olabilir. Lütfen tekrar giriş yapınız.";
                        } else if (xhr.status === 400) {
                            errorMessage = "Güvenlik doğrulaması (AntiForgery) başarısız oldu. Sayfayı yenileyip tekrar deneyiniz.";
                        } else if (xhr.responseJSON && xhr.responseJSON.message) {
                            errorMessage = xhr.responseJSON.message;
                        }

                        window.swal({
                            title: "Hata",
                            text: errorMessage,
                            icon: "error",
                            button: "Tamam"
                        });
                    }
                });
            });
        });
    }

    window.RouteOptTableActions = {
        initDropdowns: initActionDropdowns,
        bindDelete: bindSweetAlertDelete
    };

    document.addEventListener("DOMContentLoaded", initActionDropdowns);
})(window, document, window.jQuery);
