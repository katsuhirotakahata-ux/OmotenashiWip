/**
 * @fileoverview 予約登録画面で利用するJavaScript
 */

SC9L00228 = function() {
};

/**
 * 予約登録画面を管理するコントローラへのパス
 */
SC9L00228.controllerPath = 'SC9L00228';

/**
 * 対象データの会社コード
 */
SC9L00228.kaisyaCd = '';

/**
 * 対象データの店舗コード
 */
SC9L00228.tenpoCd = '';

/**
 * 対象データの顧客ID
 */
SC9L00228.cstmrCd = 0;

/**
 * 対象データの車両ID
 */
SC9L00228.vclCd = 0;

/**
 * 対象データの予約ID
 */
SC9L00228.yoyakuId = 0;

/**
 * 対象データの来店通知ID
 */
SC9L00228.rttCd = 0;

/**
 * 来店目的マスタリスト
 */
SC9L00228.mokutekiMasterList = new Array();

/**
 * 時間表示間隔
 */
SC9L00228.timeInterval = 15;

/**
 * SMBサービス情報
 */
SC9L00228.purposeSmb = null;

/**
 * 洗車待ち時間
 */
SC9L00228.washWaitTime = 0;

/**
 * 変更前来店目的コード
 */
SC9L00228.oldMokutekiCd = '';


/**
 * データを一括で読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuId - 予約ID
 * @param {number} rttCd - 来店通知ID
 */
SC9L00228.loadAll = function(kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId, rttCd) {
  SC9L00228.showLoading();

  SC9L00228.kaisyaCd = kaisyaCd;
  SC9L00228.tenpoCd = tenpoCd;
  SC9L00228.cstmrCd = cstmrCd;
  SC9L00228.vclCd = vclCd;
  SC9L00228.yoyakuId = yoyakuId;
  SC9L00228.rttCd = rttCd;

  // 一括で読み込み
  $.ajax({
    type: 'POST',
    url: SC9L00228.controllerPath + '/LoadAll',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'cstmrCd': cstmrCd,
      'vclCd': vclCd,
      'yoyakuId': yoyakuId,
      'rttCd': rttCd,
    },
    success: function(data) {
      // 全データの読み込みが完了
      SC9L00228.setData(data);
      OC9L00230.setData(data);
      SC9L00228.hideLoading();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      // エラーが発生
      console.error(XMLHttpRequest);
      SC9L00228.confirmDialog('読込に失敗', SC9L00228.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      SC9L00228.hideLoading();
    }
  });
};

/**
 * データを一括で登録します。
 */
