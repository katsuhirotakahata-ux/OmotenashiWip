/**
 * @fileoverview 情報共通部品 - eケア情報関連で利用するJavaScript
 */

OC9L00208 = function() {
}

/**
 * eケア情報を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00208.setControllerPath = function(path) {
  OC9L00208.controllerPath = path;
}

/**
 * eケア情報を管理するコントローラへのパス
 */
OC9L00208.controllerPath = 'OC9L00208';

/**
 * 対象データの会社コード
 */
OC9L00208.kaisyaCd = '';

/**
 * 対象データの車両ID
 */
OC9L00208.vclCd = 0;

/**
 * 対象データの顧客ID
 */
OC9L00208.cstmrCd = 0;

/**
 * eケア情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00208.load = function(kaisyaCd, vclCd, cstmrCd) {
  OC9L00208.kaisyaCd = kaisyaCd;
  OC9L00208.vclCd = vclCd;
  OC9L00208.cstmrCd = cstmrCd;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00208.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd
    },
    success: function(data) {
      OC9L00208.setECare(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('eケア情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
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
 * eケア情報を画面に設定します。
 * @param {Object} data - eケア情報
 */
OC9L00208.setECare = function(data) {
  // TODO: ダミーじゃない処理を作成する
  var dummy = OC9L00208.getDummyData();
  OC9L00208.setDummyData(dummy);
}

/**
 * eケア情報を画面から取得します。
 * @return {Object} eケア情報
 */
OC9L00208.getECare = function() {
  var data = new Object();
  // TODO: ちゃんとした値を取得する
  return data;
}

/**
 * ダミーデータを取得
 * @return {Object} ダミーデータ
 */
OC9L00208.getDummyData = function() {
  // テスト用データを戻す
  var reservation = new Object();

  // eケア
  reservation.ecare = new Array();
  var ecare1 = new Object();
  ecare1.content = 'ウォッシャー残量不足';
  ecare1.date = '2016/07/18';
  ecare1.status = '';
  reservation.ecare.push(ecare1);

  var ecare2 = new Object();
  ecare2.content = '後席の内部センサ故障';
  ecare2.date = '2016/07/21';
  ecare2.status = '連絡済';
  reservation.ecare.push(ecare2);

  return reservation;
}

/**
 * ダミーデータを画面に設定する
 * @param {Object} reservation - ダミーデータ
 */
OC9L00208.setDummyData = function(reservation) {

  // eケア
  $('#common-details-ecare').find('tr:gt(0)').remove();
  for (var i = 0; i < reservation.ecare.length; i++) {
    addCustomerDetailsEcare(reservation.ecare[i]);
  }
}

/**
 * eケアのリストに行を追加する
 * @param {Object} ecare - eケア情報
 */
function addCustomerDetailsEcare(ecare) {
  var tr = $('<tr></tr>');
  tr.append(createTextCol(null, ecare.content));
  tr.append(createTextCol(null, ecare.date));
  tr.append(createTextCol(null, ecare.status));
  $('#common-details-ecare').append(tr);
}

/**
 * テキスト表示の列を生成する
 * @param {string} className - 設定するクラス名
 * @param {string} value - 設定する値
 * @return {Element} 生成した列要素
 */
function createTextCol(className, value) {
  var td = $('<td></td>');
  if (className) {
    td.addClass(className);
  }
  td.text(value);
  return td;
}

/**
 * テキスト入力の列を生成する
 * @param {string} className - 設定するクラス名
 * @param {string} value - 設定する値
 * @param {boolean} readonly - 読み取り専用
 * @param {Function} fn - 値変更時のコールバック関数
 * @return {Element} 生成した列要素
 */
function createInputTextCol(className, value, readonly, fn) {
  var text = $('<input type=text />');
  if (className) {
    text.addClass(className);
  }
  text.val(unescapeHtml(value));
  if (readonly) {
    text.attr('readonly', true);
  }
  if (fn) {
    text.change(fn);
  }
  var td = $('<td></td>');
  td.append(text);
  return td;
}

/**
 * チェック入力の列を生成する
 * @param {string} className - 設定するクラス名
 * @param {boolean} value - 設定する値
 * @return {Element} 生成した列要素
 */
function createInputCheckCol(className, value) {
  var check = $('<input type=checkbox />');
  if (className) {
    check.addClass(className);
  }
  var td = $('<td></td>');
  td.append(check);
  return td;
}

/**
 * 関係選択の列を生成する
 * @param {string} className - 設定するクラス名
 * @param {string} value - 設定する値
 * @return {Element} 生成した列要素
 */
function createSelectRelationCol(className, value) {
  var select = $('<select size="1"></select>');
  if (className) {
    select.addClass(className);
  }
  var options = ['本人', '配偶者', 'お子様', 'ご両親', 'ご友人', 'その他'];
  for (var i = 0; i < options.length; i++) {
    if (options[i] == value) {
      select.append($('<option selected>' + options[i] + '</option>'));
    } else {
      select.append($('<option>' + options[i] + '</option>'));
    }
  }
  var td = $('<td></td>');
  td.append(select);
  return td;
}

/**
 * 日付選択の列を生成する
 * @param {string} trId - 行のID
 * @param {string} className - 設定するクラス名
 * @param {string} value - 設定する値
 * @param {Function} fn - 値変更時のコールバック関数
 * @return {Element} 生成した列要素
 */
function createSelectDateCol(trId, className, value, fn) {
  var text = $('<input type="text" readonly="readonly" />');
  text.attr('id', trId + 'date');
  text.addClass('day-picker');
  if (className) {
    text.addClass(className);
  }
  if (fn) {
    text.change(fn);
  }
  text.val(value);
  var td = $('<td></td>');
  td.append(text);
  return td;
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
