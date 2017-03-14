/**
 * @fileOverview 動作選択(L30406).
 */

/**
 * グローバル変数.
 */
var L30406;
var L30406Biz;
var L30406Model;
var L30406Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面Model.
     */
    L30406Model = {

        /**
         * 設定
         */
        Setting: {

            /**
             * Action URL
             */
            Action: {
                RegisterKaisoSiji: '',
                RegisterMovingParea: '',
            },

            /**
             * エラーメッセージ 
             */
            ErrMessage: [],
        },
    },

    /**
     * 画面内定数.
     */
    L30406Const = {
        /**
         * 
         */
    },

    /**
     * 画面処理.
     */
    L30406 = {

        /**
         * 回送指示ボタン押下処理
         */
        onBtnKaisoSiji: function () {

            /* 処理中パネル表示 */
            L30406._Loading();

            var values = L3Common.getUrlVars();
            var prevParea = values["prevPArea"];
            var nextParea = values["nextPArea"];
            var vclCd = values["vclCd"];
            var rttCd = $('#L30406-Vehicle').attr('rttCd');
            
            // 回送指示登録
            L30406Biz._registerKaisoSiji(prevParea, nextParea, vclCd, rttCd);
        },

        /**
         * 車両移動ボタン押下処理
         */
        onBtnMovingParea: function () {

            /* 処理中パネル表示 */
            L30406._Loading();

            var values = L3Common.getUrlVars();
            var prevParea = values["prevPArea"];
            var nextParea = values["nextPArea"];
            var vclCd = values["vclCd"];
            var rttCd = $('#L30406-Vehicle').attr('rttCd');

            // 車両移動登録
            L30406Biz._registerVehicleStatus(nextParea, vclCd);
        },

        /**
         * 処理中パネル表示
         */
        _Loading: function () {
            $("#L30406-divLoadingIcon").css("visibility", "visible");
        },

        /**
         * 処理中パネル非表示
         */
        _LoadComplete: function () {
            $("#L30406-divLoadingIcon").css("visibility", "hidden");
        },
    },

    /**
     * ビジネスロジック.
     */
    L30406Biz = {

        /**
         * 回送指示登録
         */
        _registerKaisoSiji: function (prevParea, nextParea, vclCd, rttCd) {
            var p = L3Common.post(L30406Model.Setting.Action.RegisterKaisoSiji, {
                vclCd: vclCd,
                rttCd: rttCd,
                prevPareaCd: prevParea,
                nextPareaCd: nextParea,
            });
            p.done(function (response) {
                if (response === L3Const.ERR_CODE.SUCCESS) {
                    setTimeout(function () { parent.L30402.closePopup(false) }, 1);
                }
                else {
                    alert(L30406Model.Setting.ErrMessage[1]);
                }

                /* 処理中パネル非表示 */
                L30406._LoadComplete();
            });
            p.fail(function (response) {
                alert(L30406Model.Setting.ErrMessage[1] + response);

                /* 処理中パネル非表示 */
                L30406._LoadComplete();
            });
        },

        /**
         * 車両移動登録
         */
        _registerVehicleStatus: function (nextParea, vclCd) {
            var p = L3Common.post(L30406Model.Setting.Action.RegisterMovingParea, {
                vclCd: vclCd,
                nextPareaCd: nextParea,
            });
            p.done(function (response) {
                if (response === L3Const.ERR_CODE.SUCCESS) {
                    setTimeout(function () { parent.L30402.closePopup(false) }, 1);
                }
                else {
                    alert(L30406Model.Setting.ErrMessage[0]);
                }

                /* 処理中パネル非表示 */
                L30406._LoadComplete();
            });
            p.fail(function (response) {
                alert(L30406Model.Setting.ErrMessage[0] + response);

                /* 処理中パネル非表示 */
                L30406._LoadComplete();
            });
        },
    }

})();

$(function () {

    /* 処理中パネル非表示 */
    L30406._LoadComplete();

    /**
     * 車両移動ボタン押下
     */
    $('#L30406-btnMove').on('click', function () {
        L30406.onBtnMovingParea();
    });

    /**
     * 回送指示ボタン押下
     */
    $('#L30406-btnKaiso').on('click', function () {
        L30406.onBtnKaisoSiji();
    });

    $('#L3_btnPopUpClose').on('click', function () {
        // ポップアップを閉じる
        parent.L30402.closePopup();
    });
});

