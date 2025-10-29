/**
 * @fileoverview メモ情報登録・編集で利用するJavaScript
 */
SC9L00248PopUp = function () {
}

/**
 * 申し送りリスト
 */
SC9L00248PopUp.transferOfList = new Array();

/**
 * 編集用のリスト
 */
SC9L00248PopUp.editList = new Array();

/**
 * マスタ編集用のリスト
 */
SC9L00248PopUp.editMasterList = new Array();

/**
 * 今日の日付
 */
SC9L00248PopUp.today = '';

/**
 * カレンダーアイコンのパス
 */
SC9L00248PopUp.calendarIconPath = '/Image/SC9L00248_calendar.png';

/**
 * 来店通知ID
 */
SC9L00248PopUp.rttId = 0;

/**
 * 顧客ID
 */
SC9L00248PopUp.cstmrCd = 0;

/**
 * 車両ID
 */
SC9L00248PopUp.vclCd = 0;

/**
 * エラートラップ用の関数を定義する
 * @param {object} ns - 名前空間(namespace)
 */
(function (ns) {
  /**
    * エラートラップを行いつつ引数で指定されたアクションを実行します
    * @param {function} action - 実行したいアクション
    * @param {function} error - 例外発生時に行う処理
    * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
    * @return {object} actionの戻り値
    */
  ns.tryAction = ns.tryAction || function (action, error, complete) {

    try {

      if (action) {

        return action.call(this);
      }

    } catch (e) {

      console.log("tryAction Error: " + e.message, e);

      if (error) {

        error.call(this, e);
      }

    } finally {

      if (complete) {

        complete.call(this);
      }
    }
  };

  /**
    * エラートラップを行いつつ引数で指定されたアクションを実行する関数を作成します
    * @param {function} action - 実行したいアクション
    * @param {function} error - 例外発生時に行う処理
    * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
    */
  ns.createTryAction = ns.createTryAction || function (action, error, complete) {

    return function () {

      var args = arguments;

      ns.tryAction.call(this, function () { action.apply(this, args) }, error, complete)
    };
  };

  /**
    * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
    * @param {object} params - Ajaxのパラメータ
    * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
    */
  ns.tryAjax = ns.tryAjax || function (params, finallyAction) {

    var innerSuccess = params.success;
    var innerError = params.error;
    var innerComplete = params.complete;

    if (params.success) {

      params.success = function () {

        var args = arguments;

        ns.tryAction.call(this, function () { innerSuccess.apply(this, args); });
      };
    }

    if (params.error) {

      params.error = function () {

        var args = arguments;

        ns.tryAction.call(this, function () { innerError.apply(this, args); });
      };
    }

    params.complete = function () {

      var args = arguments;

      ns.tryAction.call(this, function () {

        if (innerComplete) {

          innerComplete.apply(this, args);
        }

      }, null, finallyAction);
    };

    return $.ajax(params);
  };

  /** 
   * エラートラップを行いつつ引数で指定されたパラメータでAjaxによるPOSTアクセスを実行します 
   * @param {string} url - POST先URL 
   * @param {object} data - 送信データ 
   * @param {function} resultAction - サーバーからの応答に対する処理関数 
   * @param {string} dataType - サーバー応答のデータ種別 
   * @param {function} finallyAction - POSTアクセス後の処理完了後に行う後処理用関数 
   */
  ns.tryPost = ns.tryPost || function (url, data, resultAction, dataType, finallyAction) {

    var innerAction = resultAction;

    if (resultAction) {

      resultAction = function () {

        var args = arguments;

        ns.tryAction.call(this, function () { innerAction.apply(this, args); }, null, finallyAction);
      };

    } else {

      resultAction = finallyAction;
    }

    return $.post(url, data, resultAction, dataType);
  };
})(SC9L00248PopUp);


/////////////////////////////////////////////////////////////////////////
// 初期表示
/////////////////////////////////////////////////////////////////////////
/**
 * データを一括で読み込みます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} rttCd - 来店通知ID
 */
SC9L00248PopUp.loadAll = function (cstmrCd, vclCd, rttCd) {

  var action = function () {

    SC9L00248PopUp.showLoading();

    // 一括で読み込み
    SC9L00248PopUp.tryAjax({
      type: 'POST',
      url: SC9L00248.controllerPath + '/LoadAll',
      data: {
        'cstmrCd': cstmrCd,
        'vclCd': vclCd,
        'rttCd': rttCd
      },
      success: function (data) {
        // 全データの読み込みが完了
        SC9L00248PopUp.setData(data);
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        // エラーが発生
        console.error(XMLHttpRequest);
        alert('読込に失敗しました。');
      }
    }, SC9L00248PopUp.hideLoading);
  };

  var error = SC9L00248PopUp.hideLoading;

  SC9L00248PopUp.tryAction.call(this, action, error);
};
/**
 * ローディングアイコン表示
 */
