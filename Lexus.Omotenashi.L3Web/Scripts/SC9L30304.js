//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 石原
// 作成日：2016/11/04
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/11/04       NTPS 石原        新規作成
//

/**
 * @fileOverview 呈茶実績登録(L30304).
 */

/**
 * グローバル変数.
 */
var L30304;
var L30304Biz;
var L30304Model;
var L30304Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面Model.
     */
    L30304Model = {

        ///* 設定 */
        //Setting: {

        //    /* 会社コード */
        //    kaisyaCd: '',

        //    /* 店舗コード */
        //    tenpoCd: '',

        //    /* 来店通知ID */
        //    rttCd: -1,

        //},
    },

    /**
     * 画面内定数.
     */
    L30304Const = {},

    /**
     * 画面処理.
     */
    L30304 = {

        Load: function () {
            ///* 各パラメータ設定 */
            //var kaisyaCd = L30304Model.Setting.kaisyaCd;
            //var tenpoCd = L30304Model.Setting.tenpoCd;
            //var rttCd = L30304Model.Setting.rttCd;

            //console.log(kaisyaCd);
        },

        /**
         * 呈茶マスタ設定画面を呼び出す処理
         */
        onbtnTeicyaMaster: function () {

            var query = L3Common.getUrlVars();

            var url = '../SC9L30313/Index' +
                '?cdKaisya=' + query.cdKaisya +
                '&cdTenpo=' + query.cdTenpo;

            L3Common.openPopup({
                src: url,
                id: "L30304_Teicya_Jisseki",
                posi: [10, 3.25],
                size: [700, 600],
                zidx: 1000
            });
        },

        /**
         * 呈茶実績登録処理
         */
        onbtnRegisterTeicyaJisseki: function () {
            L30304Biz._registerTeicyaJisseki();
        },

        /**
         * 呈茶指示取消処理
         */
        onbtnCancelTeicyaSiji: function () {
            L30304Biz._cancelTeicyaSiji();
        },

        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup("L30304_Teicya_Jisseki");
            return;
        },

        /**
         * 親ウインドウへクローズを呼び出す処理
         * @param {bool} updated - 更新フラグ
         */
        onbtnClose: function () {
            parent.L30303.closePopup(false);
            return false;
        },

        /* 呈茶実績登録画面を表示 */
        _setTeicyaJissekiInfo: function (aData) {
        }
    },

    L30304Biz = {
        /* 呈茶実績登録 */
        _registerTeicyaJisseki: function (action) {
            var query = L3Common.getUrlVars();

            // API に渡す引数を設定
            var ck = {
                KaisyaCd: query.cdKaisya,
                TenpoCd: query.cdTenpo
            };

            /* ここでテーブルから顔通知IDとドリンクCDを抜く出してパラメータに格納する */
            var obj = {};


            var servingResultInfo = {
                RttCd: query.rttCd,
                /* 顧客ごとのドリンクCD */
                CustomerInfo: obj
            };

            L3Common.post(action,
            {
                cdKaisya: query.cdKaisya,
                cdTenpo: query.cdTenpo,
                ServingResultInfo: servingResultInfo,
                
            },
            function (aData, aTextStatus, aJqXHR) {
            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
            });
        },

        /* 呈茶指示取消 */
        _cancelTeicyaSiji: function (action) {
            var query = L3Common.getUrlVars();

            L3Common.post(action,
            {
                cdKaisya: query.cdKaisya,
                cdTenpo: query.cdTenpo,
                cdRtt: query.cdRtt,
            },
            function (aData, aTextStatus, aJqXHR) {
            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
            });
        }
    }
})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* 呈茶マスタ設定のポップアップイベント */
    $("#L30304_btnTeicyMaster").on('click', function (e) {
        return L30304.onbtnTeicyaMaster(this);
    });

    /* 閉じるボタンイベント */
    $("#L3_btnPopUpClose").on('click', function (e) {
        return L30304.onbtnClose(this);
    });

    /* 呈茶指示取消ボタンイベント */
    $(".L30304-btnCancel").on('click', function (e) {
        return L30304.onbtnCancelTeicyaSiji();
    });

    /* 呈茶実績登録ボタンイベント */
    $(".L30304-btnRegist").on('click', function (e) {
        return L30304.onbtnRegisterTeicyaJisseki();
    });

    /* 横スクロールの左方向 */
    $(".L30304-TableNo-Arrow-Before").on('click', function (e) {
        var data = [];
        var base = [];
        $("[id^=L30304-TableNo-Data-]").each(function () {
            var id = this.id.replace("L30304-TableNo-Data-", "");
            base.push(Number(id));
            if ($(this).css("display") == "inline-block") {
                data.push(Number(id));
            }
        });
        var minBase = Math.min.apply(null, base);
        var maxInline = Math.max.apply(null, data);
        var minInline = Math.min.apply(null, data);

        if (minInline != minBase) {
            minInline -= 1;
            $("#L30304-TableNo-Data-" + ("0" + minInline).slice(-2) ).css('display', 'inline-block');
            $("#L30304-TableNo-Data-" + ("0" + maxInline).slice(-2) ).css('display', 'none');
        }
    });

    /* 横スクロールの右方向 */
    $(".L30304-TableNo-Arrow-Next").on('click', function (e) {
        var data = [];
        var base = [];
        $("[id^=L30304-TableNo-Data-]").each(function () {
            var id = this.id.replace("L30304-TableNo-Data-", "");
            base.push(Number(id));
            if ($(this).css("display") == "inline-block") {
                data.push(Number(id));
            }
        });
        var maxBase = Math.max.apply(null, base);
        var maxInline = Math.max.apply(null, data);
        var minInline = Math.min.apply(null, data);

        if (maxInline != maxBase) {
            maxInline += 1;
            $("#L30304-TableNo-Data-" + ("0" + minInline).slice(-2) ).css('display', 'none');
            $("#L30304-TableNo-Data-" + ("0" + maxInline).slice(-2) ).css('display', 'inline-block');
        }
    });

    $("[id^=L30304-TableNo-Data-]").on('click', function () {
        var nonFocus = {
            "border": "none",
            "background": "rgba(127, 127, 127, 1)"
        };
        $("[id^=L30304-TableNo-Data-]").css(nonFocus);
        var focus = {
            "border": "double 1px #ff3c00",
            "background": "rgba(237,125,49,0.4)"
        };
        $(this).css(focus);
    });

});