SC9L00228.commitAll = function() {
  SC9L00228.showLoading();

  var data = SC9L00228.getData();
  var result = $.ajax({
    type: 'POST',
    url: SC9L00228.controllerPath + '/CommitAll',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function(msg) {
      if (msg == 'OK') {
        // 登録が完了
        SC9L00228.hideLoading();
        SC9L00228.closeRegist();
      } else {
        // エラーが発生
        console.error(msg);
        SC9L00228.confirmDialog('登録に失敗', msg);
        SC9L00228.hideLoading();
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      // エラーが発生
      console.error(XMLHttpRequest);
      SC9L00228.confirmDialog('登録に失敗', SC9L00228.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      SC9L00228.hideLoading();
    }
  });
};

/**
 * 登録後の閉じる処理
 */
SC9L00228.closeRegist = function() {
  if (window.parent.SC9L00228 && (typeof window.parent.SC9L00228.regist) == 'function') {
    window.parent.SC9L00228.regist();
  }
};

/**
 * キャンセルで閉じる
 */
SC9L00228.closeCancel = function() {
  if (window.parent.SC9L00228 && (typeof window.parent.SC9L00228.cancel) == 'function') {
    window.parent.SC9L00228.cancel();
  }
};

/**
 * ローディングアイコン表示
 */
SC9L00228.showLoading = function() {
  $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L00228.hideLoading = function() {
  $('#divLoadingIcon').hide();
};

/**
 * SMB予約（サービス）の来店目的コード
 */
SC9L00228.SMB_CD = '10';

/**
 * SMB予約（サービス）のクラス名
 * @const {string}
 */
SC9L00228.SMB_CLASS = 'smb';

/**
 * 商談の来店目的コード
 * @const {string}
 */
SC9L00228.OPPORTUNITY_CD = '30';

/**
 * 商談のクラス名
 * @const {string}
 */
SC9L00228.OPPORTUNITY_CLASS = 'opportunity';

/**
 * 試乗の来店目的コード
 * @const {string}
 */
SC9L00228.TESTDRIVE_CD = '31';

/**
 * 試乗のクラス名
 * @const {string}
 */
SC9L00228.TESTDRIVE_CLASS = 'testdrive';

/**
 * 納車の来店目的コード
 * @const {string}
 */
SC9L00228.DELIVERYCAR_CD = '41';

/**
 * 納車のクラス名
 * @const {string}
 */
SC9L00228.DELIVERYCAR_CLASS = 'deliverycar';

/**
 * 洗車の来店目的コード
 * @const {string}
 */
SC9L00228.CARWASH_CD = '20';

/**
 * 洗車来店の来店目的コード
 * @const {string}
 */
SC9L00228.CARWASH_RAITEN_CD = '22';

/**
 * 洗車のクラス名
 * @const {string}
 */
SC9L00228.CARWASH_CLASS = 'carwash';

/**
 * L利用の来店目的コード
 * @const {string}
 */
SC9L00228.LUSE_CD = '43';

/**
 * L利用のクラス名
 * @const {string}
 */
SC9L00228.LUSE_CLASS = 'luse';

/**
 * P利用の来店目的コード
 * @const {string}
 */
SC9L00228.PUSE_CD = '42';

/**
 * P利用のクラス名
 * @const {string}
 */
SC9L00228.PUSE_CLASS = 'puse';

/**
 * その他の来店目的コード
 * @const {string}
 */
SC9L00228.OTHER_CD = '99';

/**
 * その他のクラス名
 * @const {string}
 */
SC9L00228.OTHER_CLASS = 'other';

/**
 * サービス飛び込みの来店目的コード
 * @const {string}
 */
SC9L00228.SERVICE_CD = '40';

/**
 * サービス飛び込みのクラス名
 * @const {string}
 */
SC9L00228.SERVICE_CLASS = 'service';

/**
 * 来店目的のクラスを取得します。
 * @param {string} mokutekiCd - 来店目的コード
 * @return {string} クラス
 */
SC9L00228.getPurposeClass = function(mokutekiCd) {
  switch (mokutekiCd) {
    case SC9L00228.SMB_CD:
      return SC9L00228.SMB_CLASS;

    case SC9L00228.OPPORTUNITY_CD:
      return SC9L00228.OPPORTUNITY_CLASS;

    case SC9L00228.TESTDRIVE_CD:
      return SC9L00228.TESTDRIVE_CLASS;

    case SC9L00228.DELIVERYCAR_CD:
      return SC9L00228.DELIVERYCAR_CLASS;

    case SC9L00228.CARWASH_CD:
    case SC9L00228.CARWASH_RAITEN_CD:
      return SC9L00228.CARWASH_CLASS;

    case SC9L00228.LUSE_CD:
      return SC9L00228.LUSE_CLASS;

    case SC9L00228.PUSE_CD:
      return SC9L00228.PUSE_CLASS;

    case SC9L00228.OTHER_CD:
      return SC9L00228.OTHER_CLASS;

    case SC9L00228.SERVICE_CD:
      return SC9L00228.SERVICE_CLASS;

    default:
      return '';
  }
};

/**
 * 来店目的の名称を取得します。
 * @param {string} mokutekiCd - 来店目的コード
 * @return {string} 来店目的名称
 */
SC9L00228.getPurposeName = function(mokutekiCd) {
  for (var i = 0; i < SC9L00228.mokutekiMasterList.length; i++) {
    if (SC9L00228.mokutekiMasterList[i].CdMokuteki == mokutekiCd) {
      return SC9L00228.mokutekiMasterList[i].MjMokuteki;
    }
  }
  return mokutekiCd;
};

/**
 * 来店目的クラスリスト
 */
SC9L00228.purposeClassList = new Array(
  SC9L00228.SMB_CLASS,
  SC9L00228.OPPORTUNITY_CLASS,
  SC9L00228.TESTDRIVE_CLASS,
  SC9L00228.DELIVERYCAR_CLASS,
  SC9L00228.CARWASH_CLASS,
  SC9L00228.LUSE_CLASS,
  SC9L00228.PUSE_CLASS,
  SC9L00228.OTHER_CLASS,
  SC9L00228.SERVICE_CLASS
);

/**
 * 来店目的の選択ボタンを取得します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {Element} 来店目的の選択ボタン
 */
SC9L00228.getPurposeButton = function(purposeClass) {
  return $('.' + purposeClass);
};

/**
 * 来店目的の情報パネルを取得します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {Element} 来店目的の情報パネル
 */
SC9L00228.getPurposePanel = function(purposeClass) {
  return $('.' + purposeClass + '-panel');
};

/**
 * 選択された来店目的を示すクラス名
 * @const {string}
 */
SC9L00228.ACTIVE_CLASS = 'active';



/**
 * データを設定します。
 * @param {Object} data - データ
 */
SC9L00228.setData = function(data) {
  SC9L00228.mokutekiMasterList = data.MokutekiMasterList;
  SC9L00228.timeInterval = data.TimeInterval;
  SC9L00228.washWaitTime = data.WashWaitTime;
  if (data.PurposeList.length > 0) {
    SC9L00228.oldMokutekiCd = data.PurposeList[0].CdMokutekiOld;
  }
  SC9L00228.initPurposeButton(data);
  SC9L00228.initOtherButtons(data.OtherMokutekiMasterList);

  // ドラムロール初期化
  // ※表示されている状態で初期化しないと、ドラム位置がずれやすい？

  // 来店日時ドラムロール初期化
  if (data.PurposeList.length > 0) {
    SC9L00228.setRaitenDateTime(data.PurposeList[0]);
  } else {
    initDatetimeDrumroll('visitdatetime-ctl', null, SC9L00228.timeInterval, 0, false);
  }

  // P利用の戻り時間ドラムロール初期化
  var panel = SC9L00228.getPurposePanel(SC9L00228.PUSE_CLASS);
  panel.show();
  SC9L00228.clearPurposeDataPuse();
  panel.hide();

  // 洗車の戻り時間ドラムロール初期化
  var panel = SC9L00228.getPurposePanel(SC9L00228.CARWASH_CLASS);
  panel.show();
  SC9L00228.clearPurposeDataCarwash();
  panel.hide();

  SC9L00228.setPurposeData(data.PurposeList);
};

/**
 * データを取得します。
 * @return {Object} データ
 */
SC9L00228.getData = function() {
  var data = new Object();
  data.CdKaisya = SC9L00228.kaisyaCd;
  data.CdTenpo = SC9L00228.tenpoCd;
  data.CdCstmr = SC9L00228.cstmrCd ? SC9L00228.cstmrCd : 0;
  data.CdVcl = SC9L00228.vclCd ? SC9L00228.vclCd : 0;
  data.CdYoyaku = SC9L00228.yoyakuId ? SC9L00228.yoyakuId : 0;
  data.CdRtt = SC9L00228.rttCd ? SC9L00228.rttCd : 0;

  data.PurposeList = SC9L00228.getPurposeData();
  data.GoyomeiList = OC9L00230.goyomeiList;
  data.TransferOfList = OC9L00230.transferOfList;
  data.CautionList = OC9L00230.cautionList;

  return data;
};

/**
 * 来店目的ボタンを初期化します。
 * @param {Object} data - データ
 */
SC9L00228.initPurposeButton = function(data) {

  // 来店目的がサービスの場合、目的ボタンは全て非表示
  // TODO: 複数目的対応時に修正する
  if (data.PurposeList.length == 1 &&
    data.PurposeList[0].CdMokuteki == SC9L00228.SMB_CD) {
    return;
  }

  for (var i = 0; i < data.MokutekiMasterList.length; i++) {
    var purposeClass = SC9L00228.getPurposeClass(data.MokutekiMasterList[i].CdMokuteki);
    if (purposeClass && (purposeClass != SC9L00228.SERVICE_CLASS || SC9L00228.rttCd > 0)) {
      SC9L00228.getPurposeButton(purposeClass).show();
    }
  }
};

/**
 * 来店目的情報を設定します。
 * @param {Object} purposeList - 来店目的情報リスト
 */
SC9L00228.setPurposeData = function(purposeList) {
  var firstClass = null;
  for (var i = 0; i < purposeList.length; i++) {
    var purposeClass = SC9L00228.getPurposeClass(purposeList[i].CdMokuteki);
    if (purposeClass) {
      SC9L00228.showPurposePanel(purposeClass);
      SC9L00228.setPurposeDataTo(purposeClass, purposeList[i]);
      SC9L00228.getPurposeButton(purposeClass).addClass(SC9L00228.ACTIVE_CLASS);
      if (!firstClass) {
        firstClass = purposeClass;
      }
    }
  }
  if (firstClass) {
    SC9L00228.showPurposePanel(purposeClass);
  }
};

/**
 * 指定された来店目的に情報を設定します。
 * @param {string} purposeClass - 来店目的クラス
 * @param {Object} purposeData - 来店目的情報
 */
SC9L00228.setPurposeDataTo = function(purposeClass, purposeData) {
  switch (purposeClass) {
    case SC9L00228.SMB_CLASS:
      SC9L00228.setPurposeDataSMB(purposeData);
      break;

    case SC9L00228.OPPORTUNITY_CLASS:
      SC9L00228.setPurposeDataOpportunity(purposeData);
      break;

    case SC9L00228.TESTDRIVE_CLASS:
      SC9L00228.setPurposeDataTestdrive(purposeData);
      break;

    case SC9L00228.DELIVERYCAR_CLASS:
      SC9L00228.setPurposeDataDeliverycar(purposeData);
      break;

    case SC9L00228.CARWASH_CLASS:
      SC9L00228.setPurposeDataCarwash(purposeData);
      break;

    case SC9L00228.LUSE_CLASS:
      SC9L00228.setPurposeDataLuse(purposeData);
      break;

    case SC9L00228.PUSE_CLASS:
      SC9L00228.setPurposeDataPuse(purposeData);
      break;

    case SC9L00228.OTHER_CLASS:
      SC9L00228.setPurposeDataOther(purposeData);
      break;

    case SC9L00228.SERVICE_CLASS:
      SC9L00228.setPurposeDataService(purposeData);
      break;
  }
};

/**
 * 来店目的情報を取得します。
 * @return {Object} 来店目的情報リスト
 */
SC9L00228.getPurposeData = function() {
  var purposeList = new Array();
  for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
    var btn = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]);
    if (btn.hasClass(SC9L00228.ACTIVE_CLASS)) {
      var purposeData = SC9L00228.getPurposeDataFrom(SC9L00228.purposeClassList[i]);
      if (purposeData) {
        purposeList.push(purposeData);
      }
    }
  }
  return purposeList;
};

