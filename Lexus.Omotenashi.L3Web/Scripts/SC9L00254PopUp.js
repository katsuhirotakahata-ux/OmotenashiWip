/**
 * @fileoverview 座席使用リストで利用するJavaScript
*/
SC9L00254PopUp = function () {
}

/**
 * 座席使用リストの表示処理
 * @param {number} rttId - 来店通知ID
 * @param {string} dtMove - 移動時間
 * @param {object} callBackLoadComplete - 画面表示完了に実行するコールバック関数
 */
SC9L00254PopUp.Show = function (rttId, dtMove, callBackLoadComplete) {
    var popup = $("<div id='POPUP_SC9L00254'></div>");
    popup.load(SC9L00254.controllerPath + '/Index?rttId=' + rttId + '&dtMove=' + dtMove, function () {
        $("#POPUP_SC9L00254").removeClass("ui-dialog-content");
        $("#POPUP_SC9L00254").removeClass("ui-widget-content");
        $(this).show();
        if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
            callBackLoadComplete();
        }
    });

    var frame = popup.dialog({
        modal: true,
        draggable: false,
        width: 1476,
        height: 581,
        title: '座席使用リスト',
        dialogClass: "zasekiDlg",    //ダイアログのclass
        resizable: false,
        open: function () {
            $(this).css('width', '1476px');  // Dialog内に表示するiframeの幅の設定
            $(this).css('height', '513px'); // Dialog内に表示するiframeの高さの設定
            $('.ui-dialog-titlebar-close').hide(); // titlebarのcloseボタンを隠す
            $("#POPUP_SC9L00254").removeClass("ui-dialog-content");
            $("#POPUP_SC9L00254").removeClass("ui-widget-content");
        },
        close: function () {
            frame.dialog("destroy");
            setTimeout(function () {
                popup.remove();
            }, 500);
        }
    });

    // dialogのz-indexを変更（optionの設定が反映されないため）
    $('.ui-dialog.ui-corner-all.ui-widget.ui-widget-content.ui-front').css('z-index', '900');

    // dialogのoverlayのクリックイベント（ダイアログごと消去）
    $(document).on("click", ".ui-widget-overlay", function () {
        // ローディングアイコン表示中は無効化する
        if ($("#SC9L00254_Loading").is(':visible')) {
            return;
        }
        SC9L00254.closePopup();
    });
}