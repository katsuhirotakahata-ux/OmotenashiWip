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

OC9L00216 = function () {
}

/**
 * 呈茶実績画面のコントロールパスを設定する
 */
OC9L00216.setControllerPath = function (path) {
    OC9L00216.controllerPath = path;
}

/**
 * 呈茶実績画面のコントロールパス
 */
OC9L00216.controllerPath = '~/OC9L00206';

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

            kaisyaCd: '',           /* 会社コード */
            tenpoCd: '',            /* 店舗コード */
            rttCd: -1,              /* 来店通知ID */
            rchipNo: -1,            /* チップＮｏ */
            tAreaCd: "",            /* 店内エリアコード */
            tableNo: "",            /* テーブルNo */
            initTableNo: "",        /* 初期テーブルNo */
            tsijiKb: "",            /* 呈茶指示フラグ */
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

        Load: function (CdTarea, CdTableNo, initTableNo, KbTsiji) {

            /* パラメータ登録 */
            var query = getUrlVars();
            L00216Model.Setting.kaisyaCd = query.cdKaisya;
            L00216Model.Setting.tenpoCd = query.cdTenpo;
            L00216Model.Setting.rttCd = query.cdRtt;
            L00216Model.Setting.rchipNo = query.chipNo;

            L00216Model.Setting.tAreaCd = CdTarea;
            L00216Model.Setting.tableNo = CdTableNo;
            L00216Model.Setting.initTableNo = initTableNo;
            L00216Model.Setting.tsijiKb = KbTsiji;
        },

        /**
         * 呈茶実績登録ボタンの有効無効を切り替える処理
         */
        isbtnTeicyaJisseki: function () {
            // テーブルNo変更時に活性と非活性を制御
            if (L00216Model.Setting.tableNo !== L00216Model.Setting.initTableNo) {
                $(".L00216-btnRegist").prop('disabled', false).removeClass('L3-btn-Disable').addClass('L3-btnShadow');
                return false;
            } else {
                $(".L00216-btnRegist").prop('disabled', true).removeClass('L3-btnShadow').addClass('L3-btn-Disable');
            }

            // 画面読み込み時、飲み物が全て未選択の場合のみ登録ボタンは非活性
            var tr = $(".L00216-Table-Row");
            $(tr).each(function () {
                var id = this.id.replace("L00216-Tr-", "");
                var drinkId = $("#" + this.id).find('select option:selected').val();
                if (drinkId != "") {
                    $(".L00216-btnRegist").prop('disabled', false).removeClass('L3-btn-Disable').addClass('L3-btnShadow');
                    return false;
                } else {
                    $(".L00216-btnRegist").prop('disabled', true).removeClass('L3-btnShadow').addClass('L3-btn-Disable');
                }
            });
        },

        /**
         * 呈茶指示取消ボタンの有効無効を判定する処理
         */
        isbtnTeicyaSiji: function () {
            if (L00216Model.Setting.tsijiKb === L00216Const.KB_TSIJI_CANCEL) {
                $(".L00216-btnCancel").prop('disabled', true).removeClass('L3-btnShadow').addClass('L3-btn-Disable');
            }
        },
        
        /**
         * 呈茶実績登録処理
         */
        onbtnRegisterTeicyaJisseki: function (obj) {
            var tr = $(".L00216-Table-Row");
            var customerInfoArray = [];
            $(tr).each(function () {
                var id = this.id.replace("L00216-Tr-", "");
                var drinkId = $("#" + this.id).find('select option:selected').val();

                if (id != "" && drinkId != "" && drinkId != undefined) {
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
            var obj = {
                rttCd: L00216Model.Setting.rttCd,
                chipNo: L00216Model.Setting.rchipNo,
                instructKbn: L00216Const.KB_TSIJI_CANCEL,
            }

            L00216Biz._cancelTeicyaSiji(obj);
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
            alert("呈茶指示取消に失敗しました");
        },

        /* エラーメッセージを表示 */
        _TJisekiDbErrorAlert: function (errCode) {
            alert("呈茶実績登録に失敗しました");
        }
    },

    L00216Biz = {
        /* 呈茶実績登録 */
        _registerTeicyaJisseki: function (para) {

            var send = {
                kaisyaCd: L00216Model.Setting.kaisyaCd,
                tenpoCd: L00216Model.Setting.tenpoCd,
                aData: para
            }

            var result = $.ajax({
                type: 'POST',
                url: OC9L00216.controllerPath + '/SetJisseki',
                contentType: 'application/json',
                data: JSON.stringify(send),
                success: function (msg) {
                    if (msg == 'OK') {
                        // 画面を閉じる
                        setTimeout(function () { L00216Biz._requestClosePopup(true) }, 1);
                    } else {
                        L00216._TSijiDbErrorAlert("呈茶実績登録に失敗しました" + msg);
                    }
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    L00216._TSijiDbErrorAlert("呈茶実績登録に失敗しました" + msg);
                }
            });

        },

        /* 呈茶指示取消 */
        _cancelTeicyaSiji: function (para) {

            var send = {
                kaisyaCd: L00216Model.Setting.kaisyaCd,
                tenpoCd: L00216Model.Setting.tenpoCd,
                aData: para
            }

            var result = $.ajax({
                type: 'POST',
                url: OC9L00216.controllerPath + '/SetSiji',
                contentType: 'application/json',
                data: JSON.stringify(send),
                success: function (msg) {
                    if (msg == 'OK') {
                        // 画面を閉じる
                        console.log("呈茶指示成功　閉じる", msg);
                        setTimeout(function () { L00216Biz._requestClosePopup(true) }, 1);
                    } else {
                        L00216._TSijiDbErrorAlert("呈茶指示取消に失敗しました" + msg);
                    }
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    console.error(XMLHttpRequest);
                    L00216._TSijiDbErrorAlert("呈茶指示取消に失敗しました" + XMLHttpRequest);
                }
            });
        },

        /* ポップアップのクローズ依頼 */
        _requestClosePopup: function (bool) {

            /* 本画面を閉じる */
            parent.closePopUpTeicyaJisseki(bool);
            return false;
        }
    }
})();