SC9L00248PopUp.showLoading = function () {
  $('#SC9L00248_Loading').show();

  //setTimeout(function () {
  //  $("#SC9L00248_Loading").css("z-index", "5000");
  //}, 100);
};

/**
 * ローディングアイコン非表示
 */
SC9L00248PopUp.hideLoading = function () {
  $('#SC9L00248_Loading').hide();

  //setTimeout(function () {
  //  $("#SC9L00248_Loading").css("z-index", "0");
  //}, 100);
};

/**
 * カレンダーから受け取った日付を"yy’MM/dd"の形に変更します
 * @param {string} date - 日付(yyyyMMdd または yyyy/MM/dd)
 */
SC9L00248PopUp.DateFormat = function (date) {
  if (date) {
    if (date.length == 8) {
      return date.substr(2, 2) + '’' + date.substr(4, 2) + '/' + date.substr(6, 2);
    } else {
      var dates = date.split('/');
      return dates[0].substr(2, 2) + '’' + dates[1] + '/' + dates[2];
    }
  }
}

/**
 * データを設定します。
 * @param {Object} data - データ
 */
SC9L00248PopUp.setData = function (data) {
  var date = new Date();
  SC9L00248PopUp.today = date.getFullYear() + '/' +
             ('0' + (Number(date.getMonth()) + 1)).slice(-2) + '/' +
             ('0' + date.getDate()).slice(-2);
  SC9L00248PopUp.transferOfList = data.TransferOfList;

  SC9L00248PopUp.editList = SC9L00248PopUp.sortTransferOf(JSON.parse(JSON.stringify(SC9L00248PopUp.transferOfList.TransferOfList)));
  $('.SC9L00248-pop li').remove();
  $('.edit-text').val('');
    // マスターの内容を表示
  SC9L00248PopUp.editMasterList = JSON.parse(JSON.stringify(SC9L00248PopUp.transferOfList.TransferOfMasterList));
  $.each(SC9L00248PopUp.editMasterList, function (index, model) {
    var checked = '';
    if (model.KbSelect == '1') {
      checked = ' checked="checked"';
    }

    if (model.FgFuncSetting == '1') {
      $('#SC9L00248-func-setting-ul').append('<li style="padding-left:31px;"></li>');
      $('.SC9L00248-pop #SC9L00248-func-setting-ul li').filter(':last').append('<label style="position: relative;"><input class="settingChkBox2" type="checkbox" value="' + index + '"' + checked + '/><span class="image"></span>' + escapeHTML(model.MjText || '') + '</label>');
      if (model.KbTuti == '20') {
        $('.SC9L00248-pop #SC9L00248-func-setting-ul li').filter(':last').find('select').append($('<option>').val('20').text(OC9L00230.DateFormat(model.DdTutied)));
      }
      $('.SC9L00248-pop #SC9L00248-func-setting-ul li').filter(':last').find('select').val(model.KbTuti);
    }
    else {
      $('#SC9L00248-pop-choice-ul').append('<li></li>');
      $('.SC9L00248-pop #SC9L00248-pop-choice-ul li').filter(':last').append('<label><input class="settingChkBox" type="checkbox" value="' + index + '"' + checked + '/>' + escapeHTML(model.MjText || '') + '</label>'); //.append(OC9L00230.Calendar);
      if (model.KbTuti == '20') {
      $('.SC9L00248-pop #SC9L00248-pop-choice-ul li').filter(':last').find('select').append($('<option>').val('20').text(OC9L00230.DateFormat(model.DdTutied)));
      }
      $('.SC9L00248-pop #SC9L00248-pop-choice-ul li').filter(':last').find('select').val(model.KbTuti);
    }
  });
  // リストの内容を表示
  $.each(SC9L00248PopUp.editList, function (index, model) {
    var checked = '';
    if (model.KbDelete == '0') {
      checked = ' checked="checked"';
    }
    $('#SC9L00248-pop-free-ul').append('<li></li>');
    $('.SC9L00248-pop li').filter(':last').append('<label><input class="settingChkBox" type="checkbox" value="' + index + '"' + checked + '/>' + '<input id="edit-memo-' + index + '"' + 'class="memo-edit-text" value="' + (model.MjValue || '') + '"' + 'type="text"' + 'maxLength="50"' + '/>' + '<label>'); //.append(SC9L00248PopUp.Calendar);
    if (model.KbTuti == '20') {
      $('.SC9L00248-pop li').filter(':last').find('select').append($('<option>').val('20').text(SC9L00248PopUp.DateFormat(model.DdTutied)));
    }
    $('.SC9L00248-pop li').filter(':last').find('select').val(model.KbTuti);
  });
  SC9L00248PopUp.setUpCheckbox();
  //$('.SC9L00248-pop .tit').text('メモ');
  //$('.SC9L00248-pop .tit').removeClass('infoIconMaintenance');
  //$('.SC9L00248-pop .tit').addClass('infoIconShin');
  //$('.SC9L00248-pop .tit').removeClass('infoIcon');
  $('.SC9L00248-pop .period').show();
  SC9L00248PopUp.setUpCalendar();
  // 編集時の処理
  $(".memo-edit-text").unbind("change");
  $('.memo-edit-text').on('change', function () {
      // IDを取得し、値を抽出
      var id = $(this).attr('id');
      const index = id.replace("edit-memo-", "");
      // 値が異なるかの判定
      if (SC9L00248PopUp.editList[index].MjValue != $(this).val()) {
          //現在の日付と時刻を取得
          const date = new Date();
          const today =
              date.getFullYear() +
              "/" +
              ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
              "/" +
              ("0" + date.getDate()).slice(-2) +
              " " +
              ("0" + date.getHours()).slice(-2) +
              ":" +
              ("0" + date.getMinutes()).slice(-2) +
              ":" +
              ("0" + date.getSeconds()).slice(-2);
          // 日付を更新
          SC9L00248PopUp.editList[index].DtKosin = today;
          // 名前を登録
          var value = $(this).val();
          SC9L00248PopUp.editList[index].MjValue = value;
      }
  });
  // 追加ボタン
  $('.next').unbind('click');
  $('.next').click(function () {
    SC9L00248PopUp.createTransferOf();
    SC9L00248PopUp.setUpCheckbox();
    $('.edit-text').focus();
  });
  // 登録
  // $('.SC9L00248-commit').unbind('click');
  // $('.SC9L00248-commit').click(function () {
  //   SC9L00248PopUp.transferOfList.TransferOfMasterList = JSON.parse(JSON.stringify(SC9L00248PopUp.editMasterList));
  //   SC9L00248PopUp.transferOfList.TransferOfList = JSON.parse(JSON.stringify(SC9L00248PopUp.editList));
  // });
};

