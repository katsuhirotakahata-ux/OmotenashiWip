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
 * @fileOverview スタッフ在店設定(L30321).
 */

/**
 * グローバル変数.
 */
var L30321;
var L30321Biz;
var L30321Model;
var L30321Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内定数.
     */
    L30321Model = {
        StaffAction: function (name, code, color, detail1, detail2) {
            this.name = name;
            this.code = code;
            this.color = color;
            this.detail1 = detail1;
            this.detail2 = detail2;
        },

        /**
         * スタッフスケジュール登録アクションURL
         * @type {string}
         */
        RegistStaff: '',

        /**
         * 戻り時間の入力インターバル
         * @type {string}
         */
        ReturnTimeInterval: 15,

        /**
         * 内部スケジュールデータ
         */
        ScheduleData: {
            scId: '',
            name: '',
            date: {},
            detail: '',
            category: '1',
            startDate: {},
            endDate: {}
        },

        /**
         * スタッフ行動リスト
         */
        StaffActions: [],
        
        errMsg: []
    },

    /**
     * 画面内定数.
     */
    L30321Const = {

        // 画面内で使用する定数の定義
        // 全文字大文字とする
        TIME:15

    },

    /**
     * 画面処理.
     */
    L30321 = {

        // 処理中パネル非表示
        _Loading: function () {
            $("#L30321-divLoadingIcon").css("visibility", "visible");
        },

        // 処理中パネル非表示
        _LoadComplete: function () {
            $("#L30321-divLoadingIcon").css("visibility", "hidden");
        },

        /**
         * 閉じるボタンクリックイベント
         */
        onbtnClose: function (e) {

            // 親画面にクローズの依頼
            if (parent.L30302 != undefined) {
                if ($.isFunction(parent.L30302.closePopup) == true) {
                    parent.L30302.closePopup(false);
                }
            } else {
                if ($.isFunction(parent.L30332.closePopup) == true) {
                    parent.L30332.closePopup(false);
                }
            }

            return false;
        },

        /**
         * 登録ボタンクリックイベント
         */
        onBtnRegist: function (e) {

            L30321Biz._setStaffData();

        }
    },

    /**
     * ビジネスロジック.
     */
    L30321Biz = {

        /* マスタ登録 */
        _setStaffData: function () {

            var end;
            if (L3Common.isNullOrEmpty($('#L30321-back-time').val()) ||
                $('#L30321-back-time').val() == 0) {
                end = null;
            }
            else {
                end = $('#L30321-back-time').val();
            }

            /* 処理中パネル表示 */
            L30321._Loading();

            L3Common.post(L30321Model.RegistStaff,
            {
                scId: L30321Model.ScheduleData.scId,
                date: L30321Model.ScheduleData.date,
                category: $('#L30321-work-situation').val(),
                detail: $('#L30321-destination').val(),
                startDate: new Date(),
                endDate: end
            },
            function (aData, aTextStatus, aJqXHR) {
                // 成功時
                if (aData != "OK") {
                    // エラーアラートを表示する
                    alert(L30321Model.errMsg[0]);
                } else {
                    setTimeout(function () {
                        L30321.onbtnClose(false);
                    }, 1);
                }

                /* 処理中パネル非表示 */
                L30321._LoadComplete();

            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
                // 通信エラー等時の処理
                alert(L30321Model.errMsg[0] + ':' + L3Common.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));

                /* 処理中パネル非表示 */
                L30321._LoadComplete();

            });
        },
    }
})();

/**
 * 画面イベント処理.
 */
$(function () {
    /**
     * 設定値に応じて入力項目を有効化する
     */
    var setControlActivate = function () {
        var a = L30321Model.StaffActions.find(function(elm, idx, array) {
            return elm.code == L30321Model.ScheduleData.category;
        });

        // 行先
        if (!L3Common.isNullOrEmpty(a) && a.detail1 == '1') {
            $('#L30321-destination').removeAttr('disabled');
        }
        else {
            $('#L30321-destination').attr('disabled', true);
        }

        // 戻り時間
        if (!L3Common.isNullOrEmpty(a) && a.detail2 == '1') {
            $('#L30321-back-time').removeAttr('disabled');
        }
        else {
            $('#L30321-back-time').attr('disabled', true);
        }
    };

    var params = L3Common.getUrlVars();
    L30321Model.ScheduleData.scId = params.cdSyain;
    L30321Model.ScheduleData.name = params.staffName;

    /* ボタンイベント */

    /* 登録ボタン */
    $("#btnRegist").on('click', L30321.onBtnRegist);

    /* キャンセルボタン */
    $("#btnCancel").on('click', L30321.onbtnClose);

    /* 閉じるボタン */
    $("#L3_btnPopUpClose").on('click', L30321.onbtnClose);

    /* 出退勤状況 */
    $('#L30321-work-situation').on('change', function (e) {
        L30321Model.ScheduleData.category = $('#L30321-work-situation').val();
        $('#L30321-back-time').val("");
        $('#L30321-destination').val("");
        setControlActivate();
    });

    /* 戻り時間の初期化 */
    OC9L00221.setTimebox($("#L30321-back-time"), L30321Model.ReturnTimeInterval, true);

    /* 戻り時間選択 */
    $('#L30321-work-situation').on('change', function (e) {
    });

    /* 戻り時間選択 */
    $('#L30321-back-time').on('change', function (e) {
    });

    L30321Model.ScheduleData.category = $('#L30321-work-situation').val();
    setControlActivate();
});


/***************************************************************/
/* 画面のルール                                                */
/***************************************************************/

// 1.idは先頭は機能IDを付加する　例：L303XX_
// 2.cssは先頭は機能IDを付加する　例：L303XX_
// 3.タグに直接処理を埋め込まない
// 4.画面にjavascriptは記述しない
// 5.L303XXModelに設定するjavascriptはhtml側に記述してもよい
