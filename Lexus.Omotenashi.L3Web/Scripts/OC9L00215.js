/**
 * @fileoverview 情報共通部品 - 来店者メモ情報関連で利用するJavaScript
 */

OC9L00215 = function () {
}

/**
 * 来店者メモ情報を管理するコントローラへのパスを設定します。
 */
OC9L00215.setControllerPath = function (path) {
    OC9L00215.controllerPath = path;
}

/**
 * 来店者メモ情報を管理するコントローラへのパス
 */
OC9L00215.controllerPath = 'OC9L00215';
OC9L00215.TeicyacontrollerPath = 'SC9L30304';

/**
 * 内部メモリ
 */
OC9L00215.cdKaisya = null;               /* 会社コード                       */
OC9L00215.cdTenpo = null;                /* 店舗コード                       */
OC9L00215.rttId = null;                  /* 来店通知ID                       */
OC9L00215.chipNo = null;                 /* チップNo                         */

OC9L00215.TArea = null;                  /* 店内エリア情報                   */
OC9L00215.InitCdTArea = null;            /* 初期選択エリアコード             */
OC9L00215.InitNoTable = null;            /* 初期選択テーブルNoコード         */

OC9L00215.SelectVisitorInfo = null;      /* 選択中の顧客情報                 */
OC9L00215.ChangeMemoInfo = [];           /* 変更されたメモ情報               */

/**
 * コールバック関数
 */
OC9L00215.CallbackTeicya = null;         /* 呈茶実績ボタンを押した時のコールバック関数 */
OC9L00215.CallbackCommit = null;         /* コミット後のコールバック関数               */

OC9L00215.GetString = function (str) {
    var ret = "";
    if ((str != null) && (str != "undefined")) {
        ret = str;
    }
    return ret;
}

