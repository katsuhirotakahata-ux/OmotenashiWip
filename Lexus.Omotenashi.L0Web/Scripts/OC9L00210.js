/**
 * @fileoverview 情報共通部品 - ToDoリスト関連で利用するJavaScript
 */

OC9L00210 = function() {
};

/**
 * ToDoリストを管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00210.setControllerPath = function(path) {
  OC9L00210.controllerPath = path;
};

/**
 * ToDoリストを管理するコントローラへのパス
 */
OC9L00210.controllerPath = 'OC9L00210';

/**
 * 対象データの会社コード
 */
OC9L00210.kaisyaCd = null;

/**
 * 対象データの店舗コード
 */
OC9L00210.tenpoCd = null;

/**
 * 対象データのToDoリストID
 */
OC9L00210.todoId = null;

/**
 * 対象データと紐づく来店予定の予約ID
 */
OC9L00210.yoyakuId = null;

/**
 * 対象データと紐づく来店通知の来店通知ID
 */
OC9L00210.rttCd = null;

/**
 * データが更新されたか管理するフラグ
 */
OC9L00210.changed = false;

/**
 * ToDoリストで選択されている行
 * @type {Object}
 */
OC9L00210.selectedRow = null;

/**
 * ToDoリストのリスト作成件数。
 * リストの行単位でユニークなIDを生成するために利用する
 * @type {number}
 */
OC9L00210.rowCount = 0;

/**
 * 担当者リスト
 */
OC9L00210.staffList = new Array();

/**
 * ToDoリストを読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} todoId - ToDoリストID (無い場合は null)
 * @param {number} yoyakuId - 予約ID (来店予定と紐付ける情報)
 * @param {number} rttCd - 来店通知ID (来店通知と紐付ける情報)
 * @param {string} tabName - 初期状態で表示するタブ名
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00210.load = function(kaisyaCd, tenpoCd, todoId, yoyakuId, rttCd, tabName) {
  OC9L00210.kaisyaCd = kaisyaCd;
  OC9L00210.tenpoCd = tenpoCd;
  OC9L00210.todoId = todoId;
  OC9L00210.yoyakuId = yoyakuId;
  OC9L00210.rttCd = rttCd;
  OC9L00210.activeTab(tabName);
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00210.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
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
};

/**
 * ToDoリストを設定します。
 * @param {object} data - ToDoリスト情報
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} todoId - ToDoリストID (無い場合は null)
 * @param {number} yoyakuId - 予約ID (来店予定と紐付ける情報)
 * @param {number} rttCd - 来店通知ID (来店通知と紐付ける情報)
 * @param {string} tabName - 初期状態で表示するタブ名
 */
OC9L00210.setData = function(data, kaisyaCd, tenpoCd, todoId, yoyakuId, rttCd, tabName) {
  OC9L00210.kaisyaCd = kaisyaCd;
  OC9L00210.tenpoCd = tenpoCd;
  OC9L00210.todoId = todoId;
  OC9L00210.yoyakuId = yoyakuId;
  OC9L00210.rttCd = rttCd;
  OC9L00210.activeTab(tabName);

  OC9L00210.setTodoList(data);
};

/**
 * ToDoリストを保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00210.commit = function() {
  var dfd = new jQuery.Deferred();
  if (OC9L00210.changed) {
    var data = OC9L00210.getTodoList();
    var result = $.ajax({
      type: 'POST',
      url: OC9L00210.controllerPath + '/Commit',
      contentType: 'application/json',
      data: JSON.stringify(data),
      success: function(msg) {
        if (msg.substr(0, 3) == 'OK:') {
          OC9L00210.todoId = msg.slice(3);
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
  } else {
    dfd.resolve();
  }
  return dfd.promise();
};

/**
 * ToDoリストを画面に設定します。
 * @param {Object} data - ToDoリスト
 */
OC9L00210.setTodoList = function(data) {
  OC9L00210.staffList = data.staffList;
  OC9L00210.clearTodoList();
  for (var i = 0; i < data.todoList.length; i++) {
    OC9L00210.addTodo(data.todoList[i]);
  }
  OC9L00210.changed = false;
  OC9L00210.adjustTabSize();
};

/**
 * ToDoリストを画面から取得します。
 * @return {Object} ToDoリスト
 */
