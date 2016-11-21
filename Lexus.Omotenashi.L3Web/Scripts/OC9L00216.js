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
                SetJisseki: ""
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

        Load: function () {
            ///* 各パラメータ設定 */
            //var kaisyaCd = L00216Model.Setting.kaisyaCd;
            //var tenpoCd = L00216Model.Setting.tenpoCd;
            //var rttCd = L00216Model.Setting.rttCd;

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
                id: "L00216_Teicya_Jisseki",
                posi: [10, 3.25],
                size: [700, 600],
                zidx: 1000
            });
        },

        /**
         * 呈茶実績登録処理
         */
        onbtnRegisterTeicyaJisseki: function (obj) {


            var rttCd = 304001;//query.cdRtt;// TODO: 呼び出し元が実装ご変更


            var rchipNo = 1;//query.rchipNo;// TODO: 呼び出し元が実装ご変更

            var tAreaCd = L00216Model.Setting.tAreaCd;

            var tableNo = L00216Model.Setting.tableNo;
            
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
                RttCd: rttCd,
                RchipNo: rchipNo,
                TAreaCd: tAreaCd,
                TableNo: tableNo,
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
                rttCd: 22,//query.cdRtt, // TODO: 呼び出し元が実装ご変更
                chipNo: 22,//query.chipNo,// TODO: 呼び出し元が実装ご変更
                instructKbn: L00216Const.KB_TSIJI_CANCEL,
            }
            para.push(obj);

            L00216Biz._cancelTeicyaSiji(para);
            return false;
        },

        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup("L00216_Teicya_Jisseki");
            return;
        },

        /**
         * 親ウインドウへクローズを呼び出す処理
         * @param {bool} updated - 更新フラグ
         */
        onbtnClose: function () {
            // TODO: 親画面を参照する
            parent.L30303.closePopup(false);
            return false;
        },

        /* 呈茶実績登録画面を表示 */
        _setTeicyaJissekiInfo: function (aData) {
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
            var query = L3Common.getUrlVars();

            L3Common.post(L00216Model.Setting.Action.SetJisseki,
            {
                kaisyaCd: "L3", //query.cdKaisya,// TODO: 呼び出し元が実装ご変更
                tenpoCd: "304", //query.cdTenpo,// TODO: 呼び出し元が実装ご変更
                aData: JSON.stringify(para),

            },
            function (aData, aTextStatus, aJqXHR) {
                // 成功時
                if (aData == L3Const.ERR_CODE.SUCCESS) {
                    // 画面を閉じる
                    L30313.onbtnClose(true);
                } else {
                    // エラーアラートを表示する
                    L00216._TJisekiDbErrorAlert(aData)
                }
            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
            });
        },

        /* 呈茶指示取消 */
        _cancelTeicyaSiji: function (para) {
            var query = L3Common.getUrlVars();

            L3Common.post(L00216Model.Setting.Action.SetSiji,
            {
                kaisyaCd: "01",//query.cdKaisya,// TODO: 呼び出し元が実装ご変更
                tenpoCd: "001",//query.cdTenpo,// TODO: 呼び出し元が実装ご変更
                aData: JSON.stringify(para),
                
            },
            function (aData, aTextStatus, aJqXHR) {
                // 成功時
                if (aData == L3Const.ERR_CODE.SUCCESS) {
                    // 画面を閉じる
                    L30313.onbtnClose(true);
                } else {
                    // エラーアラートを表示する
                    L00216._TSijiDbErrorAlert(aData)
                }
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

