/**
 * @fileoverview 洗車一覧ボードで利用するJavaScript
 */

SC9L20218 = function() {
};

/**
 * 洗車一覧ボードを管理するコントローラへのパス
 */
SC9L20218.controllerPath = 'SC9L20218';

/**
 * 会社コード
 */
SC9L20218.kaisyaCd = '';

/**
 * 店舗コード
 */
SC9L20218.tenpoCd = '';

/**
 * 顧客名
 */
SC9L20218.knOkyakuseum = '';

/**
 * 車番
 */
SC9L20218.noSeiriNo = '';

/**
 * CSVファイルを出力します。
 */
SC9L20218.csv = function() {
  window.open(SC9L20218.controllerPath + '/Csv'
    + '?kaisyaCd=' + SC9L20218.kaisyaCd
    + '&tenpoCd=' + SC9L20218.tenpoCd
    + '&knOkyakuseum=' + SC9L20218.knOkyakuseum
    + '&noSeiriNo=' + SC9L20218.noSeiriNo);
};

/***
 * 更新します。
 */
SC9L20218.reload = function() {
  SC9L20218.showLoading();
  $.when(
    SC9L20218.reloadAndon(),
    SC9L20218.reloadList())
  .done(function() {
    SC9L20218.hideLoading();
  })
  .fail(function(msg) {
    alert(msg);
    SC9L20218.hideLoading();
  });
};

/**
 * アンドンを更新します。
 */
SC9L20218.reloadAndon = function() {
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: SC9L20218.controllerPath + '/ReloadAndon',
    data: {
      'kaisyaCd': SC9L20218.kaisyaCd,
      'tenpoCd': SC9L20218.tenpoCd,
      'knOkyakuseum': SC9L20218.knOkyakuseum,
      'noSeiriNo': SC9L20218.noSeiriNo
    },
    success: function(data) {
      $('#andon').html(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('読み込みに失敗: ' + SC9L20218.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
};

/**
 * リストを更新します。
 */
SC9L20218.reloadList = function() {
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: SC9L20218.controllerPath + '/ReloadList',
    data: {
      'kaisyaCd': SC9L20218.kaisyaCd,
      'tenpoCd': SC9L20218.tenpoCd,
      'knOkyakuseum': SC9L20218.knOkyakuseum,
      'noSeiriNo': SC9L20218.noSeiriNo
    },
    success: function(data) {
      $('#Detail').html(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('読み込みに失敗: ' + SC9L20218.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
};

/**
 * タイトルの時刻を設定します。
 */
SC9L20218.setTitleTime = function() {
  var dateTime = new Date();

  var date = '';
  date += dateTime.getFullYear() + '年';
  date += ('0' + (dateTime.getMonth() + 1)).slice(-2) + '月';
  date += ('0' + dateTime.getDate()).slice(-2) + '日　';
  $('#header-date').text(date);

  var time = '';
  time += ('0' + dateTime.getHours()).slice(-2) + ':';
  time += ('0' + dateTime.getMinutes()).slice(-2);
  $('#header-time').text(time);
};

/**
 * ローディングアイコン表示
 */
SC9L20218.showLoading = function() {
  $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L20218.hideLoading = function() {
  $('#divLoadingIcon').hide();
};

$(function() {
  /**
   * CSV出力
   */
  $('#popupCsv').click(function() {
    SC9L20218.csv();
  });

  /**
   * 更新
   */
  $('#popupReload').click(function() {
    SC9L20218.reload();
  });

  /**
   * ロゴクリックによる遷移メニュー表示
   */
  $('.page-header-title-logo').click(function() {
    if ($('#SC9L20218-menu-overlay')[0]) {
      return;
    }
    var overlay = $('<div id="SC9L20218-menu-overlay"></div>');
    overlay.click(function() {
      $('.SC9L20218-menu').hide();
      $(this).hide();
      $(this).remove();
    });
    $('body').append(overlay);
    $('.SC9L20218-menu').show();
  });

  /**
   * 時刻更新
   */
  SC9L20218.setTitleTime();
  setInterval(SC9L20218.setTitleTime, 1000);

  SC9L20218.hideLoading();
});

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L20218.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};
