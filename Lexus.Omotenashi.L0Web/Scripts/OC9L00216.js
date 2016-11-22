/**
 * @fileOverview 呈茶実績登録(L00216).
 */

/**
 * グローバル変数.
 */
var L00216;
var L00216Biz;
var L00216Model;
var L00216Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面Model.
     */
    L00216Model = {

        /* 設定 */
        Setting: {

            /* 会社コード */
            kaisyaCd: '',

            /* 店舗コード */
            tenpoCd: '',

            /* 来店通知ID */
            rttCd: -1,

            /* チップＮｏ */
            rchipNo: -1,

            /* 店内エリアコード */
            tAreaCd: "",

            /* テーブルNo */
            tableNo: "",

            Action: {
                // 呈茶指示登録API
                SetSiji: "",

                // 呈茶実績登録API
                SetJisseki: "",

                // 呈茶マスタ画面
                TeicyaMaster: ""
            }
        }
    },

    /**
     * 画面内定数.
     */
    L00216Const = {

        // 呈茶指示取消
        KB_TSIJI_CANCEL: "0",

        // 呈茶不要区分
        KB_THUYO: {
            // 呈茶必要
            NONE: "1",

            // 呈茶不要
            DONE: "0"
        },

        // ドリンクID: 呈茶不要
        DRINK_NOT_NEED: "00"

    },

    /**
     * 画面処理.
     */
    L00216 = {

        POPUP: 'popupFrame',

        Load: function () {
            var query = L3Common.getUrlVars();
            /* パラメータ登録 */
            L00216Model.Setting.kaisyaCd = query.CD_KAISYA;
            L00216Model.Setting.tenpoCd = query.CD_TENPO;
            L00216Model.Setting.rttCd = query.CD_RTT;
            L00216Model.Setting.rchipNo = query.NO_RCHIP;

        },

        /**
         * 呈茶マスタ設定画面を呼び出す処理
         */
        onbtnTeicyaMaster: function () {

            var query = L3Common.getUrlVars();

            var url = L00216Model.Setting.Action.TeicyaMaster +
                '?cdKaisya=' + L00216Model.Setting.kaisyaCd +
                '&cdTenpo=' + L00216Model.Setting.tenpoCd;

            L3Common.openPopup({
                src: url,
                id: L00216.POPUP,
                posi: [10, 3.25],
                size: [700, 600],
                zidx: 1000
            });
        },

        /**
         * 呈茶実績登録処理
         */
        onbtnRegisterTeicyaJisseki: function (obj) {
            var tr = $(".L00216-Table tr");
            var setCnt = 1;
            var customerInfoArray = [];
            $(tr).each(function () {
                var id = this.id.replace("L00216-Tr-", "");
                var drinkId = $("#" + this.id).find('select option:selected').val();

                if (id != "" && drinkId != "") {
                    var huyoKbn = drinkId == "" || drinkId == L00216Const.DRINK_NOT_NEED ? L00216Const.KB_THUYO.NONE : L00216Const.KB_THUYO.DONE;

                    var drinkData = {
                        CstmrCd: id,
                        HuyoKbn: huyoKbn,
                        DrinkId: drinkId
                    };
                    customerInfoArray.push(drinkData);
                }

            })
            var para = {
                RttCd: L00216Model.Setting.rttCd,
                RchipNo: L00216Model.Setting.rchipNo,
                TAreaCd: L00216Model.Setting.tAreaCd,
                TableNo: L00216Model.Setting.tableNo,
                CustomerInfoArray: customerInfoArray
            }

            L00216Biz._registerTeicyaJisseki(para);
        },

        /**
         * 呈茶指示取消処理
         */
        onbtnCancelTeicyaSiji: function (obj) {
            var para = [];
            var query = L3Common.getUrlVars();
            var obj = {
                rttCd: L00216Model.Setting.rttCd,
                chipNo: L00216Model.Setting.rchipNo,
                instructKbn: L00216Const.KB_TSIJI_CANCEL,
            }
            para.push(obj);

            L00216Biz._cancelTeicyaSiji(para);
        },

        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (bool) {
            L3Common.closePopup(L00216.POPUP);
            return bool;
        },

        /**
         * 親ウインドウへクローズを呼び出す処理
         * @param {bool} updated - 更新フラグ
         */
        onbtnClose: function () {
            L00216Biz._requestClosePopup(false);
            return false;
        },

        /* エラーメッセージを表示 */
        _TSijiDbErrorAlert: function (errCode) {
            var ErrMsg = "呈茶指示取消に失敗しました"; // エラーメッセージがちゃんと定義されたら直す
            L3Common.doErrAlert(L3Const.MESSAGE.ERR, ErrMsg, errCode);
        },

        /* エラーメッセージを表示 */
        _TJisekiDbErrorAlert: function (errCode) {
            var ErrMsg = "呈茶実績登録に失敗しました"; // エラーメッセージがちゃんと定義されたら直す
            L3Common.doErrAlert(L3Const.MESSAGE.ERR, ErrMsg, errCode);
        }
    },

    L00216Biz = {
        /* 呈茶実績登録 */
        _registerTeicyaJisseki: function (para) {
            var ps = L3Common.post(L00216Model.Setting.Action.SetJisseki,
                {
                    kaisyaCd: L00216Model.Setting.kaisyaCd,
                    tenpoCd: L00216Model.Setting.tenpoCd,
                    aData: JSON.stringify(para),

                });
            ps.done(function (response) {
                // 成功時
                if (response == L3Const.ERR_CODE.SUCCESS) {
                    // 画面を閉じる
                    setTimeout(function () { L00216Biz._requestClosePopup(true) }, 1);
                } else {
                    // エラーアラートを表示する
                    L00216._TJisekiDbErrorAlert(response);
                }
            });
        },

        /* 呈茶指示取消 */
        _cancelTeicyaSiji: function (para) {
            var ps = L3Common.post(L00216Model.Setting.Action.SetSiji,
                {
                    kaisyaCd: L00216Model.Setting.kaisyaCd,
                    tenpoCd: L00216Model.Setting.tenpoCd,
                    aData: JSON.stringify(para),

                });
            ps.done(function (response) {
                // 成功時
                if (response == L3Const.ERR_CODE.SUCCESS) {
                    // 画面を閉じる
                    console.log("呈茶指示成功　閉じる", response);
                    setTimeout(function () { L00216Biz._requestClosePopup(true) }, 1);
                } else {
                    // エラーアラートを表示する
                    L00216._TSijiDbErrorAlert(response);
                }
            });
        },

        /* ポップアップのクローズ依頼 */
        _requestClosePopup: function () {
            if (parent.L30302 == null) {
                parent.L30303.closePopup(true);
            } else {
                parent.L30302.closePopup(true);
            }
            return false;
        }
    }
})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* 呈茶マスタ設定のポップアップイベント */
    $("#L00216_btnTeicyMaster").on('click', function (e) {
        return L00216.onbtnTeicyaMaster(this);
    });

    /* 閉じるボタンイベント */
    $("#L3_btnPopUpClose").on('click', function (e) {
        return L00216.onbtnClose(this);
    });

    /* 呈茶指示取消ボタンイベント */
    $(".L00216-btnCancel").on('click', function (e) {
        return L00216.onbtnCancelTeicyaSiji(this);
    });

    /* 呈茶実績登録ボタンイベント */
    $(".L00216-btnRegist").on('click', function (e) {
        return L00216.onbtnRegisterTeicyaJisseki(this);
    });

    /* 横スクロールの左方向 */
    $(".L00216-TableNo-Arrow-Before").on('click', function (e) {
        var data = [];
        var base = [];
        $("[id^=L00216-TableNo-Data-]").each(function () {
            var id = this.id.replace("L00216-TableNo-Data-", "");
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
            $("#L00216-TableNo-Data-" + ("0" + minInline).slice(-2)).css('display', 'inline-block');
            $("#L00216-TableNo-Data-" + ("0" + maxInline).slice(-2)).css('display', 'none');
        }
    });

    /* 横スクロールの右方向 */
    $(".L00216-TableNo-Arrow-Next").on('click', function (e) {
        var data = [];
        var base = [];
        $("[id^=L00216-TableNo-Data-]").each(function () {
            var id = this.id.replace("L00216-TableNo-Data-", "");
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
            $("#L00216-TableNo-Data-" + ("0" + minInline).slice(-2)).css('display', 'none');
            $("#L00216-TableNo-Data-" + ("0" + maxInline).slice(-2)).css('display', 'inline-block');
        }
    });

    // テーブルNoの選択
    $("[id^=L00216-TableNo-Data-]").on('click', function () {
        var nonFocus = {
            "border": "none",
            "background": "rgba(127, 127, 127, 1)"
        };
        $("[id^=L00216-TableNo-Data-]").css(nonFocus);
        var focus = {
            "border": "double 1px #ff3c00",
            "background": "rgba(237,125,49,0.4)"
        };
        L00216Model.Setting.tableNo = $(this).attr('id').replace("L00216-TableNo-Data-", "");
        $(this).css(focus);
    });

});

