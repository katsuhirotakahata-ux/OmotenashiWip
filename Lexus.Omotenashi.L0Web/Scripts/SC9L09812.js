/**
 * @fileoverview 予約確認画面で利用するJavaScript
 */

SC9L09812 = function() {
};

/**
 * 予約確認画面を管理するコントローラへのパス
 */
SC9L09812.controllerPath = 'SC9L09812';

/**
 * 対象データの会社コード
 */
SC9L09812.kaisyaCd = '';

/**
 * 対象データの店舗コード
 */
SC9L09812.tenpoCd = '';

/**
 * 対象データの顧客ID
 */
SC9L09812.cstmrCd = 0;

/**
 * 対象データの車両ID
 */
SC9L09812.vclCd = 0;

/**
 * 対象データの予約ID
 */
SC9L09812.yoyakuId = 0;

/**
 * 対象データの来店予定年月日
 */
SC9L09812.yoyakuDt = '';

/**
 * 対象データの来店予定時間
 */
SC9L09812.yoteiTm = '';

/**
 * 洗車待ち時間
 */
SC9L09812.washWaitTime = 0;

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
    */
  ns.tryAction = ns.tryAction || function (action, error, complete) {

    try {

      if (action) {

        action.call(this);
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
})(SC9L09812);

/**
 * データを一括で読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {string} yoyakuDt - 予約年月日
 * @param {string} yoteiTm - 予定時間
 */
SC9L09812.loadAll = function (kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm) {

  var action = function () {

    SC9L09812.showLoading();

    SC9L09812.kaisyaCd = kaisyaCd;
    SC9L09812.tenpoCd = tenpoCd;
    SC9L09812.cstmrCd = cstmrCd;
    SC9L09812.vclCd = vclCd;
    SC9L09812.yoyakuDt = yoyakuDt;
    SC9L09812.yoteiTm = yoteiTm;

    // 一括で読み込み
    SC9L09812.tryAjax({
      type: 'POST',
      url: SC9L09812.controllerPath + '/LoadAll',
      data: {
        'kaisyaCd': kaisyaCd,
        'tenpoCd': tenpoCd,
        'cstmrCd': cstmrCd,
        'vclCd': vclCd,
        'yoyakuDt': yoyakuDt,
        'yoteiTm': yoteiTm,
      },
      success: function (data) {
        // 全データの読み込みが完了
        SC9L09812.setData(data);
        OC9L00230.setData(data);
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        // エラーが発生
        console.error(XMLHttpRequest);
        SC9L09812.confirmDialog('読込に失敗', '読込に失敗しました。');
      }
    }, SC9L09812.hideLoading);
  };

  var error = SC9L09812.hideLoading;

  SC9L09812.tryAction.call(this, action, error);
};

/**
 * 予約編集画面を開きます。
 */
SC9L09812.edit = function () {

  var action = function () {

    SC9L09812.showLoading();

    // 編集画面が開けるかどうか確認
    $.ajax({
      type: 'POST',
      url: SC9L09812.controllerPath + '/CheckEdit',
      data: {
        'kaisyaCd': SC9L09812.kaisyaCd,
        'tenpoCd': SC9L09812.tenpoCd,
        'cstmrCd': SC9L09812.cstmrCd,
        'vclCd': SC9L09812.vclCd,
        'yoyakuDt': SC9L09812.yoyakuDt,
        'yoteiTm': SC9L09812.yoteiTm,
      },
      success: SC9L09812.createTryAction(function (msg) {
        if (msg == 'OK') {
          // 予約登録画面表示
          SC9L00228.showResave(
            SC9L09812.cstmrCd,
            SC9L09812.vclCd,
            SC9L09812.yoyakuId,
            0,
            0,
            SC9L09812.callBackSC9L00228LoadComplete,
            SC9L09812.callBackSC9L00228Regist,
            SC9L09812.callBackSC9L00228Cancel);
        } else {
          // エラーが発生
          console.error(msg);
          SC9L09812.confirmDialog('編集できません', msg);
          SC9L09812.hideLoading();
        }
      }, SC9L09812.hideLoading),
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        // エラーが発生
        console.error(XMLHttpRequest);
        SC9L09812.confirmDialog('読込に失敗', '予約編集画面を開くことができません。');
        SC9L09812.hideLoading();
      }
    });
  };

  var error = SC9L09812.hideLoading;

  SC9L09812.tryAction.call(this, action, error);
};

