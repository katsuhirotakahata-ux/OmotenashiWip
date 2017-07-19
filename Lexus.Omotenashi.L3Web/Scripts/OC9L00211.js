/**
 * @fileoverview 情報共通部品 - 留意事項関連で利用するJavaScript
 */

OC9L00211 = function() {
};

/**
 * 留意事項を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00211.setControllerPath = function(path) {
  OC9L00211.controllerPath = path;
};

/**
 * 留意事項を管理するコントローラへのパス
 */
OC9L00211.controllerPath = 'OC9L00211';

/**
 * 対象データの会社コード
 */
OC9L00211.kaisyaCd = '';

/**
 * 対象データの店舗コード
 */
OC9L00211.tenpoCd = '';

/**
 * 対象データの車両ID
 */
OC9L00211.vclCd = 0;

/**
 * 対象データの顧客ID
 */
OC9L00211.cstmrCd = 0;

/**
 * ストール予約メモを取得する日付
 */
OC9L00211.yoyakuDate = new Date();

/**
 * データが更新されたか管理するフラグ
 */
OC9L00211.changed = false;

/**
 * 留意事項で選択されている行
 * @type {Object}
 */
OC9L00211.selectedRow = null;

/**
 * 留意事項のリスト作成件数。
 * リストの行単位でユニークなIDを生成するために利用する
 * @type {number}
 */
OC9L00211.rowCount = 0;

/**
 * 留意事項を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {string} yoyakuDate - ストール予約メモを取得する日付(未指定の場合は当日)
 * @param {string} tabName - 初期状態で表示するタブ名
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00211.load = function(kaisyaCd, tenpoCd, vclCd, cstmrCd, yoyakuDate, tabName) {
  OC9L00211.kaisyaCd = kaisyaCd;
  OC9L00211.tenpoCd = tenpoCd;
  OC9L00211.vclCd = vclCd;
  OC9L00211.cstmrCd = cstmrCd;
  OC9L00211.setYoyakuDate(yoyakuDate);
  OC9L00211.activeTab(tabName);
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00211.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd,
      'date': OC9L00211.getYoyakuDateString()
    },
    success: function(data) {
      OC9L00211.setCautionList(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('留意事項の読み込みに失敗: ' + OC9L00211.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
};

/**
 * 留意事項を設定します。
 * @param {object} data - 留意事項情報
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {string} yoyakuDate - ストール予約メモを取得する日付(未指定の場合は当日)
 * @param {string} tabName - 初期状態で表示するタブ名
 */
OC9L00211.setData = function(data, kaisyaCd, tenpoCd, vclCd, cstmrCd, yoyakuDate, tabName) {
  OC9L00211.kaisyaCd = kaisyaCd;
  OC9L00211.tenpoCd = tenpoCd;
  OC9L00211.vclCd = vclCd;
  OC9L00211.cstmrCd = cstmrCd;
  OC9L00211.setYoyakuDate(yoyakuDate);
  OC9L00211.activeTab(tabName);

  OC9L00211.setCautionList(data);
};

/**
 * 留意事項を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00211.commit = function() {
  OC9L00211.closeDialog();
  var dfd = new jQuery.Deferred();
  if (OC9L00211.changed) {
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
        dfd.reject('留意事項の保存に失敗: ' + OC9L00211.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      }
    });
  } else {
    dfd.resolve();
  }
  return dfd.promise();
};

/**
 * ストール予約メモの取得基準となる予約日を設定します。
 * @param {string} yoyaku - 予約日
 */
OC9L00211.setYoyakuDate = function(yoyaku) {
  if (yoyaku) {
    if (typeof (yoyaku) == 'string') {
      if (yoyaku.length == 8) {
        OC9L00211.yoyakuDate = new Date(
          yoyaku.substr(0, 4) + '/' + yoyaku.substr(4, 2) + '/' + yoyaku.substr(6, 2));
      } else {
        OC9L00211.yoyakuDate = new Date(yoyaku);
      }
    } else {
      OC9L00211.yoyakuDate = new Date(yoyaku);
    }
  }
};

