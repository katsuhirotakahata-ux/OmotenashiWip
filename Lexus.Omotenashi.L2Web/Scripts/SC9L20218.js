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
SC9L20218.searchFlag = 2;

/**
 * 選択されている行
 */
SC9L20218.selectedRow = null;

/**
 * フィルターのチェック状態保持用
 */
SC9L20218.filterCheck = new Array();

/**
 * CSVファイルを出力します。
 */
SC9L20218.csv = function () {

  var okyakumei = "";
  var seiriNo = "";

  if ($('#resultSearchClear').is(':visible')) {
    okyakumei = SC9L20218.knOkyakuseum
    seiriNo = SC9L20218.noSeiriNo;
  }

  window.open(SC9L20218.controllerPath + '/Csv' +
    '?kaisyaCd=' + SC9L20218.kaisyaCd +
    '&tenpoCd=' + SC9L20218.tenpoCd +
    '&knOkyakuseum=' + okyakumei +
    '&noSeiriNo=' + seiriNo);
};

/***
 * 更新します。
 */
// おもてなし-1219 2019/11/21 sh.ka START
//SC9L20218.reload = function() {
//    SC9L20218.showLoading();
//    $.when(
//      SC9L20218.reloadAndon(),
//      SC9L20218.reloadList())
//    .done(function() {
//        SC9L20218.hideLoading();
//    })
//    .fail(function(msg) {
//        alert(msg);
//        SC9L20218.hideLoading();
//    });
//};
SC9L20218.reload = function () {
    // 洗車一覧のリロード処理
    SC9L20218.reloadList();

    // アンドンのリロード処理
    SC9L20218.reloadAndonCarWashWaitTime();
    SC9L20218.reloadAndonVehicleWashNumber();
    SC9L20218.reloadAndonWorkerNumber();
};

/**
 * アンドンを更新します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
//SC9L20218.reloadAndon = function () {
//    var dfd = new jQuery.Deferred();
//    $.ajax({
//        type: 'POST',
//        url: SC9L20218.controllerPath + '/ReloadAndon',
//        data: {
//            'kaisyaCd': SC9L20218.kaisyaCd,
//            'tenpoCd': SC9L20218.tenpoCd,
//            'knOkyakuseum': SC9L20218.knOkyakuseum,
//            'noSeiriNo': SC9L20218.noSeiriNo
//        },
//        success: function (data) {
//            $('#andon').html(data);
//            dfd.resolve();
//        },
//        error: function (XMLHttpRequest, textStatus, errorThrown) {
//            console.error(XMLHttpRequest);
//            dfd.reject(Common.getDispErrorMsg(2, 'アンドン', ''));
//        }
//    });
//    return dfd.promise();
//};

// アンドン「洗車待ち」、「完了台数」を更新します
SC9L20218.reloadAndonVehicleWashNumber = function () {
    SC9L20218.showAndonVehicleWashLoading();
  $.ajax({
    type: 'POST',
    url: SC9L20218.controllerPath + '/ReloadAndonVehicleWashNumber',
    data: {
      'kaisyaCd': SC9L20218.kaisyaCd,
      'tenpoCd': SC9L20218.tenpoCd,
      'knOkyakuseum': SC9L20218.knOkyakuseum,
      'noSeiriNo': SC9L20218.noSeiriNo
    },
    success: function(data) {
      $('#andonVehicleWashNumber').html(data);
      SC9L20218.hideAndonVehicleWashLoading();
      //dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      alert(Common.getDispErrorMsg(2, 'アンドン', ''));
      SC9L20218.hideAndonVehicleWashLoading();
    }
  });
};

// アンドン「洗車待ち時間」を更新します
SC9L20218.reloadAndonCarWashWaitTime = function () {
    SC9L20218.showAndonCarWashLoading();
    $.ajax({
        type: 'POST',
        url: SC9L20218.controllerPath + '/ReloadAndonCarWashWaitTime',
        data: {
            'kaisyaCd': SC9L20218.kaisyaCd,
            'tenpoCd': SC9L20218.tenpoCd,
            'knOkyakuseum': SC9L20218.knOkyakuseum,
            'noSeiriNo': SC9L20218.noSeiriNo
        },
        success: function (data) {
            $('#andonCarWashWaitTime').html(data);
            SC9L20218.hideAndonCarWashLoading();
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            alert(Common.getDispErrorMsg(2, 'アンドン', ''));
            SC9L20218.hideAndonCarWashLoading();
        }
    });
};

// アンドン「作業人数」を更新します
SC9L20218.reloadAndonWorkerNumber = function () {
    //var dfd = new jQuery.Deferred();
    SC9L20218.showAndonWorkerLoading();
    $.ajax({
        type: 'POST',
        url: SC9L20218.controllerPath + '/ReloadAndonWorkerNumber',
        data: {
            'kaisyaCd': SC9L20218.kaisyaCd,
            'tenpoCd': SC9L20218.tenpoCd,
            'knOkyakuseum': SC9L20218.knOkyakuseum,
            'noSeiriNo': SC9L20218.noSeiriNo
        },
        success: function (data) {
            $('#andonWorkerNumber').html(data);
            SC9L20218.hideAndonWorkerLoading();
            //dfd.resolve();
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            alert(Common.getDispErrorMsg(2, 'アンドン', ''));
            SC9L20218.hideAndonWorkerLoading();
            //dfd.reject(Common.getDispErrorMsg(2, 'アンドン', ''));
        }
    });
    //return dfd.promise();
};
// おもてなし-1219 2019/11/21 sh.ka END

/**
 * リストを更新します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
SC9L20218.reloadList = function() {
    // おもてなし-1219 2019/11/21 sh.ka START
    //var dfd = new jQuery.Deferred();
    SC9L20218.showListLoading();
    // おもてなし-1219 2019/11/21 sh.ka END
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
      if ($(data).find('.resultDetail').length == 0) {
        $('#popupCsv').hide();
      } else {
        $('#popupCsv').show();
      }
      // フィルター更新
      SC9L20218.reloadFilter('.resultMokuteki');
      SC9L20218.reloadFilter('.resultMatigaisyutsu');
      // おもてなし-1219 2019/11/21 sh.ka START
      SC9L20218.hideListLoading();
      //dfd.resolve();
      // おもてなし-1219 2019/11/21 sh.ka END
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      // おもてなし-1219 2019/11/21 sh.ka START
      alert(Common.getDispErrorMsg(2, '一覧', ''));
      SC9L20218.hideListLoading();
      //dfd.reject(Common.getDispErrorMsg(2, '一覧', ''));
      // おもてなし-1219 2019/11/21 sh.ka END
    }
  });
  // おもてなし-1219 2019/11/21 sh.ka START
  //return dfd.promise();
  // おもてなし-1219 2019/11/21 sh.ka END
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
};

/**
 * ローディングアイコン表示
 */
