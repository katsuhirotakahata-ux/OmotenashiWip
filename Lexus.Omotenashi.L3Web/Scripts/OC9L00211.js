/**
 * @fileoverview 情報共通部品 - 留意事項関連で利用するJavaScript
 */

OC9L00211 = function() {
}

/**
 * 留意事項を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00211.setControllerPath = function(path) {
  OC9L00211.controllerPath = path;
}

/**
 * 留意事項を管理するコントローラへのパス
 */
OC9L00211.controllerPath = 'OC9L00211';

/**
 * 対象データの会社コード
 */
OC9L00211.kaisyaCd = '';

/**
 * 対象データの車両ID
 */
OC9L00211.vclCd = 0;

/**
 * 対象データの顧客ID
 */
OC9L00211.cstmrCd = 0;

/**
 * 留意事項を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード(現状ではNULL固定)
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00211.load = function(kaisyaCd, tenpoCd, vclCd, cstmrCd) {
  OC9L00211.kaisyaCd = kaisyaCd;
  OC9L00211.vclCd = vclCd;
  OC9L00211.cstmrCd = cstmrCd;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00211.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd
    },
    success: function(data) {
      OC9L00211.setCautionList(data);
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
 * 留意事項を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00211.commit = function() {
  var dfd = jQuery.Deferred();
  var data = OC9L00211.getCautionList();
  var result = $.ajax({
    type: 'POST',
    url: OC9L00211.controllerPath + '/Commit',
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
 * 留意事項を画面に設定します。
 * @param {Object} data - 留意事項
 */
OC9L00211.setCautionList = function(data) {
  // TODO: ダミーじゃない処理を作成する
  var dummy = OC9L00211.getDummyData();
  OC9L00211.setDummyData(dummy);
  OC9L00211.adjustTabSize();
}

/**
 * 留意事項を画面から取得します。
 * @return {Object} 留意事項
 */
OC9L00211.getCautionList = function() {
  var data = new Object();
  // TODO: ちゃんとした値を取得する
  return data;
}

/**
 * タブサイズを調整する
 */
OC9L00211.adjustTabSize = function() {
  // 留意事項のタブサイズ調整
  var h = $('#tab-caution').innerHeight() - $('#tb1-1').outerHeight(true) - 11;
  $('#tc3-1').height(h);
  $('#tc3-2').height(h);
  $('#tc3-3').height(h);
  $('#tc3-4').height(h);
  $('#tc3-5').height(h);
  $('#tc3-6').height(h);
}

/**
 * 留意事項で選択されている行
 * @type {Object}
 */
var selectedCustomerDetailsCaution;

/**
 * 留意事項のリスト作成件数。
 * リストの行単位でユニークなIDを生成するために利用する
 * @type {number}
 */
var CustomerDetailsCautionListCount = 0;


