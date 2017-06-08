/**
 * @fileoverview 詳細共通ヘッダーで利用するJavaScript
 */
OC9L00229 = function () {
}

$.ajaxSetup({
  cache: false, // こいつを追加
});

/**
 * 来店詳細画面を管理するコントローラへのパス
 */
OC9L00229.controllerPath = 'OC9L00229';

OC9L00229.cstmrCd = 0;
OC9L00229.rttCd = 0;
OC9L00229.vclCd = 0;

OC9L00229.birthdayList = {};

OC9L00229.nameChangeFlg = '0';

/**
 * 一週間を示すミリ秒
 * @const {number}
 */
OC9L00229.ONE_WEEK_MILLISECONDS = 1000 * 60 * 60 * 24 * 7;

/**
 * 誕生日マークの表示を更新する
 * @param {string} date - 判定する日付(YYYYMMDD)
 */
OC9L00229.updateBirthdayMark = function (date) {

  if (OC9L00229.isBirthdayWithinOneWeek(date)) {
    $('#birthdayIcon').css('display', '');
  } else {
    $('#birthdayIcon').css('display', 'none');
  }
};

/**
 * 一週間以内に誕生日があるか判定する
 * @param {string} date - 判定する日付(YYYYMMDD)
 * @return {boolean} 一週間以内に誕生日がある場合は true
 */
OC9L00229.isBirthdayWithinOneWeek = function (date) {
  var re = false;
  for (var i = 0; i < OC9L00229.birthdayList.length; i++) {
    if (OC9L00229.isWithinOneWeek(date, OC9L00229.birthdayList[i])) {
      re = true;
      break;
    }
  }
  return re;
};

/**
 * 一週間以内か判定する
 * @param {string} date - 判定する日付(YYYYMMDD)
 * @param {string} birthday - 誕生日(YYYYMMDD)
 * @return {boolean} 一週間以内の場合は true
 */
OC9L00229.isWithinOneWeek = function (date, birthday) {
  // 判定する日付
  var nd = new Date(date.substr(0, 4), parseInt(date.substr(4, 2), 10) - 1, date.substr(6, 2));
  // 誕生日（年は判定する日付の年）
  var bd = new Date(date.substr(0, 4), parseInt(birthday.substr(4, 2), 10) - 1, birthday.substr(6, 2));
  if (nd.getMonth() == 0 && bd.getMonth() == 11) {
    bd.setFullYear(bd.getFullYear() - 1);
  }
  if (bd - nd < -OC9L00229.ONE_WEEK_MILLISECONDS) {
    bd.setFullYear(bd.getFullYear() + 1);
  }
  if (bd - nd <= OC9L00229.ONE_WEEK_MILLISECONDS) {
    return true;
  }
  return false;
};
/**
 * 値をセットする（Razorの構文エラー回避用）
 * @param {Object} value - 値
 * @return {Object} 値
 */
OC9L00229.setValue = function (value) {
  return value;
}

/**
 * 詳細ヘッダー情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00229.commit = function () {

  var dfd = jQuery.Deferred();
  var data = {
    CdCstmr: OC9L00229.cstmrCd,
    CdVcl: OC9L00229.vclCd,
    CdRtt: OC9L00229.rttCd,
    KjOkyakuMeigi: $('#kyakuKjEdit').val()
  };

  var result = $.ajax({
    type: 'POST',
    url: OC9L00229.controllerPath + '/Commit',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function (msg) {
      if (msg.ResultCode == 'OK') {
        dfd.resolve();
      } else {
        console.error(msg);
        dfd.reject('詳細ヘッダー情報の保存に失敗: ' + msg.Message);
      }
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('詳細ヘッダー情報の保存に失敗: ' + OC9L00229.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
OC9L00229.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

OC9L00229.changeFontSize = function (elementId, minFont, maxFont, maxLength) {

    var params = {};

    //最大文字数が指定されている かつ 最大文字数より文字数が多い場合
    if (maxLength && $(elementId).text().length >= maxLength) {

        params.fontRatio = maxLength;
    } else {

        params.fontRatio = $(elementId).text().length;
    };

    //パラメータに値を指定
    params.minimum = minFont * maxLength;
    params.maximum = params.minimum;
    params.minFont = minFont;
    params.maxFont = maxFont;

    //文字サイズを自動調節
    $(elementId).flowtype(params);
};

/**
  * 文字数によってフォントサイズを自動調整します。
  * @param {Object} kjid - 取得した漢字名
  * @param {Object} knid - 取得したカナ名
  */
OC9L00229.changeSizeSingle = function (kjid, knid) {

    OC9L00229.changeFontSize(kjid, 28, 46, 21);
    OC9L00229.changeFontSize(knid, 17, 30);
};

/**
  * 文字数によってフォントサイズを自動調整します。
  * @param {Object} kjid - 取得した漢字名
  * @param {Object} knid - 取得したカナ名
  */
OC9L00229.changeSizeDouble = function (kjid, knid) {

    var fSize;
    var fSizeKana;

    //文字数が１４文字以上の場合フォントを１８に指定
    if ($(kjid).text().length >= 14) {

        fSize = 14
        //文字数が１４文字未満の場合フォントサイズを文字数に合わせて調整する
    } else {

        fSize = $(kjid).text().length
    };

    //文字数が３０文字以上の場合フォントを15に指定
    if ($(knid).text().length >= 30) {

        fSizeKana = 30
        //文字数が３０文字未満の場合フォントサイズを文字数に合わせて調整する
    } else {

        fSizeKana = $(knid).text().length
    };

    //文字サイズを自動調節
    $(kjid).flowtype({
        minimum: 252,
        maximum: 252,
        minFont: 18,
        maxFont: 46,
        fontRatio: fSize
    });

    $(knid).flowtype({
        minimum: 225,
        maximum: 225,
        minFont: 15,
        maxFont: 30,
        fontRatio: fSizeKana
    });
};

$(function () {

  // 客名クリック
  $(document).on("click", "#kyakuKjView", function () {
    if (OC9L00229.nameChangeFlg === '1') {
      $('#kyakuKjView').css('display', 'none');
      $('#kyakuKjEdit').css('display', '');
      $('#kyakuKjEdit').focus();
      document.getElementById("kyakuKjEdit").value += '';
    }
  });

  // 客名入力ロストフォーカス
  $(document).on("blur", "#kyakuKjEdit", function () {
    OC9L00229.commit()
    .done(function () {
      // 全データの保存が完了
      if ($('#kyakuKjEdit').val() !== '') {
        $('#kyakuKjView').text($('#kyakuKjEdit').val());
        $('.reservation-information-shimei').children('span').css('display', '');
      } else {
        $('#kyakuKjView').text('新規お客様');
        $('.reservation-information-shimei').children('span').css('display', 'none');
      }
      OC9L00229.changeSizeSingle('#kyakuKjView', '#kyakuKnView');
      $('#kyakuKjEdit').css('display', 'none');
      $('#kyakuKjView').css('display', '');
    })
    .fail(function (msg) {
      // エラーが発生
      alert(msg);
    });
  });

  //文字数によって文字サイズを変更する
  if ($('#kyakuKjView').length === 0) {

      OC9L00229.changeSizeDouble('#kyakuKjViewDoubleMeigi', '#kyakuKnViewDoubleMeigi');
      OC9L00229.changeSizeDouble('#kyakuKjViewDoubleSiyo', '#kyakuKnViewDoubleSiyo');
  } else {

      OC9L00229.changeSizeSingle('#kyakuKjView', '#kyakuKnView');
  }
});