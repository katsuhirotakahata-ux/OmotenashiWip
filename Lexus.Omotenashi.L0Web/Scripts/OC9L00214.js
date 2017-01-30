/**
 * @fileoverview 情報共通部品 - 作業状況情報関連で利用するJavaScript
 */

OC9L00214 = function () {
}

/**
 * 作業状況情報を管理するコントローラへのパスを設定します。
 */
OC9L00214.setControllerPath = function (path) {
    OC9L00214.controllerPath = path;
}

/**
 * 作業状況情報を管理するコントローラへのパス
 */
OC9L00214.controllerPath = 'OC9L00214';

/**
 * 作業状況情報を読み込みます。
 * @param {string} KaisyaCode - 会社コード
 * @param {string} TenpoCode - 会社コード
 * @param {number} RaitenTutiId - 来店通知ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00214.load = function (cdKaisya, cdTenpo, rttId) {
    
    var dfd = jQuery.Deferred();
    $.ajax({
        type: 'POST',
        url: OC9L00214.controllerPath + '/Load',
        data: {
            'kaisyaCd': cdKaisya,
            'tenpoCd': cdTenpo,
            'rttId': rttId,
        },
        success: function (data) {
            OC9L00214._setModel(data);
            dfd.resolve();
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            dfd.reject('作業状況情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        }
    });
    return dfd.promise();
}

OC9L00214.setData = function (data, cdKaisya, cdTenpo, rttId) {

    OC9L00214._setModel(data);
}

OC9L00214._setModel = function (data) {

    // データ表示
    OC9L00214.SetText("OC9L00214_Request" , data.mjMokuteki);               /* 来店目的     */
    OC9L00214.SetText("OC9L00214_Request_Stat" , data.mjNyusyukko);         /* 入庫区分     */
    OC9L00214.SetText("OC9L00214_Grade", data.DaisyaName);                  /* 車のグレード */
    OC9L00214.SetText("OC9L00214_AddNo", data.DaisyaAddNumber);             /* 登録番号     */
    OC9L00214.SetText("OC9L00214_Place", data.DaisyaPlace);                 /* 駐車位置     */
    var str = convertYYMMDDtoMMsDD(data.DtDelivery) + "  " + convertHHMMtoHHcMM(data.TmDelivery)
    OC9L00214.SetText("OC9L00214_Delivery", str);                           /* 引渡予定時間 */
    OC9L00214.SetText("OC9L00214_Stat" , data.workStatus);                  /* 作業状況     */
    OC9L00214.SetText("OC9L00214_AnswerSC" , data.answerSC);                /* 応対SC       */
}

OC9L00214.SetText = function (tTag, str) {

    var setVal = "";
    if (typeof (str) != "undefined") {
        setVal = str;
    }
    if (str == null) {
        setVal = str;
    }
    $("#" + tTag).text(setVal);
}

/**
 * 駐車場管理画面に遷移
 */
OC9L00214._gotoVehicleInfoPage = function () {
    var rttId = location.search.match(/cdRtt=([0-9]+)(&|$)/)[1];
    var chipNo = location.search.match(/chipNo=([0-9]+)(&|$)/)[1];
    var path = location.pathname.split('/');
    path.splice(-1, 1, 'SC9L30402');
    var str = path.reduce(function (n, elm, index) {
        return n + '/' + elm;
    }, '');
    var url = str + '?Detail=true&RttId=' + encodeURIComponent(rttId) + '&ChipNo=' + encodeURIComponent(chipNo);
    //history.replaceState('', '', url);
    window.location = url.replace('//', '/');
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

/**
 * 画面イベント処理.
 */
$(function () {
    if ('L30402' in parent) {
        $('#OC9L00214_Kaiso').hide();
    }
    else {
        /* 回送ボタン */
        $('#OC9L00214_Kaiso').on('click', function () {
            OC9L00214._gotoVehicleInfoPage();
        })
    }
});