$(function() {
  // タブの生成
  $('#tab-caution').tabs({ active: 5 });

  /**
   * 留意事項の全タブ選択時にデータ再構築
   */
  $('#tab-caution').tabs({
    beforeActivate: function(event, ui) {
      if (ui.newTab.index() == 5) {
        $('#common-details-caution-all').find('li').remove();
        $('#common-details-caution-welcome').find('li').each(function(index, li) {
          addCustomerDetailsCautionList('common-details-caution-all', getCustomerDetailsCautionFromLi($(li)));
        });
        $('#common-details-caution-in-store').find('li').each(function(index, li) {
          addCustomerDetailsCautionList('common-details-caution-all', getCustomerDetailsCautionFromLi($(li)));
        });
        $('#common-details-caution-forwarding').find('li').each(function(index, li) {
          addCustomerDetailsCautionList('common-details-caution-all', getCustomerDetailsCautionFromLi($(li)));
        });
        $('#common-details-caution-delivery').find('li').each(function(index, li) {
          addCustomerDetailsCautionList('common-details-caution-all', getCustomerDetailsCautionFromLi($(li)));
        });
        $('#common-details-caution-common').find('li').each(function(index, li) {
          addCustomerDetailsCautionList('common-details-caution-all', getCustomerDetailsCautionFromLi($(li)));
        });
      }
    }
  });

  /**
   * ウィンドウサイズ変更時に各要素のサイズを調整
   */
  $(window).on('load resize', function() {
    OC9L00211.adjustTabSize();
  });

  /**
   * 留意事項の出迎え工程に行を追加する
   */
  $('.common-details-caution-welcome-add').click(function() {
    var caution = new Object();
    caution.content = '';
    caution.proc = PROC_TYPE.WELCOME;
    addCustomerDetailsCaution(caution);
  });

  /**
   * 留意事項の出迎え工程で行を削除する
   */
  $('.common-details-caution-welcome-delete').click(function() {
    if (selectedCustomerDetailsCaution != null &&
        selectedCustomerDetailsCaution.proc == PROC_TYPE.WELCOME) {
      var li = $('#' + selectedCustomerDetailsCaution.id);
      li.remove();
      selectedCustomerDetailsCaution = null;
      if ($('#common-details-caution-welcome').find('li').length == 0) {
        $('#tb3-1').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });

  /**
   * 留意事項の店内工程に行を追加する
   */
  $('.common-details-caution-in-store-add').click(function() {
    var caution = new Object();
    caution.content = '';
    caution.proc = PROC_TYPE.IN_STORE;
    addCustomerDetailsCaution(caution);
  });

  /**
   * 留意事項の店内工程で行を削除する
   */
  $('.common-details-caution-in-store-delete').click(function() {
    if (selectedCustomerDetailsCaution != null &&
        selectedCustomerDetailsCaution.proc == PROC_TYPE.IN_STORE) {
      var li = $('#' + selectedCustomerDetailsCaution.id);
      li.remove();
      selectedCustomerDetailsCaution = null;
      if ($('#common-details-caution-in-store').find('li').length == 0) {
        $('#tb3-2').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });

  /**
   * 留意事項の回送工程に行を追加する
   */
  $('.common-details-caution-forwarding-add').click(function() {
    var caution = new Object();
    caution.content = '';
    caution.proc = PROC_TYPE.FORWARDING;
    addCustomerDetailsCaution(caution);
  });

  /**
   * 留意事項の回送工程で行を削除する
   */
  $('.common-details-caution-forwarding-delete').click(function() {
    if (selectedCustomerDetailsCaution != null &&
        selectedCustomerDetailsCaution.proc == PROC_TYPE.FORWARDING) {
      var li = $('#' + selectedCustomerDetailsCaution.id);
      li.remove();
      selectedCustomerDetailsCaution = null;
      if ($('#common-details-caution-forwarding').find('li').length == 0) {
        $('#tb3-3').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });

  /**
   * 留意事項の引渡し工程に行を追加する
   */
  $('.common-details-caution-delivery-add').click(function() {
    var caution = new Object();
    caution.content = '';
    caution.proc = PROC_TYPE.DELIVERY;
    addCustomerDetailsCaution(caution);
  });

  /**
   * 留意事項の引渡し工程で行を削除する
   */
  $('.common-details-caution-delivery-delete').click(function() {
    if (selectedCustomerDetailsCaution != null &&
        selectedCustomerDetailsCaution.proc == PROC_TYPE.DELIVERY) {
      var li = $('#' + selectedCustomerDetailsCaution.id);
      li.remove();
      selectedCustomerDetailsCaution = null;
      if ($('#common-details-caution-delivery').find('li').length == 0) {
        $('#tb3-4').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });

  /**
   * 留意事項の共通工程に行を追加する
   */
  $('.common-details-caution-common-add').click(function() {
    var caution = new Object();
    caution.content = '';
    caution.proc = PROC_TYPE.COMMON;
    addCustomerDetailsCaution(caution);
  });

  /**
   * 留意事項の共通工程で行を削除する
   */
  $('.common-details-caution-common-delete').click(function() {
    if (selectedCustomerDetailsCaution != null &&
        selectedCustomerDetailsCaution.proc == PROC_TYPE.COMMON) {
      var li = $('#' + selectedCustomerDetailsCaution.id);
      li.remove();
      selectedCustomerDetailsCaution = null;
      if ($('#common-details-caution-common').find('li').length == 0) {
        $('#tb3-5').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });
});

/**
 * ダミーデータを取得
 * @return {Object} ダミーデータ
 */
OC9L00211.getDummyData = function() {
  // テスト用データを戻す
  var reservation = new Object();

  // 留意事項
  reservation.caution = new Array();
  var cautionData =
    '出迎え,ドア開け禁止;' +
    '店内,キッズルーム優先;' +
    '回送,土足禁止;' +
    '回送,ドラレコ有り;' +
    '引渡し,支払いは、会社付;' +
    '引渡し,お見送り禁止;' +
    '共通,お名前禁止;';
  var cautions = cautionData.split(';');
  for (var i = 0; i < cautions.length; i++) {
    var items = cautions[i].split(',');
    if (items.length > 1) {
      var caution = new Object();
      caution.proc = items[0];
      caution.content = items[1];
      reservation.caution.push(caution);
    }
  }

  return reservation;
}

/**
 * ダミーデータを画面に設定する
 * @param {Object} reservation - ダミーデータ
 */
OC9L00211.setDummyData = function(reservation) {
  // 留意事項
  $('#tb3-1').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb3-2').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb3-3').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb3-4').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb3-5').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb3-6').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#common-details-caution-welcome').find('li').remove();
  $('#common-details-caution-in-store').find('li').remove();
  $('#common-details-caution-forwarding').find('li').remove();
  $('#common-details-caution-delivery').find('li').remove();
  $('#common-details-caution-common').find('li').remove();
  $('#common-details-caution-all').find('li').remove();
  for (var i = 0; i < reservation.caution.length; i++) {
    addCustomerDetailsCaution(reservation.caution[i]);
  }
}

/**
 * 留意事項に行を追加する
 * @param {Object} caution - 留意事項
 */
function addCustomerDetailsCaution(caution) {
  switch (caution.proc) {
    case PROC_TYPE.WELCOME:
      $('#tb3-1').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsCautionList('common-details-caution-welcome', caution);
      break;
    case PROC_TYPE.IN_STORE:
      $('#tb3-2').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsCautionList('common-details-caution-in-store', caution);
      break;
    case PROC_TYPE.FORWARDING:
      $('#tb3-3').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsCautionList('common-details-caution-forwarding', caution);
      break;
    case PROC_TYPE.DELIVERY:
      $('#tb3-4').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsCautionList('common-details-caution-delivery', caution);
      break;
    case PROC_TYPE.COMMON:
      $('#tb3-5').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsCautionList('common-details-caution-common', caution);
      break;
  }
  $('#tb3-6').addClass(DATA_EXSITS_TAB_CLASS);
  addCustomerDetailsCautionList('common-details-caution-all', caution);
}

/**
 * 指定された工程の留意事項に行を追加する
 * @param {string} listId - 指定工程の留意事項リストを示すID
 * @param {Object} caution - 留意事項
 */
function addCustomerDetailsCautionList(listId, caution) {
  CustomerDetailsCautionListCount++;
  var id = 'CustomerDetailsCautioRow' + CustomerDetailsCautionListCount;
  var li = $('<li></li>');
  li.attr('id', id);
  if (listId == 'common-details-caution-all') {
    li.text(caution.content);
  } else {
    var input = $('<input type="text" />');
    input.addClass('common-details-caution-content');
    input.val(caution.content);
    li.append(input);
    var input2 = $('<input type="hidden" />');
    input2.val(caution.proc);
    li.append(input2);
    li.on('click', CustomerDetailsCautionRowClick);
  }
  $('#' + listId).append(li);
}

/**
 * 留意事項の一行から留意事項情報を取得する
 * @param {Element} li - 留意事項の一行
 * @return {Object} 留意事項情報
 */
function getCustomerDetailsCautionFromLi(li) {
  var caution = new Object();
  caution.id = li.attr('id');
  caution.content = li.find('input').eq(0).val();
  caution.proc = li.find('input').eq(1).val();
  return caution;
}

/**
 *  留意事項の行をクリック（選択）する
 * @this {tr}
 */
function CustomerDetailsCautionRowClick() {
  $(this).addClass(SELECTED_LIST_ROW);
  var caution = getCustomerDetailsCautionFromLi($(this));
  if (selectedCustomerDetailsCaution != null && selectedCustomerDetailsCaution.id != caution.id) {
    $('#' + selectedCustomerDetailsCaution.id).removeClass(SELECTED_LIST_ROW);
  }
  selectedCustomerDetailsCaution = caution;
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