/**
 * 申し送りリストを降順にソート
 * @param {Array} modelList - 申し送りリスト
 */
SC9L00248PopUp.sortTransferOf = function (modelList) {
    if (modelList != null) {
        // 降順にソート
        modelList.sort(function (a, b) {
            var dateAA = new Date(a.DtKosin);
            var dateBA = new Date(b.DtKosin);
            if ((a.DtKosin || b.DtKosin) && (a.DtKosin != b.DtKosin)) {
                return dateBA - dateAA;
            }
            var dateA = new Date(a.DtSakusei);
            var dateB = new Date(b.DtSakusei);
            return dateB - dateA;
        })
    }
    return modelList;
}

/**
 * 申し送りを作成します。
 */
SC9L00248PopUp.createTransferOf = function () {
  var text = $.trim($('.edit-text').val());
  if (text && text.length <= 50) {
    const date = new Date();
    //現在の日付と時刻を取得
    const today =
        date.getFullYear() +
        "/" +
        ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
        "/" +
        ("0" + date.getDate()).slice(-2) +
        " " +
        ("0" + date.getHours()).slice(-2) +
        ":" +
        ("0" + date.getMinutes()).slice(-2) +
        ":" +
        ("0" + date.getSeconds()).slice(-2);
    var model = new Object();
    var index = $('.SC9L00248-pop #SC9L00248-pop-free-ul li').length;
    // var code = $('.SC9L00248-pop .edit select').val();
    var code = '10'; // 今回のみ固定
    $('.edit-text').val('');
    model.CdMsoklist = '0';
    model.MjValue = text;
    model.KbTuti = code;
    if (code == '20') {
      model.DdTutied = $('.SC9L00248-pop .edit .detail-picker').val();
    } else {
      model.DdTutied = '';
    }
    model.KbDelete = '0';
    model.CdRtuke = '0';
    model.KbEdit = '0';
    model.DtSakusei = today;
    model.DtKosin = today;

    // フリー項目を編集した箇所の値詰めなおし
    SC9L00248PopUp.editList.sort(function (a, b) {
        var dateAA = a.DtKosin ? new Date(a.DtKosin) : new Date(0);
        var dateBA = b.DtKosin ? new Date(b.DtKosin) : new Date(0);
        return dateBA - dateAA;
    });
    SC9L00248PopUp.editList.unshift(model);
    $('#SC9L00248-pop-free-ul').empty();

    // フリー項目表示
    $.each(SC9L00248PopUp.editList, function (index, model) {
      if (model.MjValue !== '') {
          var checked = "";
          if (model.KbDelete == "0") {
              checked = ' checked="checked"';
          }
          $('#SC9L00248-pop-free-ul').append('<li></li>');
          $('.SC9L00248-pop li').filter(':last').append('<label><input class="settingChkBox" type="checkbox" value="' + index + '" ' + checked + '/>' + '<input id="edit-memo-' + index + '"' + 'class="memo-edit-text" value="' + (model.MjValue || '') + '"' + 'type="text"' + 'maxLength="50"' + '/>' + '<label>').append($('.SC9L00248-pop .edit .period'));
      }
     });
    // $('.SC9L00248-pop .edit .edit-text').after(SC9L00248PopUp.Calendar);
    // 編集時の処理
    $(".memo-edit-text").unbind("change");
    $('.memo-edit-text').on('change', function () {
        // IDを取得し、値を抽出
        var id = $(this).attr('id');
        const index = id.replace("edit-memo-", "");
        // 値が異なるかの判定
        if (SC9L00248PopUp.editList[index].MjValue != $(this).val()) {
            //現在の日付と時刻を取得
            const date = new Date();
            const today =
                date.getFullYear() +
                "/" +
                ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
                "/" +
                ("0" + date.getDate()).slice(-2) +
                " " +
                ("0" + date.getHours()).slice(-2) +
                ":" +
                ("0" + date.getMinutes()).slice(-2) +
                ":" +
                ("0" + date.getSeconds()).slice(-2);
            // 日付を更新
            SC9L00248PopUp.editList[index].DtKosin = today;
            // 名前を登録
            var value = $(this).val();
            SC9L00248PopUp.editList[index].MjValue = value;
        }
    });
    SC9L00248PopUp.setUpCalendar();
  }
}

