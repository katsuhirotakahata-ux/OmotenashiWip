/**
 * @fileOverview 呈茶実績登録(L00216).
 */

/**
 * グローバル変数.
 */
var L00216;
var L00216Biz;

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
OC9L00216.controllerPath = '~/OC9L00216';

/**
 * 内部パラメータ
 */ 
OC9L00216.kaisyaCd = '';　　        　　/* 会社コード           */
OC9L00216.tenpoCd = '';   　　　        /* 店舗コード           */
OC9L00216.rttCd = -1;　　　         　  /* 来店通知ID           */
OC9L00216.rchipNo = '';　　　         　/* チップNo             */
OC9L00216.tAreaCd = '';　　　         　/* 店内エリアコード     */
OC9L00216.tableNo = '';　　　         　/* テーブルNo           */
OC9L00216.dispTableIdx = 0; 　　        /* テーブル示位置       */
OC9L00216.tsijiKb = '';　　　         　/* 呈茶指示区分         */

/**
 * 定数
 */
OC9L00216.KB_TSIJI_CANCEL = "0";　　　　/* 呈茶キャンセル       */
OC9L00216.DRINK_NOT_NEED = "00";　　　　/* 呈茶不要のドリンクID */
OC9L00216.KB_THUYO_NONE = "1";          /* 呈茶必要             */
OC9L00216.KB_THUYO_DONE = "0";          /* 呈茶不要             */

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面処理.
     */
    L00216 = {

        Load: function (CdTarea, CdTableNo, initTableNo, KbTsiji) {

            /* パラメータ登録 */
            var query = getUrlVars();
            OC9L00216.kaisyaCd = query.cdKaisya;
            OC9L00216.tenpoCd = query.cdTenpo;
            OC9L00216.rttCd = query.cdRtt;
            OC9L00216.rchipNo = query.chipNo;

            OC9L00216.tAreaCd = CdTarea;
            OC9L00216.tableNo = CdTableNo;
            OC9L00216.initTableNo = initTableNo;
            OC9L00216.tsijiKb = KbTsiji;
        },

        /**
         * 呈茶実績登録ボタンの有効無効を切り替える処理
         */
        isbtnTeicyaJisseki: function () {
            // テーブルNo変更時に活性と非活性を制御
            if (OC9L00216.tableNo !== OC9L00216.initTableNo) {
                $(".OC9L00216-btnRegist").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');
                return false;
            } else {
                $(".OC9L00216-btnRegist").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
            }

            // 画面読み込み時、飲み物が全て未選択の場合のみ登録ボタンは非活性
            var tr = $(".OC9L00216-Table-Row");
            $(tr).each(function () {
                var id = this.id.replace("OC9L00216-Tr-", "");
                var drinkId = $("#" + this.id).find('select option:selected').val();
                if (drinkId != "") {
                    $(".OC9L00216-btnRegist").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');
                    return false;
                } else {
                    $(".OC9L00216-btnRegist").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
                }
            });
        },

        /**
         * 呈茶指示取消ボタンの有効無効を判定する処理
         */
        isbtnTeicyaSiji: function () {
            if (OC9L00216.tsijiKb === OC9L00216.KB_TSIJI_CANCEL) {
                $(".OC9L00216-btnCancel").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
            }
        },
        
        /**
         * 呈茶実績登録処理
         */
        onbtnRegisterTeicyaJisseki: function (obj) {
            var tr = $(".OC9L00216-Table-Row");
            var customerInfoArray = [];
            $(tr).each(function () {
                var id = this.id.replace("OC9L00216-Tr-", "");
                var drinkId = $("#" + this.id).find('select option:selected').val();

                if (id != "" && drinkId != "" && drinkId != undefined) {
                    var huyoKbn = (drinkId == "" || drinkId == OC9L00216.DRINK_NOT_NEED ? OC9L00216.KB_THUYO_NONE : OC9L00216.KB_THUYO_DONE);

                    var drinkData = {
                        CstmrCd: id,
                        HuyoKbn: huyoKbn,
                        DrinkId: drinkId
                    };
                    customerInfoArray.push(drinkData);
                }

            })
            var para = {
                RttCd: OC9L00216.rttCd,
                RchipNo: OC9L00216.rchipNo,
                TAreaCd: OC9L00216.tAreaCd,
                TableNo: OC9L00216.tableNo,
                CustomerInfoArray: customerInfoArray
            }

            L00216Biz._registerTeicyaJisseki(para);
        },

        /**
         * 呈茶指示取消処理
         */
        onbtnCancelTeicyaSiji: function (obj) {
            var obj = {
                rttCd: OC9L00216.rttCd,
                chipNo: OC9L00216.rchipNo,
                instructKbn: OC9L00216.KB_TSIJI_CANCEL,
            }

            L00216Biz._cancelTeicyaSiji(obj);
        },

        /**
         * 左へボタン
         */
        onBtnArrowBefore: function () {
            var row = $("[id^=OC9L00216-TableNo-Data-]");

            // 非表示エリアがない時は表示しない
            if ((row.length < 6) || (OC9L00216.dispTableIdx == 0)) {
                return;
            }

            // Indexを移動
            OC9L00216.dispTableIdx--;

            // テーブルエリア表示
            L00216._SetTableNo();

            return false;
        },

        /**
         * 右へボタン
         */
        onBtnArrowAfter: function () {
            var row = $("[id^=OC9L00216-TableNo-Data-]");

            // 非表示エリアがない時は表示しない
            if ((row.length < 6) || ((OC9L00216.dispTableIdx + 6) == row.length)) {
                return;
            }

            // Indexを移動
            OC9L00216.dispTableIdx++;

            // テーブルエリア表示
            L00216._SetTableNo();

            return false;
        },
        
        /**
         * テーブルNoクリック
         */
        onBtnTableNo: function (obj) {

            var nonFocus = {
                "border": "none",
                "background": "rgba(127, 127, 127, 1)",
                "font-size": "22px"
            };
            $("[id^=OC9L00216-TableNo-Data-]").css(nonFocus);
            var focus = {
                "border": "double 1px #ff3c00",
                "background": "rgba(237,125,49,0.4)",
                "font-size": "22px"
            };
            OC9L00216.tableNo = $(obj).attr('value');

            $(obj).css(focus);
            L00216.isbtnTeicyaJisseki();
            return false;
        },

        /**
         * テーブル表示切替
         */
        _SetTableNo: function () {
            $("[id^=OC9L00216-TableNo-Data-]").each(function () {
                var id = parseInt($(this).attr('id').replace("OC9L00216-TableNo-Data-", ""));
                if ((OC9L00216.dispTableIdx <= id) && (id < (OC9L00216.dispTableIdx + 6))) {
                    $(this).css('display', "");
                }
                else {
                    $(this).css('display', "none");
                }
            });
        },

        /**
         * 親ウインドウへクローズを呼び出す処理
         * @param {bool} updated - 更新フラグ
         */
        onbtnClose: function () {
            L00216Biz._requestClosePopup(false);
            return false;
        },
    },

    L00216Biz = {
        /* 呈茶実績登録 */
        _registerTeicyaJisseki: function (para) {

            var send = {
                kaisyaCd: OC9L00216.kaisyaCd,
                tenpoCd: OC9L00216.tenpoCd,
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
                        alert("呈茶実績登録に失敗しました" + msg);
                    }
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    alert("呈茶実績登録に失敗しました" + msg);
                }
            });

        },

        /* 呈茶指示取消 */
        _cancelTeicyaSiji: function (para) {

            var send = {
                kaisyaCd: OC9L00216.kaisyaCd,
                tenpoCd: OC9L00216.tenpoCd,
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
                        alert("呈茶指示取消に失敗しました" + msg);
                    }
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    console.error(XMLHttpRequest);
                    alert("呈茶指示取消に失敗しました" + XMLHttpRequest);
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
    $("#OC9L00216-btnClose").on('click', function (e) {
        return L00216.onbtnClose(this);
    });

    /* 呈茶指示取消ボタンイベント */
    $(".OC9L00216-btnCancel").on('click', function (e) {
        return L00216.onbtnCancelTeicyaSiji(this);
    });

    /* 呈茶実績登録ボタンイベント */
    $(".OC9L00216-btnRegist").on('click', function (e) {
        return L00216.onbtnRegisterTeicyaJisseki(this);
    });

    /* 横スクロールの左方向 */
    $(".OC9L00216-TableNo-Arrow-Before").on('click', function (e) {
        return L00216.onBtnArrowBefore();
    });

    /* 横スクロールの右方向 */
    $(".OC9L00216-TableNo-Arrow-Next").on('click', function (e) {
        return L00216.onBtnArrowAfter();
    });

    // テーブルNoの選択
    $("[id*=OC9L00216-TableNo-Data-]").on('click', function () {
        return L00216.onBtnTableNo(this);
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

