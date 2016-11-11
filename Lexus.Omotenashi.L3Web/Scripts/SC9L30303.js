//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岡田
// 作成日：2016/10/07
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/10/07       NTPS 岡田        新規作成
//

/**
 * @fileOverview お客様詳細(L30303).
 */

/**
 * グローバル変数.
 */
var L30303;
var L30303Biz;
var L30303Model;
var L30303Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内Model.
     */
    L30303Model = {

        DispVistorIdx: 0,                  /* 初期来店者選択Idx      */
        TblVtrInitMarginLeft: 0,           /* 初期表示開始Idx        */
        DispVtrStArea: 0,                  /* 表示開始Idx            */
        DispVtrEdArea: 4,                  /* 表示開始Idx            */
        Customer: null,                    /* お客様情報             */
        AreaTable: null,                   /* エリア情報             */
        TeicyaList: null,                  /* 飲み物リスト           */
        VisitorGroup: null,                /* 来店者リスト情報       */
        Visitor: null,                     /* 表示している来店者情報 */
        WorkStatus: null,                  /* 作業状況情報           */
        ToDo: null,　                      /* ToDo情報               */

        /* 設定 */
        Setting: {
            /* アプリケーションのベースURL */
            BaseUrl: '',
            /* Action URL */
            Action: {
                GetDispDataInfo: '',       /* 顧客情報全て取得       */
                GetCustomerInfo: '',       /* お客様情報取得処理     */
                GetAreaTableInfo: '',      /* エリア情報取得処理     */
                GetTeicyaListInfo: '',     /* 飲み物リスト取得処理   */
                GetVisitorInfo: '',        /* お客様(1人)情報取得    */
                GetWorkStatusInfo: '',     /* 作業状況情報取得処理   */
                GetToDoInfo: ''            /* ToDo情報取得処理       */
            }
        },
    },

    /**
     * 画面内定数.
     */
    L30303Const = {

        /* 呈茶対象フラグ */
        TEICYA: {
            ON: "1",
            OFF: "0"
        },
        
        PHOTO_TR_ID: "L30303_TblVistorTd",  /* 来店者のID             */
        TODO_TR_ID: "L30303_ToDoActTd"      /* TODOの実績のID         */

    },

    /**
     * 画面処理.
     */
    L30303 = {

        init: function () {

            // サーバパラメータのセット
            SetModel();

            // 来店者エリアの初期値取得
            //L30303Model.TblVtrInitMarginLeft = parseInt($("#L30303_TblVistor").css("margin-left").replace("px", ""));

            // お客様情報を取得/設定
            L30303Biz._getVistorData(L30303Model.Setting.Action.GetDispDataInfo, L30303._setDispDataInfo);

            return false;
        },

        /* 来店者アイコンクリックイベント */
        onbtnVisitorIcon: function (obj) {
            return false;
        },

        /* 閉じるボタンイベント */
        onbtnClose: function () {

            // 親画面にクローズの依頼
            parent.L30302.closePopup(false);
            return false;
        },

        /* 更新ボタンイベント */
        onbtnUpDate: function () {

            // 親画面にクローズの依頼
            //parent.L30302.closePopup(true);
            return false;
        },

        /* テーブルエリアの変更イベント */
        onChangedVisterArea: function () {

            var tblIdx = $('#L30303_ddArea').val();

            $('select#L30303_ddTable option').remove();
            if (L30303Model.AreaTable.length > tblIdx) {

                var tblLst = L30303Model.AreaTable[tblIdx];
                for (var j = 0 ; j < tblLst.tableNo.length ; j++) {
                    $('#L30303_ddTable').append($('<option>').html(tblLst.tableNo[j]).val(tblLst.tableNo[j]));
                }
            }

            return false;
        },

        /* 写真ボタンイベント */
        onbtnPhoto: function (e) {
            //var noseq = e.target.id.replace(L30303Const.PHOTO_TR_ID, "");

            //L30303Model.DispVistorIdx = parseInt(noseq);

            //L30303._chgVisitorInfo(noseq);

            return false;
        },

        /* 右へボタンイベント */
        onbtnPhotoRight: function () {

            //// 現在の表示Idx
            //if (L30303Model.VisitorGroup.length <= L30303Model.DispVistorIdx + 1) {
            //    L30303Model.DispVistorIdx = 0;
            //    L30303Model.DispVtrStArea = 0;
            //    L30303Model.DispVtrEdArea = 4;
            //} else {
            //    L30303Model.DispVistorIdx++;
            //    L30303Model.DispVistorStArea++;
            //}

            ///* 来店者情報切替 */
            //L30303._chgVisitorInfo(L30303Model.DispVistorIdx);

            ///* 来店者が5人以下は処理しない */
            //if (L30303Model.VisitorGroup.length <= 5) {
            //    return false;
            //}

            ///* 表示エリア設定 */
            //var flgMov = false;
            //if (L30303Model.DispVistorIdx > 4) {
            //    L30303Model.DispVtrStArea++;
            //    L30303Model.DispVtrEdArea++;
            //    flgMov = true;
            //}

            ///* 表示エリアの変更 */
            //if ((L30303Model.DispVistorIdx == L30303Model.DispVtrEdArea) && (flgMov)) {
            //    var nwleft = parseInt($("#L30303_TblVistor").css("margin-left").replace("px", ""));
            //    $("#L30303_TblVistor").css("margin-left", -(nwleft + 99));
            //}
            //    /* 先頭に戻ったら定位置に移動 */
            //else if (L30303Model.DispVistorIdx == 0) {
            //    $("#L30303_TblVistor").css("margin-left", 0);
            //}
            return false;
        },

        /* 写真左へボタンイベント */
        onbtnPhotoLeft: function () {

            //// 現在の表示Idx
            //if (L30303Model.DispVistorIdx - 1 < 0) {
            //    /* 表示来店者番号 */
            //    L30303Model.DispVistorIdx = L30303Model.VisitorGroup.length - 1;

            //    if (L30303Model.VisitorGroup.length > 5) {
            //        L30303Model.DispVtrStArea = L30303Model.DispVistorIdx - 4;
            //        L30303Model.DispVtrEdArea = L30303Model.DispVistorIdx;
            //    } else {
            //        L30303Model.DispVtrStArea = 0;
            //        L30303Model.DispVtrEdArea = 4;
            //    }
            //} else {
            //    L30303Model.DispVistorIdx--;
            //}

            ///* 来店者情報切替 */
            //L30303._chgVisitorInfo(L30303Model.DispVistorIdx);

            ///* 来店者が5人以下は処理しない */
            //if (L30303Model.VisitorGroup.length <= 5) {
            //    return false;
            //}

            ///* 表示エリア外に移動 */
            //var flg = false;
            //if (L30303Model.DispVistorIdx < L30303Model.DispVtrStArea) {
            //    L30303Model.DispVtrStArea--;
            //    L30303Model.DispVtrEdArea--;
            //    flg = true;
            //}

            ///* 表示エリアを左に移動 */
            //if ((L30303Model.DispVistorIdx == L30303Model.DispVtrStArea) && (flg)) {
            //    var nwleft = parseInt($("#L30303_TblVistor").css("margin-left").replace("px", ""));
            //    $("#L30303_TblVistor").css("margin-left", (nwleft + 99));
            //}
            //    /* 最後の来店者を表示するため移動 */
            //else if (L30303Model.DispVistorIdx == L30303Model.VisitorGroup.length - 1) {
            //    $("#L30303_TblVistor").css("margin-left", -(((L30303Model.VisitorGroup.length - 5) * 99)));
            //}

            return false;
        },

        /* お客様情報表示 */
        _setDispDataInfo: function (aData) {

            //// テーブルエリア情報
            L30303._setTableAreInfo(aData.Area);


            //// 来店者グループ情報設定
            //L30303._setVisitorGroupInfo(aData.Visitor);

            // 来店者情報設定
            //L30303._chgVisitorInfo(0);
            //L30303._setVisitorInfo(aData.Visitor[0]);

        },

        /* テーブル情報表示 */
        _setTableAreInfo: function (aData) {

            L30303Model.AreaTable = aData;

            $('select#L30303_ddArea option').remove();
            $('select#L30303_ddTable option').remove();

            /* データ無しはリストを空にして終了 */
            if (L3Common.isNullOrEmpty(aData) == true)
                return;

            /* エリア情報 */
            for (var i = 0 ; i < aData.length; i++)
                $('#L30303_ddArea').append($('<option>').html(aData[i].AreaName).val(i));

            // テーブルNoをセット
            L30303.onChangedVisterArea();

            // ドロップダウンリストのイベント
            $("#L30303_ddArea").on("change", L30303.onChangedVisterArea);
        },

        /* 来店者グループ表示 */
        _setVisitorGroupInfo: function (aData) {

            ///* 来店者情報を保持 */
            //L30303Model.VisitorGroup = aData;

            //$("#L30303_TblVistorTr").remove();

            //var awidth = (aData.length * 100);
            //if (awidth < 500) {
            //    awidth = 500;
            //}

            ///* 来店者 */
            //var addhtml = [];
            //addhtml.push('<tr id="L30303_TblVistorTr" style="height:100%; width: ' + awidth + 'px;">');

            //var i = 0;
            //for (i = 0 ; i < aData.length ; i++) {
            //    addhtml.push('<td>');
            //    addhtml.push('  <input id="' + L30303Const.PHOTO_TR_ID + i + '" style="height:118px;width:93px;border-width:3px;border-style:solid;" type="image" src="' + aData[i].PhotoPash + '"/>');
            //    addhtml.push('</td>');
            //}
            //for (; i < 5; i++) {
            //    addhtml.push('<td></td>');
            //}

            //addhtml.push('</tr>');

            //$("#L30303_TblVistor").width(awidth);
            //$("#L30303_TblVistor").append(addhtml.join(''));

            //// 写真にクリックイベントリストのイベント
            //for (var j = 0 ; j < aData.length ; j++) {
            //    $('#' + L30303Const.PHOTO_TR_ID + j + '').on("click", L30303.onbtnPhoto);
            //}
            return;

        },

        /* 来店者情報切替 */
        _chgVisitorInfo: function (aIdx) {

            //L30303Model.VisitorGroup[aIdx];

            //var tr = $("[id*=" + L30303Const.PHOTO_TR_ID + "]");
            //$(tr).each(function () {
            //    var id = this.id.replace(L30303Const.PHOTO_TR_ID, "");
            //    if (id == aIdx) {
            //        $(this).css("border-color", "yellow");
            //    } else {
            //        $(this).css("border-color", "black");
            //    }
            //})

            //// 来店者情報設定
            //L30303Biz._getVisitorOneData(L30303Model.VisitorGroup[aIdx].NuSeq, L30303Model.Setting.Action.GetVisitorInfo, L30303._setVisitorInfo);
        },

        /* 来店者情報(1人)表示 */
        _setVisitorInfo: function (aData) {

            ///* 来店者情報を保持 */
            //L30303Model.Visitor = aData;

            //$("#L30303_VisitorName1").val(L3Common.getObjectValue(aData, "NameKana"));        /* 来店者名(カナ) */
            //$("#L30303_VisitorName2").val(L3Common.getObjectValue(aData, "NameKanji"));       /* 来店者名(漢字) */
            //$("#L30303_CustomerRelation").val(L3Common.getObjectValue(aData, "Relation"));    /* お客様との関係 */
            //$("#L30303_txtCaution").val(L3Common.getObjectValue(aData, "TeicyaNotes"));       /* 呈茶時注意事項 */
            //$("#L30303_lblBeforeTeicya").val(L3Common.getObjectValue(aData, "BeforeDrink"));  /* 前回呈茶実績 */
            //$("#L30303_txtMemo").val(L3Common.getObjectValue(aData, "Memo"));                  /* メモ */

            //$("#L30303_ddLikeDrink").val(L3Common.getObjectValue(aData, "LikeDrink"));        /* お好みのドリンク選択 */
        },

        /* 行のスタイルを取得 */
        _getRowStyle: function (aIdx) {
            //var ret = "";
            //if ((aIdx % 2) == 0) {
            //    ret = "L3-tblRow-Even";
            //} else {
            //    ret = "L3-tblRow-Odd";
            //}
            //return ret;
        },
    },

    /**
     * ビジネスロジック.
     */
    L30303Biz = {

        /* 来店者情報で取得 */
        _getVistorData: function (action, callBackFunc) {

            // クエリストリングから取得
            var Query = L3Common.getUrlVars();

            L3Common.post(action,
            {
                cdKaisya: Query.cdKaisya,
                cdTenpo: Query.cdTenpo,
                cdRtt: Query.cdRtt,
            },
            function (aData, aTextStatus, aJqXHR) {
                if ($.isFunction(callBackFunc)) {
                    callBackFunc(aData);
                }
            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
            });
        },

        /* 来店者1人で取得 */
        _getVisitorOneData: function (aNoSeq, action, callBackFunc) {

            // クエリストリングから取得
            var Query = L3Common.getUrlVars();

            L3Common.post(action,
            {
                cdKaisya: Query.cdKaisya,
                cdTenpo: Query.cdTenpo,
                cdRtt: Query.cdRtt,
                noSeq: aNoSeq
            },
            function (aData, aTextStatus, aJqXHR) {
                if ($.isFunction(callBackFunc)) {
                    callBackFunc(aData);
                }
            },
            function (aJqXHR, aTextStatus, aErrorThrown) {
            });
        },

        /* 年齢を取得 */
        _getAge: function (aBirthDay) {
            var ret = "";

            if (aBirthDay == "")
                return ret;

            try {
                var date = new Date(aBirthDay);
            } catch (e) {
                return ret;
            }
            var nowdt = new Date();
            var today = parseInt('' + nowdt.getFullYear() + L3Common.formatNumber(nowdt.getMonth(), 2) + L3Common.formatNumber(nowdt.getDate(), 2));
            var birthday = parseInt('' + date.getFullYear() + L3Common.formatNumber(date.getMonth(), 2) + L3Common.formatNumber(date.getDate(), 2));

            return parseInt((today - birthday) / 10000);
        },

        /* 年齢を取得 */
        _IsBarthDay: function (aBirthDay) {
            var ret = false;
            var date = new Date();
            var bdate = new Date(aBirthDay);

            if (date.getMonth() == bdate.getMonth() &&
                date.getDate() == bdate.getDate()) {
                ret = true;
            }
            return ret;
        },

    }

})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* 画面の初期化 */
    L30303.init();
    
    /* 来店者アイコンクリックイベント */
    $("[id*=L30303_btnVisitorIcon]").on('click', function (e) {
        return false;
        //return L30303.onbtnVisitorIcon(this, e);
    });

    /* 閉じるボタンイベント */
    $("#L30303_btnClose").on('click', function (e) {
        return L30303.onbtnClose();
    });

    /* 更新ボタンイベント */
    $("#L30303_btnUpDate").on('click', function (e) {

        $("#L30303_txtMemo").dialog({
            buttons: {    // ボタンを設定

                height: 900,
                width: 900,
                modal: true,
                // 「はい」ボタンのテキストとイベントハンドラ
                "はい": function (event) {
                    // event.target でボタンの要素を参照
                    alert($(event.target).text());
                    $(this).dialog("close");
                },

                // 「いいえ」ボタンのテキストとイベントハンドラ
                "いいえ": function () { $(this).dialog("close"); },

                // 「いいえ」ボタンのテキストとイベントハンドラ
                "回送": function () { $(this).dialog("close"); }
            }
        });

        return L30303.onbtnUpDate();
    });

    /* 来店者表示-右へボタンイベント */
    $("#L30303_VisitorRight").on('click', function (e) {
        return false;
        //return L30303.onbtnPhotoRight();
    });

    /* 来店者表示-左へボタンイベント */
    $("#L30303_VisitorLeft").on('click', function (e) {
        return false;
        //return L30303.onbtnPhotoLeft();
    });

});