/**
 * 予約編集画面の画面読込完了時のコールバック
 */
SC9L09812.callBackSC9L00228LoadComplete = function() {
  SC9L09812.hideLoading();
};

/**
 * 予約編集画面の登録時のコールバック
 */
SC9L09812.callBackSC9L00228Regist = function() {
  SC9L09812.loadAll(
    SC9L09812.kaisyaCd,
    SC9L09812.tenpoCd,
    SC9L09812.cstmrCd,
    SC9L09812.vclCd,
    SC9L09812.yoyakuDt,
    SC9L09812.yoteiTm
    );
  SC9L09812.reloadHeader(SC9L09812.yoyakuId, SC9L09812.vclCd, SC9L09812.cstmrCd);

};

/**
 * 予約編集画面のキャンセル時のコールバック
 */
SC9L09812.callBackSC9L00228Cancel = function () {
    SC9L09812.reloadHeader(SC9L09812.yoyakuId, SC9L09812.vclCd, SC9L09812.cstmrCd);
};

/**
 * ヘッダー情報リロード
 * @param {number} cdYoyaku - 予約ID
 * @param {number} cdVcl - 車両ID
 * @param {number} cdCstmr - 顧客ID
 */
SC9L09812.reloadHeader = function (cdYoyaku, cdVcl, cdCstmr) {
    // ローディングアイコン
    // $("#LinkedListLoading").show();

    var postParam = {
        cdYoyaku: cdYoyaku,
        cdVcl: cdVcl,
        cdCstmr: cdCstmr
    };

    $.ajax({
        type: "POST",
        cache: false,
        url: SC9L09812.controllerPath + '/ReloadHeader',
        data: postParam,
        success: function (data) {
            $("#reservation-information").html(data);
            // $("#LinkedListLoading").hide();
        }
    });
}


/**
 * キャンセルで閉じる
 */
SC9L09812.closeCancel = function () {
    if (window.parent.SC9L09812 && (typeof window.parent.SC9L09812.cancel) == 'function') {
        window.parent.SC9L09812.cancel();
    }
};


/**
 * ローディングアイコン表示
 */
