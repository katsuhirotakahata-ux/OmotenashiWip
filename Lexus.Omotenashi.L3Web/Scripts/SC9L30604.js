/**
 * @fileOverview 回送キャンセル(L30604).
 */

/**
 * グローバル変数.
 */
var L30604;
var L30604Biz;
var L30604Model;
var L30604Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内定数.
     */
    L30604Const = {
    },

    /**
     * 画面Model.
     */
    L30604Model = {
        KaisyaCd: "",        /* 会社コード */
        TenpoCd: "",         /* 店舗コード */
        vclId: -1,           /* 車両ＩＤ   */
        orgParkAreaCd: "",   /* 回送元駐車場エリアコード */
        dstParkAreaCd: "",   /* 回送先駐車場エリアコード */
        cdAnsSyain: "",      /* 回送先駐車場エリアコード */
        errMsg: [],          /* ErrMsg     */

        /* 設定 */
        Setting: {            
            BaseUrl: '',     /* アプリケーションのベースURL */
            Action: {        /* Action URL @namespace       */
                KaisoCancel: '',  /* 回送指示登録                */
            }
         }
    },

    /**
     * 画面処理.
     */
    L30604 = {

        OnClickKaisoCancel: function () {
            L30604Biz.OnClickKaisoCancel();
        },

        OnClickClose: function (bool) {

            /* 駐車管理画面 */
            if (parent.L30402 != null) {
                parent.L30402.closePopup(bool);
            }
        },
        
        errAlert: function (msg) {
            alert(msg);
        },

        /* 処理中パネル表示   */
        LoadStart: function () {
            $("#L30604-divLoadingIcon").fadeIn();
        },

        /* 処理中パネル非表示 */
        LoadComplete: function () {
            $("#L30604-divLoadingIcon").hide();
        }
    },

    /**
     * ビジネスロジック.
     */
    L30604Biz = {

        OnClickKaisoCancel: function () {

            /* 処理中パネル表示 */
            L30604.LoadStart();
            
            L3Common.post(L30604Model.Setting.Action.KaisoCancel,
            {
                kaisyaCd: L30604Model.KaisyaCd,
                TenpoCd: L30604Model.TenpoCd,
                vclId: L30604Model.vclId,
                orgAreaCd: L30604Model.orgParkAreaCd,
                dstAreaCd: L30604Model.dstParkAreaCd,
                syainCd: L30604Model.cdAnsSyain
            },
            function (aData, aTextStatus, aJqXHR) {
                // 成功時
                if (aData != "OK") {
                    // エラーアラートを表示する
                    L30604.errAlert(L30604Model.errMsg[0]);

                } else {
                    L30604.OnClickClose(true);
                }

                /* 処理中パネル非表示 */
                L30604.LoadComplete();

            },
            function (aJqXHR, aTextStatus, aErrorThrown) {

                // 通信エラー等時の処理
                L30604.errAlert(L30604Model.errMsg[0]);

                /* 処理中パネル非表示 */
                L30604.LoadComplete();
            });
        },
    }

})();

$(function () {

    /* 回送キャンセルボタン */
    $("#L30604-KaisoCancel").on("click", function () {
        L30604.OnClickKaisoCancel();
        return false;
    })

    /* ×ボタン */
    $("#common-details-close-img").on("click", function () {
        L30604.OnClickClose(false);
        return false;
    })

});