/**
 * 画面イベント処理.
 */
$(function () {

    // 画面読み込み時呈茶実績登録ボタンの有効判定
    L00216.isbtnTeicyaJisseki();

    // 画面読み込み時呈茶指示取消ボタンの有効判定
    L00216.isbtnTeicyaSiji();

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
            $("#L00216-TableNo-Data-" + minInline).css('display', 'inline-block');
            $("#L00216-TableNo-Data-" + maxInline).css('display', 'none');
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
            $("#L00216-TableNo-Data-" + minInline).css('display', 'none');
            $("#L00216-TableNo-Data-" + maxInline).css('display', 'inline-block');
        }
    });

    // テーブルNoの選択
    $("[id^=L00216-TableNo-Data-]").on('click', function () {
        var nonFocus = {
            "border": "none",
            "background": "rgba(127, 127, 127, 1)",
            "font-size": "30px"
        };
        $("[id^=L00216-TableNo-Data-]").css(nonFocus);
        var focus = {
            "border": "double 1px #ff3c00",
            "background": "rgba(237,125,49,0.4)",
            "font-size": "30px"
        };
        L00216Model.Setting.tableNo = $(this).attr('id').replace("L00216-TableNo-Data-", "");
        $(this).css(focus);
        L00216.isbtnTeicyaJisseki();
    });

    // selectタグ変更時、実績登録ボタンの有効無効処理
    $('select').change(function () {
        L00216.isbtnTeicyaJisseki();
    });
});



/// <summary>
/// QueryStringを取得する
/// </summary>
function getUrlVars() {
    var vars = [], max = 0, hash = "", array = "";
    var url = window.location.search;

    hash = url.slice(1).split('&');
    max = hash.length;
    for (var i = 0; i < max; i++) {
        array = hash[i].split('=');   //keyと値に分割。
        //vars.push(array[0]);        //末尾にクエリ文字列のkeyを挿入。
        vars[array[0]] = array[1];    //先ほど確保したkeyに、値を代入。
    }
    return vars;
}

