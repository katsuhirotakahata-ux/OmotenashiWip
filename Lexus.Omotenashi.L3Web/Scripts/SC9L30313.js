//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岡田
// 作成日：2016/09/26
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/09/29       NTPS 岡田        新規作成
//

/**
 * @fileOverview 呈茶マスタ設定(L30313).
 */

/**
 * グローバル変数.
 */
var L30313;
var L30313Biz;
var L30313Model;
var L30313Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面Model.
     */
    L30313Model = {
        /**
         * 設定
        */
        Setting: {
            /**
             * アプリケーションのベースURL
             * @type {string}
             */
            BaseUrl: '',
            /**
             * Action URL
             */
            Action: {
                RegistMasterTable: "",

            },

        },

        /* エラーメッセージ */
        ErrMessage: [],

        /* マスタ登録時のパラメータobjの作成 */
        _createRegistPara: function (aDrinkCode, aDrinkName, aDrinkNameAW, aDispNo, aDispChecked) {
            var obj = {
                drinkCode: aDrinkCode,
                drinkName: aDrinkName,
                drinkNameAW: aDrinkNameAW,
                dispNo: aDispNo,
                dispEnable: L30313Biz._IsChecked(aDispChecked),
            }
            return obj;
        },
    },

    /**
     * 画面内定数.
     */
    L30313Const = {

        /* 入力エラーコード */
        INPUT_ERR : {
            SUCCESS: 0,                    // エラー無し
            ADD_MAX: 1,                    // 100件を超えては登録できない
            INPUT: 2,                      // 入力エラー
            LOGIC: 3,                      // ロジックエラー
            DUPLICATE_NAME: 4,             // ドリンク名称重複エラー
        },

        DRINK_ERR: {
            SUCCESS: 0,                     // エラー無し
            PC_OVER_LENGTH: 11,             // PC用ドリンク名称文字数超過
            PC_INVALID_CHAR: 12,            // PC用ドリンク名称不正文字
            WATCH_OVER_LENGTH: 21,          // WATCH用ドリンク名称文字数超過
            WATCH_INVALID_CHAR: 22,         // WATCH用ドリンク名称不正文字
        }
    },

    /**
     * 画面処理.
     */
    L30313 = {

        NewRecodeCnt: 0,               // 新規追加レコード番号

        
        /* 追加ボタン */
        onbtnRowAdd: function (obj) {
            var a = L30313Model.ErrMessage;
            // ドリンクIDを割り振る
            var drId = L30313Biz._createDRId();
            var drName = $("#L30313_txtNewDrinkName").val();
            var drNameAW = $("#L30313_txtNewDrinkNameAW").val();
            var dispNo = L30313._getMaxDispNo();

            // 追加チェック
            var errCode = L30313._IsAddRow(drId, drName, drNameAW, dispNo);
            if (errCode != L30313Const.INPUT_ERR.SUCCESS) {
                L30313._errorAlert(errCode);
                return false;
            }

            //入力文字列チェック
            var q = L3Common.post(L30313Model.Setting.Action.CheckInputDrink,
                {
                    pcData: drName,
                    watchData: drNameAW
                });

            q.done(function (res) {
                switch (res) {

                    //OK
                    case L30313Const.DRINK_ERR.SUCCESS:
                        // テーブルに行を追加する
                        L30313._createRow(drId, dispNo, drName, drNameAW);

                        // 入力値をクリアする
                        $("#L30313_txtNewDrinkName").val("");
                        $("#L30313_txtNewDrinkNameAW").val("");
                        break;

                    //アラート (PC用ドリンク名文字数NG)
                    case L30313Const.DRINK_ERR.PC_OVER_LENGTH:
                        
                        L3Common.doErrAlert(L3Const.MESSAGE.ERR, "飲物の文字数が超過しています。", L3Const.ERR_CODE.SEQUENCE);
                        break;

                    //アラート (PC用ドリンク名不正文字列)
                    case L30313Const.DRINK_ERR.PC_INVALID_CHAR:
                        L3Common.doErrAlert(L3Const.MESSAGE.ERR, "飲物に不正文字が使用されています。", L3Const.ERR_CODE.SEQUENCE);
                        break;

                    //アラート (Watch用ドリンク名文字数NG)
                    case L30313Const.DRINK_ERR.WATCH_OVER_LENGTH:
                        L3Common.doErrAlert(L3Const.MESSAGE.ERR, "短縮名の文字数が超過しています。", L3Const.ERR_CODE.SEQUENCE);
                        break;

                    //アラート (Watch用ドリンク名不正文字列)
                    case L30313Const.DRINK_ERR.WATCH_INVALID_CHAR:
                        L3Common.doErrAlert(L3Const.MESSAGE.ERR, "短縮名に不正文字が使用されています。", L3Const.ERR_CODE.SEQUENCE);
                        break;
                }
            });

            return false;
        },

        /* 登録ボタン */
        onbtnRegist: function (obj) {
            var para = [];

            // 呈茶不要を追加
            var TopObj = L30313Model._createRegistPara("00", "呈茶不要", "呈茶不要", 0, "on");

            // パラメータとして追加する
            para.push(TopObj)

            // その他ドリンクを追加
            var tr = $("[id*=L30313_tr_]");
            var setCnt = 1;
            $(tr).each(function () {

                var id = this.id.replace("L30313_tr_", "");
                var Obj = "";
                if ($("#L30313_chkRowDel_" + id).prop("checked")) {
                } else {
                    Obj = L30313Model._createRegistPara(id,
                                                    $("#L30313_trDrName_" + id)[0].innerText.trim(),
                                                    $("#L30313_trDrNameAW_" + id)[0].innerText.trim(),
                                                   setCnt,
                                                    $("#L30313_chkID_" + id + ":checked").val());

                    // パラメータとして追加する
                    para.push(Obj)
                    setCnt++;
                }
            })
            // DB登録
            L30313Biz._setMasterTeble(para);

            return false;
        },

        /* 閉じるボタン */
        onbtnClose: function () {

            /* 処理中パネル表示 */
            $("#divLoadingIcon").show();

            // 親画面にクローズの依頼
            $(location).attr("href", document.URL);
        },
        
        /* 上へボタン */
        onbtnSortUp: function (obj) {

            // クリック行と上の行を入替
            var tr = obj.parentNode.parentNode;
            if (tr.previousElementSibling != null) {
                $(tr).insertBefore(tr.previousElementSibling);
            }

            // 表示順番を更新する
            L30313._setDispNo();

            return false;
        },
        
        /* 下へボタン */
        onbtnSortDown: function (obj) {

            // クリック行と下の行を入替
            var tr = obj.parentNode.parentNode;
            if (tr.nextElementSibling != null) {
                $(tr).insertAfter(tr.nextElementSibling);
            }

            // 表示順番を更新する
            L30313._setDispNo();

            return false;
        },
        
        /* 表示順番を取得する */
        _getMaxDispNo: function () {
            var obj = $("[id*=L30313_trdispNo_]");
            
            var dispMaxNo = 0;
            $(obj).each(function (){
                var dispNo = parseInt(this.innerText);
                if (dispMaxNo < dispNo) {
                    dispMaxNo = dispNo;
                }
            })
            return (dispMaxNo + 1);
        },
        
        /* 表示順番を振り直す */
        _setDispNo: function () {
            var dispNo = 1;
            var obj = $("[id*=L30313_trdispNo_]");
            $(obj).each(function (){
                this.innerText = dispNo;
                dispNo++;
            })
        },

        /* 新規追加できるか確認する */
        _IsAddRow: function (drId, drName, drNameAW, dispNo) {
            var err = L30313Const.INPUT_ERR.SUCCESS;

            // 必須項目エラー
            if (drName.trim() == "" || drNameAW.trim() == "") {
                err = L30313Const.INPUT_ERR.INPUT;
                return err;
            }

            // 登録限界チェックエラー
            var cnt = 0;
            var obj = $("[id*=L30313_trdispNo_]");
            $(obj).each(function () {
                cnt++;
                if (cnt >= 99) {
                    err = L30313Const.INPUT_ERR.ADD_MAX;
                }
            })

            // 名前重複チェックエラー
            var obj = $("[id*=L30313_trDrName_]");
            $(obj).each(function () {
                if (jQuery.trim(this.innerText) == jQuery.trim(drName)) {
                    err = L30313Const.INPUT_ERR.DUPLICATE_NAME;
                }
            })

            return err;
        },
        
        /* テーブルに行を追加する */
        _createRow: function ( DRid , DispOrder, DrinkName, DrinkNameAW) {
            var addhtml = [];

            // id設定
            var trID = "L30313_tr_" + DRid;
            var dispID = "L30313_trdispNo_" + DRid;
            var Name = "L30313_trDrName_" + DRid;
            var NameAW = "L30313_trDrNameAW_" + DRid;
            var chkID = "L30313_chkID_" + DRid;
            var upID = "L30313_btnSortUp_" + DRid;
            var downID = "L30313_btnSortDown_" + DRid;
            var delID = "L30313_chkRowDel_" + DRid;
                        
            addhtml.push(' <div id="' + trID + '" class="L30313-Add-Drink-tr2">');
            addhtml.push('     <div class="L30313-Add-Drink-td1">');
            addhtml.push('         <div class="L30313-Add-Drink-td1-btn" id="' + dispID + '">');
            addhtml.push('             ' + DispOrder + '');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L30313-Add-Drink-td2">');
            addhtml.push('         <div>');
            addhtml.push('             <input class="L30313-Add-Drink-td2-bar" type="image" src="Image/verticalline1.png" />');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L30313-Add-Drink-td3">');
            addhtml.push('         <div id="' + Name + '" style="font-size: 20pt; color: white;">');
            addhtml.push('             ' + L3Common.escapeHTML(DrinkName) + '');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L30313-Add-Drink-td2">');
            addhtml.push('         <div>');
            addhtml.push('             <input class="L30313-Add-Drink-td2-bar" type="image" src="Image/verticalline1.png" />');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L30313-Add-Drink-td4">');
            addhtml.push('         <div id="' + NameAW + '" style="font-size: 20pt; color: white;">');
            addhtml.push('             ' + L3Common.escapeHTML(DrinkNameAW) + '');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L30313-Add-Drink-td5">');
            addhtml.push('         <input id="' + chkID + '" class="L3-chk L3-chk-light" type="checkbox" checked="checked">');
            addhtml.push('         <label class="L3-chk-btn" for="' + chkID + '"></label>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L30313-Add-Drink-td6">');
            addhtml.push('         <input id="' + upID + '" class="L3-btn L30313-btn" type="button" value="↑" />');
            addhtml.push('         <input id="' + downID + '" class="L3-btn L30313-btn" type="button" value="↓" />');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L30313-Add-Drink-td7">');
            addhtml.push('         <input id="' + delID + '" class="L3-chk-btn L30313-btn" type="checkbox" />');
            addhtml.push('     </div>');
            addhtml.push(' </div>');

            // テーブルに追加する
            $("#L30313_masterTable").append(addhtml.join(''));

            // 各ボタンのイベントを追加する
            $("#" + upID).on("click", L30313_eventSortUp);
            $("#" + downID).on("click", L30313_eventSortDown);
            $("#" + delID).prop("checked", false);
        },
        
        /* エラーメッセージを表示 */
        _errorAlert: function (errCode) {
            var ErrMsg = "";
            switch (errCode) {
                case L30313Const.INPUT_ERR.ADD_MAX:
                    ErrMsg = L30313Model.ErrMessage[1];
                    break;
                case L30313Const.INPUT_ERR.DUPLICATE_NAME:
                    ErrMsg = L30313Model.ErrMessage[2];
                    break;
                case L30313Const.INPUT_ERR.INPUT:
                    ErrMsg = L30313Model.ErrMessage[3];
                    break;
            }

            /* エラーメッセージ表示 */
            if (ErrMsg != "") {
                L3Common.doErrAlert(L3Const.MESSAGE.ERR, ErrMsg, errCode);
            }
        },

        /* エラーメッセージを表示 */
        _DbErrorAlert: function (errCode) {
            var ErrMsg = L30313Model.ErrMessage[0];
            L3Common.doErrAlert(L3Const.MESSAGE.ERR, ErrMsg, errCode);
        },
    },

    /**
     * ビジネスロジック.
     */
    L30313Biz = {
        

        /* チェックボックスのOn/Off */
        _IsChecked: function (checked) {
            if (checked == "on") {
                return L3Const.ON;
            } else {
                return L3Const.OFF;
            }
        },

        /* 新規のドリンクIdを割り振る */
        _createDRId: function () {
            L30313.NewRecodeCnt++;
            var str = "NR" + L3Common.formatNumber(L30313.NewRecodeCnt , 2);
            return str;
        },

        /* マスタ登録 */
        _setMasterTeble: function (para) {

            var lPara = "";

            /* 処理中パネル表示 */
            $("#divLoadingIcon").show();

            // クエリストリングから取得
            var Query = L3Common.getUrlVars();

            L3Common.post(L30313Model.Setting.Action.RegistMasterTable,
            {
                aData: JSON.stringify(para),
            },
            function (aData, aTextStatus, aJqXHR) {
                // 成功時
                if (aData != L3Const.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    L30313._DbErrorAlert(aData);
                } else {
                    L30313.onbtnClose();
                }

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();

            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
                // 通信エラー等時の処理
                L30313._DbErrorAlert(L3Const.ERR_CODE.SEQUENCE);

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();
            });
        },
    }

})();

/**
 * 画面イベント処理.
 */
$(function () {
    $(".L30313_tr7 :checked").prop("checked", false);
    /* 追加ボタン */
    $("#L30313_btnRowAdd").on('click', function (e) {
        return L30313.onbtnRowAdd(this);
    });

    /* 登録ボタン */
    $("#L30313_btnRegist").on('click', function (e) {
        return L30313.onbtnRegist(this);
    });

    /* 閉じるボタン */
    $("#L30313_btnClose").on('click', function (e) {
        return L30313.onbtnClose();
    });

    /* ヘッダー部の×ボタン */
    $("#L3_btnPopUpClose").on('click', function (e) {
        return L30313.onbtnClose();
    });
    /* 上へボタン */
    $("[id*=L30313_btnSortUp_]").on('click', L30313_eventSortUp);
    /* 下へボタン */
    $("[id*=L30313_btnSortDown_]").on('click', L30313_eventSortDown);
});

/* 上へボタン */
function L30313_eventSortUp(e) {
    L30313.onbtnSortUp(this);
};
/* 下へボタン */
function L30313_eventSortDown(e) {
    L30313.onbtnSortDown(this);
};