/**
 * 来店者情報を読み込みます。
 * @param {string} cdKaisya - 会社コード
 * @param {string} cdTenpo - 店舗コード
 * @param {number} cstmrId - 顧客ID
 * @param {number} rttId - 来店通知ID
 * @param {number} chipNo - チップNo
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00215.load = function (cdKaisya, cdTenpo, cstmrId, rttId, chipNo) {

    /* Load時のパラメータ保持 */
    OC9L00215.cdKaisya = cdKaisya;
    OC9L00215.cdTenpo = cdTenpo;
    OC9L00215.rttId = rttId;
    OC9L00215.chipNo = chipNo;
    
    var dfd = jQuery.Deferred();
    $.ajax({
        type: 'POST',
        url: OC9L00215.controllerPath + '/Load',
        data: {
            'cdKaisya': OC9L00215.cdKaisya,
            'cdTenpo': OC9L00215.cdTenpo,
            'cstmrId': cstmrId,
            'rttId': OC9L00215.rttId,
            'chipNo': OC9L00215.chipNo,
        },
        success: function (data) {
            OC9L00215.setModel(data);
            dfd.resolve();
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            dfd.reject('来店者メモ情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        }
    });
    return dfd.promise();
}

/**
 * 初期描画
 */
OC9L00215.setModel = function (data) {

    // テーブル情報を保持する
    OC9L00215.TArea = data.tableInfo;
    OC9L00215.InitCdTArea = OC9L00215.GetString(data.chipInfo.CdTArea);
    OC9L00215.InitNoTable = OC9L00215.GetString(data.chipInfo.CdTableNo);

    // 選択中の来店者情報を保持
    OC9L00215.SelectVisitorInfo = OC9L00215.GetVisitorInfoObj(data.visitorInfo.cstmrId,
                                                              data.visitorInfo.KaotutiId,
                                                              data.visitorInfo.BeforTeicya,
                                                              data.visitorInfo.MjRtMemo);

    // 選択中の来店者情報を表示
    OC9L00215.SetSelectVisitorInfo();

    // 店内エリアを設定
    OC9L00215.SetTArea(data.tableInfo);

    // テーブルエリアコードを設定
    OC9L00215.SetTableNo(OC9L00215.InitCdTArea);

    // エリアの初期選択
    if (OC9L00215.InitCdTArea == "") {
        $('#OC9L00215_ddArea').val(OC9L00215.TArea[0].cdTArea);
    } else {
        $('#OC9L00215_ddArea').val(OC9L00215.InitCdTArea);
    }
    $('#OC9L00215_ddTable').val(OC9L00215.InitNoTable);


}

/**
 * 選択中の来店者情報を表示
 */
OC9L00215.SetSelectVisitorInfo = function () {

    $("#OC9L00215_beforeTeicya").text(OC9L00215.SelectVisitorInfo.befTeicya);  /* 前回呈茶実績 */
    $("#OC9L00215_txtMemo").text(OC9L00215.SelectVisitorInfo.memo);            /* 来店者メモ   */
}

/**
 * 店内エリアセット
 */
OC9L00215.SetTArea = function (TArea) {

    $('select#OC9L00215_ddArea option').remove();
    for (var i = 0 ; i < TArea.length ; i++) {
        $('#OC9L00215_ddArea').append($('<option>').html(TArea[i].mjTAreaName).val(TArea[i].cdTArea));
    }
}

/**
 * テーブルNoセット
 */
OC9L00215.SetTableNo = function (cdTArea) {

    //  店内エリア情報取得
    var selTarea = null;
    for (var i = 0 ; i < OC9L00215.TArea.length ; i++) {
        if (cdTArea == OC9L00215.TArea[i].cdTArea)
            selTarea = OC9L00215.TArea[i];
    }

    // テーブルNo設定
    $('select#OC9L00215_ddTable option').remove();
    $('#OC9L00215_ddTable').append($('<option>').html("").val(""));
    if (selTarea != null) {
        for (var i = 0 ; i < selTarea.cdTableNo.length ; i++) {
            $('#OC9L00215_ddTable').append($('<option>').html(selTarea.cdTableNo[i]).val(selTarea.cdTableNo[i]));
        }
    }
}

/**
 * 来店者メモの更新後のコールバック関数
 */
OC9L00215.SetCallbackCommit = function (func) {
    OC9L00215.CallbackCommit = func;
}

/**
 * 呈茶実績ボタンを押した時のコールバック処理
 */
OC9L00215.SetCallbackTeicya = function (func) {
    OC9L00215.CallbackTeicya = func;
}

/**
 * ローカル情報のobj生成
 */
OC9L00215.GetVisitorInfoObj = function (aCstmrId, aKaotutiId, aBefTeicya, aMemo) {

    var obj = {
        cstmrId: aCstmrId,
        kaotutiId: aKaotutiId,
        befTeicya: aBefTeicya,
        memo: aMemo,
    };
    return obj;
}
/**
 * ローカル情報の店者情報を取得
 */
OC9L00215.GetVisitorInfo = function (cstmrId, kaotutiId) {

    var ret = {
        idx: -1,
        val: null
    };

    for (var i = 0 ; i < OC9L00215.ChangeMemoInfo.length ; i++) {
        /* 一致する来店者を検索する */
        if ((OC9L00215.ChangeMemoInfo[i].kaotutiId == kaotutiId)) {
            ret.idx = i;
            ret.val = OC9L00215.ChangeMemoInfo[i];
        }
    }
    return ret;
}
/**
 * 変更内容をローカルを追加/変更
 */
OC9L00215.SaveVisitorInfo = function () {

    var nowMemo = $("#OC9L00215_txtMemo").val();
    if (nowMemo != OC9L00215.SelectVisitorInfo.memo) {
        /* 新規追加 */
        OC9L00215.SetVisitorInfo(OC9L00215.SelectVisitorInfo.cstmrId,
                                 OC9L00215.SelectVisitorInfo.kaotutiId,
                                 OC9L00215.SelectVisitorInfo.befTeicya,
                                 nowMemo);
    }
}

/**
 * ローカル情報を追加/変更
 */
OC9L00215.SetVisitorInfo = function (aCstmrId, aKaotutiId, aBefTeicya, aMemo) {

    var localInfo = OC9L00215.GetVisitorInfo(aCstmrId, aKaotutiId);
    if (localInfo.idx == -1) {
        // 新規追加
        localInfo = OC9L00215.GetVisitorInfoObj(aCstmrId, aKaotutiId, aBefTeicya, aMemo);

        OC9L00215.ChangeMemoInfo[OC9L00215.ChangeMemoInfo.length] = localInfo;
    } else {
        // 内容変更
        localInfo.val.memo = aMemo;
        OC9L00215.ChangeMemoInfo[localInfo.idx] = localInfo.val;
    }
}

/**
 * ローカル情報を削除
 */
OC9L00215.DelVisitorInfo = function (cstmrId, kaotutiId) {

    var localInfo = OC9L00215.GetVisitorInfo(cstmrId, kaotutiId);
    if ((localInfo.idx != -1) && (localInfo.idx < OC9L00215.ChangeMemoInfo.length)) {
        OC9L00215.ChangeMemoInfo.splice(localInfo.idx, 1)
    }
}


/**
 * 来店者情報画面コールバック関数　来店者変更時
 */
OC9L00215.CallBackVisitorChange = function (obj) {

    /* 変更内容を保存 */
    OC9L00215.SaveVisitorInfo();

    /* 来店者情報を取得 */
    var dfd = jQuery.Deferred();
    $.ajax({
        type: 'POST',
        url: OC9L00215.controllerPath + '/GetVisitorInfo',
        async: true,
        data: {
            'cdKaisya': OC9L00215.cdKaisya,
            'cdTenpo': OC9L00215.cdTenpo,
            'cstmrId': obj.cstmrId,
        },
        success: function (data) {

            /* ローカルメモリの確認 */
            var selectObj = null;
            var localInfo = OC9L00215.GetVisitorInfo(obj.cstmrId, obj.kaotutiId);
            if (localInfo.idx == -1) {
                /* 新規作成 */
                selectObj = OC9L00215.GetVisitorInfoObj(obj.cstmrId, obj.kaotutiId, data.BeforTeicya, data.MjRtMemo);
            } else {
                /* 内容変更 */
                selectObj = localInfo.val;
                selectObj.befTeicya = data.BeforTeicya;
            }

            // データを設定/表示
            OC9L00215.SelectVisitorInfo = selectObj;
            OC9L00215.SetSelectVisitorInfo();
            dfd.resolve();
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {

            /* 空データで新規作成 */
            OC9L00215.SelectVisitorInfo = OC9L00215.GetVisitorInfoObj(obj.cstmrId, obj.kaotutiId, "", "");
            OC9L00215.SetSelectVisitorInfo();

            console.error(XMLHttpRequest);
            dfd.reject('来店者情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        }
    });
    return dfd.promise();
}

/**
 * 来店者情報画面コールバック関数　来店者削除時
 */
OC9L00215.CallBackVisitorDelete = function (obj) {

    // ローカルメモリを削除
    OC9L00215.DelVisitorInfo(obj.cstmrId, obj.kaotutiId);
}

/**
 * 来店者情報画面コールバック関数  来店者情報登録完了時
 */
OC9L00215.CallbackVisitorCommit = function (obj) {

    
    /* DBにコミット */
    return OC9L00215.Commit();
}

/**
 * 来店者情報画面コールバック関数  来店者情報登録完了時
 */
OC9L00215.commit = function (obj, openPopup) {

    /* 変更内容を保存 */
    OC9L00215.SaveVisitorInfo();

    if (obj != null) {

        for (var i = 0 ; i < obj.length; i++) {

            for (var j = 0 ; j < OC9L00215.ChangeMemoInfo.length ; j++) {

                /* 顧客IDを設定し直す */
                if (OC9L00215.ChangeMemoInfo[j].kaotutiId == obj[i].kaotutiId) {
                    OC9L00215.ChangeMemoInfo[j].cstmrId = obj[i].cstmrId;
                }
            }
        }
    }

    var dfd = new jQuery.Deferred();
    var data = OC9L00215.getModel();

    var result = $.ajax({
        type: 'POST',
        url: OC9L00215.controllerPath + '/Commit',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: function (msg) {
            if (msg == 'OK') {

                // 呈茶実績登録画面遷移
                if (openPopup == true) {
                    OC9L00215.openPopupTeicya();   // 呈茶実績画面を表示
                } else {
                    if ($.isFunction(OC9L00215.CallbackCommit)) {
                        OC9L00215.CallbackCommit();
                    }
                }
                dfd.resolve();
            } else {
                console.error(msg);
                dfd.reject('来店者メモ情報登録に失敗: ' + msg);
                alert(msg);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            dfd.reject('来店者メモ情報登録に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        }
    });
    return dfd.promise();
}

OC9L00215.getModel = function () {

    // パラメータ設定
    var ret = {
        wrtData: {
            cdKaisya: OC9L00215.cdKaisya,
            cdTenpo: OC9L00215.cdTenpo,
            rttId: OC9L00215.rttId,
            chipNo: OC9L00215.chipNo,
            IsAreaChange: false,
            cdTArea: null,
            cdTableNo: null,
            kbTeicya: "0"
        },
        visitorMemo: []
    }

    // テーブル情報セット
    ret.wrtData.cdTArea = $('#OC9L00215_ddArea option:selected').val();
    ret.wrtData.cdTableNo = $('#OC9L00215_ddTable option:selected').val();

    if ((ret.wrtData.cdTArea != OC9L00215.InitCdTArea) || (ret.wrtData.cdTableNo != OC9L00215.InitNoTable)) {
        ret.wrtData.IsAreaChange = true;
    }

    // 呈茶指示
    if ($('#OC9L00215_TeicyaSiji:checked').val() == "on") {
        ret.wrtData.kbTeicya = "1";    // 指示
    }

    // 来店者メモ情報(変更分)
    if (OC9L00215.ChangeMemoInfo.length > 0) {
        for (var i = 0; i < OC9L00215.ChangeMemoInfo.length ; i++) {
            ret.visitorMemo.push({
                cstmrId: OC9L00215.ChangeMemoInfo[i].cstmrId,
                KaotutiId: OC9L00215.ChangeMemoInfo[i].kaotutiId,
                BeforTeicya: OC9L00215.ChangeMemoInfo[i].befTeicya,
                MjRtMemo: OC9L00215.ChangeMemoInfo[i].memo
            });
        }
    }

    return ret;
}

OC9L00215.openPopupTeicya = function () {
    
    var html = [];
    html.push('<div id = "OC9L00215_Teicya_popup" ');
    html.push('  style = "position: absolute;');
    html.push('           top:15%; left:30%;');
    html.push('           z-index:2000;"');
    html.push('  >');
    html.push('  <iframe id = "OC9L00215_Teicya_popupFrame"  ');
    html.push('         src = "' + OC9L00215.TeicyacontrollerPath + '?cdKaisya=' + OC9L00215.cdKaisya + '&cdTenpo=' + OC9L00215.cdTenpo + '&cdRtt=' + OC9L00215.rttId + '&chipNo=' + OC9L00215.chipNo + '" ');
    html.push('       style = "height:800px;');
    html.push('                width: 650px;');
    html.push('                top: 0; left: 0;');
    html.push('                border: 0; margin: 0; padding: 0; border-radius: 5px;');
    html.push('                overflow: hidden;"');
    html.push('  />');
    html.push('</div>');
    html.push('<div id="OC9L00215_Teicya_panel" class="L3-WaitPanel" style="z-index:1999"></div>');
    $('body').append(html.join(''));
}

OC9L00215.closePopupTeicya = function () {
    $('#OC9L00215_Teicya_panel').remove("");
    $('#OC9L00215_Teicya_popup').remove("");
}

/**
 * 画面イベント処理.
 */
$(function () {

    /* テーブルエリア変更 */
    $('#OC9L00215_ddArea').on('change', function () {
        OC9L00215.SetTableNo($('#OC9L00215_ddArea option:selected').val());
    })

    /* 呈茶実績ボタン */
    $('#OC9L00215_TeicyaActual').on('click', function () {
        
        // 呈茶実績ボタンを押した時のコールバック
        if ($.isFunction(OC9L00215.CallbackTeicya)) {
            OC9L00215.ActTeicyaFlg = true;
            OC9L00215.CallbackTeicya();
        } else {
            OC9L00215.openPopupTeicya();
        }

    })


    $('#change').on('click', function () {

        var obj = {
            cstmrId: $("#change_cstmr").val(),
            kaotutiId: $("#change_kao").val()
        };

        OC9L00215.CallBackVisitorChange(obj);
    })
    $('#delete').on('click', function () {

        var obj = {
            cstmrId: $("#delete_cstmr").val(),
            kaotutiId: $("#delete_kao").val()
        };

        OC9L00215.CallBackVisitorDelete(obj);

    })
    $('#commit').on('click', function () {

        var obj = [];


        OC9L00215.CallbackVisitorCommit(obj);
    })

});

/* 呈茶実績画面を閉じる */
function closePopUpTeicyaJisseki(bool) {
    OC9L00215.closePopupTeicya();
}

/**
 * 一週間を示すミリ秒
 * @const {number}
 */
var ONE_WEEK_MILLISECONDS = 1000 * 60 * 60 * 24 * 7;

/**
 * 現在時刻を設定する
 */
function setHeaderDateTime() {
    $('#header-time').text(formatDateTime(new Date()));
}

/**
 * 現在の日付を取得する
 * @return {string} yyyy/MM/dd にフォーマットされた文字列
 */
function getCurrentDateString() {
    return getDateString(new Date());
}

/**
 * 日付を yyyy/MM/dd のフォーマットで取得する
 * @param {Date} date - 対象日付
 * @return {string} yyyy/MM/dd にフォーマットされた文字列
 */
function getDateString(date) {
    var text = '';
    if (date) {
        text += date.getFullYear() + '/';
        text += ('0' + (date.getMonth() + 1)).slice(-2) + '/';
        text += ('0' + date.getDate()).slice(-2);
    }
    return text;
}

/**
 * 日付を MM/dd のフォーマットで取得する
 * @param {Date} date - 対象日付
 * @return {string} MM/dd にフォーマットされた文字列
 */
function getMonthDayString(date) {
    var text = '';
    if (date) {
        text += ('0' + (date.getMonth() + 1)).slice(-2) + '/';
        text += ('0' + date.getDate()).slice(-2);
    }
    return text;
}

/**
 * 時刻を hh:mm のフォーマットで取得する
 * @param {Date} time - 対象時刻
 * @return {string} hh:mm にフォーマットされた文字列
 */
function getTimeString(time) {
    var text = '';
    if (time) {
        text += ('0' + time.getHours()).slice(-2) + ':';
        text += ('0' + time.getMinutes()).slice(-2);
    }
    return text;
}

/**
 * 日付を 元号○年○月○日 のフォーマットで取得する
 * @param {Date} date - 対象日付
 * @return {string} 元号○年○月○日 にフォーマットされた文字列
 */
function getWarekiDateString(date) {
    var wareki = '';
    if (date) {
        wareki = date.toLocaleDateString('ja-JP-u-ca-japanese',
          { era: 'long', year: 'numeric', month: 'long', day: 'numeric' });
        // IE11では取得した和暦が'月‎月'の3文字(中央に不明な空白文字)となる場合がある
        // ※文字コード '月'8206 '‎'24180 '月'8206
        wareki = wareki.replace('月‎月', '月');
    }
    return wareki;
}

/**
 * yyyyMMdd形式の日付文字列をMM/dd形式の日付文字列に変換する
 * @param {string} yyyymmdd - yyyyMMdd形式の日付文字列
 * @return {string} MM/dd形式の日付文字列
 */
function convertYYMMDDtoMMsDD(yyyymmdd) {
    if (yyyymmdd) {
        return yyyymmdd.substr(4, 2) + '/' + yyyymmdd.substr(6, 2);
    }
    return '';
}

/**
 * hhmm形式の時刻文字列をhh:mm形式の時刻文字列に変換する
 * @param {string} hhmm - hhmm形式の時刻文字列
 * @return {string} hh:mm形式の時刻文字列
 */
function convertHHMMtoHHcMM(hhmm) {
    if (hhmm) {
        return hhmm.substr(0, 2) + ':' + hhmm.substr(2, 2);
    }
    return '';
}

/**
 * Ajax の通信で発生したエラーメッセージを取得します。
 * @param {Object} XMLHttpRequest - 
 */
function getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown) {
    if (errorThrown && errorThrown.message) {
        return errorThrown.message;
    }
    if (XMLHttpRequest.statusText) {
        return XMLHttpRequest.statusText;
    }
}