OC9L00210.getTodoList = function() {
  if ((OC9L00210.todoId == null || OC9L00210.todoId == 0) &&
    (OC9L00210.yoyakuId == null || OC9L00210.yoyakuId == 0) &&
    typeof OC9L00209 == 'function' &&
    OC9L00209.reservation &&
    OC9L00209.reservation.reserveList &&
    OC9L00209.reservation.reserveList.length > 0) {
    OC9L00210.yoyakuId = OC9L00209.reservation.reserveList[0].yoyakuId;
  }

  var data = new Object();
  data.kaisyaCd = OC9L00210.kaisyaCd;
  data.tenpoCd = OC9L00210.tenpoCd;
  data.todoId = OC9L00210.todoId;
  data.yoyakuId = OC9L00210.yoyakuId;
  data.rttCd = OC9L00210.rttCd;

  data.todoList = new Array();
  $('#OC9L00210-welcome').find('tr:gt(0)').each(function(index, tr) {
    data.todoList.push(OC9L00210.getTodoFromTr($(tr)));
  });
  $('#OC9L00210-in-store').find('tr:gt(0)').each(function(index, tr) {
    data.todoList.push(OC9L00210.getTodoFromTr($(tr)));
  });
  $('#OC9L00210-forwarding').find('tr:gt(0)').each(function(index, tr) {
    data.todoList.push(OC9L00210.getTodoFromTr($(tr)));
  });
  $('#OC9L00210-delivery').find('tr:gt(0)').each(function(index, tr) {
    data.todoList.push(OC9L00210.getTodoFromTr($(tr)));
  });

  return data;
};

/**
 * データが存在することを示すクラス名
 * @const {string}
 */
OC9L00210.DATA_EXSITS_TAB_CLASS = 'data-exists-tab';

/**
 * 選択されたリストの行であることを示すクラス名
 * @const {string}
 */
OC9L00210.SELECTED_LIST_ROW = 'common-details-selected-list-row';

/**
 * チェックされた行であることを示すクラス名
 * @const {string}
 */
OC9L00210.CHECKED_ROW = 'OC9L00210-checked-row';

/**
 * 工程コード
 * @enum {string}
 */
OC9L00210.PROC_CODE = {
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
   * 全て
   */
  ALL: '9'
};

/**
 * 工程コード
 * @enum {string}
 */
OC9L00210.PROC_NAME = {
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
   * 全て
   */
  ALL: '全て'
};

/**
 * 工程名を取得します。
 * @param {string} code - 工程コード
 * @return {string} 工程名
 */
OC9L00210.getProcName = function(code) {
  switch (code) {
    case OC9L00210.PROC_CODE.WELCOME:
      return OC9L00210.PROC_NAME.WELCOME;
    case OC9L00210.PROC_CODE.IN_STORE:
      return OC9L00210.PROC_NAME.IN_STORE;
    case OC9L00210.PROC_CODE.FORWARDING:
      return OC9L00210.PROC_NAME.FORWARDING;
    case OC9L00210.PROC_CODE.DELIVERY:
      return OC9L00210.PROC_NAME.DELIVERY;
    case OC9L00210.PROC_CODE.ALL:
      return OC9L00210.PROC_NAME.ALL;
    default:
      return code;
  }
};

/**
 * 工程コードを取得します。
 * @param {string} name - 工程名
 * @return {string} 工程コード
 */
OC9L00210.getProcCode = function(name) {
  switch (name) {
    case OC9L00210.PROC_NAME.WELCOME:
      return OC9L00210.PROC_CODE.WELCOME;
    case OC9L00210.PROC_NAME.IN_STORE:
      return OC9L00210.PROC_CODE.IN_STORE;
    case OC9L00210.PROC_NAME.FORWARDING:
      return OC9L00210.PROC_CODE.FORWARDING;
    case OC9L00210.PROC_NAME.DELIVERY:
      return OC9L00210.PROC_CODE.DELIVERY;
    case OC9L00210.PROC_NAME.ALL:
      return OC9L00210.PROC_CODE.ALL;
    default:
      return name;
  }
};

/**
 * 工程に対応したタブIDを取得します
 * @param {string} proc - 工程コード
 * @return {string} タブID
 */
