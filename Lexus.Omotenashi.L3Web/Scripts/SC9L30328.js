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
         * スタッフスケジュール登録アクションURL
         * @type {string}
         */
        RegistStaff: '',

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
        }
    },

    /**
     * 画面内定数.
     */
    L30328Const = {

        // 画面内で使用する定数の定義
        // 全文字大文字とする
        TIME:15

    },

    /**
     * 画面処理.
     */
    L30328 = {
        /**
         * 閉じるボタンクリックイベント
         */
        onbtnClose: function (e) {

            // 親画面にクローズの依頼
            parent.L30302.closePopup(false);
            return false;
        },

        /**
         * 登録ボタンクリックイベント
         */
        onBtnRegist: function (e) {
            var end;
            if (L3Common.isNullOrEmpty($('#L30328-back-time').val()) ||
                $('#L30328-back-time').val() == 0) {
                end = null;
            }
            else {
                end = $('#L30328-back-time').val();
            }
            var d = L3Common.post(L30328Model.RegistStaff,
                {
                    scId: L30328Model.ScheduleData.scId,
                    date: L30328Model.ScheduleData.date,
                    category: $('#L30328-work-situation').val(),
                    detail: $('#L30302-destination').val(),
                    startDate: new Date(),
                    endDate: end
                });
            d.done(function (response) {
                if (response == 0) {
                    setTimeout(function () { parent.L30302.closePopup(false) }, 1);
                }
            });
        }
    },

    /**
     * ビジネスロジック.
     */
    L30328Biz = {

        // 画面処理のデータ操作を行う時に定義をする

    }
})();

/**
 * 画面イベント処理.
 */
$(function () {
    var setControlActivate = function () {
        if (L30328Model.ScheduleData.category == '2') {
            $('#L30328-destination').removeAttr('disabled');
            $('#L30328-back-time').removeAttr('disabled');
        }
        else {
            $('#L30328-destination').attr('disabled', true);
            $('#L30328-back-time').attr('disabled', true);
        }
    };

    var params = L3Common.getUrlVars();
    L30328Model.ScheduleData.scId = params.cdSyain;
    L30328Model.ScheduleData.name = params.staffName;

    /* ボタンイベント */

    /* 登録ボタン */
    $("#btnRegist").on('click', L30328.onBtnRegist);

    /* キャンセルボタン */
    $("#btnCancel").on('click', L30328.onbtnClose);

    /* 閉じるボタン */
    $("#L3_btnPopUpClose").on('click', L30328.onbtnClose);

    /* 出退勤状況 */
    $('#L30328-work-situation').on('change', function (e) {
        L30328Model.ScheduleData.category = $('#L30328-work-situation').val();
        setControlActivate();
    });

    /* 戻り時間選択 */
    $('#L30328-back-time').on('change', function (e) {

    });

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
