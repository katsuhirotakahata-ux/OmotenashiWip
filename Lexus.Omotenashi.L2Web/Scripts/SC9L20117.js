$(function(){

    var target;
    // Popup Cancelボタン押下
    $('#popupCancel,.closebtn').on('click', function (e) {

        // メイン画面を閉じる
        if (window.parent.SC9L20117 == undefined || (typeof window.parent.SC9L20117.Cancel) !== "function") {
            return;
        }
        window.parent.SC9L20117.Cancel();
    });


    $('#popupWaitInfoPrint').on('click', function (e) {

        location.href = "../SC9L20117/print"
    });

    $('#popupReload').on('click', function (e) {

        var hideLoading = function () {
            SC9L20117.CloseLoading();
        };

        var action = function () {
            SC9L20117.ShowLoading();
            L2Common.tryAjax({
                type: "POST",
                cache: false,
                url: "../SC9L20117/Reload",
                data: {
                },
                success: function (data) {
                    $("#Detail").html(data);
                    if ($(".resultTblDetail tr").length!=0) {
                        $("#popupWaitInfoPrint").show();
                        $("#popupWaitInfoPrint").prev().show();
                    } else {
                        $("#popupWaitInfoPrint").hide();
                        $("#popupWaitInfoPrint").prev().hide();
                    }
                }
            },
            hideLoading);
        };

        var error = hideLoading;

        L2Common.tryAction.call(this, action, error);
    });
});
SC9L20117 = {}
// ローディングアイコン表示
SC9L20117.ShowLoading = function () {
    $("#SC9L20117_Loading").show();
    $("#SC9L20117_Loading").css("z-index", "5000");
}

// ローディングアイコン非表示
SC9L20117.CloseLoading = function () {
    $("#SC9L20117_Loading").hide();
    $("#SC9L20117_Loading").css("z-index", "0");
}