OC9L00210.getProcTabId = function(proc) {
  switch (proc) {
    case OC9L00210.PROC_CODE.WELCOME:
      return 'OC9L00210-tb1';
    case OC9L00210.PROC_CODE.IN_STORE:
      return 'OC9L00210-tb2';
    case OC9L00210.PROC_CODE.FORWARDING:
      return 'OC9L00210-tb3';
    case OC9L00210.PROC_CODE.DELIVERY:
      return 'OC9L00210-tb4';
    case OC9L00210.PROC_CODE.ALL:
      return 'OC9L00210-tb5';
    default:
      return proc;
  }
};

/**
 * 工程に対応したリストIDを取得します
 * @param {string} proc - 工程コード
 * @return {string} リストID
 */
OC9L00210.getProcListId = function(proc) {
  switch (proc) {
    case OC9L00210.PROC_CODE.WELCOME:
      return 'OC9L00210-welcome';
    case OC9L00210.PROC_CODE.IN_STORE:
      return 'OC9L00210-in-store';
    case OC9L00210.PROC_CODE.FORWARDING:
      return 'OC9L00210-forwarding';
    case OC9L00210.PROC_CODE.DELIVERY:
      return 'OC9L00210-delivery';
    case OC9L00210.PROC_CODE.ALL:
      return 'OC9L00210-all';
    default:
      return proc;
  }
};

/**
 * 担当者名を取得します。
 * @param {string} code - 担当者コード
 * @return {string} 担当者名
 */
OC9L00210.getStaffName = function(code) {
  for (var i = 0; i < OC9L00210.staffList.length; i++) {
    if (OC9L00210.staffList[i].staffCd == code) {
      return OC9L00210.staffList[i].staffName;
    }
  }
  return code;
};

/**
 * ToDoリストを初期化します。
 */
OC9L00210.clearTodoList = function() {
  OC9L00210.selectedRow = null;
  OC9L00210.rowCount = 0;
  $('#OC9L00210-welcome').find('tr:gt(0)').remove();
  $('#OC9L00210-in-store').find('tr:gt(0)').remove();
  $('#OC9L00210-forwarding').find('tr:gt(0)').remove();
  $('#OC9L00210-delivery').find('tr:gt(0)').remove();
  $('#OC9L00210-all').find('tr:gt(0)').remove();
  OC9L00210.updateTabClass();
};

/**
 * ToDoリストタブのデータ有無クラスを更新します。
 */
OC9L00210.updateTabClass = function() {
  var dataNone = true;
  if ($('#OC9L00210-welcome').find('tr:gt(0)').length == 0) {
    $('#OC9L00210-tb1').removeClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
  } else {
    $('#OC9L00210-tb1').addClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
    dataNone = false;
  }
  if ($('#OC9L00210-in-store').find('tr:gt(0)').length == 0) {
    $('#OC9L00210-tb2').removeClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
  } else {
    $('#OC9L00210-tb2').addClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
    dataNone = false;
  }
  if ($('#OC9L00210-forwarding').find('tr:gt(0)').length == 0) {
    $('#OC9L00210-tb3').removeClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
  } else {
    $('#OC9L00210-tb3').addClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
    dataNone = false;
  }
  if ($('#OC9L00210-delivery').find('tr:gt(0)').length == 0) {
    $('#OC9L00210-tb4').removeClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
  } else {
    $('#OC9L00210-tb4').addClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
    dataNone = false;
  }
  if (dataNone) {
    $('#OC9L00210-tb5').removeClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
  } else {
    $('#OC9L00210-tb5').addClass(OC9L00210.DATA_EXSITS_TAB_CLASS);
  }
};

/**
 * タブサイズを調整する
 */
OC9L00210.adjustTabSize = function() {
  // ToDoリストのタブサイズ調整
  var h = $('#OC9L00210-tab').innerHeight() - $('#OC9L00210-tb1').outerHeight(true) - 11;
  $('#OC9L00210-tc1').height(h);
  $('#OC9L00210-tc2').height(h);
  $('#OC9L00210-tc3').height(h);
  $('#OC9L00210-tc4').height(h);
  $('#OC9L00210-tc5').height(h);
};

