/**
 * @fileoverview 情報共通部品 - お客様情報関連で利用するJavaScript
 */

OC9L00206 = function() {
}

/**
 * お客様情報を管理するコントローラへのパスを設定します。
 */
OC9L00206.setControllerPath = function(path) {
  OC9L00206.controllerPath = path;
}

/**
 * お客様情報を管理するコントローラへのパス
 */
OC9L00206.controllerPath = 'OC9L00206';

/**
 * 対象データの会社コード
 */
OC9L00206.kaisyaCd = '';

/**
 * 対象データの車両ID
 */
OC9L00206.vclCd = 0;

/**
 * 対象データの顧客ID
 */
OC9L00206.cstmrCd = 0;

/**
 * 対象データの来店通知ID
 */
OC9L00206.rttCd = 0;

/**
 * お客様情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {number} rttCd - 来店通知ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00206.load = function(kaisyaCd, vclCd, cstmrCd, rttCd) {
  OC9L00206.kaisyaCd = kaisyaCd;
  OC9L00206.vclCd = vclCd;
  OC9L00206.cstmrCd = cstmrCd;
  OC9L00206.rttCd = rttCd;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00206.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd,
      'rttCd': rttCd
    },
    success: function(data) {
      OC9L00206.setPerson(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('留意事項の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * お客様情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00206.commit = function() {
  var dfd = jQuery.Deferred();
  var data = OC9L00206.getPerson();
  var result = $.ajax({
    type: 'POST',
    url: OC9L00206.controllerPath + '/Commit',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function(msg) {
      if (msg == 'OK') {
        dfd.resolve();
      } else {
        console.error(msg);
        dfd.reject('留意事項の保存に失敗: ' + msg);
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('留意事項の保存に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * お客様情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00206.setReadOnly = function(readOnly) {
}

/**
 * お客様情報を画面に設定します。
 * @param {Object} data - お客様情報
 */
OC9L00206.setPerson = function(data) {
  OC9L00206.adjustTabSize();
}

/**
 * お客様情報を画面から取得します。
 * @return {Object} お客様情報
 */
OC9L00206.getPerson = function() {
  var data = new Object();
  return data;
}

/**
 * タブサイズを調整する
 */
