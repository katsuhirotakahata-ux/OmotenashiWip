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
        SC9L09916.Show("ログアウト", message, okBtn);
    });

    $(".showMoreButton").on("click", function () {
        const button = $(this);
        const parent = button.closest(".notificationAreaOutLine");
        const hiddenItems = parent.find(".hiddenMjRyuui");

        // ボタンに保持された展開状態（初回は false）
        let expanded = button.data("expanded") || false;

        if (expanded) {
            // 非表示に戻す
            hiddenItems.hide();
            button.find(".showMoreButtonArrow").text("＞");
        } else {
            // 表示する
            hiddenItems.show();
            button.find(".showMoreButtonArrow").text("＜");
        }

        // 展開状態を反転して保存
        button.data("expanded", !expanded);
    });
});