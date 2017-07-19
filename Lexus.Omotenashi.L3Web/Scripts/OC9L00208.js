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
 * eケア情報
 */
OC9L00208.eCareList = new Array();

/**
 * 一覧URL
 */
OC9L00208.listUrl = '';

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
  var dfd = new jQuery.Deferred();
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
      dfd.reject('eケア情報の読み込みに失敗: ' + OC9L00208.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * eケア情報を設定します。
 * @param {object} data - eケア情報
 * @param {string} kaisyaCd - 会社コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 */
OC9L00208.setData = function(data, kaisyaCd, vclCd, cstmrCd) {
  OC9L00208.kaisyaCd = kaisyaCd;
  OC9L00208.vclCd = vclCd;
  OC9L00208.cstmrCd = cstmrCd;

  OC9L00208.setECare(data);
}

/**
 * 選択されたリストの行であることを示すクラス名
 * @const {string}
 */
OC9L00208.SELECTED_LIST_ROW = 'common-details-selected-list-row';

/**
 * eケア情報を画面に設定します。
 * @param {Object} data - eケア情報
 */
OC9L00208.setECare = function(data) {
  OC9L00208.eCareList = data.eCareList;
  $('#common-details-ecare').find('tr:gt(0)').remove();
  if (data.eCareList != null) {
    for (var i = 0; i < data.eCareList.length; i++) {
      OC9L00208.addCustomerDetailsEcare(data.eCareList[i]);
    }
  }
}

/**
 * eケア情報を画面から取得します。
 * @return {Object} eケア情報
 */
OC9L00208.getECare = function() {
  var data = new Object();
  return data;
}

/**
 * eケアのリストに行を追加する
 * @param {Object} ecare - eケア情報
 */
OC9L00208.addCustomerDetailsEcare = function(ecare) {
  var tr = $('<tr></tr>');
  tr.append('<td>' + ecare.content.replace(/\\n/g, '<br />') + '</td>');
  tr.append(OC9L00208.createTextCol(null, ecare.date));
  tr.append('<td><input type="hidden" class="url" value="' + ecare.sysUrl + '" /></td>');
  tr.on('click', OC9L00208.clickRow);
  $('#common-details-ecare').append(tr);
  if (ecare.listUrl) {
    OC9L00208.listUrl = ecare.listUrl;
  }
}

/**
 * eケア情報をクリック（選択）する
 * @this {tr}
 */
OC9L00208.clickRow = function () {
  if ($(this).hasClass(OC9L00208.SELECTED_LIST_ROW)) {
    $('.' + OC9L00208.SELECTED_LIST_ROW).removeClass(OC9L00208.SELECTED_LIST_ROW);
  } else {
    $('.' + OC9L00208.SELECTED_LIST_ROW).removeClass(OC9L00208.SELECTED_LIST_ROW);
    $(this).addClass(OC9L00208.SELECTED_LIST_ROW);
  }
};

/**
 * テキスト表示の列を生成する
 * @param {string} className - 設定するクラス名
 * @param {string} value - 設定する値
 * @return {Element} 生成した列要素
 */
OC9L00208.createTextCol = function(className, value) {
  var td = $('<td></td>');
  if (className) {
    td.addClass(className);
  }
  td.text(value);
  return td;
}

/**
 * Ajax の通信で発生したエラーメッセージを取得します。
 * @param {Object} XMLHttpRequest - 
 */
OC9L00208.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
} 

$(function() {
  /**
   * 車両ポータル
   */
  $('.OC9L00208-car-portal').click(function() {
    var url = $('.' + OC9L00208.SELECTED_LIST_ROW).find('.url').val();
    if (url) {
      window.open(url, 'popupCarPortal', 'width=400, height=300, menubar=no, toolbar=no, scrollbars=yes').focus();
    } else if (OC9L00208.listUrl) {
      window.open(OC9L00208.listUrl, 'popupCarPortal', 'width=400, height=300, menubar=no, toolbar=no, scrollbars=yes').focus();
    }
  });
});