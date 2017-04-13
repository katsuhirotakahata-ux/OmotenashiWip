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
 * 洗車一覧ボードを閉じます。
 */
SC9L20218.close = function() {
  if (window.parent.SC9L20218 && (typeof window.parent.SC9L20218.close) == 'function') {
    window.parent.SC9L20218.close();
  }
};

/**
 * CSVファイルを出力します。
 */
SC9L20218.csv = function() {
  // TODO: CSV出力
};

/***
 * 更新します。
 */
SC9L20218.reload = function() {
  // TODO: 更新処理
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
  $('#SC9L20218_Loading').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L20218.hideLoading = function() {
  $('#SC9L20218_Loading').hide();
};

$(function() {
  /**
   * 閉じる
   */
  $('#popupCancel').click(function() {
    SC9L20218.close();
  });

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

  SC9L20218.setTitleTime();
  setInterval(SC9L20218.setTitleTime, 1000);

  SC9L20218.hideLoading();
});