/**
 * 指定したタブ名のタブをアクティブにする
 * @param {string} tabName - タブ名
 */
OC9L00210.activeTab = function(tabName) {
  var tabIndex;
  switch (tabName) {
    case OC9L00210.PROC_NAME.WELCOME:
      tabIndex = 0;
      break;
    case OC9L00210.PROC_NAME.IN_STORE:
      tabIndex = 1;
      break;
    case OC9L00210.PROC_NAME.FORWARDING:
      tabIndex = 2;
      break;
    case OC9L00210.PROC_NAME.DELIVERY:
      tabIndex = 3;
      break;
    default:
      tabIndex = 4;
      break;
  }
  $('#OC9L00210-tab').tabs({ active: tabIndex });
};

/**
 * ToDoリストに行を追加する
 * @param {Object} todo - ToDo情報
 */
OC9L00210.addTodo = function(todo) {
  OC9L00210.rowCount++;
  todo.id = 'OC9L00210-row' + OC9L00210.rowCount;
  $('#' + OC9L00210.getProcTabId(todo.proc)).addClass(OC9L00206.DATA_EXSITS_TAB_CLASS);
  OC9L00210.addTodoList(OC9L00210.getProcListId(todo.proc), todo);
  $('#OC9L00210-tb5').addClass(OC9L00206.DATA_EXSITS_TAB_CLASS);
  OC9L00210.addTodoList('OC9L00210-all', todo);
};

/**
 * 指定された工程のToDoリストに行を追加する
 * @param {string} listId - 指定工程のToDoリストを示すID
 * @param {Object} todo - ToDo情報
 */
OC9L00210.addTodoList = function(listId, todo) {
  var tr = $('<tr></tr>');
  if (todo.checked) {
    tr.addClass(OC9L00210.CHECKED_ROW);
  }
  if (listId == 'OC9L00210-all') {
    tr.attr('id', todo.id + '-all');
    tr.append(OC9L00210.createTextCol('OC9L00210-content-col-all', todo.content));
    tr.append(OC9L00210.createTextCol('OC9L00210-proc-col-all', OC9L00210.getProcName(todo.proc)));
    tr.append(OC9L00210.createTextCol('OC9L00210-notice-col-all', todo.notice));
    tr.append(OC9L00210.createTextCol('OC9L00210-staff-col-all', OC9L00210.getStaffName(todo.staffCd)));
    tr.append(OC9L00210.createInputCheckCol('OC9L00210-check-col-all', 'OC9L00210-check', todo.checked));
  } else {
    tr.attr('id', todo.id);
    tr.append(OC9L00210.createInputTextCol('OC9L00210-content-col', 'OC9L00210-content', todo.content, 50));
    tr.append(OC9L00210.createInputTextCol('OC9L00210-proc-col', 'OC9L00210-proc', OC9L00210.getProcName(todo.proc), null, true));
    tr.append(OC9L00210.createInputTextCol('OC9L00210-notice-col', 'OC9L00210-notice', todo.notice, 1));
    tr.append(OC9L00210.createSelectStaffCol('OC9L00210-staff-col', 'OC9L00210-staff', todo.staffCd));
    tr.append(OC9L00210.createInputCheckCol('OC9L00210-check-col', 'OC9L00210-check', todo.checked));
    tr.on('click', OC9L00210.clickRow);
  }
  $('#' + listId).append(tr);
};

/**
 * ToDoリストの一行からToDo情報を取得する
 * @param {Element} tr - ToDoリストの一行
 * @return {Object} ToDo情報
 */
OC9L00210.getTodoFromTr = function(tr) {
  var cells = tr.children();
  var todo = new Object();
  todo.id = tr.attr('id');
  todo.todoId = OC9L00210.todoId;
  todo.proc = OC9L00210.getProcCode(cells.eq(1).find('input').eq(0).val());
  todo.content = cells.eq(0).find('input').eq(0).val();
  todo.notice = cells.eq(2).find('input').eq(0).val();
  todo.staffCd = cells.eq(3).find('select').eq(0).val();
  todo.checked = cells.eq(4).find('input').eq(0).prop('checked');
  return todo;
};

/**
 * ToDoリストの行をクリック（選択）する
 * @this {tr}
 */
