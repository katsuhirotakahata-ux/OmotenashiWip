/**
 * @fileoverview 情報共通部品 - 車両情報関連で利用するJavaScript
 */

OC9L00207 = function() {
}

/**
 * 車両情報を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00207.setControllerPath = function(path) {
  OC9L00207.controllerPath = path;
}

/**
 * 車両情報を管理するコントローラへのパス
 */
OC9L00207.controllerPath = 'OC9L00207';

/**
 * 対象データの会社コード
 */
OC9L00207.kaisyaCd = '';

/**
 * 対象データの車両ID
 */
OC9L00207.vclCd = 0;

/**
 * 対象データの顧客ID
 */
OC9L00207.cstmrCd = 0;

/**
 * 車両情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00207.load = function(kaisyaCd, vclCd, cstmrCd) {
  OC9L00207.kaisyaCd = kaisyaCd;
  OC9L00207.vclCd = vclCd;
  OC9L00207.cstmrCd = cstmrCd;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00207.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd
    },
    success: function(data) {
      OC9L00207.setCar(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('車両情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * 車両情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00207.commit = function() {
  var dfd = jQuery.Deferred();
  var data = OC9L00207.getCar();
  var result = $.ajax({
    type: 'POST',
    url: OC9L00207.controllerPath + '/Commit',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function(msg) {
      if (msg == 'OK') {
        dfd.resolve();
      } else {
        console.error(msg);
        dfd.reject('車両情報の保存に失敗: ' + msg);
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('車両情報の保存に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * 車両情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00207.setReadOnly = function(readOnly) {
}

/**
 * 車両情報を画面に設定します。
 * @param {Object} data - 車両情報
 */
OC9L00207.setCar = function(data) {
  // TODO: ダミーじゃない処理を作成する
  var dummy = OC9L00207.getDummyData();
  OC9L00207.setDummyData(dummy);
}

/**
 * 車両情報を画面から取得します。
 * @return {Object} 車両情報
 */
OC9L00207.getCar = function() {
  var data = new Object();
  // TODO: ちゃんとした値を取得する
  return data;
}


/**
 * ダミーデータを取得
 * @return {Object} ダミーデータ
 */
OC9L00207.getDummyData = function() {
  // テスト用データを戻す
  var reservation = new Object();

  // 車両情報
  reservation.rikusi = '名古屋';
  reservation.syasyu = '330';
  reservation.gyotai = 'な';
  reservation.seiri = '7777';
  reservation.syamei = 'LS';
  reservation.color = '黒';
  reservation.frt = new Date(2014, 9, 22);

  return reservation;
}

/**
 * ダミーデータを画面に設定する
 * @param {Object} reservation - ダミーデータ
 */
OC9L00207.setDummyData = function(reservation) {
  // 車両情報
  $('#common-details-rikusi').text(reservation.rikusi);
  $('#common-details-syasyu').text(reservation.syasyu);
  $('#common-details-gyotai').text(reservation.gyotai);
  $('#common-details-seiri').text(reservation.seiri);
  $('#common-details-syamei').text(reservation.syamei);
  $('#common-details-color').text(reservation.color);
  $('#common-details-frt').text(getWarekiDateString(reservation.frt));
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
