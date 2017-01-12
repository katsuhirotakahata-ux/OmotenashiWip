/**
 * @fileOverview 駐車不可台数設定(L30405).
 */

/**
 * グローバル変数.
 */
var L30405;
var L30405Biz;
var L30405Model;
var L30405Const;


/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面処理.
     */
    L30405 = {

        /**
         * 車種名の表示編集
         */
        load: function () {
            var tr = $('[id*=L30405-tr-]');
            $(tr).each(function (index, val) {
                // 車種取得
                var fullName = $('#L30405-tr-' + index).children('#L30405-SyasyuColumn').text();

                // 表示内容を加工する
                fullName = $.trim(fullName.slice(0, 10)) + '(' + $('#L30405-tr-' + index).children('#L30405-SyasyuColumn').attr('color') + ')';

                // 編集した車種を表示する
                $('#L30405-tr-' + index).children('#L30405-SyasyuColumn').text(fullName);
            });
        },

        /**
         * 車両情報選択
         */
        selectedViechleInfo: function (e) {
            // 選択された行の車両IDを渡す
            parent.L30402.sendSelectedViechleInfo($(e).attr('cdvcl'));
        },

        /**
         * マウスが乗った処理
         */
        mouseEnter: function (e) {
            $(e.children).addClass('L30405-TableFocus');
        },

        /**
         * マウスが離れた処理
         */
        mouseLeace: function (e) {
            $(e.children).removeClass('L30405-TableFocus');
        },
    },

    /**
     * ビジネスロジック.
     */
    L30405Biz = {},

    /**
     * 画面Model.
     */
    L30405Model = {},

    /**
     * 画面内定数.
     */
    L30405Const = {}

})();

$(function () {

    // 画面読み込み時
    L30405.load();

    // 閉じるボタン
    $('#L30405-Close').on('click', function () {
        // ポップアップを閉じる
        parent.L30402.closePopup(false);
    });

    $('#L3_btnPopUpClose').on('click', function () {
        // ポップアップを閉じる
        parent.L30402.closePopup(false);
    });

    // 車両情報選択 ボタン
    $('[id*=L30405-tr-]').on('click', function () {
        L30405.selectedViechleInfo(this);
    });

    // マウスオーバー処理
    $('[id*=L30405-tr-]').hover(function () {
        L30405.mouseEnter(this);
    }, function () {
        L30405.mouseLeace(this);
    });
});