SC9L09812.showLoading = function() {
  $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L09812.hideLoading = function() {
  $('#divLoadingIcon').hide();
};

/**
 * SMB予約（サービス）の来店目的コード
 * @const {string}
 */
SC9L09812.SMB_CD = '10';

/**
 * SMB予約（サービス）のクラス名
 * @const {string}
 */
SC9L09812.SMB_CLASS = 'smb';

/**
 * 商談の来店目的コード
 * @const {string}
 */
//SC9L09812.OPPORTUNITY_CD = '30';

/**
 * 商談のクラス名
 * @const {string}
 */
//SC9L09812.OPPORTUNITY_CLASS = 'opportunity';

/**
 * 試乗の来店目的コード
 * @const {string}
 */
//SC9L09812.TESTDRIVE_CD = '31';

/**
 * 試乗のクラス名
 * @const {string}
 */
//SC9L09812.TESTDRIVE_CLASS = 'testdrive';

/**
 * 納車の来店目的コード
 * @const {string}
 */
//SC9L09812.DELIVERYCAR_CD = '41';

/**
 * 納車のクラス名
 * @const {string}
 */
//SC9L09812.DELIVERYCAR_CLASS = 'deliverycar';

/**
 * 洗車の来店目的コード
 * @const {string}
 */
//SC9L09812.CARWASH_CD = '20';

/**
 * 洗車来店の来店目的コード
 * @const {string}
 */
//SC9L09812.CARWASH_RAITEN_CD = '22';

/**
 * 洗車のクラス名
 * @const {string}
 */
//SC9L09812.CARWASH_CLASS = 'carwash';

/**
 * L利用の来店目的コード
 * @const {string}
 */
//SC9L09812.LUSE_CD = '43';

/**
 * L利用のクラス名
 * @const {string}
 */
//SC9L09812.LUSE_CLASS = 'luse';

/**
 * P利用の来店目的コード
 * @const {string}
 */
//SC9L09812.PUSE_CD = '42';

/**
 * P利用のクラス名
 * @const {string}
 */
//SC9L09812.PUSE_CLASS = 'puse';

/**
 * その他の来店目的コード
 * @const {string}
 */
//SC9L09812.OTHER_CD = '99';

/**
 * その他のクラス名
 * @const {string}
 */
//SC9L09812.OTHER_CLASS = 'other';

/**
 * サービス飛び込みの来店目的コード
 * @const {string}
 */
SC9L09812.SERVICE_CD = '40';

/**
 * サービス飛び込みのクラス名
 * @const {string}
 */
SC9L09812.SERVICE_CLASS = 'service';

/**
 * 来店目的のクラスを取得します。
 * @param {string} mokutekiCd - 来店目的コード
 * @return {string} クラス
 */
//SC9L09812.getPurposeClass = function(mokutekiCd) {
//  switch (mokutekiCd) {
//    case SC9L09812.SMB_CD:
//      return SC9L09812.SMB_CLASS;

//    case SC9L09812.OPPORTUNITY_CD:
//      return SC9L09812.OPPORTUNITY_CLASS;

//    case SC9L09812.TESTDRIVE_CD:
//      return SC9L09812.TESTDRIVE_CLASS;

//    case SC9L09812.DELIVERYCAR_CD:
//      return SC9L09812.DELIVERYCAR_CLASS;

//    case SC9L09812.CARWASH_CD:
//    case SC9L09812.CARWASH_RAITEN_CD:
//      return SC9L09812.CARWASH_CLASS;

//    case SC9L09812.LUSE_CD:
//      return SC9L09812.LUSE_CLASS;

//    case SC9L09812.PUSE_CD:
//      return SC9L09812.PUSE_CLASS;

//    case SC9L09812.OTHER_CD:
//      return SC9L09812.OTHER_CLASS;

//    case SC9L09812.SERVICE_CD:
//      return SC9L09812.SERVICE_CLASS;

//    default:
//      return '';
//  }
//};



/**
 * データを設定します。
 * @param {Object} data - データ
 */
SC9L09812.setData = function(data) {
  //SC9L09812.washWaitTime = data.WashWaitTime;
  SC9L09812.yoyakuId = data.CdYoyaku;
  SC9L09812.clearData();
  //SC9L09812.setPurposeData(data.PurposeList);

    // お好み表示
  $('#okonomiView').text(data.Okonomi);
  $('#okonomiEdit').val(data.Okonomi);
};

/**
 * データをクリアします。
 */
SC9L09812.clearData = function() {
  $('.SC9L09812-purpose-box').empty();
  $('.SC9L09812-info-box').empty();
};

/**
 * 来店目的情報を設定します。
 * @param {Object} purposeList - 来店目的情報リスト
 */
//SC9L09812.setPurposeData = function(purposeList) {
//  for (var i = 0; i < purposeList.length; i++) {
//    var purposeClass = SC9L09812.getPurposeClass(purposeList[i].CdMokuteki);
//    if (purposeClass) {
//        SC9L09812.setPurposeDataTo(purposeClass, purposeList[i], purposeList.length);
//    }
//  }
//};

///**
// * 指定された来店目的に情報を設定します。
// * @param {string} purposeClass - 来店目的クラス
// * @param {Object} purposeData - 来店目的情報
// */
//SC9L09812.setPurposeDataTo = function (purposeClass, purposeData, length) {
//    // 来店日時設定
//  SC9L09812.setRaitenDateTime(purposeData);

//  // 来店目的設定
//  if ($('.SC9L09812-purpose-box').text() != "") {
//      $('.SC9L09812-purpose-box').append("/");
//  }
//  if (purposeClass == SC9L09812.OTHER_CLASS) {
      

//      // 2018/08/30 おもてなし-969対応 ken.takeuchi START

//      if (purposeData.MjMem == null) {
//          $('.SC9L09812-purpose-box').append(purposeData.MjMokup);
//      }
//      else{
//          $('.SC9L09812-purpose-box').append(purposeData.MjMem);
//      }

//      //$('.SC9L09812-purpose-box').append('その他');

//      if (length > 1) {
//          $('.SC9L09812-info-box').append('<p class="info-title">&lt;その他&gt;</p>');
//      }
      
//      // 2018/08/30 おもてなし-969対応 ken.takeuchi END
      
//  } else {
//      $('.SC9L09812-purpose-box').append(purposeData.MjMokup);

//      if (length > 1) {
//          $('.SC9L09812-info-box').append('<p class="info-title">&lt;' + purposeData.MjMokup + '&gt;</p>');
//      }
      
//  }

//  // 情報設定
//  switch (purposeClass) {
//    case SC9L09812.SMB_CLASS:
//      SC9L09812.setPurposeDataSMB(purposeData);
//      break;

//    case SC9L09812.OPPORTUNITY_CLASS:
//      SC9L09812.setPurposeDataOpportunity(purposeData);
//      break;

//    case SC9L09812.TESTDRIVE_CLASS:
//      SC9L09812.setPurposeDataTestdrive(purposeData);
//      break;

//    case SC9L09812.DELIVERYCAR_CLASS:
//      SC9L09812.setPurposeDataDeliverycar(purposeData);
//      break;

//    case SC9L09812.CARWASH_CLASS:
//      SC9L09812.setPurposeDataCarwash(purposeData);
//      break;

//    case SC9L09812.LUSE_CLASS:
//      SC9L09812.setPurposeDataLuse(purposeData);
//      break;

//    case SC9L09812.PUSE_CLASS:
//      SC9L09812.setPurposeDataPuse(purposeData);
//      break;

//    case SC9L09812.OTHER_CLASS:
//      SC9L09812.setPurposeDataOther(purposeData);
//      break;
//  }
//};

/**
 * 来店日時を設定します。
 * @param {Object} purposeData - 来店目的情報
 */
SC9L09812.setRaitenDateTime = function(purposeData) {
  if (purposeData.DdRaiten && purposeData.DdRaiten.length >= 8) {
    var year = parseInt(purposeData.DdRaiten.substr(0, 4));
    var month = parseInt(purposeData.DdRaiten.substr(4, 2));
    var date = parseInt(purposeData.DdRaiten.substr(6, 2));
    var dateTime = new Date(year, month - 1, date);
    var weekdayList = ["日", "月", "火", "水", "木", "金", "土"];
    var weekday = weekdayList[dateTime.getDay()];
    $('.raitendatetime-year').text(year);
    $('.raitendatetime-date').text(month + '月' + date + '日（' + weekday + '）');
    if (purposeData.TmRaiten && purposeData.TmRaiten.length >= 4) {
      var hour = parseInt(purposeData.TmRaiten.substr(0, 2));
      var minuts = purposeData.TmRaiten.substr(2, 4);
      $('.raitendatetime-time').text(hour + ':' + minuts);
    }
    if (OC9L00229 && typeof (OC9L00229.updateBirthdayMark) == 'function') {
      OC9L00229.updateBirthdayMark(purposeData.DdRaiten);
    }
  }
};

/**
 * SMBのデータを設定します。
 * @param {Object} data - SMBデータ
 */
SC9L09812.setPurposeDataSMB = function(data) {
  if (data.Service) {
    var table = SC9L09812.createInfoTable();
    // 担当TS
    if (data.Service.KjMeka) {
      SC9L09812.addInfoRow(table, '担当TS', data.Service.KjMeka);
    }
    // 引渡予定時刻
    var hikiDate = SC9L09812.parseDate(data.Service.DdHkyotei, data.Service.TmHkyotei);
    if (hikiDate) {
      SC9L09812.addInfoRow(table, '引渡予定時刻', SC9L09812.formatDateTime(hikiDate));
    }
    // 代車
    if (data.Service.MjDaisyame) {
      SC9L09812.addInfoRow(table, '代車', data.Service.MjDaisyame);
    }
    $('.SC9L09812-info-box').append(table);
  }
};

///**
// * 商談のデータを設定します。
// * @param {Object} data - 商談データ
// */
//SC9L09812.setPurposeDataOpportunity = function(data) {
//    if (data.SyoudanList) {
//        var table = SC9L09812.createInfoTable();
//        $.each(data.SyoudanList, function () {
//            var tr = "<tr class='OpportunityCar'><td class='DisCarName'>" + this.carName + "</td><td class='DisCarGrade'>" + this.carGrade + "</td><td class='DisCsarColor'>" + this.carColor + "</td></tr>";
//            $(table).append(tr);
//        });
//        $('.SC9L09812-info-box').append(table);
//    }
//};

///**
// * 試乗のデータを設定します。
// * @param {Object} data - 試乗データ
// */
//SC9L09812.setPurposeDataTestdrive = function(data) {
//  if (data.MjMem) {
//    var table = SC9L09812.createInfoTable();
//    SC9L09812.addInfoRow(table, '試乗メモ', data.MjMem);
//    $('.SC9L09812-info-box').append(table);
//  }
//  $(data.FacilityReservationList).each(function(index, element) {
//    var st = SC9L09812.parseDate(element.DdKaisi, element.TmKaisi);
//    var ed = SC9L09812.parseDate(element.DdSyuryo, element.TmSyuryo);
//    var s;
//    if (ed) {
//      if (st.getFullYear() == ed.getFullYear() &&
//        st.getMonth() == ed.getMonth() &&
//        st.getDate() == ed.getDate()) {
//        // 同日の戻り
//        s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatTime(ed);
//      } else {
//        // 日を跨いだ戻り
//        s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatDateTime(ed);
//      }
//    } else {
//      // 戻り時間が未入力
//      s = SC9L09812.formatDateTime(st) + ' ～';
//    }

//    var table = SC9L09812.createInfoTable();
//    SC9L09812.addInfoRow(table, element.FacilityNameHtml, s, null, 'puse-time');
//    $('.SC9L09812-info-box').append(table);
//  });
//};

///**
// * 納車のデータを設定します。
// * @param {Object} data - 納車データ
// */
//SC9L09812.setPurposeDataDeliverycar = function(data) {
//  if (data.MjMem) {
//    var table = SC9L09812.createInfoTable();
//    SC9L09812.addInfoRow(table, '納車メモ', data.MjMem);
//    $('.SC9L09812-info-box').append(table);
//  }
//  $(data.FacilityReservationList).each(function(index, element) {
//    var st = SC9L09812.parseDate(element.DdKaisi, element.TmKaisi);
//    var ed = SC9L09812.parseDate(element.DdSyuryo, element.TmSyuryo);
//    var s;
//    if (ed) {
//      if (st.getFullYear() == ed.getFullYear() &&
//        st.getMonth() == ed.getMonth() &&
//        st.getDate() == ed.getDate()) {
//        // 同日の戻り
//        s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatTime(ed);
//      } else {
//        // 日を跨いだ戻り
//        s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatDateTime(ed);
//      }
//    } else {
//      // 戻り時間が未入力
//      s = SC9L09812.formatDateTime(st) + ' ～';
//    }

//    var table = SC9L09812.createInfoTable();
//    SC9L09812.addInfoRow(table, element.FacilityNameHtml, s, null, 'puse-time');
//    $('.SC9L09812-info-box').append(table);
//  });
//};

///**
// * 洗車のデータを設定します。
// * @param {Object} data - 洗車データ
// */
//SC9L09812.setPurposeDataCarwash = function(data) {
//  var wt = parseInt('0' + SC9L09812.washWaitTime);
//  var s = '';
//  if (wt > 60) {
//    s = Math.floor(wt / 60) + '時間';
//    wt = wt % 60;
//  }
//  s = s + wt + '分';
//  var table = SC9L09812.createInfoTable();
//  SC9L09812.addInfoRow(table, '待ち時間', s);
//  $('.SC9L09812-info-box').append(table);
//};

///**
// * L利用のデータを設定します。
// * @param {Object} data - L利用データ
// */
//SC9L09812.setPurposeDataLuse = function(data) {
//  if (data.MjMem) {
//    var table = SC9L09812.createInfoTable();
//    SC9L09812.addInfoRow(table, 'L利用', data.MjMem);
//    $('.SC9L09812-info-box').append(table);
//  }
//  $(data.FacilityReservationList).each(function(index, element) {
//    var st = SC9L09812.parseDate(element.DdKaisi, element.TmKaisi);
//    var ed = SC9L09812.parseDate(element.DdSyuryo, element.TmSyuryo);
//    var s;
//    if (ed) {
//      if (st.getFullYear() == ed.getFullYear() &&
//        st.getMonth() == ed.getMonth() &&
//        st.getDate() == ed.getDate()) {
//        // 同日の戻り
//        s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatTime(ed);
//      } else {
//        // 日を跨いだ戻り
//        s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatDateTime(ed);
//      }
//    } else {
//      // 戻り時間が未入力
//      s = SC9L09812.formatDateTime(st) + ' ～';
//    }

//    var table = SC9L09812.createInfoTable();
//    SC9L09812.addInfoRow(table, element.FacilityNameHtml, s, null, 'puse-time');
//    $('.SC9L09812-info-box').append(table);
//  });
//};

///**
// * P利用のデータを設定します。
// * @param {Object} data - P利用データ
// */
//SC9L09812.setPurposeDataPuse = function(data) {
//  var st = SC9L09812.parseDate(data.DdRaiten, data.TmRaiten);
//  var ed = SC9L09812.parseDate(data.DdPModori, data.TmPModori);
//  var s;
//  if (ed) {
//    if (st.getFullYear() == ed.getFullYear() &&
//      st.getMonth() == ed.getMonth() &&
//      st.getDate() == ed.getDate()) {
//      // 同日の戻り
//      s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatTime(ed);
//    } else {
//      // 日を跨いだ戻り
//      s = SC9L09812.formatDateTime(st) + ' ～ ' + SC9L09812.formatDateTime(ed);
//    }
//  } else {
//    // 戻り時間が未入力
//    s = SC9L09812.formatDateTime(st) + ' ～';
//  }

//  var table = SC9L09812.createInfoTable();
//  SC9L09812.addInfoRow(table, 'ご利用時間', s, null, 'puse-time');
//  $('.SC9L09812-info-box').append(table);
//};

///**
// * その他のデータを設定します。
// * @param {Object} data - その他データ
// */
//SC9L09812.setPurposeDataOther = function(data) {
//  if (data.MjMem) {
//    var table = SC9L09812.createInfoTable();
//    SC9L09812.addInfoRow(table, 'その他', data.MjMem);
//    $('.SC9L09812-info-box').append(table);
//  }
//};

/**
 * 情報テーブルを生成します。
 * @return {Element} テーブル
 */
SC9L09812.createInfoTable = function() {
  var table = $('<table></table>');
  table.addClass('SC9L09812-info-table');
  return table;
};

/**
 * 情報テーブルに行を追加します。
 * @param {Element} テーブル
 * @param {string} title - タイトル
 * @param {string} text - 内容
 * @param {string} titleClass - タイトルのクラス名
 * @param {string} textClass - 内容のクラス名
 */
SC9L09812.addInfoRow = function(table, title, text, titleClass, textClass) {
  var th = $('<th></th>');
  if (titleClass) {
    th.addClass(titleClass);
  }
  th.text(title);

  var td = $('<td></td>');
  if (textClass) {
    td.addClass(textClass);
  }
  td.text(text);

  var tr = $('<tr></tr>');
  tr.append(th);
  tr.append(td);

  table.append(tr);
};

/**
 * 日時にパースします。
 * @param {string} DD - yyyyMMdd
 * @param {string} TM - HHmm
 * @return {object} 日時
 */
SC9L09812.parseDate = function(DD, TM) {
  if (DD && DD.length >= 8) {
    var s = DD.substr(0, 4) + '/' + DD.substr(4, 2) + '/' + DD.substr(6, 2);
    if (TM && TM.length >= 4) {
      s = s + ' ' + TM.substr(0, 2) + ':' + TM.substr(2, 2);
    }
    return new Date(s);
  }
  return null;
};

/**
 * 日時を yy'MM/dd HH:mm の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 日付け文字列
 */
SC9L09812.formatDateTime = function(dateTime) {
  return SC9L09812.formatDate(dateTime) + ' ' + SC9L09812.formatTime(dateTime);
}

/**
 * 日付けを yy'MM/dd の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 日付け文字列
 */
SC9L09812.formatDate = function(dateTime) {
  var year = dateTime.getFullYear();
  var month = dateTime.getMonth() + 1;
  var date = dateTime.getDate();
  var s = ('' + year).substr(-2) + "'" + ('0' + month).substr(-2) + '/' + ('0' + date).substr(-2);
  return s;
};

/**
 * 時刻を HH:mm の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 時刻文字列
 */
SC9L09812.formatTime = function(dateTime) {
  var hour = dateTime.getHours();
  var minute = dateTime.getMinutes();
  var s = ('0' + hour).substr(-2) + ':' + ('0' + minute).substr(-2);
  return s;
};


$(function() {
  // 編集
  $('.SC9L09812-edit').click(function() {
    SC9L09812.edit();
  });

  // キャンセル
  $('.SC9L09812-cancel').click(function() {
      SC9L09812.closeCancel();
  });

    // お好みボタン押下
  $('#btnFavorite').click(function () {
      if ($('#okonomiView').css('display') == 'none') {
          $('#okonomiView').text($('#okonomiEdit').val());
          $('#okonomiView').css('display', '');
          $('#okonomiEdit').css('display', 'none');
      } else {
          $('#okonomiView').css('display', 'none');
          $('#okonomiEdit').css('display', '');
          $('#okonomiEdit').focus();
          document.getElementById("okonomiEdit").value += '';
      }
  });
});

/**
 * 確認ダイアログを表示します。
 * @param {string} title - タイトル
 * @param {string} message - メッセージ
 * @param {Object} okResponse - OK時に実行される処理
 * @param {Object} cancelResponse - Cancel時に実行される処理
 */
SC9L09812.confirmDialog = function(title, message, okResponse, cancelResponse) {
  var dlg = $('<div>' + message + '</div>');
  var buttons;

  if (okResponse || cancelResponse) {
    buttons = [
      {
        text: 'キャンセル',
        class: 'confirm-cancel-button',
        click: function() {
          $(this).dialog('close');
          if (cancelResponse) {
            cancelResponse();
          }
        }
      },
      {
        text: 'O K',
        class: 'confirm-ok-button',
        click: function() {
          $(this).dialog('close');
          if (okResponse) {
            okResponse();
          }
        }
      }
    ];
  } else {
    buttons = [
      {
        text: 'O K',
        class: 'confirm-ok-button',
        click: function() {
          $(this).dialog('close');
        }
      }
    ];
  }

  dlg.dialog({
    modal: true,
    overlay: { backgroundColor: '#000', opacity: '0.7' },
    draggable: true,
    title: title,
    closeText: '',
    height: 330,
    width: 620,
    buttons: buttons,
    open: function(event, ui) { $('.ui-dialog-titlebar-close').hide(); }
  });
};

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L09812.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

setYoteiTimeForSC9L00228 = function(yoyakuDt, yoteiTm) {
  // 予約日時を取得
  SC9L09812.yoyakuDt = yoyakuDt;
  SC9L09812.yoteiTm = yoteiTm;
};