/**
 * 指定された来店目的の情報を取得します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {Object} 来店目的情報
 */
SC9L00228.getPurposeDataFrom = function(purposeClass) {
  switch (purposeClass) {
    case SC9L00228.OPPORTUNITY_CLASS:
      return SC9L00228.getPurposeDataOpportunity();

    case SC9L00228.TESTDRIVE_CLASS:
      return SC9L00228.getPurposeDataTestdrive();

    case SC9L00228.DELIVERYCAR_CLASS:
      return SC9L00228.getPurposeDataDeliverycar();

    case SC9L00228.CARWASH_CLASS:
      return SC9L00228.getPurposeDataCarwash();

    case SC9L00228.LUSE_CLASS:
      return SC9L00228.getPurposeDataLuse();

    case SC9L00228.PUSE_CLASS:
      return SC9L00228.getPurposeDataPuse();

    case SC9L00228.OTHER_CLASS:
      return SC9L00228.getPurposeDataOther();

    case SC9L00228.SERVICE_CLASS:
      return SC9L00228.getPurposeDataService();
  }
  return null;
};

/**
 * 来店日時
 */
SC9L00228.raitenDateTime = new Date();

/**
 * 来店日時を設定します。
 * @param {Object} purposeData - 来店目的情報
 */
SC9L00228.setRaitenDateTime = function(purposeData) {
  if (purposeData.DdRaiten && purposeData.DdRaiten.length >= 8) {
    var s = purposeData.DdRaiten.substr(0, 4)
      + '/' + purposeData.DdRaiten.substr(4, 2)
      + '/' + purposeData.DdRaiten.substr(6, 2);
    if (purposeData.TmRaiten && purposeData.TmRaiten.length >= 4) {
      s = s + ' ' + purposeData.TmRaiten.substr(0, 2)
            + ':' + purposeData.TmRaiten.substr(2, 2);
    }
    SC9L00228.raitenDateTime = new Date(s);
  }

  // 日付ドラムへ日時設定
  if (SC9L00228.rttCd > 0 || purposeData.CdMokuteki == SC9L00228.SMB_CD) {
    // 来店通知・SMB予約は1分間隔で読取専用
    initDatetimeDrumroll('visitdatetime-ctl', SC9L00228.raitenDateTime, 1, 1, true);
  } else {
    // 予約は指定間隔で変更可能
    initDatetimeDrumroll('visitdatetime-ctl', SC9L00228.raitenDateTime, SC9L00228.timeInterval, 0, false);
  }
};

