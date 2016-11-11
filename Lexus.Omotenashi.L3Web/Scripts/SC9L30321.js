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

        // Modelデータを保持する領域 or javascriptで使用するModelを定義
        /* マスタ登録時のパラメータobjの作成 */
        _createRegistPara: function (aWorkDate, aScName, aDispNo, aDispChecked) {
            var obj = {
                workDate: aWorkDate,
                scName: aScName,
                dispNo: aDispNo,
                dispEnable: L30313Biz._IsChecked(aDispChecked),
            }
            return obj;
        },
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

        // 画面のイベント処理/画面操作をする処理を記述
        _setWorkDrop: function (obj) {
            var work = new Array("出勤","外出","退勤","休暇");
            for (var i = 0; i < work.length;i++){
                $('#work_situation').append($('<option></option>')
                    .val(i)
                    .text(work[i]))
            }
        },

        _setTimeDrop: function () {
            var backTime = 0;
            var dispTime = '00';
            var hour = 13;
            for (var i = 0; i < 10; i++) {
                if (backTime != 0) {
                    if (backTime > 60) {
                        hour + 1;
                        dispTime = '00'
                    } else {
                        dispTime = backTime.toString();
                    }
                };
                $('#back_time').append($('<option></option>')
                    .val(i)
                    .text(hour + ":" + dispTime));
                backTime + L30321Const.TIME;
            };
        },

        _setText: function () {
            var date = new Date();
            var year = date.getFullYear();
            var month = date.getMonth() + 1;
            var week = date.getDay();
            var day = date.getDate();
            var yobi = new Array("日", "月", "火", "水", "木", "金", "土");
            $('#scName').text("安藤 学");
            $('#destination').val("江南");
            $('#now_date').text((year + "/" + month + "/" + day + " " + "(" + yobi[week] + ")"));
        },

        /* 閉じるボタンイベント */
        onbtnClose: function () {

            // 親画面にクローズの依頼
            parent.L30302.closePopup(false);
            return false;
        },

    },

    /**
     * ビジネスロジック.
     */
    L30321Biz = {

        // 画面処理のデータ操作を行う時に定義をする

    }
})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* ボタンイベント */
    /* 登録ボタン */
    $("#btnRegist").on('click', function (e) {
        return L30321.onbtnRegist(this);
    });

    /* 閉じるボタン */
    $("#btnCancel").on('click', function (e) {
        return L30321.onbtnClose(false);
    });

    $("#L30321-img-close").on('click', function (e) {
        return L30321.onbtnClose(false);
    });
});


/***************************************************************/
/* 画面のルール                                                */
/***************************************************************/

// 1.idは先頭は機能IDを付加する　例：L303XX_
// 2.cssは先頭は機能IDを付加する　例：L303XX_
// 3.タグに直接処理を埋め込まない
// 4.画面にjavascriptは記述しない
// 5.L303XXModelに設定するjavascriptはhtml側に記述してもよい
