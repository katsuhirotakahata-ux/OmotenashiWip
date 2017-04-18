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

/***
 * 検索用のフラグ 1：名前, 2：車番
 */
SC9L20218.searchFlag = 1;

/**
 * 選択されている行
 */
SC9L20218.selectedRow = null;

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

      // ポップアップ
      $('.resultDetail div').click(function() {
        SC9L20218.popupRyuiGoyomei($(this).parents(".resultDetail"));
      });
      // 名前
      $('#resultSearchName').click(function() {
        SC9L20218.searchFlag = 1;
        SC9L20218.setSearch();
      });
      // 車番
      $('#resultSearchNumber').click(function() {
        SC9L20218.searchFlag = 2;
        SC9L20218.setSearch();
      });
      // 検索
      $('#resultSearchEnter').click(function() {
        SC9L20218.search();
      });
      // 来店目的
      $('.resultHead .resultMokuteki').click(function() {
        SC9L20218.createFilter('.resultMokuteki');
      });
      // 区分
      $('.resultHead .resultMatigaisyutsu').click(function() {
        SC9L20218.createFilter('.resultMatigaisyutsu');
      });
      // 特急
      $('.expressBlue').click(function() {
        SC9L20218.popupExpress($(this).parents(".resultDetail"));
        return false;
      });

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
};

/**
 * タイトルの時刻を設定します。
 */
setHeaderDateTime = function() {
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
}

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

/***
 * 更新します。
 */
SC9L20218.searchEnter = function() {
  // TODO: 更新処理
};

/**
 * 選択された行の留意事項・ご用命を表示します。
 * @param {Element} row - 選択された行
 */
SC9L20218.popupRyuiGoyomei = function(row) {
  var ryui = row.find(".resultRyui").text();
  var goyomei = row.find(".resultGoyomei").text();
  $('.chip-consideration').html(SC9L20218.CommaToNewLine(ryui));
  $('.chip-consideration').scrollTop(0);
  $('.chip-order').html(SC9L20218.CommaToNewLine(goyomei));
  $('.chip-order').scrollTop(0);
  $('#overlay').show();
  $('#popup').show();
};

/**
 * カンマ区切りの文字列を改行コードを入れた文字列に変換する
 */
SC9L20218.CommaToNewLine = function(str) {
  var array = str.split(',');
  // 1行ならそのまま返す
  if (array.length == 1) {
    return str;
  }
  var text = '';
  for (var i = 0; i < array.length; i++) {
    text += array[i] + '<br />';
  }
  return text;
}
/***
 * 検索処理
 */
SC9L20218.search = function() {
  var text = $('#resultSearchText').val();
  if (!text) {
    return;
  }
  $('.resultDetail > div').hide();
  if (SC9L20218.searchFlag == 1) {
    // 名前検索
    SC9L20218.knOkyakuseum = text;
    SC9L20218.noSeiriNo = '';
    SC9L20218.reload();
  } else if (SC9L20218.searchFlag == 2) {
    // 車番検索
    SC9L20218.knOkyakuseum = '';
    SC9L20218.noSeiriNo = text;
    SC9L20218.reload();
  }
}
/***
 * 検索表示
 */
SC9L20218.setSearch = function() {
  if (SC9L20218.searchFlag == 1) {
    // 名前
    SC9L20218.noSeiriNo = '';
    $('#resultSearchText').val('');
    $('#resultSearchName').prop('disabled', true);
    $('#resultSearchNumber').prop('disabled', false);
  } else if (SC9L20218.searchFlag == 2) {
    // 車番
    SC9L20218.knOkyakuseum = '';
    $('#resultSearchText').val('');
    $('#resultSearchNumber').prop('disabled', true);
    $('#resultSearchName').prop('disabled', false);
  }
}
/***
 * フィルター作成
 */
SC9L20218.createFilter = function (target) {
  if ($('#resultFilter').is(':visible')) {
    return;
  }
  var filterList = new Array();
  $('.resultDetail ' + target).each(function (index, element) {
    var text = $(element).text();
    var textList = text.split('\n');
    for (var i = 0; i < textList.length; i++) {
      if (textList[i]) {
        text = textList[i];
        break;
      }
    }
    var flag = true;
    var filter = '<div><input type="checkbox" value="' + text + '" />' + text + '</div>';
    $(filterList).each(function (index, element) {
      if (element == filter) {
        flag = false;
      }
    });
    if (flag) {
      filterList.push(filter);
    }
  });
  // 表示作成
  $('.resultHead ' + target).append('<div id="resultFilter"></div>');
  $('#resultFilter').append('<div id="filterDetail"></div>');
  $('#resultFilter').append('<div id="filterButton"></div>');
  $('#filterDetail').append(filterList);
  $('#filterButton').append('<input id="filterCancel" type="button" value="キャンセル" />');
  $('#filterButton').append('<input id="filterEnter" type="button" value="OK" />');
  // ボタン
  SC9L20218.filterEnter(target);
  SC9L20218.filterCancel();
}
/***
 * フィルター検索処理
 */