// おもてなし-1219 2019/11/21 sh.ka START
SC9L20218.showLoading = function () {
    // 全体
    $('#divLoadingIcon').show();
    // 洗車待ち時間
    $('#AndonCarWashLoadingIcon').show();
    // 洗車待ち
    $('#AndonVehicleWashWaitLoadingIcon').show();
    // 完了台数
    $('#AndonVehicleWashCompLoadingIcon').show();
    // 作業人数
    $('#AndonWorkerLoadingIcon').show();
};

SC9L20218.showListLoading = function () {
    // 全体
    $('#divLoadingIcon').show();
};

SC9L20218.showAndonCarWashLoading = function () {
    // 洗車待ち時間
    $('#AndonCarWashLoadingIcon').show();
};

SC9L20218.showAndonVehicleWashLoading = function () {
    // 洗車待ち
    $('#AndonVehicleWashWaitLoadingIcon').show();
    // 完了台数
    $('#AndonVehicleWashCompLoadingIcon').show();
};

SC9L20218.showAndonWorkerLoading = function () {
    // 作業人数
    $('#AndonWorkerLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L20218.hideLoading = function () {
    // 全体
    $('#divLoadingIcon').hide();
    // 洗車待ち時間
    $('#AndonCarWashLoadingIcon').hide();
    // 洗車待ち
    $('#AndonVehicleWashWaitLoadingIcon').hide();
    // 完了台数
    $('#AndonVehicleWashCompLoadingIcon').hide();
    // 作業人数
    $('#AndonWorkerLoadingIcon').hide();
};

SC9L20218.hideListLoading = function () {
    // 全体
    $('#divLoadingIcon').hide();
};

SC9L20218.hideAndonCarWashLoading = function () {
    // 洗車待ち時間
    $('#AndonCarWashLoadingIcon').hide();
};

SC9L20218.hideAndonVehicleWashLoading = function () {
    // 洗車待ち
    $('#AndonVehicleWashWaitLoadingIcon').hide();
    // 完了台数
    $('#AndonVehicleWashCompLoadingIcon').hide();
};

SC9L20218.hideAndonWorkerLoading = function () {
    // 作業人数
    $('#AndonWorkerLoadingIcon').hide();
};
// おもてなし-1219 2019/11/21 sh.ka END

/**
 * 選択された行の留意事項・ご用命を表示します。
 * @param {Element} row - 選択された行
 */
SC9L20218.popupRyuiGoyomei = function(row) {
  var ryui = row.find('.resultRyui').text();
  var goyomei = row.find('.resultGoyomei').text();
  $('.chip-consideration').html(SC9L20218.CommaToNewLine(ryui));
  $('.chip-consideration').scrollTop(0);
  $('.chip-order').html(SC9L20218.CommaToNewLine(goyomei));
  $('.chip-order').scrollTop(0);
  $('#overlay').show();
  $('#popup').show();
};

/**
 * カンマ区切りの文字列を改行タグを入れた文字列に変換する
 * @param {string} str - カンマ区切りの文字列
 * @return {string} 改行タグ区切りの文字列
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
};

/***
 * 検索処理
 */
SC9L20218.search = function() {
  var text = $('#resultSearchText').val();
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
};

/***
 * 検索表示
 */
SC9L20218.setSearch = function() {
  if (SC9L20218.searchFlag == 1) {
    // 名前
    SC9L20218.noSeiriNo = '';
    $('#resultSearchText').val('');
    $('#resultSearchName').addClass('resultSearchBtn-enable');
    $('#resultSearchNumber').removeClass('resultSearchBtn-enable');

    SessionStorage.setSearchType(0);
  } else if (SC9L20218.searchFlag == 2) {
    // 車番
    SC9L20218.knOkyakuseum = '';
    $('#resultSearchText').val('');
    $('#resultSearchNumber').addClass('resultSearchBtn-enable');
    $('#resultSearchName').removeClass('resultSearchBtn-enable');

    SessionStorage.setSearchType(1);
  }
};

/***
 * フィルター作成
 */
SC9L20218.createFilter = function(target) {
  // フィルターの枠を作成
  $('.resultHead ' + target).append('<div class="resultFilter"></div>');
  $(target + ' .resultFilter').append('<div class="filterDetail"></div>');
  $(target + ' .resultFilter').append('<div class="filterButton"></div>');
  $(target + ' .filterButton').append('<input class="filterCancel" type="button" value="キャンセル" />');
  $(target + ' .filterButton').append('<input class="filterEnter" type="button" value="OK" />');
  $('.resultFilter').hide();
  // フィルターの内容を作成
  SC9L20218.reloadFilter(target);
};

/***
 * フィルター更新
 */
SC9L20218.reloadFilter = function(target) {
  var filterList = new Array();
  $('.resultDetail ' + target).each(function(index, element) {
    var text = $(element).find('.resultMatigaisyutsuItem').eq(0).text();
    if (!text) {
      text = $(element).text();
    }
    if (filterList.indexOf(text) == -1) {
      filterList.push(text);
    }
  });
  filterList.sort();
  for (var i = 0; i < filterList.length; i++) {
    var text = filterList[i];
    filterList[i] = '<div><label><input type="checkbox" value="' + text + '" checked="checked" />' + text + '</label></div>';
  }
  // 削除
  $(target + ' .filterDetail div').remove();
  // 作成
  $(target + ' .filterDetail').append(filterList);
};

/***
 * フィルター検索処理
 */
SC9L20218.filterEnter = function() {
  $('.filterEnter').click(function() {
    $('.resultDetail').hide();
    // 1行ずつ確認
    $('.resultDetail').each(function(index, element) {
      var mokutekiText = $(element).find('.resultMokuteki').text();
      var matigaisyutsuText = $(element).find('.resultMatigaisyutsu .resultMatigaisyutsuItem').eq(0).text();
      if (!matigaisyutsuText) {
        matigaisyutsuText = $(element).find('.resultMatigaisyutsu').text();
      }
      // 来店目的の条件と一致するか
      var dispFlag = false;
      $('.resultMokuteki .filterDetail div').each(function(index, element) {
        if ($(element).find('input').prop('checked')) {
          var filter = $(element).find('input').val();
          if (filter == mokutekiText) {
            dispFlag = true;
          }
        }
      });

      // 来店目的の条件と一致
      if (dispFlag) {
        // 区分の条件と一致するか
        dispFlag = false;
        $('.resultMatigaisyutsu .filterDetail div').each(function(index, element) {
          if ($(element).find('input').prop('checked')) {
            var filter = $(element).find('input').val();
            if (filter == matigaisyutsuText) {
              dispFlag = true;
            }
          }
        });
      }

      // 来店目的と区分に一致している場合に表示
      if (dispFlag) {
        $(element).show();
      }
    });

    $('.resultFilter').hide();
    $('#overlay').hide();
    return false;
  });
};

/***
 * フィルターキャンセル処理
 */
SC9L20218.filterCancel = function() {
  $('.filterCancel').click(function() {
    $('.resultFilter').hide();
    $('#overlay').hide();
    SC9L20218.loadFilterCheck();
    return false;
  });
};

/***
 * フィルターのチェック状態を保存
 */
SC9L20218.saveFilterCheck = function() {
  if ($('.resultFilter').is(':visible')) {
    return;
  }
  SC9L20218.filterCheck = new Array();
  $('.filterDetail div').each(function(index, element) {
    SC9L20218.filterCheck.push($(element).find('input').prop('checked'));
  });
};

/***
 * フィルターのチェック状態を読み込む
 */
SC9L20218.loadFilterCheck = function() {
  $('.filterDetail div').each(function(index, element) {
    $(element).find('input').prop('checked', SC9L20218.filterCheck[index])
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
  $('#pop-cancel').hide();
};

/**
 * 特急確認画面でOK
 */
SC9L20218.popupExpressOk = function() {
  $('#overlay').hide();
  $('#pop-express').hide();
  SC9L20218.showLoading();
  var cdVcl = SC9L20218.selectedRow.find('.resultCdVcl').text();
  var rttId = SC9L20218.selectedRow.find('.resultRttId').text();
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
        alert(msg);
        SC9L20218.hideLoading();
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      alert(Common.getDispErrorMsg(2, '洗車情報', ''));
      SC9L20218.hideLoading();
    }
  });
};