/**
 * 来店日時を取得します。
 * @param {Object} purposeData - 来店目的情報
 */
SC9L00228.getRaitenDateTime = function(purposeData) {
  SC9L00228.raitenDateTime = new Date($('#visitdatetime-value').val());
  var dateTime = SC9L00228.raitenDateTime;

  purposeData.DdRaiten =
    dateTime.getFullYear()
    + ('0' + (dateTime.getMonth() + 1)).slice(-2)
    + ('0' + dateTime.getDate()).slice(-2);

  purposeData.TmRaiten =
    ('0' + dateTime.getHours()).slice(-2)
    + ('0' + dateTime.getMinutes()).slice(-2);
};

/**
 * 来店目的を選択
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.selectPurpose = function(purposeClass) {
  var btn = SC9L00228.getPurposeButton(purposeClass);
  if (btn.hasClass(SC9L00228.ACTIVE_CLASS)) {
    // 対象の解除
    if (SC9L00228.isInputedPurposeData(purposeClass)) {
      SC9L00228.confirmDialog('削除確認', '入力されているデータを削除しますか？',
        function() {
          SC9L00228.clearPurposeData(purposeClass);
          btn.removeClass(SC9L00228.ACTIVE_CLASS);
          SC9L00228.showPurposePanel('');
        });
      return;
    }
    btn.removeClass(SC9L00228.ACTIVE_CLASS);
    SC9L00228.showPurposePanel('');
  } else {
    // 対象の選択
    if (SC9L00228.isInputedPurposeDataAnother(purposeClass)) {
      SC9L00228.confirmDialog('削除確認', '入力されているデータを削除しますか？',
        function() {
          SC9L00228.clearPurposeDataAnother(purposeClass);
          btn.addClass(SC9L00228.ACTIVE_CLASS);
          SC9L00228.showPurposePanel(purposeClass);
        });
      return;
    }
    SC9L00228.clearPurposeDataAnother(purposeClass);
    btn.addClass(SC9L00228.ACTIVE_CLASS);
    SC9L00228.showPurposePanel(purposeClass);
  }
};

/**
 * 来店目的データが入力されているか判定します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeData = function(purposeClass) {
  switch (purposeClass) {
    case SC9L00228.OPPORTUNITY_CLASS:
      return SC9L00228.isInputedPurposeDataOpportunity();

    case SC9L00228.TESTDRIVE_CLASS:
      return SC9L00228.isInputedPurposeDataTestdrive();

    case SC9L00228.DELIVERYCAR_CLASS:
      return SC9L00228.isInputedPurposeDataDeliverycar();

    case SC9L00228.CARWASH_CLASS:
      return SC9L00228.isInputedPurposeDataCarwash();

    case SC9L00228.LUSE_CLASS:
      return SC9L00228.isInputedPurposeDataLuse();

    case SC9L00228.PUSE_CLASS:
      return SC9L00228.isInputedPurposeDataPuse();

    case SC9L00228.OTHER_CLASS:
      return SC9L00228.isInputedPurposeDataOther();

    case SC9L00228.SERVICE_CLASS:
      return SC9L00228.isInputedPurposeDataService();
  }
  return false;
};

/**
 * 指定された来店目的以外でデータが入力されているか判定します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataAnother = function(purposeClass) {
  for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
    if (SC9L00228.purposeClassList[i] != purposeClass &&
      SC9L00228.isInputedPurposeData(SC9L00228.purposeClassList[i])) {
      return true;
    }
  }
  return false;
};

/**
 * 来店目的データを消去します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clearPurposeData = function(purposeClass) {
  switch (purposeClass) {
    case SC9L00228.OPPORTUNITY_CLASS:
      SC9L00228.clearPurposeDataOpportunity();
      break;

    case SC9L00228.TESTDRIVE_CLASS:
      SC9L00228.clearPurposeDataTestdrive();
      break;

    case SC9L00228.DELIVERYCAR_CLASS:
      SC9L00228.clearPurposeDataDeliverycar();
      break;

    case SC9L00228.CARWASH_CLASS:
      SC9L00228.clearPurposeDataCarwash();
      break;

    case SC9L00228.LUSE_CLASS:
      SC9L00228.clearPurposeDataLuse();
      break;

    case SC9L00228.PUSE_CLASS:
      SC9L00228.clearPurposeDataPuse();
      break;

    case SC9L00228.OTHER_CLASS:
      SC9L00228.clearPurposeDataOther();
      break;

    case SC9L00228.SERVICE_CLASS:
      SC9L00228.clearPurposeDataService();
      break;
  }
};

/**
 * 指定された来店目的以外のデータを消去します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clearPurposeDataAnother = function(purposeClass) {
  for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
    if (SC9L00228.purposeClassList[i] != purposeClass) {
      SC9L00228.clearPurposeData(SC9L00228.purposeClassList[i]);
      var btn = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]);
      btn.removeClass(SC9L00228.ACTIVE_CLASS);
    }
  }
};

/**
 * 指定された来店目的の情報パネルを表示します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.showPurposePanel = function(purposeClass) {
  for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
    var panel = SC9L00228.getPurposePanel(SC9L00228.purposeClassList[i]);
    if (SC9L00228.purposeClassList[i] == purposeClass) {
      panel.show();
    } else {
      panel.hide();
    }
  }
};

/**
 * 入力したデータが正常か判定します。
 * @return {boolean} 正常な場合は true
 */
