/**
 * @fileoverview 情報共通部品 - ToDoリスト関連で利用するJavaScript
 */

OC9L00210 = function() {
}

/**
 * ToDoリストを管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00210.setControllerPath = function(path) {
  OC9L00210.controllerPath = path;
}

/**
 * ToDoリストを管理するコントローラへのパス
 */
OC9L00210.controllerPath = 'OC9L00210';

/**
 * 対象データの会社コード
 */
OC9L00210.kaisyaCd = '';

/**
 * 対象データのToDoリストID
 */
OC9L00210.todoId = 0;

/**
 * ToDoリストを読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {number} todoId - ToDoリストID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00210.load = function(kaisyaCd, todoId) {
  OC9L00210.kaisyaCd = kaisyaCd;
  OC9L00210.todoId = todoId;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00210.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'todoId': todoId
    },
    success: function(data) {
      OC9L00210.setTodoList(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('ToDoリストの読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * ToDoリストを保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00210.commit = function() {
  var dfd = jQuery.Deferred();
  var data = OC9L00210.getTodoList();
  var result = $.ajax({
    type: 'POST',
    url: OC9L00210.controllerPath + '/Commit',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function(msg) {
      if (msg == 'OK') {
        dfd.resolve();
      } else {
        console.error(msg);
        dfd.reject('ToDoリストの保存に失敗: ' + msg);
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('ToDoリストの保存に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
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
 * ToDoリストを画面に設定します。
 * @param {Object} data - ToDoリスト
 */
OC9L00210.setTodoList = function(data) {
  // TODO: ダミーじゃない処理を作成する
  var dummy = OC9L00210.getDummyData();
  OC9L00210.setDummyData(dummy);
  OC9L00210.adjustTabSize();
}

/**
 * ToDoリストを画面から取得します。
 * @return {Object} ToDoリスト
 */
OC9L00210.getTodoList = function() {
  var data = new Object();
  // TODO: ちゃんとした値を取得する
  return data;
}

/**
 * タブサイズを調整する
 */
OC9L00210.adjustTabSize = function() {
  // ToDoリストのタブサイズ調整
  var h = $('#tab-todo').innerHeight() - $('#tb1-1').outerHeight(true) - 11;
  $('#tc2-1').height(h);
  $('#tc2-2').height(h);
  $('#tc2-3').height(h);
  $('#tc2-4').height(h);
  $('#tc2-5').height(h);
}

/**
 * ToDoリストで選択されている行
 * @type {Object}
 */
var selectedCustomerDetailsTodo;

/**
 * ToDoリストのリスト作成件数。
 * リストの行単位でユニークなIDを生成するために利用する
 * @type {number}
 */
var CustomerDetailsTodoListCount = 0;