SC9L20218.filterEnter = function (target) {
  $('#filterEnter').click(function() {
    $('.resultDetail').hide();
    $('#filterDetail div').each(function (index, element) {
      if ($(element).find('input').prop('checked')) {
        var filter = $(element).find('input').val();
        $('.resultDetail > div').each(function (index, element) {
          var text = $(element).filter(target).text();
          var textList = text.split('\n');
          for (var i = 0; i < textList.length; i++) {
            if (textList[i]) {
              text = textList[i];
              break;
            }
          }
          if (text == filter) {
            $(this).parent().show();
          }
        });
      }
    });
    $('#resultFilter').remove();
    return false;
  });
};

/***
 * フィルターキャンセル処理
 */
SC9L20218.filterCancel = function() {
  $('#filterCancel').click(function() {
    $('#resultFilter').remove();
    return false;
  });
};

/**
 * 特急確認画面を表示します。
 * @param {Element} row - 選択された行
 */
SC9L20218.popupExpress = function(row) {
  SC9L20218.selectedRow = row;
  $('#overlay').show();
  $('#pop-express').show();
};

/**
 * 特急確認画面でキャンセル
 */
SC9L20218.popupExpressCancel = function() {
  SC9L20218.selectedRow = null;
  $('#overlay').hide();
  $('#pop-express').hide();
};

/**
 * 特急確認画面でOK
 */
SC9L20218.popupExpressOk = function() {
  $('#overlay').hide();
  $('#pop-express').hide();
  SC9L20218.showLoading();
  var cdVcl = SC9L20218.selectedRow.find(".resultCdVcl").text();
  var rttId = SC9L20218.selectedRow.find(".resultRttId").text();
  $.ajax({
    type: 'POST',
    url: SC9L20218.controllerPath + '/Express',
    data: {
      'kaisyaCd': SC9L20218.kaisyaCd,
      'tenpoCd': SC9L20218.tenpoCd,
      'cdVcl': cdVcl,
      'rttId': rttId
    },
    success: function(msg) {
      if (msg == 'OK') {
        SC9L20218.hideLoading();
        SC9L20218.reload();
      } else {
        console.error(msg);
        alert('特急対応に失敗: ' + msg);
        SC9L20218.hideLoading();
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      alert('特急対応に失敗: ' + SC9L20218.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      SC9L20218.hideLoading();
    }
  });
};

$(function() {
  /**
   * 名前
   */
  $('#resultSearchName').click(function() {
    SC9L20218.searchFlag = 1;
    SC9L20218.setSearch();
  });
  /**
   * 車番
   */
  $('#resultSearchNumber').click(function() {
    SC9L20218.searchFlag = 2;
    SC9L20218.setSearch();
  });
  /**
   * 検索
   */
  $('#resultSearchEnter').click(function() {
    SC9L20218.search();
  });
  /**
   * 来店目的
   */
  $('.resultHead .resultMokuteki').click(function() {
    SC9L20218.createFilter('.resultMokuteki');
  });
  /**
   * 区分
   */
  $('.resultHead .resultMatigaisyutsu').click(function() {
    SC9L20218.createFilter('.resultMatigaisyutsu');
  });
  // ポップアップ
  $('.resultDetail div').click(function() {
    SC9L20218.popupRyuiGoyomei($(this).parents(".resultDetail"));
  });

  // 特急
  $('.expressBlue').click(function() {
    SC9L20218.popupExpress($(this).parents(".resultDetail"));
    return false;
  });
  // 特急確認画面でキャンセル
  $('.pop-express-cancel').click(function() {
    SC9L20218.popupExpressCancel();
  });
  // 特急確認画面でOK
  $('.pop-express-ok').click(function() {
    SC9L20218.popupExpressOk();
  });

  // オーバーレイ
  $('#overlay').click(function() {
    $('#popup').hide();
    $('#pop-express').hide();
    $('#overlay').hide();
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