/**
 * 洗車なし確認画面でOK
 */
SC9L20218.popupCandelOk = function () {
    $('#overlay').hide();
    $('#pop-cancel').hide();
    SC9L20218.showLoading();
    var washNo = SC9L20218.selectedRow.find('#resultNoWash').val();
    var washplan = SC9L20218.selectedRow.find('#resultWashPlanDate').val();
    var rttId = SC9L20218.selectedRow.find('.resultRttId').text();
    $.ajax({
        type: 'POST',
        url: SC9L20218.controllerPath + '/Cancel',
        data: {
            'kaisyaCd': SC9L20218.kaisyaCd,
            'tenpoCd': SC9L20218.tenpoCd,
            'washNo': washNo,
            'washplan': washplan,
            'rttId': rttId
        },
        success: function (msg) {
            if (msg == 'OK') {
                SC9L20218.hideLoading();
                SC9L20218.reload();
            } else {
                console.error(msg);
                alert(msg);
                SC9L20218.hideLoading();
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            alert(Common.getDispErrorMsg(2, '洗車情報', ''));
            SC9L20218.hideLoading();
        }
    });
};

/**
 * 復元ﾎﾞﾀﾝ押下
 */
SC9L20218.ResetBtnClick = function (row) {
    $('#overlay').hide();
    $('#pop-cancel').hide();
    SC9L20218.showLoading();
    var washNo = row.find('#resultNoWash').val();
    var washplan = row.find('#resultWashPlanDate').val();
    var rttId = row.find('.resultRttId').text();
    $.ajax({
        type: 'POST',
        url: SC9L20218.controllerPath + '/Reset',
        data: {
            'kaisyaCd': SC9L20218.kaisyaCd,
            'tenpoCd': SC9L20218.tenpoCd,
            'washNo': washNo,
            'washplan': washplan,
            'rttId': rttId
        },
        success: function (msg) {
            if (msg == 'OK') {
                SC9L20218.hideLoading();
                SC9L20218.reload();
            } else {
                console.error(msg);
                alert(msg);
                SC9L20218.hideLoading();
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            alert(Common.getDispErrorMsg(2, '洗車情報', ''));
            SC9L20218.hideLoading();
        }
    });
};

/**
 * 洗車なし確認画面を表示します。
 * @param {Element} row - 選択された行
 */
SC9L20218.popupCancel = function (row) {
    SC9L20218.selectedRow = row;
    $('#overlay').show();
    $('#pop-cancel').show();
};

$(function() {
  /**
   * 画面読み込み時
   */
  $(window).load(function() {
    // フィルター作成
    SC9L20218.createFilter('.resultMokuteki');
    SC9L20218.createFilter('.resultMatigaisyutsu');
    SC9L20218.filterEnter();
    SC9L20218.filterCancel();

    // セッションストレージより値を取得
    // 検索種別の取得
    var type = SessionStorage.getSearchType();
    if (type == 0) {
      SC9L20218.searchFlag = 1;
      SC9L20218.setSearch();
    } else {
      SC9L20218.searchFlag = 2;
      SC9L20218.setSearch();
    }

    // 入力値の取得
    var value = SessionStorage.getSearchValue();
    if (value != null) {
      $('#resultSearchText').val(value);
      if (type == 0) {
        SC9L20218.knOkyakuseum = value;
      } else {
        SC9L20218.noSeiriNo = value;
      }
    }
  });
  /**
   * 名前
   */
  $('#resultSearchName').on('click', function () {
    if ($('#resultSearchClear').is(':visible')) {
      return;
    }
    SC9L20218.searchFlag = 1;
    SC9L20218.setSearch();

    // 入力値の削除
    SessionStorage.removeSearchValue();

    $("#resultSearchText").focus();
  });
  /**
   * 車番
   */
  $('#resultSearchNumber').on('click', function () {
    if ($('#resultSearchClear').is(':visible')) {
      return;
    }
    SC9L20218.searchFlag = 2;
    SC9L20218.setSearch();

    // 入力値の削除
    SessionStorage.removeSearchValue();

    $("#resultSearchText").focus();
  });
  /**
   * 検索
   */
  $('#resultSearchEnter').on('click', function () {
    if ($('#divLoadingIcon').is(':visible')) {
      return;
    }

    var val = $('#resultSearchText').val().trim();
    if (val == "" || val == null) {
      return;
    }

    // 検索条件を固定化する
    $('#resultSearchEnter').css("display", "none");
    $('#resultSearchClear').css("display", "inline-block");
    $("#resultSearchText").prop('disabled', true);

    SC9L20218.search();
  });

  /* 検索条件テキストボックスでエンター押下 */
  $("#resultSearchText").on("keydown", function (e) {
    if (e.which == 13 || e.which == 123) {
      var val = $('#resultSearchText').val().trim();
      if (val == "" || val == null) {
        return;
      }

      // SessionStorageへテキスト入力値を保存
      SessionStorage.setSearchValue(val);

      $("#resultSearchEnter").click();
    } 
  });

  /* 検索条件テキストボックスのフォーカス外れた処理 */
  $("#resultSearchText").on("focusout", function (e) {

    // SessionStorageへテキスト入力値を保存
    SessionStorage.setSearchValue($('#resultSearchText').val());
  });
 /**
 * 検索クリア
 */
  $('#resultSearchClear').on('click', function () {
    if ($('#divLoadingIcon').is(':visible')) {
      return;
    }
    // 検索条件を初期化する
    $('#resultSearchEnter').css("display", "inline-block");
    $('#resultSearchClear').css("display", "none");
    $("#resultSearchText").prop('disabled', false);
    $('#resultSearchText').val('');

    // SessionStorageの情報をクリアする。
    // 検索種別の削除 
    SessionStorage.removeSearchType();
    // 入力値の削除
    SessionStorage.removeSearchValue();

    $("#resultSearchText").focus();

    SC9L20218.search();
  });
  /**
   * 来店目的
   */
  $('.resultHead .resultMokuteki').on('click', function() {
    SC9L20218.saveFilterCheck();
    $('#overlay').show();
    $(this).find('.resultFilter').show();
  });
  /**
   * 区分
   */
  $('.resultHead .resultMatigaisyutsu').on('click', function() {
    SC9L20218.saveFilterCheck();
    $('#overlay').show();
    $(this).find('.resultFilter').show();
  });

  // 留意事項・ご用命
  $('#Detail').on('click', '.resultDetail .resultRyuiGoyomei', function() {
    SC9L20218.popupRyuiGoyomei($(this).parents('.resultDetail'));
  });

  // 特急
  $('#Detail').on('click', '.expressBlue', function() {
    // 完了している場合は処理を行わない
    if ($(this).parent().parent().hasClass('status-complete')) {
      return;
    }
    SC9L20218.popupExpress($(this).parents('.resultDetail'));
    return false;
  });

    // 洗車なし
  $('#Detail').on('click', '.cancelBtn', function () {
      // 完了している場合は処理を行わない
      if ($(this).parent().parent().hasClass('status-complete')) {
          return;
      }
      SC9L20218.popupCancel($(this).parents('.resultDetail'));
      return false;
  });
    // 復元
  $('#Detail').on('click', '.resetBtn', function () {

      SC9L20218.ResetBtnClick($(this).parents('.resultDetail'));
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
    // 洗車なし確認画面でOK
  $('.pop-cancel-ok').click(function () {
      SC9L20218.popupCandelOk();
  });

  // オーバーレイ
  $('#overlay').click(function() {
    $('.resultFilter').hide();
    $('#popup').hide();
    $('#pop-express').hide();
    $('#pop-cancel').hide();
    $('#overlay').hide();
    SC9L20218.loadFilterCheck();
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