/**
 * 動的に作った期間選択部品にイベントを設定します
 */
SC9L00248PopUp.setUpCalendar = function () {
  // 詳細画面用のカレンダー
  $('.detail-picker').datepicker({
    dateFormat: 'yymmdd',
    showWeek: false,
    showMonth: false,
    showOn: 'button',
    buttonImageOnly: true,
    buttonImage: SC9L00248PopUp.calendarIconPath,
    buttonText: '',
  });

  // カレンダー選択後の処理
  $('.detail-picker').unbind('change');
  $('.detail-picker').change(function () {
    $(this).parent().find('select option[value="20"]').remove();
    $(this).parent().find('select').append($('<option>').val('20').text(SC9L00248PopUp.DateFormat($(this).val())));
    $(this).parent().find('select').val('20');
    $(this).parent().find('select').change();
  });

  // セレクトボックスの処理
  $('.SC9L00248-pop li select').unbind('change');
  $('.SC9L00248-pop li select').change(function () {
    var index = $(this).parent().parent().find('input[type="checkbox"]').val();
    var code = $(this).val();
    var date = $(this).parent().find('.detail-picker').val();
    var id = $(this).parents("ul")[0].id;
    if (id == "SC9L00248-pop-free-ul") {
      SC9L00248PopUp.editList[index].KbTuti = code;
      if (code == '20') {
        SC9L00248PopUp.editList[index].DdTutied = date;
      } else {
        SC9L00248PopUp.editList[index].DdTutied = '';
      }
      SC9L00248PopUp.editList[index].KbEdit = '1';
    } else {
      SC9L00248PopUp.editMasterList[index].KbTuti = code;
      if (code == '20') {
        SC9L00248PopUp.editMasterList[index].DdTutied = date;
      } else {
        SC9L00248PopUp.editMasterList[index].DdTutied = '';
      }
      SC9L00248PopUp.editMasterList[index].KbEdit = '1';
    }
  });
}

/**
 * 動的に作ったチェックボックスにイベントを設定します
 */