OC9L00206.adjustTabSize = function() {
  // お客様情報のタブサイズ調整
  var h = $('#tab-okyaku').innerHeight() - $('#tb1-1').outerHeight(true) - 11;
  $('#tc1-1').height(h);
  $('#tc1-2').height(h);
  $('#tc1-3').height(h);
  $('#tc1-4').height(h);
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

/* =============================================================== */
/* お客様情報に関連した処理                                        */
/* =============================================================== */




/**
 * お客様情報のご家族で選択されているご家族情報
 * @type {Object}
 */
var selectedCustomerDetailsFamily;

/**
 * お客様情報のご家族のリスト作成件数。
 * リストの行単位でユニークなIDを生成するために利用する
 * @type {number}
 */
var CustomerDetailsFamilyListCount = 0;

$(function() {
  // タブの生成
  $('#tab-okyaku').tabs();

  /**
   * ウィンドウサイズ変更時に各要素のサイズを調整
   */
  $(window).on('load resize', function() {
    OC9L00206.adjustTabSize();
  });

  /**
   * お客様情報のご家族に行を追加する
   */
  $('.common-details-family-add').click(function() {
    var family = new Object();
    family.name = '';
    family.relation = '本人';
    family.event = '';
    family.date = getCurrentDateString();
    addCustomerDetailsFamily(family);
  });

  /**
   * お客様情報のご家族で行を削除する
   */
  $('.common-details-family-delete').click(function() {
    if (selectedCustomerDetailsFamily != null) {
      var tr = $('#' + selectedCustomerDetailsFamily.id);
      tr.remove();
      selectedCustomerDetailsFamily = null;
      updateBirthdayMark();
    }
  });
});

/**
 * 予約詳細ダイアログの初期化
 */
function initDetailsDialog() {
  $('#tab-okyaku').tabs('option', 'active', 0);
  $('#tab-todo').tabs('option', 'active', 4);
  $('#tab-caution').tabs('option', 'active', 5);
}

/**
 * ダミーデータを取得
 * @return {Object} ダミーデータ
 */
OC9L00206.getDummyData = function() {
  // テスト用データを戻す
  var reservation = new Object();
  // お客様情報
  reservation.meigininKana = 'ｻﾄｳﾀﾛｳ';
  reservation.meiginin = '佐藤 太郎';
  reservation.siyousyaKana = 'ｻﾄｳﾀﾛｳ';
  reservation.siyousya = '佐藤 太郎';
  reservation.kounyuTenpo = '星が丘';
  reservation.staff = '山田（斎藤）';
  reservation.meka = '田島';
  reservation.tel = '090-000-000';

  // ご家族
  reservation.gokazoku = new Array();
  var family1 = new Object();
  family1.name = '佐藤 太郎';
  family1.relation = '本人';
  family1.event = '誕生日';
  family1.date = '1977' + getCurrentDateString().substr(4);
  reservation.gokazoku.push(family1);

  var family2 = new Object();
  family2.name = '佐藤 花子';
  family2.relation = '配偶者';
  family2.event = '誕生日';
  family2.date = '1988/08/08';
  reservation.gokazoku.push(family2);

  var family3 = new Object();
  family3.name = '佐藤 太郎';
  family3.relation = '本人';
  family3.event = '結婚記念日';
  family3.date = '2001/01/01';
  reservation.gokazoku.push(family3);

  // 購入履歴
  reservation.purchase = new Array();

  // 来店履歴
  reservation.visit = new Array();

  return reservation;
}

/**
 * ダミーデータを画面に設定する
 * @param {Object} reservation - ダミーデータ
 */
OC9L00206.setDummyData = function(reservation) {
  // お客様情報
  $('#tb1-1').addClass(DATA_EXSITS_TAB_CLASS);
  $('#common-details-meiginin-kana').text(reservation.meigininKana);
  $('#common-details-meiginin').text(reservation.meiginin);
  $('#common-details-siyousya-kana').text(reservation.siyousyaKana);
  $('#common-details-siyousya').text(reservation.siyousya);
  $('#common-details-kounyu-tenpo').text(reservation.kounyuTenpo);
  var staff = '';
  if (reservation.tanto) {
    staff += 'SC: ' + reservation.tanto + '<br />';
  }
  if (reservation.meka) {
    staff += 'サービス: ' + reservation.meka + '<br />';
  }
  $('#common-details-staff').html(staff);
  $('#common-details-tel').text(reservation.tel);

  // ご家族
  $('#tb1-2').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#common-details-family-list').find('tr:gt(0)').remove();
  if (reservation.gokazoku.length > 0) {
    $('#tb1-2').addClass(DATA_EXSITS_TAB_CLASS);
  }
  for (var i = 0; i < reservation.gokazoku.length; i++) {
    addCustomerDetailsFamily(reservation.gokazoku[i]);
  }

  // 購入履歴
  $('#tb1-3').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#common-details-purchase-list').find('tr:gt(0)').remove();
  if (reservation.purchase.length > 0) {
    $('#tb1-3').addClass(DATA_EXSITS_TAB_CLASS);
  }
  for (var i = 0; i < reservation.purchase.length; i++) {
    addCustomerDetailsPurchase(reservation.purchase[i]);
  }

  // 来店履歴
  $('#tb1-4').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#common-details-visit-list').find('tr:gt(0)').remove();
  if (reservation.visit.length > 0) {
    $('#tb1-4').addClass(DATA_EXSITS_TAB_CLASS);
  }
  for (var i = 0; i < reservation.visit.length; i++) {
    addCustomerDetailsVisit(reservation.visit[i]);
  }
}

/**
 * お客様情報のご家族のリストに行を追加する
 * @param {Object} family - ご家族情報
 */
function addCustomerDetailsFamily(family) {
  CustomerDetailsFamilyListCount++;
  var trId = 'CustomerDetailsFamilyRow' + CustomerDetailsFamilyListCount;
  var tr = $('<tr></tr>');
  tr.attr('id', trId);
  tr.append(createInputTextCol('common-details-family-name', family.name));
  tr.append(createSelectRelationCol('common-details-family-relation', family.relation));
  tr.append(createInputTextCol('common-details-family-event', family.event, false, function() { updateBirthdayMark(); }));
  tr.append(createSelectDateCol(trId, 'common-details-family-date', family.date, function() { updateBirthdayMark(); }));
  tr.on('click', CustomerDetailsFamilyRowClick);
  $('#common-details-family-list').append(tr);
  $('#' + trId + 'date').datepicker({
    showWeek: false,
    showMonth: false
  });
}

/**
 * お客様情報のご家族のリストの一行からご家族情報を取得する
 * @param {Element} tr - お客様情報のご家族のリストの一行
 * @return {Object} ご家族情報
 */
function getCustomerDetailsFamilyFromTr(tr) {
  var cells = tr.children();
  var family = new Object();
  family.id = tr.attr('id');
  family.name = escapeHtml(cells.eq(0).find('input').eq(0).val());
  family.relation = cells.eq(1).find('select').eq(0).val();
  family.event = escapeHtml(cells.eq(2).find('input').eq(0).val());
  family.date = cells.eq(3).find('input').eq(0).val();
  return family;
}

/**
 * お客様情報のご家族で行をクリック（選択）する
 * @this {tr}
 */
function CustomerDetailsFamilyRowClick() {
  $(this).addClass(SELECTED_LIST_ROW);
  var family = getCustomerDetailsFamilyFromTr($(this));
  if (selectedCustomerDetailsFamily != null && selectedCustomerDetailsFamily.id != family.id) {
    $('#' + selectedCustomerDetailsFamily.id).removeClass(SELECTED_LIST_ROW);
  }
  selectedCustomerDetailsFamily = family;
}

/**
 * 誕生日マークの表示を更新する
 */
function updateBirthdayMark() {
  if (isBirthdayWithinOneWeek()) {
    $('#common-details-birthday').removeClass(HIDE_BIRTHDAY_MARK);
  } else {
    $('#common-details-birthday').addClass(HIDE_BIRTHDAY_MARK);
  }
}

/**
 * 一週間以内に誕生日があるか判定する
 * @return {boolean} 一週間以内に誕生日がある場合は true
 */
function isBirthdayWithinOneWeek() {
  var re = false;
  $('#common-details-family-list').find('tr:gt(0)').each(function(index, tr) {
    var family = getCustomerDetailsFamilyFromTr($(tr));
    if (family.event == '誕生日') {
      if (isWithinOneWeek(family.date)) {
        re = true;
      }
    }
  });
  return re;
}

/**
 * 一週間以内か判定する
 * @param {string} date - 判定する日付
 * @return {boolean} 一週間以内の場合は true
 */
function isWithinOneWeek(date) {
  var ndt = new Date();
  var bdt = new Date(date);
  var nd = new Date(ndt.getFullYear(), ndt.getMonth(), ndt.getDate());
  var bd = new Date(ndt.getFullYear(), bdt.getMonth(), bdt.getDate());
  if (nd.getMonth() == 0 && bd.getMonth() == 11) {
    bd.setFullYear(bd.getFullYear() - 1);
  }
  if (bd - nd < -ONE_WEEK_MILLISECONDS) {
    bd.setFullYear(bd.getFullYear() + 1);
  }
  if (bd - nd <= ONE_WEEK_MILLISECONDS) {
    return true;
  }
  return false;
}

/**
 * 購入履歴のリストに行を追加する
 * @param {Object} purchase - 購入履歴情報
 */
function addCustomerDetailsPurchase(purchase) {
  var tr = $('<tr></tr>');
  tr.append(createTextCol(null, purchase.date));
  tr.append(createTextCol(null, purchase.content));
  $('#common-details-purchase-list').append(tr);
}

/**
 * 来店履歴のリストに行を追加する
 * @param {Objet} visit - 来店履歴情報
 */
function addCustomerDetailsVisit(visit) {
  var tr = $('<tr></tr>');
  tr.append(createTextCol(null, visit.date));
  tr.append(createTextCol(null, visit.mokuteki));
  $('#common-details-visit-list').append(tr);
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
