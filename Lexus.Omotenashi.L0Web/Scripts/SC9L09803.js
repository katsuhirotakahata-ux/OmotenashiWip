//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 北中
// 作成日：2016/09/26
// 更新履歴      更新日           担当者           内容
// 00.01.00      2018/02/01       NTPS 北中        新規作成
//

/**
 * @fileOverview スタッフ行動設定(L09803).
 */

/**
 * グローバル変数.
 */
var L09803;
var L09803Biz;
var L09803Model;
var L09803Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面Model.
     */
    L09803Model = {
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
                CheckInputAction: "",
            },
            /**
             * キャンセル時、登録完了時に遷移するURL
             */
            BackUrl: '/L0/SC9L09801',

        },

        /**
         * 汎用定数
         */
        ON: "1",
        OFF: "0",

        /**
         * アラート区分.
         */
        MESSAGE: {
            INFO: 0,                    // インフォ
            WARNING: 1,                 // 警告
            ERR: 2,                     // エラー
        },

        /* エラーメッセージ */
        ErrMessage: [],

        /* マスタ登録時のパラメータobjの作成 */
        _createRegistPara: function (aActionCode, aActionName, aColorCode, aDispNo, aDetail2Checked) {
            var obj = {
                actionCode: aActionCode,
                actionName: aActionName,
                colorCode: aColorCode,
                dispNo: aDispNo,
                detail2Enable: L09803Biz._IsChecked(aDetail2Checked),
            }
            return obj;
        },

        /* 色区分配列(色選択の表示順) */
        action_colors: [
            /* 黄色 */
            {
                "kbColor": "2",
                "colorName": "yellow",
                "colorClass": "L09803-Action-Color-yellow"
            },
            /* 青色 */
            {
                "kbColor": "1",
                "colorName": "blue",
                "colorClass": "L09803-Action-Color-blue"
            },
            /* 紫色 */
            {
                "kbColor": "4",
                "colorName": "purple",
                "colorClass": "L09803-Action-Color-purple"
            },
            /* 緑色 */
            {
                "kbColor": "3",
                "colorName": "green",
                "colorClass": "L09803-Action-Color-green"
            },
            /* 灰色 */
            {
                "kbColor": "0",
                "colorName": "gray",
                "colorClass": "L09803-Action-Color-gray"
            },
        ],

        /**
         * 削除済スタッフ行動区分配列.
         */
        DeletedActId: [],

        /**
         * エラーコード.
         */
        ERR_CODE: {

        SUCCESS: 0,                 // Errなし
        XML: -1,                    // XMLエラー
        ARG: 1000,                  // 必須エラー
        SETTING: 1001,              // 設定エラー
        TYPE: 2000,                 // 型エラー
        SIZE: 3000,                 // サイズエラー
        VALUE: 4000,                // 値エラー
        MODULE: 5000,           　  // モジュール固定エラー
        NOT_EXISTS: 1100,           // マスターなし

        DB_UPDATE: 9000,            // 更新エラー(共通)

        DB_DUPLICATE: 9100,         // 重複エラー(共通)

        SEQUENCE: 9300,             // シーケンスエラー
        },
    },

    /**
     * 画面内定数.
     */
    L09803Const = {

        /* 入力エラーコード */
        INPUT_ERR: {
            SUCCESS: 0,                    // エラー無し
            ADD_MAX: 1,                    // 100件を超えては登録できない
            INPUT: 2,                      // 入力エラー
            LOGIC: 3,                      // ロジックエラー
            DUPLICATE_NAME: 4,             // ドリンク名称重複エラー
        },

        ACTION_ERR: {
            SUCCESS: 0,                     // エラー無し
            OVER_LENGTH: 11,                // スタッフ行動名称文字数超過
            INVALID_CHAR: 12,               // スタッフ行動名称不正文字
        }
    },

    /**
     * 画面処理.
     */
    L09803 = {

        NewRecodeCnt: 0,               // 新規追加レコード番号

        /* 色選択ボタン */
        onbtnColor: function (obj) {
            // 色区分をキャッシュ
            var kbColor = $(obj).attr("data-kbcolor");
            // 色区分配列をキャッシュ
            var colorAry = L09803Model.action_colors;
            // 現在色の配列添え字
            var index = 0;
            for (var i = 0; i < colorAry.length; i++) {
                if (kbColor === colorAry[i].kbColor) {
                    index = i;
                    break;
                }
            }

            // 現在色区分のオブジェクトを取得
            var currentColorObj = colorAry[index];


            // 添え字に1を足し、次の色区分の添え字とする。
            var nextIndex = index + 1;

            // 取得した添え字が配列末尾の添え字である場合、最初の添え字に変換する
            if (nextIndex == colorAry.length) nextIndex = 0;

            // 変更する色区分のオブジェクトを取得
            var nextColorObj = colorAry[nextIndex];

            // 色区分を変更
            $(obj).removeClass(currentColorObj.colorClass)
                  .addClass(nextColorObj.colorClass)
                  .attr("data-kbcolor", nextColorObj.kbColor);

            return;
        },

        /* 追加ボタン */
        onbtnRowAdd: function (obj) {
            var a = L09803Model.ErrMessage;
            // ドリンクIDを割り振る
            var actId = L09803Biz._createActId();
            var actName = $("#L09803_txtNewActionName").val();
            var colorKb = $("#L09803_newActionColor").attr("data-kbcolor");
            var colorObj = L09803.getActionColorObj(colorKb);
            var dispNo = L09803._getMaxDispNo();

            // 追加チェック
            var errCode = L09803._IsAddRow(actId, actName, dispNo);
            if (errCode != L09803Const.INPUT_ERR.SUCCESS) {
                L09803._errorAlert(errCode);
                return false;
            }

            //入力文字列チェック
            var q = L09803Biz.post(L09803Model.Setting.Action.CheckInputAction,
                {
                    data: actName
                });

            q.done(function (res) {
                switch (res) {
                    case L09803Const.ACTION_ERR.SUCCESS: //OK
                        // テーブルに行を追加する
                        L09803._createRow(actId, dispNo, actName, colorObj[0]);

                        // 入力値をクリアする
                        $("#L09803_txtNewActionName").val("");
                        break;

                    case L09803Const.ACTION_ERR.OVER_LENGTH:  //アラート (スタッフ行動名称文字数NG)
                        L09803Biz.doErrAlert(L09803Model.MESSAGE.ERR, "スタッフ行動の文字数が超過しています。", L09803Model.ERR_CODE.SEQUENCE);
                        break;

                    case L09803Const.ACTION_ERR.INVALID_CHAR: //アラート (スタッフ行動名称不正文字列)
                        L09803Biz.doErrAlert(L09803Model.MESSAGE.ERR, "スタッフ行動に不正文字が使用されています。", L09803Model.ERR_CODE.SEQUENCE);
                        break;
                }
            });

            return false;
        },

        /* 登録ボタン */
        onbtnRegist: function (obj) {
            var para = [];

            // スタッフ行動を追加
            var tr = $("[id*=L09803_tr_]");
            var setCnt = 0;
            $(tr).each(function () {

                var id = this.id.replace("L09803_tr_", "");
                var Obj = L09803Model._createRegistPara(id,
                                                    $("#L09803_trActName_" + id)[0].innerText.trim(),
                                                    $("#L09803_Color_" + id).attr("data-kbcolor"),
                                                   setCnt,
                                                    $("#L09803_chkID_" + id + ":checked").val());

                    // パラメータとして追加する
                    para.push(Obj)
                    setCnt++;
            })
            // DB登録
            L09803Biz._setMasterTeble(para);

            return false;
        },

        /* 閉じるボタン */
        onbtnClose: function () {

            /* マスタメンテメニューに戻る */
            window.location = L09803Model.Setting.BackUrl;
        },

        /* 上へボタン */
        onbtnSortUp: function (obj) {

            // クリック行と上の行を入替
            var tr = obj.parentNode.parentNode;
            if (tr.previousElementSibling != null) {
                $(tr).insertBefore(tr.previousElementSibling);
            }

            // 表示順番を更新する
            L09803._setDispNo();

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
            L09803._setDispNo();

            return false;
        },

        /* 削除ボタン */
        onbtnDelete: function (obj) {
            // クリック行のIDを取得
            var actId = obj.id.replace(/L09803_RowDel_/g, "");

            // 新規追加されたスタッフ活動か確認
            if (actId.indexOf('ADDED') == -1)
                // 削除済み配列へ加える
                L09803Model.DeletedActId.push(actId);

            // TODO: 削除
            console.log(L09803Model.DeletedActId);

            // クリック行を削除
            var tr = obj.parentNode.parentNode;

            $(tr).remove();

            // 表示順番を更新する
            L09803._setDispNo();

            return false;
        },

        /* 表示順番を取得する */
        _getMaxDispNo: function () {
            var obj = $("[id*=L09803_trdispNo_]");

            var dispMaxNo = 0;
            $(obj).each(function () {
                var dispNo = parseInt(this.innerText);
                if (dispMaxNo < dispNo) {
                    dispMaxNo = dispNo;
                }
            })
            return (dispMaxNo + 1);
        },

        /* 表示順番を振り直す */
        _setDispNo: function () {
            var dispNo = 0;
            var obj = $("[id*=L09803_trdispNo_]");
            $(obj).each(function () {
                this.innerText = dispNo;
                dispNo++;
            })
        },

        /* 新規追加できるか確認する */
        _IsAddRow: function (actId, actName, dispNo) {
            var err = L09803Const.INPUT_ERR.SUCCESS;

            // 必須項目エラー
            if (actName.trim() == "") {
                err = L09803Const.INPUT_ERR.INPUT;
                return err;
            }

            // 登録限界チェックエラー
            var cnt = 0;
            var obj = $("[id*=L09803_trdispNo_]");
            $(obj).each(function () {
                cnt++;
                if (cnt >= 99) {
                    err = L09803Const.INPUT_ERR.ADD_MAX;
                }
            })

            // 名前重複チェックエラー
            var obj = $("[id*=L09803_trActName_]");
            $(obj).each(function () {
                if (jQuery.trim(this.innerText) == jQuery.trim(actName)) {
                    err = L09803Const.INPUT_ERR.DUPLICATE_NAME;
                }
            })

            return err;
        },

        /* テーブルに行を追加する */
        _createRow: function (ActId, DispOrder, ActionName, ColorObj) {
            var addhtml = [];

            // id設定
            var trID = "L09803_tr_" + ActId;
            var dispID = "L09803_trdispNo_" + ActId;
            var Name = "L09803_trActName_" + ActId;
            var colorID = "L09803_Color_" + ActId;
            var chkID = "L09803_chkID_" + ActId;
            var upID = "L09803_btnSortUp_" + ActId;
            var downID = "L09803_btnSortDown_" + ActId;
            var delID = "L09803_RowDel_" + ActId;

            addhtml.push(' <div id="' + trID + '" class="L09803-Add-Action-tr2">');
            addhtml.push('     <div class="L09803-Add-Action-td1">');
            addhtml.push('         <div class="L09803-Add-Action-td1-btn" id="' + dispID + '">');
            addhtml.push('             ' + DispOrder + '');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L09803-Add-Action-td2">');
            addhtml.push('         <div>');
            addhtml.push('             <input class="L09803-Add-Action-td2-bar" type="image" src="Image/verticalline1.png" />');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L09803-Add-Action-td3">');
            addhtml.push('         <div id="' + Name + '" style="font-size: 20pt; color: white;">');
            addhtml.push('             ' + L09803Biz.escapeHTML(ActionName) + '');
            addhtml.push('         </div>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L09803-Add-Action-td4">');
            addhtml.push('         <span id="' + colorID + '"  class="L09803-list-color '+ ColorObj.colorClass +'" data-kbcolor="' + ColorObj.kbColor + '"></span>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L09803-Add-Action-td5">');
            addhtml.push('         <input id="' + chkID + '" class="L0-chk L0-chk-light" type="checkbox">');
            addhtml.push('         <label class="L0-chk-btn" for="' + chkID + '"></label>');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L09803-Add-Action-td6">');
            addhtml.push('         <input id="' + upID + '" class="L0-btn L09803-btn" type="button" value="↑" />');
            addhtml.push('         <input id="' + downID + '" class="L0-btn L09803-btn" type="button" value="↓" />');
            addhtml.push('     </div>');
            addhtml.push('     <div class="L09803-Add-Action-td7">');
            addhtml.push('         <input id="' + delID + '" class="L09803-btn-delete" type="button" value="×" />');
            addhtml.push('     </div>');
            addhtml.push(' </div>');

            // テーブルに追加する
            $("#L09803_masterTable").append(addhtml.join(''));

            // 各ボタンのイベントを追加する
            $("#" + upID).on("click", L09803.eventSortUp);
            $("#" + downID).on("click", L09803.eventSortDown);
            $("#" + delID).on("click", L09803.eventDelete);
        },

        /* エラーメッセージを表示 */
        _errorAlert: function (errCode) {
            var ErrMsg = "";
            switch (errCode) {
                case L09803Const.INPUT_ERR.ADD_MAX:
                    ErrMsg = L09803Model.ErrMessage[1];
                    break;
                case L09803Const.INPUT_ERR.DUPLICATE_NAME:
                    ErrMsg = L09803Model.ErrMessage[2];
                    break;
                case L09803Const.INPUT_ERR.INPUT:
                    ErrMsg = L09803Model.ErrMessage[3];
                    break;
            }

            /* エラーメッセージ表示 */

            if (ErrMsg != "") {
                L09803Biz.doErrAlert(L09803Model.MESSAGE.ERR, ErrMsg, errCode);
            }
        },

        /* エラーメッセージを表示 */
        _DbErrorAlert: function (errCode) {
            var ErrMsg = L09803Model.ErrMessage[0];
            L09803Biz.doErrAlert(L09803Model.MESSAGE.ERR, ErrMsg, errCode);
        },

        /* 新規スタッフ行動色区分情報取得 */
        getActionColorObj: function (kbColor) {
            // 戻り値(色区分情報)
            var retObj = $.grep(L09803Model.action_colors, function (e) {
                return e["kbColor"] == kbColor;
            });

            return retObj;
        },
        /* 上へボタン */
        eventSortUp: function(e) {
            L09803.onbtnSortUp(this);
        },
        /* 下へボタン */
        eventSortDown: function(e) {
            L09803.onbtnSortDown(this);
        },
        /* 削除ボタン(追加行再設定用) */
        eventDelete: function (e) {
            L09803.onbtnDelete(this);
        }
    },

    /**
     * ビジネスロジック.
     */
    L09803Biz = {
        /* チェックボックスのOn/Off */
        _IsChecked: function (checked) {
            if (checked == "on") {
                return L09803Model.ON;
            } else {
                return L09803Model.OFF;
            }
        },

        /* 新規のスタッフ行動区分(Id)を割り振る */
        _createActId: function () {
            L09803.NewRecodeCnt++;
            var str = "ADDED" + L09803Biz.formatNumber(L09803.NewRecodeCnt, 2);
            return str;
        },

        /* マスタ登録 */
        _setMasterTeble: function (para) {

            var lPara = "";

            /* 処理中パネル表示 */
            $("#divLoadingIcon").show();

            // クエリストリングから取得
            var Query = L09803Biz.getUrlVars();

            L09803Biz.post(L09803Model.Setting.Action.RegistMasterTable,
            {
                aData: JSON.stringify(para),
                aDelData: JSON.stringify(L09803Model.DeletedActId)
            },
            function (aData, aTextStatus, aJqXHR) {
                // 成功時
                if (aData != L09803Model.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    L09803._DbErrorAlert(aData);
                } else {
                    L09803.onbtnClose();
                }

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();

                /* マスタメンテメニューに戻る */
                window.location = L09803Model.Setting.BackUrl;

            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
                // 通信エラー等時の処理
                L09803._DbErrorAlert(L09803Model.ERR_CODE.SEQUENCE);

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();
            });
        },

        /* htmlエスケープ */
        escapeHTML: function (val) {
            return $('<div>').text(val).html();
        },

        /* エラーメッセージ表示 */
        doErrAlert: function (type, msg, msgCode) {
            alert(msg);
        },

        /* 数値をゼロ埋めした後に指定桁数に整形 */
        formatNumber: function (num, i) {
            return (Array(i + 1).join('0') + num.toString()).slice(-i)
        },

        /* QueryStringを取得する */
        getUrlVars: function () {
            var vars = [], max = 0, hash = "", array = "";
            var url = window.location.search;

            //?を取り除くため、1から始める。複数のクエリ文字列に対応するため、&で区切る
            hash = url.slice(1).split('&');
            max = hash.length;
            for (var i = 0; i < max; i++) {
                array = hash[i].split('=');   //keyと値に分割。
                //vars.push(array[0]);        //末尾にクエリ文字列のkeyを挿入。
                vars[array[0]] = array[1];    //先ほど確保したkeyに、値を代入。
            }
            return vars;
        },

        /* Ajax[post]通信をします。 */
        post: function (url, arg, successCallback, errorCallback) {

            var ajaxDo = $.ajax({
                type: "POST",
                url: url,
                data: JSON.stringify(arg),
                dataType: "json",
                contentType: "application/json; charset=utf-8",

                // 送信前
                beforeSend: function (aJqXHR, aSettings) {
                }
            })
            //成功時の処理
            .done(function (data, textStatus, xhr) {

                if ($.isFunction(successCallback)) {
                    successCallback(data, textStatus, xhr);
                }

            })
            //失敗時の処理
            .fail(function (XMLHttpRequest, textStatus, errorThrown) {

                if ($.isFunction(errorCallback)) {
                    errorCallback(XMLHttpRequest, textStatus, errorThrown);
                }

            })
            //成功/失敗時の後処理
            .always(function (XMLHttpRequest, textStatus) {

            });
            return ajaxDo;
        },
    }

})();

/**
 * 画面イベント処理.
 */
$(function () {
    /* 色選択 */
    $(".L09803-Add-Action-Color").on("click", function (e) {
        return L09803.onbtnColor(this);
    });

    $(".L09803_tr7 :checked").prop("checked", false);

    /* 追加ボタン */
    $("#L09803_btnRowAdd").on('click', function (e) {
        return L09803.onbtnRowAdd(this);
    });

    /* 登録ボタン */
    $("#L09803_btnRegist").on('click', function (e) {
        return L09803.onbtnRegist(this);
    });

    /* 閉じるボタン */
    $("#L09803_btnClose").on('click', function (e) {
        return L09803.onbtnClose();
    });

    /* キャンセルボタン */
    $("#L3_btnPopUpClose").on('click', function (e) {
        return L09803.onbtnClose();
    });

    /* 削除ボタン */
    $(".L09803-btn-delete").on("click", function (e) {
        return L09803.onbtnDelete(this);
    });

    /* 上へボタン */
    $("[id*=L09803_btnSortUp_]").on('click', L09803.eventSortUp);
    /* 下へボタン */
    $("[id*=L09803_btnSortDown_]").on('click', L09803.eventSortDown);
});