SC9L00248PopUp.setUpCheckbox = function () {
  $('.SC9L00248-pop li input[type="checkbox"]').unbind('change');
  $('.SC9L00248-pop li input[type="checkbox"]').change(function () {
    var index = $(this).val();
    var id = $(this).parents("ul")[0].id;
    if ($(this).prop('checked')) {
      if (id == "SC9L00248-pop-free-ul") {
        SC9L00248PopUp.editList[index].KbDelete = '0';
      } else {
          SC9L00248PopUp.editMasterList[index].KbSelect = '1';
          // 編集
          if (SC9L00248PopUp.editMasterList[index].CdMsoklist) {
              SC9L00248PopUp.editMasterList[index].KbEdit = '1';
              const date = new Date();
              // 現在の日付と時刻を取得
              const today = date.getFullYear() + '/' +
                  ('0' + (Number(date.getMonth()) + 1)).slice(-2) + '/' +
                  ('0' + date.getDate()).slice(-2) + ' ' +
                  ('0' + date.getHours()).slice(-2) + ':' +
                  ('0' + date.getMinutes()).slice(-2) + ':' +
                  ('0' + date.getSeconds()).slice(-2);
              SC9L00248PopUp.editMasterList[index].DtKosin = today;
          // 新規作成
          } else {
              SC9L00248PopUp.editMasterList[index].KbSelect = '1';
              const date = new Date();
              // 現在の日付と時刻を取得
              const today = date.getFullYear() + '/' +
                  ('0' + (Number(date.getMonth()) + 1)).slice(-2) + '/' +
                  ('0' + date.getDate()).slice(-2) + ' ' +
                  ('0' + date.getHours()).slice(-2) + ':' +
                  ('0' + date.getMinutes()).slice(-2) + ':' +
                  ('0' + date.getSeconds()).slice(-2);
              SC9L00248PopUp.editMasterList[index].DtSakusei = today;
              SC9L00248PopUp.editMasterList[index].DtKosin = today;
          }
      }
    } else {
      if (id == "SC9L00248-pop-free-ul") {
        SC9L00248PopUp.editList[index].KbDelete = '1';
      } else {
        SC9L00248PopUp.editMasterList[index].KbSelect = '0';
      }
    }
  });
}

/**
 * メモを保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
SC9L00248PopUp.commit = function () {

  var action = function () {

    SC9L00248PopUp.showLoading();
    if ($('.edit-text').val()) {
        SC9L00248PopUp.createTransferOf();
        SC9L00248PopUp.setUpCheckbox();
        $('.edit-text').focus();
      }
    SC9L00248PopUp.transferOfList.TransferOfMasterList = JSON.parse(JSON.stringify(SC9L00248PopUp.editMasterList));
    SC9L00248PopUp.transferOfList.TransferOfList = JSON.parse(JSON.stringify(SC9L00248PopUp.editList));

    var dfd = jQuery.Deferred();
    var data = {
      CdRtt: SC9L00248PopUp.rttId,
      CstmrCd: SC9L00248PopUp.cstmrCd,
      VclCd: SC9L00248PopUp.vclCd,
      TransferOfList: SC9L00248PopUp.transferOfList
    };

    var result = $.ajax({
      type: 'POST',
      url: SC9L00248.controllerPath + '/Commit',
      contentType: 'application/json',
      data: JSON.stringify(data),
      success: function (msg) {
        if (msg.ResultCode == 'OK') {
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject(msg.Message);
        }
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        dfd.reject(Common.getDispErrorMsg(2, 'メモ', ''));
      }
    });
    return dfd.promise();
  };

  var error = SC9L00248PopUp.hideLoading;

  return SC9L00248PopUp.tryAction.call(this, action, error);
}

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L00248PopUp.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

/**
 * 今日の日付を取得(yyyy/mm/dd HH:mm:ss)
 * @returns 日付
 */
SC9L00248PopUp.getToday = function () {
    const date = new Date();
    // 現在の日付と時刻を取得
    const today = date.getFullYear() + '/' +
        ('0' + (Number(date.getMonth()) + 1)).slice(-2) + '/' +
        ('0' + date.getDate()).slice(-2) + ' ' +
        ('0' + date.getHours()).slice(-2) + ':' +
        ('0' + date.getMinutes()).slice(-2) + ':' +
        ('0' + date.getSeconds()).slice(-2);
    return today
}

// htmlエスケープ
function escapeHTML(val) {
  return $('<div>').text(val).html();
};