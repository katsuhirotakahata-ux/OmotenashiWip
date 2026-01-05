$(document).ready(function () {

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