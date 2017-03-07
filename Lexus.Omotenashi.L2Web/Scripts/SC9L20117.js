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

        $.ajax({
            type: "POST",
            cache: false,
            url: "../SC9L20117/Reload",
            data: {
            },
            success: function (data) {
                $("#Detail").html(data);
            }
        });
    });
});