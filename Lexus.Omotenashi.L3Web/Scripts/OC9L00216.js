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

            /* 初期テーブルNo */
            initTableNo: "",

            /* 呈茶指示フラグ */
            tsijiKb: "",

            Action: {
                // 呈茶指示登録API
                SetSiji: "",

                // 呈茶実績登録API
                SetJisseki: "",

                // 呈茶マスタ画面
                TeicyaMaster: "",

                // 呈茶リスト取得
                GetTeicyaList: ""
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

        Load: function (CdTarea, CdTableNo, initTableNo, KbTsiji) {

            L00216Model.Setting.tAreaCd = CdTarea;
            L00216Model.Setting.tableNo = CdTableNo;
            L00216Model.Setting.initTableNo = initTableNo;
            L00216Model.Setting.tsijiKb = KbTsiji;


            var query = L3Common.getUrlVars();
            /* パラメータ登録 */
            L00216Model.Setting.kaisyaCd = query.cdKaisya;
            L00216Model.Setting.tenpoCd = query.cdTenpo;
            L00216Model.Setting.rttCd = query.cdRtt;
            L00216Model.Setting.rchipNo = query.chipNo;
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
         * 呈茶マスタ設定画面を呼び出す処理
         */
        //onbtnTeicyaMaster: function () {

        //    var url = OC9L00216.controllerPath + '/M' +
        //        '?cdKaisya=' + L00216Model.Setting.kaisyaCd +
        //        '&cdTenpo=' + L00216Model.Setting.tenpoCd;

        //    L3Common.openPopup({
        //        src: url,
        //        id: L00216.POPUP,
        //        posi: [10, 3.25],
        //        size: [700, 600],
        //        zidx: 1000
        //    });
        //},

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
            // 呈茶リスト更新
            if (bool === true) {
                // 現在の飲み物リスト(ドリンクID)を保存
                var drinkDataList = [];
                var tr = $(".L00216-Table tr");
                var i = 0;
                $(tr).each(function () {
                    if (i > 0) {
                        var userId = this.id.replace("L00216-Tr-", "");
                        var drinkId = $("#" + this.id).find('select option:selected').val();
                        var drinkData = {
                            UserId: userId,
                            DrinkId: drinkId
                        };
                        drinkDataList[i] = drinkData;
                    }
                    i += 1;
                })

                // 最新の飲物リスト一覧を取得
                var gm = L3Common.get(OC9L00216.controllerPath + '/GetTeicyaList?CdKaisya=' + L00216Model.Setting.kaisyaCd + '&CdTenpo=' + L00216Model.Setting.tenpoCd,
                    function (data) {

                        if (data != "" || data.Result == 0) {
                            // 古いデータを削除
                            $('select').children().remove();

                            // 新しい飲物リストに入れ替える
                            var select = $('select');
                            var initOption = $('<option>').val("").text("");
                            select.append(initOption);
                            data.DrinkData.forEach(function (d) {
                                var option = $('<option>').val(d.cdDrink).text(d.drinkName);
                                select.append(option);
                            });
                            // selected 付与
                            drinkDataList.forEach(function (drinkData) {
                                $('#L00216-Select-' + drinkData.UserId).val(drinkData.DrinkId);
                            });
                            L00216.isbtnTeicyaJisseki();
                        }
                    });
            }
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
            var ps = L3Common.post(OC9L00216.controllerPath + '/SetJisseki',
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
            var ps = L3Common.post(OC9L00216.controllerPath + '/SetSiji',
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

    ///* 呈茶マスタ設定のポップアップイベント */
    //$("#L00216_btnTeicyMaster").on('click', function (e) {
    //    return L00216.onbtnTeicyaMaster(this);
    //});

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