SC9L00228.checkInputData = function() {
  for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
    var btn = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]);
    if (btn && btn.hasClass(SC9L00228.ACTIVE_CLASS)) {
      if (SC9L00228.rttCd > 0 && SC9L00228.purposeClassList[i] == SC9L00228.CARWASH_CLASS) {
        if (!SC9L00228.isInputedPurposeDataCarwash()) {
          SC9L00228.confirmDialog('確認', '待ち・外出を選択してください。');
          return false;
        }
      }
      return true;
    }
  }

  if (SC9L00228.purposeSmb) {
    return true;
  }

  SC9L00228.confirmDialog('確認', '来店目的を選択してください。');
  return false;
};

/**
 * 来店目的の共通データを取得します。
 * @return {Object} 共通データ
 */
SC9L00228.getCommonPurposeData = function() {
  var data = new Object();
  data.CdYoyaku = SC9L00228.yoyakuId ? SC9L00228.yoyakuId : 0;
  data.CdRtt = SC9L00228.rttCd ? SC9L00228.rttCd : 0;
  data.CdKaisya = SC9L00228.kaisyaCd;
  data.CdTenpo = SC9L00228.tenpoCd;
  data.CdCstmr = SC9L00228.cstmrCd ? SC9L00228.cstmrCd : 0;
  data.CdVcl = SC9L00228.vclCd ? SC9L00228.vclCd : 0;
  data.CdMokutekiOld = SC9L00228.oldMokutekiCd;

  // 来店日取得
  SC9L00228.getRaitenDateTime(data);

  return data;
};

// ========================================================
// SMB関連処理
// ========================================================

/**
 * SMBのデータを設定します。
 * @param {Object} data - SMBデータ
 */
SC9L00228.setPurposeDataSMB = function(data) {
  SC9L00228.purposeSmb = data;
  $('.smb-info-title').text(data.MjMokup);
  if (data.Service) {
    var table = SC9L00228.createInfoTable();
    // 担当TS
    if (data.Service.KjMeka) {
      SC9L00228.addInfoRow(table, '担当TS', data.Service.KjMeka);
    }
    // 引渡予定時刻
    var hikiDate = SC9L00228.parseDate(data.Service.DdHkyotei, data.Service.TmHkyotei);
    if (hikiDate) {
      SC9L00228.addInfoRow(table, '引渡予定時刻', SC9L00228.formatDateTime(hikiDate));
    }
    // 代車
    if (data.Service.MjDaisyame) {
      SC9L00228.addInfoRow(table, '代車', data.Service.MjDaisyame);
    }
    $('.smb-info-box').append(table);
  }
};


// ========================================================
// 商談関連処理
// ========================================================

/**
 * 商談のデータを消去します。
 */
SC9L00228.clearPurposeDataOpportunity = function() {
  $('#' + SC9L00228.OPPORTUNITY_CLASS + '-memo').val('');
};

/**
 * 商談にデータを設定します。
 * @param {Object} data - 商談データ
 */
SC9L00228.setPurposeDataOpportunity = function(data) {
  $('#' + SC9L00228.OPPORTUNITY_CLASS + '-memo').val(data.MjMem);
};

/**
 * 商談のデータを取得します。
 * @return {Object} 商談データ
 */
SC9L00228.getPurposeDataOpportunity = function() {
  var data = SC9L00228.getCommonPurposeData();
  data.CdMokuteki = SC9L00228.OPPORTUNITY_CD;
  data.MjMokua = SC9L00228.getPurposeName(SC9L00228.OPPORTUNITY_CD);
  data.MjMokup = SC9L00228.getPurposeName(SC9L00228.OPPORTUNITY_CD);
  data.MjMem = $('#' + SC9L00228.OPPORTUNITY_CLASS + '-memo').val();
  data.KbMatigaisyutu = '1'
  return data;
};

/**
 * 商談にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataOpportunity = function() {
  // メモ入力判定
  if ($('#' + SC9L00228.OPPORTUNITY_CLASS + '-memo').val()) {
    return true;
  }
  return false;
};


// ========================================================
// 試乗関連処理
// ========================================================

/**
 * 試乗のデータを消去します。
 */
SC9L00228.clearPurposeDataTestdrive = function() {
  $('#' + SC9L00228.TESTDRIVE_CLASS + '-memo').val('');
};

/**
 * 試乗にデータを設定します。
 * @param {Object} data - 試乗データ
 */
SC9L00228.setPurposeDataTestdrive = function(data) {
  $('#' + SC9L00228.TESTDRIVE_CLASS + '-memo').val(data.MjMem);
};

/**
 * 試乗のデータを取得します。
 * @return {Object} 試乗データ
 */
