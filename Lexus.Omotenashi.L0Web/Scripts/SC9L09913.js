$(document).ready(function () {

    // OKボタン押下時の処理
    okBtn = function () {
        // iPhone側に渡すパラメータ
        var parameter = {
            "CD_ACTION": "99"
        }
        if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.ToApp) {
            // iPhone側でログアウトポップアップ表示
            window.webkit.messageHandlers.ToApp.postMessage(parameter);
        }
    };

    // ログアウト押下時処理
    $(".logout").on("click", function () {
        const message = $(this).data("message");
        // ログアウトポップアップ表示
        SC9L09916.Show("ログアウト", message , okBtn);
    });
});