OC9L00210.clickRow = function() {
  $(this).addClass(OC9L00210.SELECTED_LIST_ROW);
  var todo = OC9L00210.getTodoFromTr($(this));
  if (OC9L00210.selectedRow != null && OC9L00210.selectedRow.id != todo.id) {
    $('#' + OC9L00210.selectedRow.id).removeClass(OC9L00210.SELECTED_LIST_ROW);
  }
  OC9L00210.selectedRow = todo;
};

/**
 * Todoリストの値を変更する
 */
OC9L00210.changeValue = function() {
  OC9L00210.changed = true;
};

/**
 * ToDoリストのチェックを変更する
 * @this {input}
 */
OC9L00210.changeCheck = function() {
  var check = $(this);
  var tr = check.parent().parent();
  if (check.prop('checked')) {
    tr.addClass(OC9L00210.CHECKED_ROW);
  } else {
    tr.removeClass(OC9L00210.CHECKED_ROW);
  }

  var id = tr.attr('id');
  if (id.substr(id.length - 4, 4) == '-all') {
    var tid = id.substr(0, id.length - 4);
    var ttr = $('#' + tid);
    if (check.prop('checked')) {
      ttr.addClass(OC9L00210.CHECKED_ROW);
    } else {
      ttr.removeClass(OC9L00210.CHECKED_ROW);
    }
    ttr.children().eq(4).find('input').prop('checked', check.prop('checked'));
  }
};

/**
 * ToDoリストに新しい行を追加する
 * @param {string} proc - 追加す工程
 */
OC9L00210.newRow = function(proc) {
  if ($('#' + OC9L00210.getProcListId(proc)).find('tr:gt(0)').length >= 99) {
    // これ以上は追加させない
    return;
  }
  var todo = new Object();
  todo.content = '';
  todo.proc = proc;
  todo.notice = '';
  todo.staff = '';
  OC9L00210.addTodo(todo);
  OC9L00210.changed = true;
};

/**
  * ToDoリストの選択行を削除する
  * @param {string} proc - 削除する工程
  */
OC9L00210.deleteRow = function(proc) {
  if (OC9L00210.selectedRow != null &&
    OC9L00210.selectedRow.proc == proc) {
    var tr = $('#' + OC9L00210.selectedRow.id);
    tr.remove();
    OC9L00210.selectedRow = null;
    OC9L00210.updateTabClass();
    OC9L00210.changed = true;
  }
};

/**
  * テキスト表示の列を生成する
  * @param {string} className - 設定するクラス名
  * @param {string} value - 設定する値
  * @return {Element} 生成した列要素
  */
OC9L00210.createTextCol = function(className, value) {
  var td = $('<td></td>');
  if (className) {
    td.addClass(className);
  }
  td.text(value);
  return td;
};

/**
  * テキスト入力の列を生成する
  * @param {string} tdClass - 列に設定するクラス名
  * @param {string} textClass - テキストボックスに設定するクラス名
  * @param {string} value - 設定する値
  * @param {number} maxlength - 最大文字数
  * @param {boolean} readonly - 読み取り専用
  * @param {Function} fn - 値変更時のコールバック関数
  * @return {Element} 生成した列要素
  */
OC9L00210.createInputTextCol = function(tdClass, textClass, value, maxlength, readonly, fn) {
  var text = $('<input type=text />');
  if (textClass) {
    text.addClass(textClass);
  }
  text.val(value);
  if (maxlength) {
    text.attr('maxlength', maxlength);
  }
  if (readonly) {
    text.attr('readonly', true);
  }
  if (fn) {
    text.change(fn);
  }
  text.on('change', OC9L00210.changeValue);
  var td = $('<td></td>');
  if (tdClass) {
    td.addClass(tdClass);
  }
  td.append(text);
  return td;
};

/**
  * 担当者選択の列を生成する
  * @param {string} tdClass - 列に設定するクラス名
  * @param {string} selectClass - セレクトボックスに設定するクラス名
  * @param {string} value - 設定する値
  * @return {Element} 生成した列要素
  */