SC9L00228.getPurposeDataTestdrive = function() {
  var data = SC9L00228.getCommonPurposeData();
  data.CdMokuteki = SC9L00228.TESTDRIVE_CD;
  data.MjMokua = SC9L00228.getPurposeName(SC9L00228.TESTDRIVE_CD);
  data.MjMokup = SC9L00228.getPurposeName(SC9L00228.TESTDRIVE_CD);
  data.MjMem = $('#' + SC9L00228.TESTDRIVE_CLASS + '-memo').val();
  data.KbMatigaisyutu = '1'
  return data;
};

/**
 * 試乗にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataTestdrive = function() {
  // メモ入力判定
  if ($('#' + SC9L00228.TESTDRIVE_CLASS + '-memo').val()) {
    return true;
  }
  return false;
};

// ========================================================
// 納車関連処理
// ========================================================

/**
 * 納車のデータを消去します。
 */
SC9L00228.clearPurposeDataDeliverycar = function() {
  $('#' + SC9L00228.DELIVERYCAR_CLASS + '-memo').val('');
};

/**
 * 納車にデータを設定します。
 * @param {Object} data - 納車データ
 */
SC9L00228.setPurposeDataDeliverycar = function(data) {
  $('#' + SC9L00228.DELIVERYCAR_CLASS + '-memo').val(data.MjMem);
};

/**
 * 納車のデータを取得します。
 * @return {Object} 納車データ
 */
SC9L00228.getPurposeDataDeliverycar = function() {
  var data = SC9L00228.getCommonPurposeData();
  data.CdMokuteki = SC9L00228.DELIVERYCAR_CD;
  data.MjMokua = SC9L00228.getPurposeName(SC9L00228.DELIVERYCAR_CD);
  data.MjMokup = SC9L00228.getPurposeName(SC9L00228.DELIVERYCAR_CD);
  data.MjMem = $('#' + SC9L00228.DELIVERYCAR_CLASS + '-memo').val();
  data.KbMatigaisyutu = '1'
  return data;
};

/**
 * 納車にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataDeliverycar = function() {
  // メモ入力判定
  if ($('#' + SC9L00228.DELIVERYCAR_CLASS + '-memo').val()) {
    return true;
  }
  return false;
};

// ========================================================
// 洗車関連処理
// ========================================================

/**
 * 洗車のデータを消去します。
 */
SC9L00228.clearPurposeDataCarwash = function() {
  var wt = parseInt('0' + SC9L00228.washWaitTime);
  var s = '';
  if (wt > 60) {
    s = Math.floor(wt / 60) + '時間';
    wt = wt % 60;
  }
  s = s + wt + '分';
  $('#carwash-waittime').text(s);

  if (SC9L00228.rttCd > 0) {
    $('.carwash-return').show();
  }

  $('#carwash-mati').removeClass(SC9L00228.ACTIVE_CLASS);
  $('#carwash-gaisyutu').removeClass(SC9L00228.ACTIVE_CLASS);

  initDatetimeDrumroll('carwashreturntime-ctrl', null, SC9L00228.timeInterval);
};

/**
 * 洗車にデータを設定します。
 * @param {Object} data - 洗車データ
 */
SC9L00228.setPurposeDataCarwash = function(data) {
  var wt = parseInt('0' + SC9L00228.washWaitTime);
  var s = '';
  if (wt > 60) {
    s = Math.floor(wt / 60) + '時間';
    wt = wt % 60;
  }
  s = s + wt + '分';
  $('#carwash-waittime').text(s);

  if (data.KbMatigaisyutu == '1') {
    $('#carwash-mati').addClass(SC9L00228.ACTIVE_CLASS);
  } else if (data.KbMatigaisyutu == '2') {
    $('#carwash-gaisyutu').addClass(SC9L00228.ACTIVE_CLASS);
  }

  var datetime = '';
  if (data.DdModori && data.DdModori.length >= 8) {
    datetime = data.DdModori.substr(0, 4)
      + '/' + data.DdModori.substr(4, 2)
      + '/' + data.DdModori.substr(6, 2);
    if (data.TmModori && data.TmModori.length >= 4) {
      datetime = datetime
        + ' ' + data.TmModori.substr(0, 2)
        + ':' + data.TmModori.substr(2, 2);
    }
  }
  initDatetimeDrumroll('pusereturntime-ctrl', datetime, SC9L00228.timeInterval);
};

/**
 * 洗車のデータを取得します。
 * @return {Object} 洗車データ
 */
SC9L00228.getPurposeDataCarwash = function() {
  var data = SC9L00228.getCommonPurposeData();
  if (SC9L00228.rttCd > 0) {
    data.CdMokuteki = SC9L00228.CARWASH_CD;
  } else {
    data.CdMokuteki = SC9L00228.CARWASH_RAITEN_CD;
  }
  data.MjMokua = SC9L00228.getPurposeName(data.CdMokuteki);
  data.MjMokup = SC9L00228.getPurposeName(data.CdMokuteki);

  if (SC9L00228.rttCd > 0) {
    if ($('#carwash-mati').hasClass(SC9L00228.ACTIVE_CLASS)) {
      // 待ち
      data.KbMatigaisyutu = '1'
    }
    if ($('#carwash-gaisyutu').hasClass(SC9L00228.ACTIVE_CLASS)) {
      // 外出
      data.KbMatigaisyutu = '2'
      var datetime = $('#carwashreturntime-value').val();
      data.DdModori = datetime.substr(0, 4) + datetime.substr(5, 2) + datetime.substr(8, 2);
      data.TmModori = datetime.substr(11, 2) + datetime.substr(14, 2);
    }
  }
  return data;
};