/**
 * ストール予約メモの取得基準となる予約日を文字列で取得します。
 * @return {string} 予約日
 */
OC9L00211.getYoyakuDateString = function() {
  var text = '';
  text += OC9L00211.yoyakuDate.getFullYear() + '/';
  text += ('0' + (OC9L00211.yoyakuDate.getMonth() + 1)).slice(-2) + '/';
  text += ('0' + OC9L00211.yoyakuDate.getDate()).slice(-2);
  return text;
};

/**
 * 重要メモダイアログを開きます。
 */
OC9L00211.openDialog = function() {
  $('#OC9L00211-Important-notes-dialog').dialog('open');
  OC9L00211.adjustMemoTabSize();
  if ($('#OC9L00211-memo-tb1').hasClass(OC9L00211.DATA_EXSITS_TAB_CLASS)) {
    $('#OC9L00211-memo-tab').tabs({ active: 0 });
  } else if ($('#OC9L00211-memo-tb2').hasClass(OC9L00211.DATA_EXSITS_TAB_CLASS)) {
    $('#OC9L00211-memo-tab').tabs({ active: 1 });
  }
  OC9L00211.timerId = setInterval(OC9L00211.checkDialogVisible, 1000);
};

/**
 * 重要メモダイアログを閉じます。
 */
OC9L00211.closeDialog = function() {
  $('#OC9L00211-Important-notes-dialog').dialog('close');
  if (OC9L00211.timerId != null) {
    clearInterval(OC9L00211.timerId);
    OC9L00211.timerId = null;
  }
};

/**
 * 重要メモダイアログ非表示監視のタイマーID
 */
OC9L00211.timerId = null;

/**
 * 重要メモダイアログ非表示監視処理
 */
OC9L00211.checkDialogVisible = function() {
  if ($('#OC9L00211-tab').is(':hidden')) {
    OC9L00211.closeDialog();
  }
};

/**
 * 留意事項を画面に設定します。
 * @param {Object} data - 留意事項
 */
OC9L00211.setCautionList = function(data) {
  OC9L00211.clearCautionList();
  for (var i = 0; i < data.cautionList.length; i++) {
    OC9L00211.addCaution(data.cautionList[i]);
  }
  OC9L00211.changed = false;
  OC9L00211.adjustTabSize();

  if (data.zyuyoMemo || data.smbMemo) {
    $('.OC9L00211-Important-notes').show();
    if (data.zyuyoMemo) {
      $('#OC9L00211-memo-tc1').text(data.zyuyoMemo);
      $('#OC9L00211-memo-tb1').addClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
    } else {
      $('#OC9L00211-memo-tc1').text('');
      $('#OC9L00211-memo-tb1').removeClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
    }
    if (data.smbMemo) {
      $('#OC9L00211-memo-tc2').text(data.smbMemo);
      $('#OC9L00211-memo-tb2').addClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
    } else {
      $('#OC9L00211-memo-tc2').text('');
      $('#OC9L00211-memo-tb2').removeClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
    }
  } else {
    $('.OC9L00211-Important-notes').hide();
  }
};

/**
 * 留意事項を画面から取得します。
 * @return {Object} 留意事項
 */
OC9L00211.getCautionList = function() {
  var data = new Object();
  data.kaisyaCd = OC9L00211.kaisyaCd;
  data.tenpoCd = OC9L00211.tenpoCd;
  data.vclCd = OC9L00211.vclCd;
  data.cstmrCd = OC9L00211.cstmrCd;

  data.cautionList = new Array();
  $('#OC9L00211-welcome').find('li').each(function(index, li) {
    data.cautionList.push(OC9L00211.getCautionFromLi($(li)));
  });
  $('#OC9L00211-in-store').find('li').each(function(index, li) {
    data.cautionList.push(OC9L00211.getCautionFromLi($(li)));
  });
  $('#OC9L00211-forwarding').find('li').each(function(index, li) {
    data.cautionList.push(OC9L00211.getCautionFromLi($(li)));
  });
  $('#OC9L00211-delivery').find('li').each(function(index, li) {
    data.cautionList.push(OC9L00211.getCautionFromLi($(li)));
  });
  $('#OC9L00211-common').find('li').each(function(index, li) {
    data.cautionList.push(OC9L00211.getCautionFromLi($(li)));
  });

  return data;
};

