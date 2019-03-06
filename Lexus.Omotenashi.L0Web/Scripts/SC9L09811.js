SC9L09811 = function () {
};

/**
 * URL定義
 */
SC9L09811.URL = {
    MASTER_MAINT_MENU: "/SC9L09801"
};

/**
 * 画面イベント処理.
 */
$(function () {

    // キャンセルボタン
    $('.SC9L09811-cancel').on('click', function () {

        $('#divLoadingIcon').show();

        // マスタメンテメニューへ戻る
        window.location.href = SC9L09811.URL.MASTER_MAINT_MENU;
    });
});