/**
 * 洗車にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataCarwash = function() {
  if (SC9L00228.rttCd > 0) {
    // 待ち・外出入力判定
    if ($('#carwash-mati').hasClass(SC9L00228.ACTIVE_CLASS) ||
      $('#carwash-gaisyutu').hasClass(SC9L00228.ACTIVE_CLASS)) {
      return true;
    }
  }
  return false;
};

/**
 * 洗車待ちを選択
 */
SC9L00228.carwashMatiClick = function() {
  $('#carwash-mati').addClass(SC9L00228.ACTIVE_CLASS);
  $('#carwash-gaisyutu').removeClass(SC9L00228.ACTIVE_CLASS);
};

/**
 * 洗車外出を選択
 */
SC9L00228.carwashGaisyutuClick = function() {
  $('#carwash-mati').removeClass(SC9L00228.ACTIVE_CLASS);
  $('#carwash-gaisyutu').addClass(SC9L00228.ACTIVE_CLASS);
};

// ========================================================
// L利用関連処理
// ========================================================

/**
 * L利用のデータを消去します。
 */
SC9L00228.clearPurposeDataLuse = function() {
  $('#' + SC9L00228.LUSE_CLASS + '-memo').val('');
};

/**
 * L利用にデータを設定します。
 * @param {Object} data - L利用データ
 */
SC9L00228.setPurposeDataLuse = function(data) {
  $('#' + SC9L00228.LUSE_CLASS + '-memo').val(data.MjMem);
};

/**
 * L利用のデータを取得します。
 * @return {Object} L利用データ
 */
SC9L00228.getPurposeDataLuse = function() {
  var data = SC9L00228.getCommonPurposeData();
  data.CdMokuteki = SC9L00228.LUSE_CD;
  data.MjMokua = SC9L00228.getPurposeName(SC9L00228.LUSE_CD);
  data.MjMokup = SC9L00228.getPurposeName(SC9L00228.LUSE_CD);
  data.MjMem = $('#' + SC9L00228.LUSE_CLASS + '-memo').val();
  data.KbMatigaisyutu = '1'
  return data;
};

/**
 * L利用にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataLuse = function() {
  // メモ入力判定
  if ($('#' + SC9L00228.LUSE_CLASS + '-memo').val()) {
    return true;
  }
  return false;
};

// ========================================================
// P利用関連処理
// ========================================================

/**
 * P利用のデータ入力判定フラグ
 */
SC9L00228.puseDataExists = false;

/**
 * P利用のデータを消去します。
 */
SC9L00228.clearPurposeDataPuse = function() {
  initDatetimeDrumroll('pusereturntime-ctrl', null, SC9L00228.timeInterval);
  SC9L00228.puseDataExists = false;
};

/**
 * P利用にデータを設定します。
 * @param {Object} data - P利用データ
 */
SC9L00228.setPurposeDataPuse = function(data) {
  var datetime = '';
  if (data.DdModori && data.DdModori.length >= 8) {
    datetime = data.DdModori.substr(0, 4)
      + '/' + data.DdModori.substr(4, 2)
      + '/' + data.DdModori.substr(6, 2);
    if (data.TmModori && data.TmModori.length >= 4) {
      datetime = datetime
        + ' ' + data.TmModori.substr(0, 2)
        + ':' + data.TmModori.substr(2, 2);
    }
  }
  initDatetimeDrumroll('pusereturntime-ctrl', datetime, SC9L00228.timeInterval);
  SC9L00228.puseDataExists = true;
};

/**
 * P利用のデータを取得します。
 * @return {Object} P利用データ
 */
SC9L00228.getPurposeDataPuse = function() {
  var data = SC9L00228.getCommonPurposeData();
  data.CdMokuteki = SC9L00228.PUSE_CD;
  data.MjMokua = SC9L00228.getPurposeName(SC9L00228.PUSE_CD);
  data.MjMokup = SC9L00228.getPurposeName(SC9L00228.PUSE_CD);
  data.KbMatigaisyutu = '2'
  var datetime = $('#pusereturntime-value').val();
  data.DdModori = datetime.substr(0, 4) + datetime.substr(5, 2) + datetime.substr(8, 2);
  data.TmModori = datetime.substr(11, 2) + datetime.substr(14, 2);

  return data;
};

/**
 * P利用の戻り時間が変更された
 */
SC9L00228.changePuseReturnTime = function() {
  SC9L00228.puseDataExists = true;
};

/**
 * P利用にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataPuse = function() {
  return SC9L00228.puseDataExists;
};

// ========================================================
// その他関連処理
// ========================================================

/**
 * その他目的入力補助ボタンを初期化します。
 * @param {Object} otherMokutekiMasterList - その多目的入力補助マスタリスト
 */
SC9L00228.initOtherButtons = function(otherMokutekiMasterList) {
  var btnArea = $('.other-buttons');
  for (var i = 0; i < otherMokutekiMasterList.length; i++) {
    var btn = $('<button onClick=SC9L00228.addPurposeDataOther("'
      + otherMokutekiMasterList[i].MjValue + '")>'
      + otherMokutekiMasterList[i].MjText + '</button>');
    btn.addClass('other-button');
    btnArea.append(btn);
  }
};

/**
 * その他のデータを追加します。
 * @param {string} value - 追加する値
 */
SC9L00228.addPurposeDataOther = function(value) {
  var mem = $('#' + SC9L00228.OTHER_CLASS + '-memo').val();
  if (mem) {
    mem = mem + ' ';
  }
  mem = mem + value;
  $('#' + SC9L00228.OTHER_CLASS + '-memo').val(mem);
};