OC9L00210.createSelectStaffCol = function(tdClass, selectClass, value) {
  var select = $('<select size="1"></select>');
  if (selectClass) {
    select.addClass(selectClass);
  }
  select.append($('<option value=""></option>'));
  for (var i = 0; i < OC9L00210.staffList.length; i++) {
    var option = '<option value="' + OC9L00210.staffList[i].staffCd + '"';
    if (OC9L00210.staffList[i].staffCd == value) {
      option = option + ' selected';
    }
    option = option + '>' + OC9L00210.staffList[i].staffName + '</option>';
    select.append($(option));
  }
  select.on('change', OC9L00210.changeValue);
  var td = $('<td></td>');
  if (tdClass) {
    td.addClass(tdClass);
  }
  td.append(select);
  return td;
};

/**
  * チェック入力の列を生成する
  * @param {string} tdClass - 列に設定するクラス名
  * @param {string} checkClass - チェックボックスに設定するクラス名
  * @param {boolean} value - 設定する値
  * @return {Element} 生成した列要素
  */
OC9L00210.createInputCheckCol = function(tdClass, checkClass, value) {
  var check = $('<input type=checkbox />');
  if (checkClass) {
    check.addClass(checkClass);
  }
  check.prop('checked', value);
  check.on('change', OC9L00210.changeCheck);
  var td = $('<td></td>');
  if (tdClass) {
    td.addClass(tdClass);
  }
  td.append(check);
  return td;
};

$(function() {
  // タブの生成
  $('#OC9L00210-tab').tabs({ active: 4 });

  /**
   * ToDoリストの全てタブ選択時にデータ再構築
   */
  $('#OC9L00210-tab').tabs({
    beforeActivate: function(event, ui) {
      if (ui.newTab.index() == 4) {
        $('#OC9L00210-all').find('tr:gt(0)').remove();
        $('#OC9L00210-welcome').find('tr:gt(0)').each(function(index, tr) {
          OC9L00210.addTodoList('OC9L00210-all', OC9L00210.getTodoFromTr($(tr)));
        });
        $('#OC9L00210-in-store').find('tr:gt(0)').each(function(index, tr) {
          OC9L00210.addTodoList('OC9L00210-all', OC9L00210.getTodoFromTr($(tr)));
        });
        $('#OC9L00210-forwarding').find('tr:gt(0)').each(function(index, tr) {
          OC9L00210.addTodoList('OC9L00210-all', OC9L00210.getTodoFromTr($(tr)));
        });
        $('#OC9L00210-delivery').find('tr:gt(0)').each(function(index, tr) {
          OC9L00210.addTodoList('OC9L00210-all', OC9L00210.getTodoFromTr($(tr)));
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
  $('.OC9L00210-welcome-add').click(function() {
    OC9L00210.newRow(OC9L00210.PROC_CODE.WELCOME);
  });

  /**
   * ToDoリストの出迎え工程で行を削除する
   */
  $('.OC9L00210-welcome-delete').click(function() {
    OC9L00210.deleteRow(OC9L00210.PROC_CODE.WELCOME);
  });

  /**
   * ToDoリストの店内工程に行を追加する
   */
  $('.OC9L00210-in-store-add').click(function() {
    OC9L00210.newRow(OC9L00210.PROC_CODE.IN_STORE);
  });

  /**
   * ToDoリストの店内工程で行を削除する
   */
  $('.OC9L00210-in-store-delete').click(function() {
    OC9L00210.deleteRow(OC9L00210.PROC_CODE.IN_STORE);
  });

  /**
   * ToDoリストの回送工程に行を追加する
   */
  $('.OC9L00210-forwarding-add').click(function() {
    OC9L00210.newRow(OC9L00210.PROC_CODE.FORWARDING);
  });

  /**
   * ToDoリストの回送工程で行を削除する
   */
  $('.OC9L00210-forwarding-delete').click(function() {
    OC9L00210.deleteRow(OC9L00210.PROC_CODE.FORWARDING);
  });

  /**
   * ToDoリストの引渡し工程に行を追加する
   */
  $('.OC9L00210-delivery-add').click(function() {
    OC9L00210.newRow(OC9L00210.PROC_CODE.DELIVERY);
  });

  /**
   * ToDoリストの引渡し工程で行を削除する
   */
  $('.OC9L00210-delivery-delete').click(function() {
    OC9L00210.deleteRow(OC9L00210.PROC_CODE.DELIVERY);
  });
});

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
OC9L00210.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};