/**
 * データが存在することを示すクラス名
 * @const {string}
 */
OC9L00211.DATA_EXSITS_TAB_CLASS = 'data-exists-tab';

/**
 * 選択されたリストの行であることを示すクラス名
 * @const {string}
 */
OC9L00211.SELECTED_LIST_ROW = 'common-details-selected-list-row';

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
 * 工程コード
 * @enum {string}
 */
OC9L00211.PROC_CODE = {
  /**
   * 出迎え
   */
  WELCOME: '1',

  /**
   * 店内
   */
  IN_STORE: '2',

  /**
   * 回送
   */
  FORWARDING: '3',

  /**
   * 引渡し
   */
  DELIVERY: '4',

  /**
   * 共通
   */
  COMMON: '5',

  /**
   * 全て
   */
  ALL: '9'
};

/**
 * 工程名
 * @enum {string}
 */
OC9L00211.PROC_NAME = {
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
 * 工程名を取得します。
 * @param {string} code - 工程コード
 * @return {string} 工程名
 */
OC9L00211.getProcName = function(code) {
  switch (code) {
    case OC9L00211.PROC_CODE.WELCOME:
      return OC9L00211.PROC_NAME.WELCOME;
    case OC9L00211.PROC_CODE.IN_STORE:
      return OC9L00211.PROC_NAME.IN_STORE;
    case OC9L00211.PROC_CODE.FORWARDING:
      return OC9L00211.PROC_NAME.FORWARDING;
    case OC9L00211.PROC_CODE.DELIVERY:
      return OC9L00211.PROC_NAME.DELIVERY;
    case OC9L00211.PROC_CODE.COMMON:
      return OC9L00211.PROC_NAME.COMMON;
    case OC9L00211.PROC_CODE.ALL:
      return OC9L00211.PROC_NAME.ALL;
    default:
      return code;
  }
};

/**
 * 工程コードを取得します。
 * @param {string} name - 工程名
 * @return {string} 工程コード
 */
OC9L00211.getProcCode = function(name) {
  switch (name) {
    case OC9L00211.PROC_NAME.WELCOME:
      return OC9L00211.PROC_CODE.WELCOME;
    case OC9L00211.PROC_NAME.IN_STORE:
      return OC9L00211.PROC_CODE.IN_STORE;
    case OC9L00211.PROC_NAME.FORWARDING:
      return OC9L00211.PROC_CODE.FORWARDING;
    case OC9L00211.PROC_NAME.DELIVERY:
      return OC9L00211.PROC_CODE.DELIVERY;
    case OC9L00211.PROC_NAME.COMMON:
      return OC9L00211.PROC_CODE.COMMON;
    case OC9L00211.PROC_NAME.ALL:
      return OC9L00211.PROC_CODE.ALL;
    default:
      return name;
  }
};

/**
 * 工程に対応したタブIDを取得します
 * @param {string} proc - 工程コード
 * @return {string} タブID
 */
OC9L00211.getProcTabId = function(proc) {
  switch (proc) {
    case OC9L00211.PROC_CODE.WELCOME:
      return 'OC9L00211-tb1';
    case OC9L00211.PROC_CODE.IN_STORE:
      return 'OC9L00211-tb2';
    case OC9L00211.PROC_CODE.FORWARDING:
      return 'OC9L00211-tb3';
    case OC9L00211.PROC_CODE.DELIVERY:
      return 'OC9L00211-tb4';
    case OC9L00211.PROC_CODE.COMMON:
      return 'OC9L00211-tb5';
    case OC9L00211.PROC_CODE.ALL:
      return 'OC9L00211-tb6';
    default:
      return proc;
  }
};

/**
 * 工程に対応したリストIDを取得します
 * @param {string} proc - 工程コード
 * @return {string} リストID
 */
OC9L00211.getProcListId = function(proc) {
  switch (proc) {
    case OC9L00211.PROC_CODE.WELCOME:
      return 'OC9L00211-welcome';
    case OC9L00211.PROC_CODE.IN_STORE:
      return 'OC9L00211-in-store';
    case OC9L00211.PROC_CODE.FORWARDING:
      return 'OC9L00211-forwarding';
    case OC9L00211.PROC_CODE.DELIVERY:
      return 'OC9L00211-delivery';
    case OC9L00211.PROC_CODE.COMMON:
      return 'OC9L00211-common';
    case OC9L00211.PROC_CODE.ALL:
      return 'OC9L00211-all';
    default:
      return proc;
  }
};

/**
 * 留意事項を初期化します。
 */
OC9L00211.clearCautionList = function() {
  OC9L00211.selectedRow = null;
  OC9L00211.rowCount = 0;
  $('#OC9L00211-welcome').find('li').remove();
  $('#OC9L00211-in-store').find('li').remove();
  $('#OC9L00211-forwarding').find('li').remove();
  $('#OC9L00211-delivery').find('li').remove();
  $('#OC9L00211-common').find('li').remove();
  $('#OC9L00211-all').find('li').remove();
  OC9L00211.updateTabClass();
};

/**
 * 留意事項タブのデータ有無クラスを更新します。
 */
OC9L00211.updateTabClass = function() {
  var dataExists = false;
  dataExists = OC9L00211.updateProcTabClass(OC9L00211.PROC_CODE.WELCOME) || dataExists;
  dataExists = OC9L00211.updateProcTabClass(OC9L00211.PROC_CODE.IN_STORE) || dataExists;
  dataExists = OC9L00211.updateProcTabClass(OC9L00211.PROC_CODE.FORWARDING) || dataExists;
  dataExists = OC9L00211.updateProcTabClass(OC9L00211.PROC_CODE.DELIVERY) || dataExists;
  dataExists = OC9L00211.updateProcTabClass(OC9L00211.PROC_CODE.COMMON) || dataExists;
  var tabId = OC9L00211.getProcTabId(OC9L00211.PROC_CODE.ALL);
  if (dataExists) {
    $('#' + tabId).addClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
  } else {
    $('#' + tabId).removeClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
  }
};

/**
 * 指定した工程タブのデータ有無クラスを更新します。
 * @param {string} proc - 工程コード
 * @return {boolean} データが存在する場合は true。
 */
OC9L00211.updateProcTabClass = function(proc) {
  if ($('#' + OC9L00211.getProcListId(proc)).find('li').length != 0) {
    $('#' + OC9L00211.getProcTabId(proc)).addClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
    return true;
  } else {
    $('#' + OC9L00211.getProcTabId(proc)).removeClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
    return false;
  }
};

/**
 * タブサイズを調整する
 */
OC9L00211.adjustTabSize = function() {
  // 留意事項のタブサイズ調整
  var h = $('#OC9L00211-tab').innerHeight() - $('#OC9L00211-tb1').outerHeight(true) - 11;
  $('#OC9L00211-tc1').height(h);
  $('#OC9L00211-tc2').height(h);
  $('#OC9L00211-tc3').height(h);
  $('#OC9L00211-tc4').height(h);
  $('#OC9L00211-tc5').height(h);
  $('#OC9L00211-tc6').height(h);
};

/**
 * 指定したタブ名のタブをアクティブにする
 * @param {string} tabName - タブ名
 */
OC9L00211.activeTab = function(tabName) {
  var tabIndex;
  switch (tabName) {
    case OC9L00211.PROC_NAME.WELCOME:
      tabIndex = 0;
      break;
    case OC9L00211.PROC_NAME.IN_STORE:
      tabIndex = 1;
      break;
    case OC9L00211.PROC_NAME.FORWARDING:
      tabIndex = 2;
      break;
    case OC9L00211.PROC_NAME.DELIVERY:
      tabIndex = 3;
      break;
    case OC9L00211.PROC_NAME.COMMON:
      tabIndex = 4;
      break;
    default:
      tabIndex = 5;
      break;
  }
  $('#OC9L00211-tab').tabs({ active: tabIndex });
};

/**
 * 重要メモのタブサイズを調整する
 */
OC9L00211.adjustMemoTabSize = function() {
  var h = $('#OC9L00211-memo-tab').innerHeight() - $('#OC9L00211-memo-tb1').outerHeight(true) - 30;
  $('#OC9L00211-memo-tc1').height(h);
  $('#OC9L00211-memo-tc2').height(h);
};

/**
 * 留意事項に行を追加する
 * @param {Object} caution - 留意事項
 */
OC9L00211.addCaution = function(caution) {
  OC9L00211.rowCount++;
  caution.id = 'OC9L00211-row' + OC9L00211.rowCount;
  $('#' + OC9L00211.getProcTabId(caution.proc)).addClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
  OC9L00211.addCautionList(OC9L00211.getProcListId(caution.proc), caution);
  $('#' + OC9L00211.getProcTabId(OC9L00211.PROC_CODE.ALL)).addClass(OC9L00211.DATA_EXSITS_TAB_CLASS);
  OC9L00211.addCautionList(OC9L00211.getProcListId(OC9L00211.PROC_CODE.ALL), caution);
};

/**
 * 指定された工程の留意事項に行を追加する
 * @param {string} listId - 指定工程の留意事項リストを示すID
 * @param {Object} caution - 留意事項
 */
OC9L00211.addCautionList = function(listId, caution) {
  var li = $('<li></li>');
  if (listId == 'OC9L00211-all') {
    li.attr('id', caution.id + '-all');
    li.text(caution.content);
  } else {
    li.attr('id', caution.id);
    var input = $('<input type="text" />');
    input.addClass('OC9L00211-content');
    input.val(caution.content);
    input.on('change', OC9L00211.changeValue);
    OC9L00211.changeHankakuKana(input);
    li.append(input);
    var input2 = $('<input type="hidden" />');
    input2.val(caution.proc);
    li.append(input2);
    li.on('click', OC9L00211.clickRow);
  }
  $('#' + listId).append(li);
};

/**
 * 留意事項の一行から留意事項情報を取得する
 * @param {Element} li - 留意事項の一行
 * @return {Object} 留意事項情報
 */
OC9L00211.getCautionFromLi = function(li) {
  var caution = new Object();
  caution.id = li.attr('id');
  caution.content = $.trim(li.find('input').eq(0).val());
  caution.proc = li.find('input').eq(1).val();
  return caution;
};

/**
 * 留意事項の行をクリック（選択）する
 * @this {tr}
 */
OC9L00211.clickRow = function() {
  $(this).addClass(OC9L00211.SELECTED_LIST_ROW);
  var caution = OC9L00211.getCautionFromLi($(this));
  if (OC9L00211.selectedRow != null && OC9L00211.selectedRow.id != caution.id) {
    $('#' + OC9L00211.selectedRow.id).removeClass(OC9L00211.SELECTED_LIST_ROW);
  }
  OC9L00211.selectedRow = caution;
};

/**
 * 留意事項の値を変更する
 */
OC9L00211.changeValue = function() {
  OC9L00211.changed = true;
};

/**
 * 留意事項に新しい行を追加する
 * @param {string} proc - 追加す工程
 */
OC9L00211.newRow = function(proc) {
  var caution = new Object();
  caution.content = '';
  caution.proc = proc;
  OC9L00211.addCaution(caution);
  OC9L00211.changed = true;
};

/**
  * 留意事項の選択行を削除する
  * @param {string} proc - 削除する工程
  */
OC9L00211.deleteRow = function(proc) {
  if (OC9L00211.selectedRow != null &&
    OC9L00211.selectedRow.proc == proc) {
    var li = $('#' + OC9L00211.selectedRow.id);
    li.remove();
    OC9L00211.selectedRow = null;
    OC9L00211.updateTabClass();
    OC9L00211.changed = true;
  }
};

/**
 * 半角カナ変換の制御フラグ
 */
OC9L00211.hankakuKanaMode = true;

/**
 * 入力した全角カナを半角カナに変換します。
 * @param {Object} text - 対象のテキストボックス
 */
OC9L00211.changeHankakuKana = function(text) {
  // 日本語入力中は制御しない
  text.on('compositionstart', function() {
    OC9L00211.hankakuKanaMode = false;
  });

  // 日本語入力確定で半角カナ変換を行う
  text.on('compositionend', function() {
    OC9L00211.hankakuKanaMode = true;
    OC9L00211.convertHankakuKana(this);
  });

  // 日本語入力中でない文字入力で半角カナ変換を行う
  text.on('keyup', function() {
    if (OC9L00211.hankakuKanaMode) {
      OC9L00211.convertHankakuKana(this);
    }
  });

  // フォーカス喪失時は必ず半角カナ変換を行う
  text.on('blur', function() {
    OC9L00211.convertHankakuKana(this);
  });
};

/**
 * 全角カナを半角カナに変換する際に利用する全角カナ定義
 */
OC9L00211.zenKana = 'アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲン' +
    'ァィゥェォャュョッーガギグゲゴザジズゼゾダヂヅデドバビブベボパピプペポヴ';

/**
 * 全角カナを半角カナに変換する際に利用する半角カナ定義
 */
OC9L00211.hanKana = new Array('ｱ', 'ｲ', 'ｳ', 'ｴ', 'ｵ', 'ｶ', 'ｷ', 'ｸ', 'ｹ', 'ｺ', 'ｻ', 'ｼ', 'ｽ', 'ｾ', 'ｿ',
    'ﾀ', 'ﾁ', 'ﾂ', 'ﾃ', 'ﾄ', 'ﾅ', 'ﾆ', 'ﾇ', 'ﾈ', 'ﾉ', 'ﾊ', 'ﾋ', 'ﾌ', 'ﾍ', 'ﾎ',
    'ﾏ', 'ﾐ', 'ﾑ', 'ﾒ', 'ﾓ', 'ﾔ', 'ﾕ', 'ﾖ', 'ﾗ', 'ﾘ', 'ﾙ', 'ﾚ', 'ﾛ', 'ﾜ', 'ｦ', 'ﾝ',
    'ｧ', 'ｨ', 'ｩ', 'ｪ', 'ｫ', 'ｬ', 'ｭ', 'ｮ', 'ｯ', 'ｰ',
    'ｶﾞ', 'ｷﾞ', 'ｸﾞ', 'ｹﾞ', 'ｺﾞ', 'ｻﾞ', 'ｼﾞ', 'ｽﾞ', 'ｾﾞ', 'ｿﾞ', 'ﾀﾞ', 'ﾁﾞ', 'ﾂﾞ', 'ﾃﾞ', 'ﾄﾞ',
    'ﾊﾞ', 'ﾋﾞ', 'ﾌﾞ', 'ﾍﾞ', 'ﾎﾞ', 'ﾊﾟ', 'ﾋﾟ', 'ﾌﾟ', 'ﾍﾟ', 'ﾎﾟ', 'ｳﾞ');

/**
 * 入力された全角カナを半角カナに変換します。
 * @param {Object} text - 対象のテキストボックス
 */
OC9L00211.convertHankakuKana = function(text) {
  var s = $(text).val();
  var plus = 0;

  // 全角カナを半角カナに変換
  var han = '';
  for (var i = 0; i < s.length; i++) {
    var c = s.charAt(i);
    var pos = OC9L00211.zenKana.indexOf(c, 0);
    if (pos == -1) {
      han += c;
    } else {
      han += OC9L00211.hanKana[pos];
      plus += OC9L00211.hanKana[pos].length - 1;
    }
  }
  if ($(text).val() != han) {
    var cp = text.selectionStart + plus;
    $(text).val(han);
    text.setSelectionRange(cp, cp);
  }
};

$(function() {
  // タブの生成
  $('#OC9L00211-tab').tabs({ active: 5 });

  /**
   * 留意事項の全タブ選択時にデータ再構築
   */
  $('#OC9L00211-tab').tabs({
    beforeActivate: function(event, ui) {
      if (ui.newTab.index() == 5) {
        $('#OC9L00211-all').find('li').remove();
        $('#OC9L00211-welcome').find('li').each(function(index, li) {
          OC9L00211.addCautionList('OC9L00211-all', OC9L00211.getCautionFromLi($(li)));
        });
        $('#OC9L00211-in-store').find('li').each(function(index, li) {
          OC9L00211.addCautionList('OC9L00211-all', OC9L00211.getCautionFromLi($(li)));
        });
        $('#OC9L00211-forwarding').find('li').each(function(index, li) {
          OC9L00211.addCautionList('OC9L00211-all', OC9L00211.getCautionFromLi($(li)));
        });
        $('#OC9L00211-delivery').find('li').each(function(index, li) {
          OC9L00211.addCautionList('OC9L00211-all', OC9L00211.getCautionFromLi($(li)));
        });
        $('#OC9L00211-common').find('li').each(function(index, li) {
          OC9L00211.addCautionList('OC9L00211-all', OC9L00211.getCautionFromLi($(li)));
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
  $('.OC9L00211-welcome-add').click(function() {
    OC9L00211.newRow(OC9L00211.PROC_CODE.WELCOME);
  });

  /**
   * 留意事項の出迎え工程で行を削除する
   */
  $('.OC9L00211-welcome-delete').click(function() {
    OC9L00211.deleteRow(OC9L00211.PROC_CODE.WELCOME);
  });

  /**
   * 留意事項の店内工程に行を追加する
   */
  $('.OC9L00211-in-store-add').click(function() {
    OC9L00211.newRow(OC9L00211.PROC_CODE.IN_STORE);
  });

  /**
   * 留意事項の店内工程で行を削除する
   */
  $('.OC9L00211-in-store-delete').click(function() {
    OC9L00211.deleteRow(OC9L00211.PROC_CODE.IN_STORE);
  });

  /**
   * 留意事項の回送工程に行を追加する
   */
  $('.OC9L00211-forwarding-add').click(function() {
    OC9L00211.newRow(OC9L00211.PROC_CODE.FORWARDING);
  });

  /**
   * 留意事項の回送工程で行を削除する
   */
  $('.OC9L00211-forwarding-delete').click(function() {
    OC9L00211.deleteRow(OC9L00211.PROC_CODE.FORWARDING);
  });

  /**
   * 留意事項の引渡し工程に行を追加する
   */
  $('.OC9L00211-delivery-add').click(function() {
    OC9L00211.newRow(OC9L00211.PROC_CODE.DELIVERY);
  });

  /**
   * 留意事項の引渡し工程で行を削除する
   */
  $('.OC9L00211-delivery-delete').click(function() {
    OC9L00211.deleteRow(OC9L00211.PROC_CODE.DELIVERY);
  });

  /**
   * 留意事項の共通工程に行を追加する
   */
  $('.OC9L00211-common-add').click(function() {
    OC9L00211.newRow(OC9L00211.PROC_CODE.COMMON);
  });

  /**
   * 留意事項の共通工程で行を削除する
   */
  $('.OC9L00211-common-delete').click(function() {
    OC9L00211.deleteRow(OC9L00211.PROC_CODE.COMMON);
  });

  /**
   * 重要メモダイアログの生成
   */
  $('#OC9L00211-Important-notes-dialog').dialog({
    autoOpen: false,
    closeText: '',
    dialogClass: 'OC9L00211-dialog',
    height: 600,
    width: 800,
    resize: function() {
      OC9L00211.adjustMemoTabSize();
    },
  });

  /**
   * 重要メモダイアログのタブ生成
   */
  $('#OC9L00211-memo-tab').tabs();


  /**
   * 重要メモダイアログを開く
   */
  $('.OC9L00211-Important-notes').click(function() {
    OC9L00211.openDialog();
  });

  /**
   * 重要メモダイアログを閉じる
   */
  $('.OC9L00211-memo-close').click(function() {
    OC9L00211.closeDialog();
  });
});

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
OC9L00211.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};