/**
 * その他のデータを消去します。
 */
SC9L00228.clearPurposeDataOther = function() {
  $('#' + SC9L00228.OTHER_CLASS + '-memo').val('');
};

/**
 * その他にデータを設定します。
 * @param {Object} data - その他データ
 */
SC9L00228.setPurposeDataOther = function(data) {
  $('#' + SC9L00228.OTHER_CLASS + '-memo').val(data.MjMem);
};

/**
 * その他のデータを取得します。
 * @return {Object} その他データ
 */
SC9L00228.getPurposeDataOther = function() {
  var data = SC9L00228.getCommonPurposeData();
  data.CdMokuteki = SC9L00228.OTHER_CD;
  data.MjMokup = '';
  data.MjMem = $('#' + SC9L00228.OTHER_CLASS + '-memo').val();
  if (data.MjMem) {
    data.MjMokup = data.MjMem.substr(0, 10);
  }
  if (!data.MjMokup) {
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.OTHER_CD);
  }
  data.MjMokua = data.MjMokup;
  data.KbMatigaisyutu = '1'
  return data;
};

/**
 * その他にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataOther = function() {
  // メモ入力判定
  if ($('#' + SC9L00228.OTHER_CLASS + '-memo').val()) {
    return true;
  }
  return false;
};

// ========================================================
// サービス飛び込み関連処理
// ========================================================

/**
 * サービス飛び込みのデータを消去します。
 */
SC9L00228.clearPurposeDataService = function() {
  $('#' + SC9L00228.SERVICE_CLASS + '-memo').val('');
};

/**
 * サービス飛び込みにデータを設定します。
 * @param {Object} data - サービス飛び込みデータ
 */
SC9L00228.setPurposeDataService = function(data) {
  $('#' + SC9L00228.SERVICE_CLASS + '-memo').val(data.MjMem);
};

/**
 * サービス飛び込みのデータを取得します。
 * @return {Object} サービス飛び込みデータ
 */
SC9L00228.getPurposeDataService = function() {
  var data = SC9L00228.getCommonPurposeData();
  data.CdMokuteki = SC9L00228.SERVICE_CD;
  data.MjMem = $('#' + SC9L00228.SERVICE_CLASS + '-memo').val();
  data.KbMatigaisyutu = '1'
  data.MjMokua = SC9L00228.getPurposeName(SC9L00228.SERVICE_CD);
  data.MjMokup = SC9L00228.getPurposeName(SC9L00228.SERVICE_CD);
  return data;
};

/**
 * サービス飛び込みにデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataService = function() {
  // メモ入力判定
  if ($('#' + SC9L00228.SERVICE_CLASS + '-memo').val()) {
    return true;
  }
  return false;
};


/**
 * 情報テーブルを生成します。
 * @return {Element} テーブル
 */
SC9L00228.createInfoTable = function() {
  var table = $('<table></table>');
  table.addClass('SC9L00227-info-table');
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
SC9L00228.addInfoRow = function(table, title, text, titleClass, textClass) {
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
SC9L00228.parseDate = function(DD, TM) {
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
SC9L00228.formatDateTime = function(dateTime) {
  return SC9L00228.formatDate(dateTime) + ' ' + SC9L00228.formatTime(dateTime);
}

/**
 * 日付けを yy'MM/dd の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 日付け文字列
 */
SC9L00228.formatDate = function(dateTime) {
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
SC9L00228.formatTime = function(dateTime) {
  var hour = dateTime.getHours();
  var minute = dateTime.getMinutes();
  var s = ('0' + hour).substr(-2) + ':' + ('0' + minute).substr(-2);
  return s;
};


$(function() {
  // 商談を選択
  $('.' + SC9L00228.OPPORTUNITY_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.OPPORTUNITY_CLASS);
  });

  // 試乗を選択
  $('.' + SC9L00228.TESTDRIVE_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.TESTDRIVE_CLASS);
  });

  // 納車を選択
  $('.' + SC9L00228.DELIVERYCAR_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.DELIVERYCAR_CLASS);
  });

  // 洗車来店を選択
  $('.' + SC9L00228.CARWASH_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.CARWASH_CLASS);
  });

  // L利用を選択
  $('.' + SC9L00228.LUSE_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.LUSE_CLASS);
  });

  // P利用を選択
  $('.' + SC9L00228.PUSE_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.PUSE_CLASS);
  });

  // その他を選択
  $('.' + SC9L00228.OTHER_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.OTHER_CLASS);
  });

  // サービス飛び込みを選択
  $('.' + SC9L00228.SERVICE_CLASS).click(function() {
    SC9L00228.selectPurpose(SC9L00228.SERVICE_CLASS);
  });

  // 洗車：待ちを選択
  $('#carwash-mati').click(function() {
    SC9L00228.carwashMatiClick();
  });

  // 洗車：外出を選択
  $('#carwash-gaisyutu').click(function() {
    SC9L00228.carwashGaisyutuClick();
  });

  // 登録
  $('.SC9L00228-commit').click(function() {
    if (SC9L00228.checkInputData()) {
      SC9L00228.commitAll();
    }
  });

  // キャンセル
  $('.SC9L00228-cancel').click(function() {
    SC9L00228.closeCancel();
  });
});

/**
 * 確認ダイアログを表示します。
 * @param {string} title - タイトル
 * @param {string} message - メッセージ
 * @param {Object} okResponse - OK時に実行される処理
 * @param {Object} cancelResponse - Cancel時に実行される処理
 */
SC9L00228.confirmDialog = function(title, message, okResponse, cancelResponse) {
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
SC9L00228.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};
