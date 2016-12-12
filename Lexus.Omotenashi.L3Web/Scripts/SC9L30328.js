//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 大竹
// 作成日：2016/10/27
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/10/27       NTPS 大竹        新規作成
//

/**
 * @fileOverview 店内利用状況詳細(L30328).
 */

/**
 * グローバル変数.
 */
var L30328;
var L30328Biz;
var L30328Model;
var L30328Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内定数.
     */
    L30328Model = {

        /**
         * 設定
         */
        Setting: {
            /**
             * アプリケーションのベースURL
             * @type {string}
             */
            BaseUrl: '',
            /**
             * Action URL
             */
            Action: {
                UpdateMansekiFlag: "",
            },
            /**
             * 会社コード
             */
            CdKaisya: '',
            /**
             * 店舗コード
             */
            CdTenpo: '',
            /**
             * 店内エリアコード
             */
            CdTarea: '',
            /**
             * 満席フラグ
             */
            FgManseki: true,

            /**
             * エラーメッセージ
             */
            ErrMsg: "",
        },
    },

    /**
     * 画面内定数.
     */
    L30328Const = {

        // 画面内で使用する定数の定義
        // 全文字大文字とする

        /**
         * 満席フラグ
         */
        KB_MANSEKI: {
            /**
             * 満席
             */
            MANSEKI: 1,

            /**
             * 空席有
             */
            EMPTY: 0,
        },
    },

    /**
     * 画面処理.
     */
    L30328 = {

        /**
         * 画面ロード時処理
         */
        load: function () {

            // 満席フラグの初期値を取得
            L30328Model.Setting.FgManseki = $('#L30328-MansekiCheck').prop('checked');
        },

        /**
         * 閉じるボタンクリックイベント
         */
        onbtnClose: function (e) {

            // 親画面にクローズの依頼
            parent.L30302.closePopup(false);
            return false;
        },

        /**
         * チェックボックスの状態から登録ボタンを制御する処理
         */
        checkManseki: function (e) {
            // 現在のチェックボックスの状態
            var checkboxStatus = e.target.checked;

            // チェックボックスが初期状態と異なる場合、登録ボタンを有効化
            if (checkboxStatus !== L30328Model.Setting.FgManseki) {
                $('#L30328-btnRegist').prop('disabled', false).removeClass('L3-btn-Disable').addClass('L3-btnShadow');
            }
            // 同じ場合、無効化
            else {
                $('#L30328-btnRegist').prop('disabled', true).removeClass('L3-btnShadow').addClass('L3-btn-Disable');
            }
        },

        /**
         * 登録ボタンクリックイベント
         */
        onbtnRegist: function (e) {
            // 現在のチェックボックスの状態
            var checkboxStatus = $('#L30328-MansekiCheck').prop('checked');
            
            L30328Biz._registerManseki(checkboxStatus);
        },

        /**
         * 処理中パネル表示
         */
        _Loading: function () {
            $("#L30328-divLoadingIcon").css("visibility", "visible");
        },

        /**
         * 処理中パネル非表示
         */
        _LoadComplete: function () {
            $("#L30328-divLoadingIcon").css("visibility", "hidden");
        },
    },

    /**
     * ビジネスロジック.
     */
    L30328Biz = {

        /**
         * 満席フラグの更新
         */
        _registerManseki: function (status) {

            /* 処理中パネル表示 */
            L30328._Loading();

            // 満席フラグの設定
            var KbManseki = status ? L30328Const.KB_MANSEKI.MANSEKI : L30328Const.KB_MANSEKI.EMPTY;

            var p = L3Common.post(L30328Model.Setting.Action.UpdateMansekiFlag,
                {
                    tareaCd: L30328Model.Setting.CdTarea,
                    mansekiKb: KbManseki
                });
            p.done(function (response) {
                if (response === L3Const.ERR_CODE.SUCCESS) {
                    setTimeout(function () { parent.L30302.closePopup(false) }, 1);
                }
                else {
                    alert(L30328Model.Setting.ErrMsg + response);
                }

                /* 処理中パネル非表示 */
                L30328._LoadComplete();
            });
            p.fail(function (response) {
                alert(L30328Model.Setting.ErrMsg + response);

                /* 処理中パネル非表示 */
                L30328._LoadComplete();
            });
        },
    }
})();

/**
 * 画面イベント処理.
 */
$(function () {

    L30328.load();

    /* ボタンイベント */

    /* 登録ボタン */
    $("#L30328-btnRegist").on('click', L30328.onbtnRegist);

    /* キャンセルボタン */
    $("#L30328-btnCancel").on('click', L30328.onbtnClose);

    /* 閉じるボタン */
    $("#L3_btnPopUpClose").on('click', L30328.onbtnClose);

    /* 満席チェックボックス */
    $('#L30328-MansekiCheck').on('change', L30328.checkManseki);

    /* 処理中パネル非表示 */
    L30328._LoadComplete();
});


/***************************************************************/
/* 画面のルール                                                */
/***************************************************************/

// 1.idは先頭は機能IDを付加する　例：L303XX_
// 2.cssは先頭は機能IDを付加する　例：L303XX_
// 3.タグに直接処理を埋め込まない
// 4.画面にjavascriptは記述しない
// 5.L303XXModelに設定するjavascriptはhtml側に記述してもよい