$(function() {
  // タブの生成
  $('#tab-todo').tabs({ active: 4 });

  /**
   * ToDoリストの全てタブ選択時にデータ再構築
   */
  $('#tab-todo').tabs({
    beforeActivate: function(event, ui) {
      if (ui.newTab.index() == 4) {
        $('#common-details-todo-all').find('tr:gt(0)').remove();
        $('#common-details-todo-welcome').find('tr:gt(0)').each(function(index, tr) {
          addCustomerDetailsTodoList('common-details-todo-all', getCustomerDetailsTodoFromTr($(tr)));
        });
        $('#common-details-todo-in-store').find('tr:gt(0)').each(function(index, tr) {
          addCustomerDetailsTodoList('common-details-todo-all', getCustomerDetailsTodoFromTr($(tr)));
        });
        $('#common-details-todo-forwarding').find('tr:gt(0)').each(function(index, tr) {
          addCustomerDetailsTodoList('common-details-todo-all', getCustomerDetailsTodoFromTr($(tr)));
        });
        $('#common-details-todo-delivery').find('tr:gt(0)').each(function(index, tr) {
          addCustomerDetailsTodoList('common-details-todo-all', getCustomerDetailsTodoFromTr($(tr)));
        });
      }
    }
  });

  /**
   * ウィンドウサイズ変更時に各要素のサイズを調整
   */
  $(window).on('load resize', function() {
    OC9L00210.adjustTabSize();
  });

  /**
   * ToDoリストの出迎え工程に行を追加する
   */
  $('.common-details-todo-welcome-add').click(function() {
    var todo = new Object();
    todo.content = '';
    todo.proc = PROC_TYPE.WELCOME;
    todo.notice = '';
    todo.staff = '';
    addCustomerDetailsTodo(todo);
  });

  /**
   * ToDoリストの出迎え工程で行を削除する
   */
  $('.common-details-todo-welcome-delete').click(function() {
    if (selectedCustomerDetailsTodo != null &&
        selectedCustomerDetailsTodo.proc == PROC_TYPE.WELCOME) {
      var tr = $('#' + selectedCustomerDetailsTodo.id);
      tr.remove();
      selectedCustomerDetailsTodo = null;
      if ($('#common-details-todo-welcome').find('tr:gt(0)').length == 0) {
        $('#tb2-1').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });

  /**
   * ToDoリストの店内工程に行を追加する
   */
  $('.common-details-todo-in-store-add').click(function() {
    var todo = new Object();
    todo.content = '';
    todo.proc = PROC_TYPE.IN_STORE;
    todo.notice = '';
    todo.staff = '';
    addCustomerDetailsTodo(todo);
  });

  /**
   * ToDoリストの店内工程で行を削除する
   */
  $('.common-details-todo-in-store-delete').click(function() {
    if (selectedCustomerDetailsTodo != null &&
        selectedCustomerDetailsTodo.proc == PROC_TYPE.IN_STORE) {
      var tr = $('#' + selectedCustomerDetailsTodo.id);
      tr.remove();
      selectedCustomerDetailsTodo = null;
      if ($('#common-details-todo-in-store').find('tr:gt(0)').length == 0) {
        $('#tb2-2').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });

  /**
   * ToDoリストの回送工程に行を追加する
   */
  $('.common-details-todo-forwarding-add').click(function() {
    var todo = new Object();
    todo.content = '';
    todo.proc = PROC_TYPE.FORWARDING;
    todo.notice = '';
    todo.staff = '';
    addCustomerDetailsTodo(todo);
  });

  /**
   * ToDoリストの回送工程で行を削除する
   */
  $('.common-details-todo-forwarding-delete').click(function() {
    if (selectedCustomerDetailsTodo != null &&
        selectedCustomerDetailsTodo.proc == PROC_TYPE.FORWARDING) {
      var tr = $('#' + selectedCustomerDetailsTodo.id);
      tr.remove();
      selectedCustomerDetailsTodo = null;
      if ($('#common-details-todo-forwarding').find('tr:gt(0)').length == 0) {
        $('#tb2-3').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });

  /**
   * ToDoリストの引渡し工程に行を追加する
   */
  $('.common-details-todo-delivery-add').click(function() {
    var todo = new Object();
    todo.content = '';
    todo.proc = PROC_TYPE.DELIVERY;
    todo.notice = '';
    todo.staff = '';
    addCustomerDetailsTodo(todo);
  });

  /**
   * ToDoリストの引渡し工程で行を削除する
   */
  $('.common-details-todo-delivery-delete').click(function() {
    if (selectedCustomerDetailsTodo != null &&
        selectedCustomerDetailsTodo.proc == PROC_TYPE.DELIVERY) {
      var tr = $('#' + selectedCustomerDetailsTodo.id);
      tr.remove();
      selectedCustomerDetailsTodo = null;
      if ($('#common-details-todo-delivery').find('tr:gt(0)').length == 0) {
        $('#tb2-4').removeClass(DATA_EXSITS_TAB_CLASS);
      }
    }
  });
});

/**
 * ダミーデータを取得
 * @return {Object} ダミーデータ
 */
OC9L00210.getDummyData = function() {
  // テスト用データを戻す
  var reservation = new Object();

  // ToDoリスト
  reservation.todo = new Array();
  var todo1 = new Object();
  todo1.content = 'GM挨拶';
  todo1.proc = PROC_TYPE.IN_STORE;
  todo1.notice = '来店時';
  todo1.staff = 'GM';
  reservation.todo.push(todo1);

  var todo2 = new Object();
  todo2.content = 'プレゼント贈呈';
  todo2.proc = PROC_TYPE.IN_STORE;
  todo2.notice = '受付後';
  todo2.staff = '2階AS';
  reservation.todo.push(todo2);

  return reservation;
}

/**
 * ダミーデータを画面に設定する
 * @param {Object} reservation - ダミーデータ
 */
OC9L00210.setDummyData = function(reservation) {
  // ToDoリスト
  $('#tb2-1').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb2-2').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb2-3').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb2-4').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#tb2-5').removeClass(DATA_EXSITS_TAB_CLASS);
  $('#common-details-todo-welcome').find('tr:gt(0)').remove();
  $('#common-details-todo-in-store').find('tr:gt(0)').remove();
  $('#common-details-todo-forwarding').find('tr:gt(0)').remove();
  $('#common-details-todo-delivery').find('tr:gt(0)').remove();
  $('#common-details-todo-all').find('tr:gt(0)').remove();
  for (var i = 0; i < reservation.todo.length; i++) {
    addCustomerDetailsTodo(reservation.todo[i]);
  }
}

/**
 * ToDoリストに行を追加する
 * @param {Object} todo - ToDo情報
 */
function addCustomerDetailsTodo(todo) {
  switch (todo.proc) {
    case PROC_TYPE.WELCOME:
      $('#tb2-1').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsTodoList('common-details-todo-welcome', todo);
      break;
    case PROC_TYPE.IN_STORE:
      $('#tb2-2').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsTodoList('common-details-todo-in-store', todo);
      break;
    case PROC_TYPE.FORWARDING:
      $('#tb2-3').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsTodoList('common-details-todo-forwarding', todo);
      break;
    case PROC_TYPE.DELIVERY:
      $('#tb2-4').addClass(DATA_EXSITS_TAB_CLASS);
      addCustomerDetailsTodoList('common-details-todo-delivery', todo);
      break;
  }
  $('#tb2-5').addClass(DATA_EXSITS_TAB_CLASS);
  addCustomerDetailsTodoList('common-details-todo-all', todo);
}

/**
 * 指定された工程のToDoリストに行を追加する
 * @param {string} listId - 指定工程のToDoリストを示すID
 * @param {Object} todo - ToDo情報
 */
function addCustomerDetailsTodoList(listId, todo) {
  CustomerDetailsTodoListCount++;
  var trId = 'CustomerDetailsTodoRow' + CustomerDetailsTodoListCount;
  var tr = $('<tr></tr>');
  tr.attr('id', trId);
  if (listId == 'common-details-todo-all') {
    tr.append(createTextCol(null, todo.content));
    tr.append(createTextCol(null, todo.proc));
    tr.append(createTextCol(null, todo.notice));
    tr.append(createTextCol(null, todo.staff));
    tr.append(createInputCheckCol(null, true));
  } else {
    tr.append(createInputTextCol('common-details-todo-content', todo.content));
    tr.append(createInputTextCol('common-details-todo-proc', todo.proc, true));
    tr.append(createInputTextCol('common-details-todo-notice', todo.notice));
    tr.append(createInputTextCol('common-details-todo-staff', todo.staff));
    tr.append(createInputCheckCol(null, true));
    tr.on('click', CustomerDetailsTodoRowClick);
  }
  $('#' + listId).append(tr);
}

/**
 * ToDoリストの一行からToDo情報を取得する
 * @param {Element} tr - ToDoリストの一行
 * @return {Object} ToDo情報
 */
function getCustomerDetailsTodoFromTr(tr) {
  var cells = tr.children();
  var todo = new Object();
  todo.id = tr.attr('id');
  todo.content = cells.eq(0).find('input').eq(0).val();
  todo.proc = cells.eq(1).find('input').eq(0).val();
  todo.notice = cells.eq(2).find('input').eq(0).val();
  todo.staff = cells.eq(3).find('input').eq(0).val();
  return todo;
}

/**
 * ToDoリストの行をクリック（選択）する
 * @this {tr}
 */
function CustomerDetailsTodoRowClick() {
  $(this).addClass(SELECTED_LIST_ROW);
  var todo = getCustomerDetailsTodoFromTr($(this));
  if (selectedCustomerDetailsTodo != null && selectedCustomerDetailsTodo.id != todo.id) {
    $('#' + selectedCustomerDetailsTodo.id).removeClass(SELECTED_LIST_ROW);
  }
  selectedCustomerDetailsTodo = todo;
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
