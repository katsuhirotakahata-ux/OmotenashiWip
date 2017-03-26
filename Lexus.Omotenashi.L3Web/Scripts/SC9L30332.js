//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岡田
// 作成日：2017103/24
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017103/24       NTPS 岡田        新規作成
//

/**
 * @fileOverview お客様詳細(L30303).
 */

/**
 * グローバル変数.
 */
var L30332;
var L30332Biz;
var L30332Model;
var L30332Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内Model.
     */
    L30332Model = {
    },
    /**
     * 画面内定数.
     */
    L30332Const = {
    },

    /**
     * 画面処理.
     */
    L30332 = {

        // SCエリア切替
        onbtnScArea: function () {
            var right = $("#scArea").css("right").replace("px", "");
            if (right >= 10) {
                // SCエリアを閉じる
                $("#scArea").animate({ "right": "0px" }, "slow",
                    function () {
                        L30332.changeDisp("ScTitle", false);
                        L30332.changeDisp("ScAreaList", false);
                    });
            } else {
                // SCエリアを開く
                $("#scArea").animate({ "right": "270px" }, "slow");
                L30332.changeDisp("ScTitle", true);
                L30332.changeDisp("ScAreaList", true);
            }
        },

        // 表示切替
        changeDisp: function (id, flag ) {
            if (flag) {
                $("#" + id).css("display", "");
            } else {
                $("#" + id).css("display", "none");
            }
        }
    }

})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* SC表示/非表示ボタン */
    $("#btnScArea").on("click", function () {
        L30332.onbtnScArea();
    })
});