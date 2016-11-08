/**
 * @fileoverview 情報共通部品 - 予約情報関連で利用するJavaScript
 */

OC9L00209 = function() {
}

/**
 * 予約情報を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00209.setControllerPath = function(path) {
  OC9L00209.controllerPath = path;
}

/**
 * 予約情報を管理するコントローラへのパス
 */
OC9L00209.controllerPath = 'OC9L00209';

/**
 * 対象データの会社コード
 */
OC9L00209.kaisyaCd = '';

/**
 * 対象データの店舗コード
 */
OC9L00209.tenpoCd = '';

/**
 * 対象データの予約ID
 */
OC9L00209.yoyakuId = 0;

/**
 * 予約情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} yoyakuId - 予約ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00209.load = function(kaisyaCd, tenpoCd, yoyakuId) {
  OC9L00209.kaisyaCd = kaisyaCd;
  OC9L00209.tenpoCd = tenpoCd;
  OC9L00209.yoyakuId = yoyakuId;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00209.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'yoyakuId': yoyakuId
    },
    success: function(data) {
      OC9L00209.setReservation(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('予約情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * 予約情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00209.Commit = function() {
  var dfd = jQuery.Deferred();
  var data = OC9L00209.getReservation();
  var result = $.ajax({
    type: 'POST',
    url: OC9L00209.controllerPath + '/Commit',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function(msg) {
      if (msg == 'OK') {
        dfd.resolve();
      } else {
        console.error(msg);
        dfd.reject('予約情報の保存に失敗: ' + msg);
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('予約情報の保存に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * 予約情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00209.setReadOnly = function(readOnly) {
}


/**
 * データが存在することを示すクラス名
 * @const {string}
 */
var DATA_EXSITS_TAB_CLASS = 'data-exists-tab';

/**
 * 選択されたリストの行であることを示すクラス名
 * @const {string}
 */
var SELECTED_LIST_ROW = 'common-details-selected-list-row';

/**
 * 誕生日マークを非表示にするクラス名
 * @const {string}
 */
var HIDE_BIRTHDAY_MARK = 'common-details-hide-birthday-mark';

/**
 * 一週間を示すミリ秒
 * @const {number}
 */
var ONE_WEEK_MILLISECONDS = 1000 * 60 * 60 * 24 * 7;

/**
 * 応対する工程の列挙型
 * @enum {string}
 */
var PROC_TYPE = {
  /**
   * 出迎え
   */
  WELCOME: '出迎え',

  /**
   * 店内
   */
  IN_STORE: '店内',

  /**
   * 回送
   */
  FORWARDING: '回送',

  /**
   * 引渡し
   */
  DELIVERY: '引渡し',

  /**
   * 共通
   */
  COMMON: '共通',

  /**
   * 全て
   */
  ALL: '全て'
};

/**
 * 予約情報を画面に設定します。
 * @param {Object} data - 予約情報
 */
OC9L00209.setReservation = function(data) {
  // TODO: ダミーじゃない処理を作成する
  var dummy = OC9L00209.getDummyData();
  OC9L00209.setDummyData(dummy);
}

/**
 * 予約情報を画面から取得します。
 * @return {Object} 予約情報
 */
OC9L00209.getReservation = function() {
  var data = new Object();
  // TODO: ちゃんとした値を取得する
  return data;
}

/**
 * ダミーデータを取得
 * @return {Object} ダミーデータ
 */
OC9L00209.getDummyData = function() {
  // テスト用データを戻す
  var reservation = new Object();

  // 予約情報
  reservation.dtYoyaku = '20161014';
  reservation.tmYotei = '1000';
  reservation.mokuteki = '12ケア';
  reservation.status = '入庫 待ち';
  reservation.nosya = new Date(2016, 9, 14, 11, 30);

  return reservation;
}

/**
 * ダミーデータを画面に設定する
 * @param {Object} reservation - ダミーデータ
 */
OC9L00209.setDummyData = function(reservation) {
  // 予約情報
  $('#common-details-reservation-date').text(convertYYMMDDtoMMsDD(reservation.dtYoyaku));
  $('#common-details-reservation-time').text(convertHHMMtoHHcMM(reservation.tmYotei));
  $('#common-details-reservation-mokuteki').text(reservation.mokuteki);
  $('#common-details-reservation-status').text(reservation.status);
  $('#common-details-reservation-delivery-date').text(getMonthDayString(reservation.nosya));
  $('#common-details-reservation-delivery-time').text(getTimeString(reservation.nosya));
}

/**
 * HTMLの要素をエスケープする
 * @param {string} str - 対象文字列
 * @return {string} エスケープされた文字列
 */
function escapeHtml(str) {
  var character = {
    '&': '&amp;',
    '<': '&lt;',
    '>': '&gt;',
    '"': '&quot;'
  };

  return str.replace(/[&<>"]/g, function(chr) {
    return character[chr];
  });
}

/**
 * HTMLの要素をアンエスケープする
 * @param {string} str - 対象文字列
 * @return {string} アンエスケープされた文字列
 */
function unescapeHtml(str) {
  var div = document.createElement('div');
  div.innerHTML = str.replace(/</g, '&lt;')
                     .replace(/>/g, '&gt;')
                     .replace(/ /g, '&nbsp;')
                     .replace(/\r/g, '&#13;')
                     .replace(/\n/g, '&#10;');
  return div.textContent || div.innerText;
}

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
