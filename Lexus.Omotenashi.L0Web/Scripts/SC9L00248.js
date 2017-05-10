/**
 * @fileoverview メモ情報登録・編集で利用するJavaScript
 */
SC9L00248 = function () {
}

/**
 * 申し送りリスト
 */
SC9L00248.transferOfList = new Array();

/**
 * 編集用のリスト
 */
SC9L00248.editList = new Array();

/**
 * マスタ編集用のリスト
 */
SC9L00248.editMasterList = new Array();

/**
 * 今日の日付
 */
SC9L00248.today = '';

/**
 * カレンダーアイコンのパス
 */
SC9L00248.calendarIconPath = '/Image/SC9L00248_calendar.png';

/**
 * 来店通知ID
 */
SC9L00248.rttId = 0;

/**
 * 顧客ID
 */
SC9L00248.cstmrCd = 0;

/**
 * 車両ID
 */
SC9L00248.vclCd = 0;

/////////////////////////////////////////////////////////////////////////
// 初期表示
/////////////////////////////////////////////////////////////////////////
/**
 * データを一括で読み込みます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} rttCd - 来店通知ID
 */
SC9L00248.loadAll = function (cstmrCd, vclCd, rttCd) {

  SC9L00248.showLoading();

  // 一括で読み込み
  $.ajax({
    type: 'POST',
    url: window.parent.SC9L00248.controllerPath + '/LoadAll',
    data: {
      'cstmrCd': cstmrCd,
      'vclCd': vclCd,
      'rttCd': rttCd
    },
    success: function (data) {
      // 全データの読み込みが完了
      SC9L00248.setData(data);

      SC9L00248.hideLoading();

      /////////////////////////////////////////////////////////////////////////
      // オーバーレイイベント
      /////////////////////////////////////////////////////////////////////////
      // オーバーレイ押下
      //$("#overlay").on("click", function () {

      //  // 特徴・行先登録
      //  if ($('#POPUP_SC9L00242').is(':visible')) {
      //    // 表示中の場合は閉じる
      //    SC9L00242.Hide();
      //  }

      //  // 呈茶実績登録
      //  if ($('#SC9L00243_Teicya_popup').is(':visible')) {
      //    // 表示中の場合は閉じる
      //    closePopup();
      //  }

      //  // オーバーレイ表示中の場合は非表示へ
      //  if ($('#overlay').is(':visible')) {
      //    $('#overlay').hide();
      //  }
      //});
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      // エラーが発生
      console.error(XMLHttpRequest);
      alert('読込に失敗' + SC9L00248.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      // SC9L00243.hideLoading();
    }
  });
};
/**
 * ローディングアイコン表示
 */
SC9L00248.showLoading = function () {
//  $('#SC9L00248_Loading').show();

  //setTimeout(function () {
  //  $("#SC9L00248_Loading").css("z-index", "5000");
  //}, 100);
};

/**
 * ローディングアイコン非表示
 */
SC9L00248.hideLoading = function () {
//  $('#SC9L00248_Loading').hide();

  //setTimeout(function () {
  //  $("#SC9L00248_Loading").css("z-index", "0");
  //}, 100);
};

/**
 * カレンダーから受け取った日付を"yy’MM/dd"の形に変更します
 * @param {string} date - 日付(yyyyMMdd または yyyy/MM/dd)
 */
SC9L00248.DateFormat = function (date) {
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
SC9L00248.setData = function (data) {
  var date = new Date();
  SC9L00248.today = date.getFullYear() + '/' +
             ('0' + (Number(date.getMonth()) + 1)).slice(-2) + '/' +
             ('0' + date.getDate()).slice(-2);
  SC9L00248.transferOfList = data.TransferOfList;

  SC9L00248.editList = JSON.parse(JSON.stringify(SC9L00248.transferOfList.TransferOfList));
  $('.SC9L00248-pop li').remove();
  $('.edit-text').val('');
  // マスターの内容を表示
  SC9L00248.editMasterList = JSON.parse(JSON.stringify(SC9L00248.transferOfList.TransferOfMasterList));
  $.each(SC9L00248.editMasterList, function (index, model) {
    var checked = '';
    if (model.KbSelect == '1') {
      checked = ' checked="checked"';
    }
    // $('#SC9L00248-pop-choice-ul').append('<li class="TransferOfMasterLi"></li>');
    $('#SC9L00248-pop-choice-ul').append('<li></li>');
    $('.SC9L00248-pop li').filter(':last').append('<input class="settingChkBox" type="checkbox" value="' + index + '"' + checked + '/>' + (model.MjText || '')); //.append(SC9L00248.Calendar);
    if (model.KbTuti == '20') {
      $('.SC9L00248-pop li').filter(':last').find('select').append($('<option>').val('20').text(SC9L00248.DateFormat(model.DdTutied)));
    }
    $('.SC9L00248-pop li').filter(':last').find('select').val(model.KbTuti);
  });
  // リストの内容を表示
  $.each(SC9L00248.editList, function (index, model) {
    var checked = '';
    if (model.KbDelete == '0') {
      checked = ' checked="checked"';
    }
    $('#SC9L00248-pop-free-ul').append('<li></li>');
    $('.SC9L00248-pop li').filter(':last').append('<input class="settingChkBox" type="checkbox" value="' + index + '"' + checked + '/>' + (model.MjValue || '')); //.append(SC9L00248.Calendar);
    if (model.KbTuti == '20') {
      $('.SC9L00248-pop li').filter(':last').find('select').append($('<option>').val('20').text(SC9L00248.DateFormat(model.DdTutied)));
    }
    $('.SC9L00248-pop li').filter(':last').find('select').val(model.KbTuti);
  });
  SC9L00248.setUpCheckbox();
  //$('.SC9L00248-pop .tit').text('メモ');
  //$('.SC9L00248-pop .tit').removeClass('infoIconMaintenance');
  //$('.SC9L00248-pop .tit').addClass('infoIconShin');
  //$('.SC9L00248-pop .tit').removeClass('infoIcon');
  $('.SC9L00248-pop .period').show();
  SC9L00248.setUpCalendar();
  // 追加ボタン
  $('.next').unbind('click');
  $('.next').click(function () {
    SC9L00248.createTransferOf();
    SC9L00248.setUpCheckbox();
    $('.edit-text').focus();
  });
  // 登録
  // $('.SC9L00248-commit').unbind('click');
  // $('.SC9L00248-commit').click(function () {
  //   SC9L00248.transferOfList.TransferOfMasterList = JSON.parse(JSON.stringify(SC9L00248.editMasterList));
  //   SC9L00248.transferOfList.TransferOfList = JSON.parse(JSON.stringify(SC9L00248.editList));
  // });
};

/**
 * 申し送りを作成します。
 */
SC9L00248.createTransferOf = function () {
  var text = $.trim($('.edit-text').val());
  if (text && text.length <= 20) {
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
    model.DtSakusei = SC9L00248.today;
    SC9L00248.editList.push(model);
    $('#SC9L00248-pop-free-ul').append('<li></li>');
    $('.SC9L00248-pop li').filter(':last').append('<input class="settingChkBox" type="checkbox" value="' + index + '" checked="checked"/>' + text).append($('.SC9L00248-pop .edit .period'));
    // $('.SC9L00248-pop .edit .edit-text').after(SC9L00248.Calendar);
    SC9L00248.setUpCalendar();
  }
}

/**
 * 動的に作った期間選択部品にイベントを設定します
 */
SC9L00248.setUpCalendar = function () {
  // 詳細画面用のカレンダー
  $('.detail-picker').datepicker({
    dateFormat: 'yymmdd',
    showWeek: false,
    showMonth: false,
    showOn: 'button',
    buttonImageOnly: true,
    buttonImage: SC9L00248.calendarIconPath,
    buttonText: '',
  });

  // カレンダー選択後の処理
  $('.detail-picker').unbind('change');
  $('.detail-picker').change(function () {
    $(this).parent().find('select option[value="20"]').remove();
    $(this).parent().find('select').append($('<option>').val('20').text(SC9L00248.DateFormat($(this).val())));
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
      SC9L00248.editList[index].KbTuti = code;
      if (code == '20') {
        SC9L00248.editList[index].DdTutied = date;
      } else {
        SC9L00248.editList[index].DdTutied = '';
      }
      SC9L00248.editList[index].KbEdit = '1';
    } else {
      SC9L00248.editMasterList[index].KbTuti = code;
      if (code == '20') {
        SC9L00248.editMasterList[index].DdTutied = date;
      } else {
        SC9L00248.editMasterList[index].DdTutied = '';
      }
      SC9L00248.editMasterList[index].KbEdit = '1';
    }
  });
}

/**
 * 動的に作ったチェックボックスにイベントを設定します
 */
SC9L00248.setUpCheckbox = function () {
  $('.SC9L00248-pop li input[type="checkbox"]').unbind('change');
  $('.SC9L00248-pop li input[type="checkbox"]').change(function () {
    var index = $(this).val();
    var id = $(this).parents("ul")[0].id;
    if ($(this).prop('checked')) {
      if (id == "SC9L00248-pop-free-ul") {
        SC9L00248.editList[index].KbDelete = '0';
      } else {
        SC9L00248.editMasterList[index].KbSelect = '1';
      }
    } else {
      if (id == "SC9L00248-pop-free-ul") {
        SC9L00248.editList[index].KbDelete = '1';
      } else {
        SC9L00248.editMasterList[index].KbSelect = '0';
      }
    }
  });
}

/**
 * メモを保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
SC9L00248.commit = function () {

  SC9L00248.showLoading();
  SC9L00248.transferOfList.TransferOfMasterList = JSON.parse(JSON.stringify(SC9L00248.editMasterList));
  SC9L00248.transferOfList.TransferOfList = JSON.parse(JSON.stringify(SC9L00248.editList));

  var dfd = jQuery.Deferred();
  var data = {
    CdRtt: SC9L00248.rttId,
    CstmrCd: SC9L00248.cstmrCd,
    VclCd: SC9L00248.vclCd,
    TransferOfList: SC9L00248.transferOfList
  };

  var result = $.ajax({
    type: 'POST',
    url: window.parent.SC9L00248.controllerPath + '/Commit',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function (msg) {
      if (msg.ResultCode == 'OK') {
        dfd.resolve();
      } else {
        console.error(msg);
        dfd.reject('メモの保存に失敗: ' + msg.Message);
      }
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('メモの保存に失敗: ' + SC9L00243.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

// jQuery
$(function () {

  // キャンセルボタン
  $('.SC9L00248-cancel').click(function () {
    window.parent.SC9L00248.Cancel();
  });

  // 登録ボタン押下
  $('.SC9L00248-commit').click(function () {
    SC9L00248.commit()
    .done(function () {
      // 全データの保存が完了
      window.parent.SC9L00248.Regist();
    })
    .fail(function (msg) {
      // エラーが発生
      alert(msg);
      SC9L00248.hideLoading();
    });
  });
});

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L00248.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};
