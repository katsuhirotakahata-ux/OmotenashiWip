/**
 * @fileoverview 予約登録画面で利用するJavaScript
 */

SC9L00228 = function () {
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
 * 対象データのチップNo
 */
SC9L00228.chipNo = 0;

/**
 * 対象データの予約画面呼び出しフラグ
 */
SC9L00228.fgCallResave = "0";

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
 * 来店目的順番リスト
 */
SC9L00228.mokutekiSortList = new Array();

/**
 * 待ち外出(初期値)
 */
SC9L00228.initMatiGaisyutu = '';

/**
 * 待ち外出
 */
SC9L00228.matiGaisyutu = '';

/**
 * 休憩外出(初期値)
 */
SC9L00228.initKyukeiGaisyutu = '';

/**
 * 休憩外出
 */
SC9L00228.kyukeiGaisyutu = '';

/**
 * 外出の戻り日
 */
SC9L00228.modoriDd = '';

/**
 * 外出の戻り時刻
 */
SC9L00228.modoriTm = '';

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
})(SC9L00228);


/**
 * データを一括で読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuId - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @param {number} chipNo - チップNO
 */
SC9L00228.loadAll = function (kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId, rttCd, chipNo, fgCallResave) {

    var action = function () {
        SC9L00228.showLoading();

        SC9L00228.kaisyaCd = kaisyaCd;
        SC9L00228.tenpoCd = tenpoCd;
        SC9L00228.cstmrCd = cstmrCd;
        SC9L00228.vclCd = vclCd;
        SC9L00228.yoyakuId = yoyakuId;
        SC9L00228.rttCd = rttCd;
        SC9L00228.chipNo = chipNo;
        SC9L00228.fgCallResave = fgCallResave;

        // 一括で読み込み
        SC9L00228.tryAjax({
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
            success: function (data) {
                // 全データの読み込みが完了
                SC9L00228.setData(data);
                OC9L00230.setData(data);
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                SC9L00228.confirmDialog('読込に失敗', 'データの読み込みに失敗しました。');
            }
        }, SC9L00228.hideLoading);
    };

    var error = SC9L00228.hideLoading;

    SC9L00228.tryAction.call(this, action, error);
};

/**
 * 重要メモを読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} cstmrCd - 顧客ID
 */
SC9L00228.loadZyuyoMemo = function (kaisyaCd, tenpoCd, cstmrCd) {

    var action = function () {
        SC9L00228.showLoading();

        SC9L00228.kaisyaCd = kaisyaCd;
        SC9L00228.tenpoCd = tenpoCd;
        SC9L00228.cstmrCd = cstmrCd;

        // 一括で読み込み
        SC9L00228.tryAjax({
            type: 'POST',
            url: SC9L00228.controllerPath + '/LoadZyuyoMemo',
            data: {
                'kaisyaCd': kaisyaCd,
                'tenpoCd': tenpoCd,
                'cstmrCd': cstmrCd,
            },
            success: function (data) {
                // 全データの読み込みが完了
                OC9L00230.setZyuyoMemoData(data);
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                SC9L00228.confirmDialog('読込に失敗', 'データの読み込みに失敗しました。');
            }
        }, SC9L00228.hideLoading);
    };

    var error = SC9L00228.hideLoading;

    SC9L00228.tryAction.call(this, action, error);
};

/**
 * データを一括で登録します。
 */
SC9L00228.commitAll = function () {

    var action = function () {
        SC9L00228.showLoading();

        var data = SC9L00228.getData();
        var result = SC9L00228.tryAjax({
            type: 'POST',
            url: SC9L00228.controllerPath + '/CommitAll',
            contentType: 'application/json',
            data: JSON.stringify(data),
            success: function (msg) {
                if (msg.ResultCode == 'OK') {
                    // 登録が完了
                    SC9L00228.closeRegist();
                } else if (msg.ResultCode == 'HAITA') {
                    // 排他エラー発生
                    SC9L00228.confirmDialog('登録に失敗', msg.Message, SC9L00228.closeCancel, null);
                } else {
                    // エラーが発生
                    console.error(msg);
                    SC9L00228.confirmDialog('登録に失敗', msg.Message);
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                var msgKino = '';
                if (SC9L00228.rttCd == 0) {
                    msgKino = "予約情報";
                }
                else {
                    msgKino = "来店目的";
                }
                SC9L00228.confirmDialog('登録に失敗', Common.getDispErrorMsg(1, msgKino, ''));
            }
        }, SC9L00228.hideLoading);
    };

    var error = SC9L00228.hideLoading;

    SC9L00228.tryAction.call(this, action, error);
};

/**
 * 登録後の閉じる処理
 */
SC9L00228.closeRegist = function () {
    if (window.parent.SC9L00228 && (typeof window.parent.SC9L00228.regist) == 'function') {
        // 予約時のみ予約時間を親画面に渡す
        if (SC9L00228.rttCd == 0 && (typeof window.parent.setYoteiTimeForSC9L00228) == 'function') {
            var purposeData = new Object();
            SC9L00228.getRaitenDateTime(purposeData);
            var yoyakuDt = purposeData.DdRaiten;
            var yoteiTm = purposeData.TmRaiten;
            window.parent.setYoteiTimeForSC9L00228(yoyakuDt, yoteiTm);
        }
        window.parent.SC9L00228.regist();
    }
};

/**
 * キャンセルで閉じる
 */
SC9L00228.closeCancel = function () {
    if (window.parent.SC9L00228 && (typeof window.parent.SC9L00228.cancel) == 'function') {
        window.parent.SC9L00228.cancel();
    }
};

/**
 * ローディングアイコン表示
 */
SC9L00228.showLoading = function () {
    $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L00228.hideLoading = function () {
    $('#divLoadingIcon').hide();
};

/**
 * 親のローディングアイコン表示
 */
SC9L00228.showParentLoading = function () {
    if ($('#divLoadingIcon', parent.document).html()) {
        $('#divLoadingIcon', parent.document).show();
    } else if ($('#SC9L20115_Loading', parent.document).html()) {
        $('#SC9L20115_Loading', parent.document).show();
    } else {
        $('#divLoadingIcon').show();
    }
};

/**
 * 親のローディングアイコン非表示
 */
SC9L00228.hideParentLoading = function () {
    $('#divLoadingIcon', parent.document).hide();
    $('#SC9L20115_Loading', parent.document).hide();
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
 * Miraieｶﾌｪの来店目的コード
 * @const {string}
 */
SC9L00228.MIRAIECAFE_CD = '51';

/**
 * Miraieｶﾌｪのクラス名
 * @const {string}
 */
SC9L00228.MIRAIECAFE_CLASS = 'cafe';

/**
 * Miraieｲﾍﾞの来店目的コード
 * @const {string}
 */
SC9L00228.MIRAIEEVENT_CD = '52';

/**
 * Miraieｲﾍﾞのクラス名
 * @const {string}
 */
SC9L00228.MIRAIEEVENT_CLASS = 'event';

/**
 * keeperの来店目的コード
 * @const {string}
 */
SC9L00228.KEEPER_CD = '53';

/**
 * keeperのクラス名
 * @const {string}
 */
SC9L00228.KEEPER_CLASS = 'keeper';

/**
*SMB登録元区分
*/
SC9L00228.KB_TOROKUMOT_SMB = '01';


/**
 * 来店目的のクラスを取得します。
 * @param {string} mokutekiCd - 来店目的コード
 * @return {string} クラス
 */
SC9L00228.getPurposeClass = function (mokutekiCd) {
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

        case SC9L00228.MIRAIECAFE_CD:
            return SC9L00228.MIRAIECAFE_CLASS;

        case SC9L00228.MIRAIEEVENT_CD:
            return SC9L00228.MIRAIEEVENT_CLASS;

        case SC9L00228.KEEPER_CD:
            return SC9L00228.KEEPER_CLASS;
    }

    if (Number(mokutekiCd) >= 100) {
        return "customPurpose" + mokutekiCd;
    } else {
        return "";
    }
};

/**
 * 来店目的の名称を取得します。
 * @param {string} mokutekiCd - 来店目的コード
 * @return {string} 来店目的名称
 */
SC9L00228.getPurposeName = function (mokutekiCd) {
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
    SC9L00228.OPPORTUNITY_CLASS,
    SC9L00228.TESTDRIVE_CLASS,
    SC9L00228.DELIVERYCAR_CLASS,
    SC9L00228.CARWASH_CLASS,
    SC9L00228.LUSE_CLASS,
    SC9L00228.PUSE_CLASS,
    SC9L00228.OTHER_CLASS,
    SC9L00228.SERVICE_CLASS,
    SC9L00228.MIRAIECAFE_CLASS,
    SC9L00228.MIRAIEEVENT_CLASS,
    SC9L00228.KEEPER_CLASS,
    SC9L00228.SMB_CLASS
);

/**
 * 来店目的の選択ボタンを取得します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {Element} 来店目的の選択ボタン
 */
SC9L00228.getPurposeButton = function (purposeClass) {
    return $('.' + purposeClass);
};

/**
 * 来店目的の情報パネルを取得します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {Element} 来店目的の情報パネル
 */
SC9L00228.getPurposePanel = function (purposeClass) {
    return $('.' + purposeClass + '-panel');
};

/**
 * 選択された来店目的を示すクラス名
 * @const {string}
 */
SC9L00228.ACTIVE_CLASS = 'active';

/**
 * 初期表示来店目的を示すクラス名
 * @const {string}
 */
SC9L00228.SYOKI_CLASS = 'syoki';

/**
 * 削除来店目的を示すクラス名
 * @const {string}
 */
SC9L00228.SAKUJYO_CLASS = 'sakujyo';

/**
 * データを設定します。
 * @param {Object} data - データ
 */
SC9L00228.setData = function (data) {
    SC9L00228.mokutekiMasterList = data.MokutekiMasterList;
    for (var i = 0; i < data.MokutekiMasterList.length; i++) {
        if (data.MokutekiMasterList[i].CdMokuteki >= 100) {
            SC9L00228.purposeClassList.push("customPurpose" + data.MokutekiMasterList[i].CdMokuteki);
        }
    }
    SC9L00228.timeInterval = data.TimeInterval;
    SC9L00228.washWaitTime = data.WashWaitTime;
    SC9L00228.purposeList = data.PurposeList;
    if (data.PurposeList.length > 0) {
        SC9L00228.oldMokutekiCd = data.PurposeList[0].CdMokutekiOld;
    }
    SC9L00228.initPurposeButton(data);
    SC9L00228.initOtherButtons(data.OtherMokutekiMasterList);
    if (SC9L00228.rttCd > 0) {
        $('.mati-gaisyutu').show();
        if (data.PurposeList.length > 0) {
            // 外出の時のみ初期設定
            if (data.PurposeList[0].KbMatigaisyutu == "2" || data.PurposeList[0].FgKyukeigaisyutu == "1") {
                SC9L00228.initMatiGaisyutu = data.PurposeList[0].KbMatigaisyutu;
                SC9L00228.initKyukeiGaisyutu = data.PurposeList[0].FgKyukeigaisyutu;
                SC9L00228.matiGaisyutu = data.PurposeList[0].KbMatigaisyutu;
                SC9L00228.kyukeiGaisyutu = data.PurposeList[0].FgKyukeigaisyutu;

                SC9L00228.modoriDd = data.PurposeList[0].DdModori;
                SC9L00228.modoriTm = data.PurposeList[0].TmModori;
            }
        }
    }

    // 来店日時ドラムロール初期化
    if (data.PurposeList.length > 0) {
        SC9L00228.setRaitenDateTime(data.PurposeList[0]);
    } else {
        initDatetimeDrumroll('visitdatetime-ctl', null, SC9L00228.timeInterval, 0, false);
    }
    // 商談予約初期化
    var panel = SC9L00228.getPurposePanel(SC9L00228.OPPORTUNITY_CLASS);
    panel.show();
    SC9L00228.initDataOpportunity(data.CatNameList);
    panel.hide();

    SC9L00228.initDataTestdrive(data);
    SC9L00228.initDataDeliverycar(data);
    SC9L00228.initDataLuse(data);

    SC9L00228.setPurposeData(data.PurposeList);

    // お好み表示
    $('#okonomiView').text(data.Okonomi);
    $('#okonomiEdit').val(data.Okonomi);
    SC9L00228.OkonomiShowAllDisplay(data.Okonomi);
};

/**
 * データを取得します。
 * @return {Object} データ
 */
SC9L00228.getData = function () {
    var data = new Object();
    data.CdKaisya = SC9L00228.kaisyaCd;
    data.CdTenpo = SC9L00228.tenpoCd;
    data.CdCstmr = SC9L00228.cstmrCd ? SC9L00228.cstmrCd : 0;
    data.CdVcl = SC9L00228.vclCd ? SC9L00228.vclCd : 0;
    data.CdYoyaku = SC9L00228.yoyakuId ? SC9L00228.yoyakuId : 0;
    data.CdRtt = SC9L00228.rttCd ? SC9L00228.rttCd : 0;
    data.ChipNo = SC9L00228.chipNo ? SC9L00228.chipNo : 0;
    data.FgCallResave = SC9L00228.fgCallResave ? SC9L00228.fgCallResave : "0";

    data.PurposeList = SC9L00228.getPurposeData();
    data.GoyomeiList = OC9L00230.goyomeiList;
    data.TransferOfList = OC9L00230.transferOfList;
    data.CautionList = OC9L00230.cautionList;
    data.ZyuyoMemoList = OC9L00230.ZyuyoMemoList;
    data.Okonomi = $('#okonomiEdit').val();

    return data;
};

/**
 * 来店目的ボタンを初期化します。
 * @param {Object} data - データ
 */
SC9L00228.initPurposeButton = function (data) {

    // SMB(サービス)が目的に含まれるか確認
    var smbFlg = false;
    if (data.PurposeList.length > 0) {
        for (var i = 0; i < data.PurposeList.length; i++) {
            if (data.PurposeList[i].CdMokuteki == SC9L00228.SMB_CD) {
                smbFlg = true;
                break;
            }
        }
    }
    for (var i = 0; i < data.MokutekiMasterList.length; i++) {

        if (data.MokutekiMasterList[i].CdMokuteki >= 100) {
            var purposeClass = "customPurpose" + data.MokutekiMasterList[i].CdMokuteki;
        } else {
            var purposeClass = SC9L00228.getPurposeClass(data.MokutekiMasterList[i].CdMokuteki);
        }

        if (purposeClass) {
            if (purposeClass != SC9L00228.SERVICE_CLASS && purposeClass != SC9L00228.CARWASH_CLASS && purposeClass != SC9L00228.SMB_CLASS) {
                SC9L00228.getPurposeButton(purposeClass).show();
            } else {
                if ((purposeClass == SC9L00228.SERVICE_CLASS && SC9L00228.rttCd > 0 && !smbFlg) || (purposeClass == SC9L00228.CARWASH_CLASS && !smbFlg) || (purposeClass == SC9L00228.SMB_CLASS && smbFlg)) {
                    SC9L00228.getPurposeButton(purposeClass).show();
                }
            }
        }
    }
};

/**
 * 来店目的情報を設定します。
 * @param {Object} purposeList - 来店目的情報リスト
 */
SC9L00228.setPurposeData = function (purposeList) {
    var firstClass = null;
    var firstIndex = null;
    for (var i = 0; i < purposeList.length; i++) {
        var purposeClass = SC9L00228.getPurposeClass(purposeList[i].CdMokuteki);
        if (purposeClass) {
            SC9L00228.showPurposePanel(purposeClass);
            SC9L00228.setPurposeDataTo(purposeClass, purposeList[i]);
            SC9L00228.getPurposeButton(purposeClass).addClass(SC9L00228.ACTIVE_CLASS);
            SC9L00228.getPurposeButton(purposeClass).addClass(SC9L00228.SYOKI_CLASS);
            SC9L00228.getPurposeButton(purposeClass).val(purposeList[i].CdYoyaku);
            if (purposeClass == SC9L00228.CARWASH_CLASS) {
                SC9L00228.getPurposeButton(SC9L00228.SERVICE_CLASS).attr("disabled", "disabled");
            } else if (purposeClass == SC9L00228.SERVICE_CLASS) {
                SC9L00228.getPurposeButton(SC9L00228.CARWASH_CLASS).attr("disabled", "disabled");
            }
            var index = SC9L00228.getPurposeIndex(purposeClass);
            SC9L00228.mokutekiSortList.push(index);
            if (firstIndex == null || firstIndex > index) {
                firstClass = purposeClass;
                firstIndex = index;
            }
            SC9L00228.showTab(purposeClass);
        }
    }
    if (firstClass) {
        SC9L00228.showPurposePanel(firstClass);
        $("." + firstClass + "Tab").addClass("active");
        SC9L00228.setTab(firstClass, "1");
    }
};

/**
 * 指定された来店目的に情報を設定します。
 * @param {string} purposeClass - 来店目的クラス
 * @param {Object} purposeData - 来店目的情報
 */
SC9L00228.setPurposeDataTo = function (purposeClass, purposeData) {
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

        case SC9L00228.MIRAIECAFE_CLASS:
            SC9L00228.setPurposeDataMiraieCafe(purposeData);
            break;

        case SC9L00228.MIRAIEEVENT_CLASS:
            SC9L00228.setPurposeDataMiraieEvent(purposeData);
            break;

        case SC9L00228.KEEPER_CLASS:
            SC9L00228.setPurposeDataKeeper(purposeData);
            break;
    }
    if (parseInt(purposeData.CdMokuteki) >= 100) {
        $('#' + 'customPurpose' + purposeData.CdMokuteki + '-memo').val(purposeData.MjMem);
    }
};

/**
 * 来店目的情報を取得します。
 * @return {Object} 来店目的情報リスト
 */
SC9L00228.getPurposeData = function () {
    var purposeList = new Array();
    var smbData = SC9L00228.getPurposeDataSMB();
    if (smbData) {
        purposeList.push(smbData);
    }
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        var btn = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]);
        if (btn.hasClass(SC9L00228.ACTIVE_CLASS)) {
            var purposeData = SC9L00228.getPurposeDataFrom(SC9L00228.purposeClassList[i]);
            if (purposeData) {
                var yoyakuCd = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]).val();
                purposeData.CdYoyaku = yoyakuCd ? yoyakuCd : 0;
                purposeList.push(purposeData);
            }
        }
        if (btn.hasClass(SC9L00228.SAKUJYO_CLASS)) {
            var purposeData = SC9L00228.getPurposeDataFrom(SC9L00228.purposeClassList[i]);
            if (purposeData) {
                var yoyakuCd = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]).val();
                purposeData.CdYoyaku = yoyakuCd ? yoyakuCd : 0;
                purposeData.KbDelete = "1";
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
SC9L00228.getPurposeDataFrom = function (purposeClass) {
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

        case SC9L00228.MIRAIECAFE_CLASS:
            return SC9L00228.getPurposeDataMiraieCafe();

        case SC9L00228.MIRAIEEVENT_CLASS:
            return SC9L00228.getPurposeDataMiraieEvent();

        case SC9L00228.KEEPER_CLASS:
            return SC9L00228.getPurposeDataKeeper();
    }
    if (purposeClass.startsWith('customPurpose')) {
        var data = SC9L00228.getCommonPurposeData();
        data.CdMokuteki = purposeClass.replace("customPurpose", "");
        data.MjMem = $('#' + purposeClass + '-memo').val();
        data.MjMokua = SC9L00228.getPurposeName(purposeClass.replace("customPurpose", ""));
        data.MjMokup = SC9L00228.getPurposeName(purposeClass.replace("customPurpose", ""));
        return data;
    }
    return null;
};

/**
 * 来店日時
 */
SC9L00228.raitenDateTime = new URLSearchParams(window.location.search).get("raitenDateTime") ? new Date(new URLSearchParams(window.location.search).get("raitenDateTime")) : new Date();

/**
 * 来店日時を設定します。
 * @param {Object} purposeData - 来店目的情報
 */
SC9L00228.setRaitenDateTime = function (purposeData) {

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
    if (SC9L00228.rttCd > 0
        || purposeData.CdMokuteki == SC9L00228.SMB_CD
        || (purposeData.CdMokuteki == SC9L00228.CARWASH_CD &&
            (purposeData.KbTorokmot == SC9L00228.KB_TOROKUMOT_SMB
                || (purposeData.KbTorokmot == null && purposeData.CdSmbYoyaku > 0)
            )
        )
    ) {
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
SC9L00228.getRaitenDateTime = function (purposeData) {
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
 * 来店日時が変更された時の処理
 */
SC9L00228.changeRaitenDateTime = function () {
    if (SC9L00228.rttCd == 0) {
        var visitDate = $('#visitdatetime-value').val();
        visitDate = visitDate.substr(0, 4) + visitDate.substr(5, 2) + visitDate.substr(8, 2);
        var raitenDate = SC9L00228.raitenDateTime;
        raitenDate = SC9L00228.raitenDateTime.getFullYear() + ('0' + (SC9L00228.raitenDateTime.getMonth() + 1)).substr(-2) + ('0' + SC9L00228.raitenDateTime.getDate()).substr(-2);
        if (OC9L00229 && typeof (OC9L00229.updateBirthdayMark) == 'function') {
            OC9L00229.updateBirthdayMark(visitDate);
        }
        if (visitDate != raitenDate) {
            SC9L00228.raitenDateTime = new Date($('#visitdatetime-value').val());
            SC9L00228.loadAllFacilityReservation(SC9L00228.raitenDateTime);
        }
    }
};

/**
 * 来店目的を選択
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.selectPurpose = function (purposeClass) {
    var btn = SC9L00228.getPurposeButton(purposeClass);
    if (btn.hasClass(SC9L00228.ACTIVE_CLASS)) {
        // 対象の解除
        if (SC9L00228.isInputedPurposeData(purposeClass)) {
            SC9L00228.confirmDialog('削除確認', '入力されているデータを削除しますか？',
                function () {
                    btn.removeClass(SC9L00228.ACTIVE_CLASS);
                    if (purposeClass == SC9L00228.CARWASH_CLASS) {
                        SC9L00228.getPurposeButton(SC9L00228.SERVICE_CLASS).removeAttr("disabled");
                    } else if (purposeClass == SC9L00228.SERVICE_CLASS) {
                        SC9L00228.getPurposeButton(SC9L00228.CARWASH_CLASS).removeAttr("disabled");
                    }
                    if (btn.hasClass(SC9L00228.SYOKI_CLASS)) {
                        btn.addClass(SC9L00228.SAKUJYO_CLASS);
                    }
                    var index = SC9L00228.getPurposeIndex(purposeClass);
                    SC9L00228.DelMokutekiSortList(index);
                    if (SC9L00228.getPurposePanel(purposeClass).is(":hidden")) {
                        var displayIndex = SC9L00228.getPurposeIndex(SC9L00228.GetDisplayPurposeClass());
                    } else {
                        var changetPurposeClass = SC9L00228.GetChangePurposeClass(index);
                        SC9L00228.showPurposePanel(changetPurposeClass);
                        $(".detailsbox-info ul.tab li").removeClass("active");
                        $("." + changetPurposeClass + "Tab").addClass("active");
                    }
                    SC9L00228.setTab(purposeClass, "2");
                    SC9L00228.checkMatiGaisyutu();
                    SC9L00228.initializeMatiGaisyutuAndKyukeiGaisyutu();
                }, function () { });
            return;
        }
        btn.removeClass(SC9L00228.ACTIVE_CLASS);
        if (btn.hasClass(SC9L00228.SYOKI_CLASS)) {
            btn.addClass(SC9L00228.SAKUJYO_CLASS);
        }
        var index = SC9L00228.getPurposeIndex(purposeClass);
        SC9L00228.DelMokutekiSortList(index);
        if (SC9L00228.getPurposePanel(purposeClass).is(":hidden")) {
            var displayIndex = SC9L00228.getPurposeIndex(SC9L00228.GetDisplayPurposeClass());
        } else {
            var changetPurposeClass = SC9L00228.GetChangePurposeClass(index);
            SC9L00228.showPurposePanel(changetPurposeClass);
            $(".detailsbox-info ul.tab li").removeClass("active");
            $("." + changetPurposeClass + "Tab").addClass("active");
        }
        SC9L00228.setTab(purposeClass, "2");
        SC9L00228.checkMatiGaisyutu();
    } else {
        // 対象の選択
        //if (SC9L00228.isInputedPurposeDataAnother(purposeClass)) {
        //  SC9L00228.confirmDialog('削除確認', '入力されているデータを削除しますか？',
        //    function() {
        //      SC9L00228.clearPurposeCheckAnother(purposeClass);
        //      btn.addClass(SC9L00228.ACTIVE_CLASS);
        //      SC9L00228.showPurposePanel(purposeClass);
        //      SC9L00228.clearPurposeData(purposeClass);
        //    });
        //  return;
        //}
        //SC9L00228.clearPurposeCheckAnother(purposeClass);
        btn.addClass(SC9L00228.ACTIVE_CLASS);
        btn.removeClass(SC9L00228.SAKUJYO_CLASS);
        var purposeLength = btn.parents("table").find(".active").length;
        var index = SC9L00228.getPurposeIndex(purposeClass);
        if (purposeLength > 1) {
        }
        SC9L00228.mokutekiSortList.push(index);
        SC9L00228.setTab(purposeClass, "1");

        SC9L00228.showPurposePanel(purposeClass);
        SC9L00228.clearPurposeData(purposeClass);
        $(".detailsbox-info ul.tab li").removeClass("active");
        $("." + purposeClass + "Tab").addClass("active");
        if (purposeClass == SC9L00228.CARWASH_CLASS || purposeClass == SC9L00228.SERVICE_CLASS || purposeClass == SC9L00228.MIRAIECAFE_CLASS) {
            if (SC9L00228.matiGaisyutu != '') {
                SC9L00228.getCarWashReservation();
            }
        }
    }
};

SC9L00228.showTab = function (purposeClass) {
    var tab = $('.' + purposeClass + "Tab");
    SC9L00228.setTabCss();
    tab.show();
}
SC9L00228.hideTab = function (purposeClass) {
    var tab = $('.' + purposeClass + "Tab");
    SC9L00228.setTabCss();
    tab.hide();
}

/**
 * Tabボタンの設定
 */
SC9L00228.setTab = function (purposeClass, type) {
    var btn = SC9L00228.getPurposeButton(purposeClass);
    if (type == "1") {
        SC9L00228.showTab(purposeClass);
    } else if (type == "2") {
        SC9L00228.hideTab(purposeClass);
    }
    var purposeLength = btn.parents("table").find(".active").length;
    if (purposeLength > 4) {
        var w = 905;
        w = (w - (purposeLength - 1) * 11) / purposeLength;
        $(".detailsbox-info ul.tab li").css("width", w + "px");
    } else {
        $(".detailsbox-info ul.tab li").css("width", "218px");
    }
}

/**
 * TabボタンのCSS設定
 */
SC9L00228.setTabCss = function () {
    var firstIndex = 0;
    var lastIndex = 0;
    if (SC9L00228.mokutekiSortList.length > 0) {
        firstIndex = SC9L00228.mokutekiSortList[0];
        lastIndex = SC9L00228.mokutekiSortList[0];
        for (var i = 0; i < SC9L00228.mokutekiSortList.length; i++) {
            if (firstIndex > SC9L00228.mokutekiSortList[i]) {
                firstIndex = SC9L00228.mokutekiSortList[i];
            }
            if (lastIndex < SC9L00228.mokutekiSortList[i]) {
                lastIndex = SC9L00228.mokutekiSortList[i];
            }
        }
        $(".detailsbox-info .tab li.first").removeClass("first");
        var firstClass = SC9L00228.purposeClassList[firstIndex];
        $('.' + firstClass + "Tab").addClass("first");

        $(".detailsbox-info .tab li.last").removeClass("last");
        if (SC9L00228.mokutekiSortList.length > 3) {
            var lastClass = SC9L00228.purposeClassList[lastIndex];
            $('.' + lastClass + "Tab").addClass("last");
        }
    }
}

/**
 * 来店目的順番リストにindexを取得
 */
SC9L00228.getPurposeIndex = function (purposeClass) {
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        if (SC9L00228.purposeClassList[i] == purposeClass) {
            return i;
        }
    }
}

/**
 * 来店目的順番リスト削除
 */
SC9L00228.DelMokutekiSortList = function (sort) {
    for (var i = 0; i < SC9L00228.mokutekiSortList.length; i++) {
        if (SC9L00228.mokutekiSortList[i] == sort) {
            SC9L00228.mokutekiSortList.splice(i, 1);
            break;
        }
    }
}

/**
 * 表示中の来店目的を削除の場合、表示の来店目的
 */
SC9L00228.GetChangePurposeClass = function (index) {
    var prevIndex = index;
    var nextIndex = index;
    for (var i = 0; i < SC9L00228.mokutekiSortList.length; i++) {
        if (index > SC9L00228.mokutekiSortList[i]) {
            if (prevIndex < SC9L00228.mokutekiSortList[i] || prevIndex == index) {
                prevIndex = SC9L00228.mokutekiSortList[i];
            }
        } else if (index < SC9L00228.mokutekiSortList[i]) {
            if (nextIndex > SC9L00228.mokutekiSortList[i] || nextIndex == index) {
                nextIndex = SC9L00228.mokutekiSortList[i];
            }
        }
    }
    if (prevIndex == index && nextIndex == index) {
        return "";
    } else if (prevIndex < nextIndex && prevIndex != index) {
        return SC9L00228.purposeClassList[prevIndex];
    } else {
        return SC9L00228.purposeClassList[nextIndex];
    }
}

/**
 * 表示中の来店目的
 */
SC9L00228.GetDisplayPurposeClass = function () {
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        var panel = SC9L00228.getPurposePanel(SC9L00228.purposeClassList[i]);
        if (!panel.is(":hidden")) {
            return SC9L00228.purposeClassList[i];
        }
    }
}

// Tab押下
SC9L00228.purposeClick = function (obj) {
    if (!$(obj).hasClass("active")) {
        var className = $(obj)[0].className
        if ($(obj).hasClass("first") || $(obj).hasClass("last")) {
            className = className.replace("first", "").replace(/(^\s*)|(\s*$)/g, "");
            className = className.replace("last", "").replace(/(^\s*)|(\s*$)/g, "");
        }
        var purposeClass = className.replace("Tab", "");
        $(".detailsbox-info ul.tab li").removeClass("active");
        $(obj).addClass("active");
        SC9L00228.showPurposePanel(purposeClass);
    }
}

/**
 * 来店目的データが入力されているか判定します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeData = function (purposeClass) {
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

        case SC9L00228.MIRAIECAFE_CLASS:
            return SC9L00228.isInputedPurposeDataMiraieCafe();

        case SC9L00228.MIRAIEEVENT_CLASS:
            return SC9L00228.isInputedPurposeDataMiraieEvent();

        case SC9L00228.KEEPER_CLASS:
            return SC9L00228.isInputedPurposeDataKeeper();
    }
    if (purposeClass.startsWith('customPurpose')) {
        if ($('#' + purposeClass + '-memo').val()) {
            return true;
        }
        return false;
    }
    return false;
};

/**
 * 指定された来店目的以外でデータが入力されているか判定します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataAnother = function (purposeClass) {
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        if (SC9L00228.purposeClassList[i] != purposeClass) {
            var btn = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]);
            if (btn && btn.hasClass(SC9L00228.ACTIVE_CLASS) &&
                SC9L00228.isInputedPurposeData(SC9L00228.purposeClassList[i])) {
                return true;
            }
        }
    }
    return false;
};

/**
 * 来店目的データを消去します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clearPurposeData = function (purposeClass) {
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

        case SC9L00228.MIRAIECAFE_CLASS:
            SC9L00228.clearPurposeDataMiraieCafe();
            break;

        case SC9L00228.MIRAIEEVENT_CLASS:
            SC9L00228.clearPurposeDataMiraieEvent();
            break;

        case SC9L00228.KEEPER_CLASS:
            SC9L00228.clearPurposeDataKeeper();
            break;
    }

    if (purposeClass.startsWith('customPurpose')) {
        $('#' + purposeClass + '-memo').val('');
    }
};

/**
 * 指定された来店目的以外のデータを消去します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clearPurposeDataAnother = function (purposeClass) {
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        if (SC9L00228.purposeClassList[i] != purposeClass) {
            SC9L00228.clearPurposeData(SC9L00228.purposeClassList[i]);
            var btn = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]);
            btn.removeClass(SC9L00228.ACTIVE_CLASS);
        }
    }
};

/**
 * 指定された来店目的以外の選択を解除します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clearPurposeCheckAnother = function (purposeClass) {
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        if (SC9L00228.purposeClassList[i] != purposeClass) {
            var btn = SC9L00228.getPurposeButton(SC9L00228.purposeClassList[i]);
            btn.removeClass(SC9L00228.ACTIVE_CLASS);
        }
    }
};

/**
 * 指定された来店目的の情報パネルを表示します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.showPurposePanel = function (purposeClass) {
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        var panel = SC9L00228.getPurposePanel(SC9L00228.purposeClassList[i]);
        if (SC9L00228.purposeClassList[i] == purposeClass) {
            panel.show();
            if ($("#" + purposeClass + '-returntime-ctrl').is(':visible')) {
                SC9L00228.setReturnDateTime(purposeClass, SC9L00228.modoriDd, SC9L00228.modoriTm);
            }
        } else {
            panel.hide();
        }
    }
};

/**
 * 入力したデータが正常か判定します。
 * @return {boolean} 正常な場合は true
 * 
 * 
 */
SC9L00228.checkInputData = function () {
    var checkFlg = "0";
    for (var i = 0; i < SC9L00228.purposeClassList.length; i++) {
        var purposeClass = SC9L00228.purposeClassList[i];
        var btn = SC9L00228.getPurposeButton(purposeClass);
        if (btn && btn.hasClass(SC9L00228.ACTIVE_CLASS)) {
            if (SC9L00228.rttCd > 0 &&
                purposeClass != SC9L00228.OPPORTUNITY_CLASS &&
                purposeClass != SC9L00228.TESTDRIVE_CLASS &&
                purposeClass != SC9L00228.LUSE_CLASS &&
                purposeClass != SC9L00228.PUSE_CLASS &&
                purposeClass != SC9L00228.DELIVERYCAR_CLASS &&
                purposeClass != SC9L00228.MIRAIECAFE_CLASS &&
                purposeClass != SC9L00228.MIRAIEEVENT_CLASS &&
                purposeClass != SC9L00228.KEEPER_CLASS &&
                parseInt(purposeClass.replace("customPurpose", "")) < 100
            ) {
                if (!SC9L00228.getMatiGaisyutu(purposeClass)) {
                    SC9L00228.confirmDialog('確認', '「待ち」・「休憩 ⇒ 外出」・「外出」を選択してください。');
                    checkFlg = "2";
                    break;
                }
            }
            if (checkFlg == "0") {
                checkFlg = "1";
            }
        }
    }

    if (checkFlg == "2") {
        return false;
    } else if (checkFlg == "1") {
        return true;
    } else if (checkFlg == "0") {
        SC9L00228.confirmDialog('確認', '来店目的を選択してください。');
        return false;
    }
};

/**
 * 来店目的の共通データを取得します。
 * @return {Object} 共通データ
 */
SC9L00228.getCommonPurposeData = function () {
    var data = new Object();
    //data.CdYoyaku = SC9L00228.yoyakuId ? SC9L00228.yoyakuId : 0;
    data.CdRtt = SC9L00228.rttCd ? SC9L00228.rttCd : 0;
    data.CdKaisya = SC9L00228.kaisyaCd;
    data.CdTenpo = SC9L00228.tenpoCd;
    data.CdCstmr = SC9L00228.cstmrCd ? SC9L00228.cstmrCd : 0;
    data.CdVcl = SC9L00228.vclCd ? SC9L00228.vclCd : 0;
    data.CdMokutekiOld = SC9L00228.oldMokutekiCd;
    data.ChipNo = SC9L00228.chipNo ? SC9L00228.chipNo : 0;

    // 来店日取得
    SC9L00228.getRaitenDateTime(data);

    return data;
};

/**
 * 日時ドラムロールにデータを設定します。
 * @param {string} id - 対象のID
 * @param {string} date - 日付(yyyyMMdd)
 * @param {string} time - 時間(HHmm)
 * @param {string} requiredTime - 時刻指定必須 自由:0 必須:1 
 */
SC9L00228.setDatetimeDrumroll = function (id, date, time, requiredTime) {
    var datetime = '';
    if (date && date.length >= 8) {
        datetime = date.substr(0, 4) + '/' + date.substr(4, 2) + '/' + date.substr(6, 2);
        if (time && time.length >= 4) {
            datetime = datetime + ' ' + time.substr(0, 2) + ':' + time.substr(2, 2);
        }
    }
    if ($('#' + id).is(':visible')) {
        if (requiredTime == '1') {
            initDatetimeDrumroll(id, datetime, SC9L00228.timeInterval);
        } else {
            var readOnlyFlg = false;
            if (SC9L00228.matiGaisyutu != '2' && SC9L00228.kyukeiGaisyutu != '1') {
                readOnlyFlg = true;
            }
            initDatetimeDrumrollWithUnspecified(id, datetime, SC9L00228.timeInterval, 1, readOnlyFlg);
        }
    }
};

/**
 * 日時ドラムロールに活性を設定します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.setDatetimeDrumroll2 = function (purposeClass) {

    var datetime = $('#' + purposeClass + '-returntime-value').val();
    var readOnlyFlg = false;
    if (SC9L00228.matiGaisyutu != "2" && SC9L00228.kyukeiGaisyutu != '1') {
        readOnlyFlg = true;
    }
    var id = purposeClass + '-returntime-ctrl';
    initDatetimeDrumrollWithUnspecified(id, datetime, SC9L00228.timeInterval, 1, readOnlyFlg);
};

/**
 * 外出の戻り日時を設定します。
 * @param {string} purposeClass - 来店目的クラス
 * @param {string} date - 日付(yyyyMMdd)
 * @param {string} time - 時間(HHmm)
 */
SC9L00228.setReturnDateTime = function (purposeClass, date, time) {
    // 日付があって、時間がない場合
    var ltime = time;
    if (date && !ltime) {
        ltime = '----';
    }
    SC9L00228.setDatetimeDrumroll(purposeClass + '-returntime-ctrl', date, ltime, '0');
};

/**
 * 外出の戻り日を取得します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {string} 日付(yyyyMMdd)
 */
SC9L00228.getReturnDate = function (purposeClass) {
    return SC9L00228.modoriDd;
};

/**
 * 外出の戻り時刻を取得します。
 * @param {string} purposeClass - 来店目的クラス
 * @return {string} 時間(HHmm)
 */
SC9L00228.getReturnTime = function (purposeClass) {
    return SC9L00228.modoriTm;
};

/**
 * 待ち外出の値を設定します。
 * @param {string} purposeClass - 来店目的クラス
 * @param {string} kbMatigaisyutu - 待ち外出区分
 * @param {string} fgKyukeigaisyutu - 休憩外出フラグ
 */
SC9L00228.setMatiGaisyutu = function (purposeClass, kbMatigaisyutu, fgKyukeigaisyutu) {
    $('#' + purposeClass + '-mati').removeClass(SC9L00228.ACTIVE_CLASS);
    $('#' + purposeClass + '-kyukeigaisyutu').removeClass(SC9L00228.ACTIVE_CLASS);
    $('#' + purposeClass + '-gaisyutu').removeClass(SC9L00228.ACTIVE_CLASS);
    if (kbMatigaisyutu == '1') {
        if (fgKyukeigaisyutu == '0') {
            $('#' + purposeClass + '-mati').addClass(SC9L00228.ACTIVE_CLASS);
        } else if (fgKyukeigaisyutu == '1') {
            $('#' + purposeClass + '-kyukeigaisyutu').addClass(SC9L00228.ACTIVE_CLASS);
        }
    } else if (kbMatigaisyutu == '2') {
        $('#' + purposeClass + '-gaisyutu').addClass(SC9L00228.ACTIVE_CLASS);
    }

    // 初期の待ち外出区分が外出の場合、ボタンの操作を不可にする
    if (SC9L00228.initMatiGaisyutu == '2' || SC9L00228.initKyukeiGaisyutu == '1') {
        $('#' + purposeClass + '-mati').prop("disabled", true);
        $('#' + purposeClass + '-kyukeigaisyutu').prop("disabled", true);
        $('#' + purposeClass + '-gaisyutu').prop("disabled", true);
    }
};

/**
 * 全部待ち外出の値を設定します。
 * @param {string} kbMatigaisyutu - 待ち外出区分
 */
SC9L00228.setAllMatiGaisyutu = function (kbMatigaisyutu, fgKyukeigaisyutu) {
    $(".mati-gaisyutu-button").each(function () {
        var flg = $(this)[0].id.split("-")[1];
        if (kbMatigaisyutu == 1 && fgKyukeigaisyutu == 0) {
            if (flg == "mati") {
                $(this).addClass(SC9L00228.ACTIVE_CLASS);
            } else {
                $(this).removeClass(SC9L00228.ACTIVE_CLASS);
            }
        } else if (kbMatigaisyutu == 2) {
            if (flg == "gaisyutu") {
                $(this).addClass(SC9L00228.ACTIVE_CLASS);
            } else {
                $(this).removeClass(SC9L00228.ACTIVE_CLASS);
            }
        } else if (kbMatigaisyutu == 1 && fgKyukeigaisyutu == 1) {
            if (flg == "kyukeigaisyutu") {
                $(this).addClass(SC9L00228.ACTIVE_CLASS);
            } else {
                $(this).removeClass(SC9L00228.ACTIVE_CLASS);
            }
        }
    })
}

/**
 * 全部外出の戻り日を設定します。
 */
SC9L00228.changeReturnDateTime = function (obj) {
    var dateTime = $(obj).val();
    var date = dateTime.substr(0, 4) + dateTime.substr(5, 2) + dateTime.substr(8, 2);
    var time = dateTime.substr(11, 2) + dateTime.substr(14, 2);
    SC9L00228.modoriDd = date;
    SC9L00228.modoriTm = time;
}

/**
 * 待ち外出の値を取得します。
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.getMatiGaisyutu = function (purposeClass) {
    return SC9L00228.matiGaisyutu;
};

/**
 * 待ちを選択
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clickMati = function (purposeClass) {
    SC9L00228.matiGaisyutu = "1";
    SC9L00228.kyukeiGaisyutu = "0";
    SC9L00228.setDatetimeDrumroll2(purposeClass);
    SC9L00228.setAllMatiGaisyutu("1", "0");
    if ($("button." + SC9L00228.CARWASH_CLASS + ", button." + SC9L00228.SERVICE_CLASS).hasClass(SC9L00228.ACTIVE_CLASS)) {
        SC9L00228.getCarWashReservation();
    }
};

/**
 * 外出を選択
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clickGaisyutu = function (purposeClass) {
    SC9L00228.matiGaisyutu = "2";
    SC9L00228.kyukeiGaisyutu = "0";
    SC9L00228.setDatetimeDrumroll2(purposeClass);
    SC9L00228.setAllMatiGaisyutu("2", "0");
    if ($("button." + SC9L00228.CARWASH_CLASS + ", button." + SC9L00228.SERVICE_CLASS).hasClass(SC9L00228.ACTIVE_CLASS)) {
        SC9L00228.getCarWashReservation();
    }
};

/**
 * 休憩外出を選択
 * @param {string} purposeClass - 来店目的クラス
 */
SC9L00228.clickKyukeiGaisyutu = function (purposeClass) {
    SC9L00228.matiGaisyutu = "1";
    SC9L00228.kyukeiGaisyutu = "1";
    SC9L00228.setDatetimeDrumroll2(purposeClass);
    SC9L00228.setAllMatiGaisyutu("1", "1");
    if ($("button." + SC9L00228.CARWASH_CLASS + ", button." + SC9L00228.SERVICE_CLASS).hasClass(SC9L00228.ACTIVE_CLASS)) {
        SC9L00228.getCarWashReservation();
    }
};


/**
 * 目的を選択しないの場合、変数を削除
*/
SC9L00228.checkMatiGaisyutu = function (purposeClass) {
    //if (SC9L00228.mokutekiSortList.length == 0) {
    //    SC9L00228.matiGaisyutu = '';
    //    SC9L00228.modoriDd = '';
    //    SC9L00228.modoriTm = '';
    //}
}


// ========================================================
// SMB関連処理
// ========================================================

/**
 * SMBのデータを設定します。
 * @param {Object} data - SMBデータ
 */
SC9L00228.setPurposeDataSMB = function (data) {
    SC9L00228.purposeSmb = data;

    //var titleTag = '<div class="purpose-info-title smb-info-title">' + data.MjMokup + '</div>';

    //$('.smb-info-box').append(titleTag);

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
    if (SC9L00228.rttCd > 0) {
        SC9L00228.matiGaisyutu = data.KbMatigaisyutu;
        SC9L00228.setMatiGaisyutu(SC9L00228.SMB_CLASS, data.KbMatigaisyutu, data.FgKyukeigaisyutu);
        SC9L00228.modoriDd = data.DdModori;
        SC9L00228.modoriTm = data.TmModori;
        SC9L00228.setReturnDateTime(SC9L00228.SMB_CLASS, data.DdModori, data.TmModori);
    } else {
        if (SC9L00228.matiGaisyutu != '') {
            SC9L00228.setMatiGaisyutu(SC9L00228.SMB_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
            if (SC9L00228.matiGaisyutu == '2' || SC9L00228.kyukeiGaisyutu == '1') {
                if (SC9L00228.modoriDd != '' && SC9L00228.modoriTm != '') {
                    SC9L00228.setReturnDateTime(SC9L00228.SMB_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
                }
            }
        }
    }
};

/**
 * SMBのデータを取得します。
 * @return {Object} サービス飛び込みデータ
 */
SC9L00228.getPurposeDataSMB = function () {
    if (!SC9L00228.purposeSmb) {
        return null;
    }
    var data = SC9L00228.purposeSmb;
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.getMatiGaisyutu(SC9L00228.SMB_CLASS);
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.getReturnDate(SC9L00228.SMB_CLASS);
            data.TmModori = SC9L00228.getReturnTime(SC9L00228.SMB_CLASS);
        } else {
            data.DdModori = '';
            data.TmModori = '';
        }
    }
    return data;
};


// ========================================================
// 商談関連処理
// ========================================================

/**
 * 商談のデータを初期化。
 */
SC9L00228.initDataOpportunity = function (data) {
    var carNameInfoDivs = "";
    var carName = "";
    var initInfo = "<li><div>指定なし</div></li>";
    var carData = eval(data);
    var count = 0;
    for (var i in carData) {
        if (carData[i].carName != carName) {
            var newline = "";
            var fontsize = "";
            if ($.trim(carData[i].carName).length > 14) {
                newline = " newline";
            } else if ($.trim(carData[i].carName).length > 11) {
                var count1 = 14 - $.trim(carData[i].carName).length;
                fontsize = " style='font-size:" + (16 + Number(count1)) + "px'";
            }
            carNameInfoDivs = carNameInfoDivs + "<li><div class='" + newline + "'" + fontsize + ">" + carData[i].carName + "</div></li>";
            carName = carData[i].carName;
            count++;
        }
    }

    $('.carNameInfo ul').html(carNameInfoDivs);


    if (count > 5) {
        $('.carNameInfo').flickEndless({
            vertical: true,
            useCssTansform: false,
            increment: 2
        });
    }

    $('.carGradeInfo ul').html(initInfo);
    $('.carColorInfo ul').html(initInfo);


    $(".carName ul li").click(function () {
        SC9L00228.liClick($(this));
    });

    $(".carName ul li").click(function () {

        var carGradeInfoDivs = "";
        var carGrade = "";

        $('.carColor').html("");
        $('.carColor').html("<div class='carColorInfo'><ul></ul></div>");
        $('.carGrade').html("");
        $('.carGrade').html("<div class='carGradeInfo'><ul></ul></div>");

        $('.carColorInfo ul').html("<li class='selected'><div>指定なし</div></li>");

        carName = $(this).text();
        carGradeInfoDivs = "<li class='selected'><div>指定なし</div></li>";
        if (carName == "指定なし") {
            $('.carGradeInfo ul').html(carGradeInfoDivs);
        } else {
            var count = 1;
            for (var i in carData) {
                if (carData[i].carName == carName && carData[i].carGrade != carGrade) {
                    var fontsize = "";
                    if ($.trim(carData[i].carGrade).length > 16) {
                        var count1 = 21 - $.trim(carData[i].carGrade).length;
                        if (count1 < 0) {
                            count1 = 0;
                        }
                        fontsize = " style='font-size:" + (16 + Number(count1) * 0.7) + "px'";
                    }
                    carGradeInfoDivs = carGradeInfoDivs + "<li><div " + fontsize + ">" + carData[i].carGrade + "</div></li>";
                    carGrade = carData[i].carGrade;
                    count++;
                }
            }

            $('.carGradeInfo ul').html(carGradeInfoDivs);

            $('.carGradeInfo ul li div').each(function () {
                if (this.offsetWidth < this.scrollWidth || this.offsetHeight < this.scrollHeight) {
                    $(this).addClass("newline");
                }
            });

            if (count > 5) {
                $('.carGradeInfo').flickEndless({
                    vertical: true,
                    useCssTansform: false,
                    increment: 2
                });
            }
        }

        $("#opportunity-addBtn").prop('disabled', true);

        $(".carGrade ul li").click(function () {
            SC9L00228.liClick($(this));
        });
        $(".carColor ul li").click(function () {
            SC9L00228.liClick($(this));
            $("#opportunity-addBtn").prop('disabled', false);
        });

        $(".carGrade ul li").click(function () {

            if ($("div", this)[0].offsetWidth < $("div", this)[0].scrollWidth || $("div", this)[0].offsetHeight < $("div", this)[0].scrollHeight) {
                $("div", this).addClass("newlineSel");
            }

            var carColorInfoDivs = "";
            var carColor = "";

            $('.carColor').html("");
            $('.carColor').html("<div class='carColorInfo'><ul></ul></div>");

            carGrade = $(this).text();
            carColorInfoDivs = "<li class='selected'><div>指定なし</div></li>";
            if (carGrade == "指定なし") {
                $('.carColorInfo ul').html(carColorInfoDivs);
            } else {
                var count = 1;
                for (var i in carData) {
                    if (carData[i].carName == carName && carData[i].carGrade == carGrade && carData[i].carColor != carColor) {
                        var newline = "";
                        var fontsize = "";
                        if ($.trim(carData[i].carColor).length > 28) {
                            newline = " newline";
                        } else if ($.trim(carData[i].carColor).length > 22) {
                            var count1 = 28 - $.trim(carData[i].carColor).length;
                            fontsize = " style='font-size:" + (16 + Number(count1) * 0.5) + "px'";
                        }
                        carColorInfoDivs = carColorInfoDivs + "<li><div class='" + newline + "'" + fontsize + ">" + carData[i].carColor + "</div></li>";
                        carColor = carData[i].carColor;
                        count++;
                    }
                }

                $('.carColorInfo ul').html(carColorInfoDivs);

                if (count > 5) {
                    $('.carColorInfo').flickEndless({
                        vertical: true,
                        useCssTansform: false,
                        increment: 2
                    });
                }
            }

            $("#opportunity-addBtn").prop('disabled', false);

            $(".carColor ul li").click(function () {
                SC9L00228.liClick($(this));
                //$("#opportunity-addBtn").prop('disabled', false);
            });
        });

        $(".carGrade ul li.selected").click();

    });
};

/**
 * 商談のデータを消去します。
 */
SC9L00228.clearPurposeDataOpportunity = function () {
    $('.carNameInfo li,.carGradeInfo li,.carColorInfo li').removeClass("selected");
    $(".opportunity-panel .infoCar table").html("");
    $("#opportunity-addBtn").prop('disabled', true);
    $('.carColor').html("");
    $('.carColor').html("<div class='carColorInfo'><ul></ul></div>");
    $('.carGrade').html("");
    $('.carGrade').html("<div class='carGradeInfo'><ul></ul></div>");
    $('.carGradeInfo ul').html("<li><div>指定なし</div></li>");
    $('.carColorInfo ul').html("<li><div>指定なし</div></li>");
}

/**
 * 商談にデータを設定します。
 * @param {Object} data - 商談データ
 */
SC9L00228.setPurposeDataOpportunity = function (carData) {
    $.each(carData.SyoudanList, function () {
        var tr = "<tr><td class='DisCarName'>" + this.carName + "</td><td class='DisCarGrade'>" + this.carGrade + "</td><td class='DisCsarColor'>" + this.carColor + "</td><td class='DisDelBtn'><div class='delete' onclick='deleteTr(this)'><img alt='' src='./Image/Common/close_button2.png'></td></td></tr>";
        $(".opportunity-panel .infoCar table").append(tr);
    });
};

/**
 * 商談のデータを取得します。
 * @return {Object} 商談データ
 */
SC9L00228.getPurposeDataOpportunity = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.OPPORTUNITY_CD;
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.OPPORTUNITY_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.OPPORTUNITY_CD);
    data.SyoudanList = new Array();
    var i = 0;
    $(".opportunity-panel .infoCar table tr").each(function () {
        var syoudan = new Object();
        i++;
        syoudan.seqNo = i;
        syoudan.CarName = $(this).find(".DisCarName").text();
        syoudan.CarGrade = $(this).find(".DisCarGrade").text();
        syoudan.CarColor = $(this).find(".DisCsarColor").text();
        data.SyoudanList.push(syoudan);
    });
    // data.KbMatigaisyutu = '1'
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.matiGaisyutu;
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.modoriDd;
            data.TmModori = SC9L00228.modoriTm;
        }
    }
    return data;
};

/**
 * 商談にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataOpportunity = function () {
    // メモ入力判定
    if ($('.infoCar table tr').length > 0) {
        return true;
    }
    return false;
};

SC9L00228.liClick = function (obj) {
    var ObjText = $(obj).children("div").text();
    $(obj).parent().children("li").each(function () {
        $("div", this).removeClass("newlineSel");
        if ($("div", this).text() == ObjText) {
            $(this).addClass("selected");
        } else {
            $(this).removeClass("selected");
        }
    });
}

SC9L00228.opportunityAddBtnClick = function () {
    var tr = "<tr><td class='DisCarName'>" + $(".carNameInfo li.selected")[0].innerText + "</td><td class='DisCarGrade'>" + $(".carGradeInfo li.selected")[0].innerText + "</td><td class='DisCsarColor'>" + $(".carColorInfo li.selected")[0].innerText + "</td><td class='DisDelBtn'><div class='delete' onclick='deleteTr(this)'><img alt='' src='./Image/Common/close_button2.png'></td></td></tr>";
    $(".opportunity-panel .infoCar table").append(tr);
    //$(".opportunity-panel table td.DisCarName").text($(".carNameInfo li.selected").text());
    //$(".opportunity-panel table td.DisCarGrade").text($(".carGradeInfo li.selected").text());
    //$(".opportunity-panel table td.DisCsarColor").text($(".carColorInfo li.selected").text());
    $('.infoCar').scrollTop($('.infoCar')[0].scrollHeight);
}

function deleteTr(obj) {
    $(".opportunity-panel .infoCar table").find(obj).parents("tr").remove();
}


// ========================================================
// 試乗関連処理
// ========================================================

/**
 * 試乗車リスト
 */
SC9L00228.TestCarList = new Array();

/**
 * 編集中の試乗車予約リスト
 */
SC9L00228.TestCarReservationList = new Array();

/**
 * 編集中以外の試乗車予約リスト
 */
SC9L00228.TestCarOtherReservationList = new Array();

/**
 * 試乗の初期化を行います。
 */
SC9L00228.initDataTestdrive = function (data) {
    if (data.TestCarList) {
        SC9L00228.TestCarList = data.TestCarList;
    }
    if (data.TestCarReservationList) {
        SC9L00228.TestCarOtherReservationList = data.TestCarReservationList;
    }
};

/**
 * 試乗ボックスの初期化を行います。
 */
SC9L00228.initDataTestdriveBox = function (date) {
    initFacilityReservationBox('testdrive-facility', date, SC9L00228.TestCarList, SC9L00228.TestCarReservationList, SC9L00228.TestCarOtherReservationList, SC9L00228.loadPurposeDataTestdrive, SC9L00228.checkPurposeDataTestdrive);
};

/**
 * 試乗車リストを読み込みます。
 */
SC9L00228.loadPurposeDataTestdrive = function (date) {
    SC9L00228.loadFacilityReservation(date, SC9L00228.TESTDRIVE_CD);
};

/**
 * 試乗のデータを消去します。
 */
SC9L00228.clearPurposeDataTestdrive = function () {
    SC9L00228.TestCarReservationList = new Array();

    SC9L00228.initDataTestdriveBox(SC9L00228.raitenDateTime);
};

/**
 * 試乗にデータを設定します。
 * @param {Object} data - 試乗データ
 */
SC9L00228.setPurposeDataTestdrive = function (data) {
    if (data.FacilityReservationList) {
        SC9L00228.TestCarReservationList = data.FacilityReservationList;
    }

    SC9L00228.initDataTestdriveBox(SC9L00228.raitenDateTime);
};

/**
 * 試乗のデータを取得します。
 * @return {Object} 試乗データ
 */
SC9L00228.getPurposeDataTestdrive = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.TESTDRIVE_CD;
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.TESTDRIVE_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.TESTDRIVE_CD);
    //data.KbMatigaisyutu = '1'
    data.FacilityReservationList = SC9L00228.TestCarReservationList;
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.matiGaisyutu;
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.modoriDd;
            data.TmModori = SC9L00228.modoriTm;
        }
    }
    return data;
};

/**
 * 試乗車予約が重複しているか確認します。
 */
SC9L00228.checkPurposeDataTestdrive = function (date, index, facilityId, kaisiDd, kaisiTm, syuryoDd, syuryoTm) {
    $.ajax({
        type: 'POST',
        url: SC9L00228.controllerPath + '/CheckFacilityReservation',
        data: {
            'kaisyaCd': SC9L00228.kaisyaCd,
            'tenpoCd': SC9L00228.tenpoCd,
            'yoyakuId': SC9L00228.yoyakuId,
            'mokutekiCd': SC9L00228.TESTDRIVE_CD,
            'facilityId': facilityId,
            'kaisiDd': kaisiDd,
            'kaisiTm': kaisiTm,
            'syuryoDd': syuryoDd,
            'syuryoTm': syuryoTm,
            'rttCd': SC9L00228.rttCd,
        },
        success: function (data) {
            if (data == 'OK') {
                // リスト更新
                if (index == null) {
                    var data = new Object();
                    data.YoyakuId = 0;
                    data.FacilityId = facilityId;
                    data.DdKaisi = kaisiDd;
                    data.TmKaisi = kaisiTm;
                    data.DdSyuryo = syuryoDd;
                    data.TmSyuryo = syuryoTm;
                    SC9L00228.TestCarReservationList.push(data);
                } else {
                    SC9L00228.TestCarReservationList[index].DdKaisi = kaisiDd;
                    SC9L00228.TestCarReservationList[index].TmKaisi = kaisiTm;
                    SC9L00228.TestCarReservationList[index].DdSyuryo = syuryoDd;
                    SC9L00228.TestCarReservationList[index].TmSyuryo = syuryoTm;
                }
                // 表示更新
                SC9L00228.initDataTestdriveBox(date);
                $('#pop-facility').hide();
                $('#overlay').hide();
            } else {
                alert(data);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            // エラーが発生
            console.error(XMLHttpRequest);
            SC9L00228.confirmDialog('確認に失敗', '試乗車予約の重複確認に失敗しました。');
        }
    });
};

/**
 * 試乗にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataTestdrive = function () {
    // 試乗車予約入力判定
    if (SC9L00228.TestCarReservationList.length) {
        return true;
    }
    return false;
};

// ========================================================
// 納車関連処理
// ========================================================

/**
 * 納車ルームリスト
 */
SC9L00228.DeliveryCarRoomList = new Array();

/**
 * 編集中の納車ルーム予約リスト
 */
SC9L00228.DeliveryCarRoomReservationList = new Array();

/**
 * 編集中以外の納車ルーム予約リスト
 */
SC9L00228.DeliveryCarRoomOtherReservationList = new Array();

/**
 * 納車の初期化を行います。
 */
SC9L00228.initDataDeliverycar = function (data) {
    if (data.DeliveryCarRoomList) {
        SC9L00228.DeliveryCarRoomList = data.DeliveryCarRoomList;
    }
    if (data.DeliveryCarRoomReservationList) {
        SC9L00228.DeliveryCarRoomOtherReservationList = data.DeliveryCarRoomReservationList;
    }
};

/**
 * 納車ボックスの初期化を行います。
 */
SC9L00228.initDataDeliverycarBox = function (date) {
    initFacilityReservationBox('deliverycar-facility', date, SC9L00228.DeliveryCarRoomList, SC9L00228.DeliveryCarRoomReservationList, SC9L00228.DeliveryCarRoomOtherReservationList, SC9L00228.loadPurposeDataDeliverycar, SC9L00228.checkPurposeDataDeliverycar);
};

/**
 * 納車ルームリストを取得します。
 */
SC9L00228.loadPurposeDataDeliverycar = function (date) {
    SC9L00228.loadFacilityReservation(date, SC9L00228.DELIVERYCAR_CD);
};

/**
 * 納車のデータを消去します。
 */
SC9L00228.clearPurposeDataDeliverycar = function () {
    SC9L00228.DeliveryCarRoomReservationList = new Array();

    SC9L00228.initDataDeliverycarBox(SC9L00228.raitenDateTime);
};

/**
 * 納車にデータを設定します。
 * @param {Object} data - 納車データ
 */
SC9L00228.setPurposeDataDeliverycar = function (data) {
    if (data.FacilityReservationList) {
        SC9L00228.DeliveryCarRoomReservationList = data.FacilityReservationList;
    }

    SC9L00228.initDataDeliverycarBox(SC9L00228.raitenDateTime);
};

/**
 * 納車のデータを取得します。
 * @return {Object} 納車データ
 */
SC9L00228.getPurposeDataDeliverycar = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.DELIVERYCAR_CD;
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.DELIVERYCAR_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.DELIVERYCAR_CD);
    data.FacilityReservationList = SC9L00228.DeliveryCarRoomReservationList;
    return data;
};

/**
 * 納車予約が重複しているか確認します。
 */
SC9L00228.checkPurposeDataDeliverycar = function (date, index, facilityId, kaisiDd, kaisiTm, syuryoDd, syuryoTm) {
    $.ajax({
        type: 'POST',
        url: SC9L00228.controllerPath + '/CheckFacilityReservation',
        data: {
            'kaisyaCd': SC9L00228.kaisyaCd,
            'tenpoCd': SC9L00228.tenpoCd,
            'yoyakuId': SC9L00228.yoyakuId,
            'mokutekiCd': SC9L00228.DELIVERYCAR_CD,
            'facilityId': facilityId,
            'kaisiDd': kaisiDd,
            'kaisiTm': kaisiTm,
            'syuryoDd': syuryoDd,
            'syuryoTm': syuryoTm,
            'rttCd': SC9L00228.rttCd,
        },
        success: function (data) {
            if (data == 'OK') {
                // リスト更新
                if (index == null) {
                    var data = new Object();
                    data.YoyakuId = 0;
                    data.FacilityId = facilityId;
                    data.DdKaisi = kaisiDd;
                    data.TmKaisi = kaisiTm;
                    data.DdSyuryo = syuryoDd;
                    data.TmSyuryo = syuryoTm;
                    SC9L00228.DeliveryCarRoomReservationList.push(data);
                } else {
                    SC9L00228.DeliveryCarRoomReservationList[index].DdKaisi = kaisiDd;
                    SC9L00228.DeliveryCarRoomReservationList[index].TmKaisi = kaisiTm;
                    SC9L00228.DeliveryCarRoomReservationList[index].DdSyuryo = syuryoDd;
                    SC9L00228.DeliveryCarRoomReservationList[index].TmSyuryo = syuryoTm;
                }
                // 表示更新
                SC9L00228.initDataDeliverycarBox(date);
                $('#pop-facility').hide();
                $('#overlay').hide();
            } else {
                alert(data);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            // エラーが発生
            console.error(XMLHttpRequest);
            SC9L00228.confirmDialog('確認に失敗', '納車予約の重複確認に失敗しました。');
        }
    });
};

/**
 * 納車にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataDeliverycar = function () {
    // 納車予約入力判定
    if (SC9L00228.DeliveryCarRoomReservationList.length) {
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
SC9L00228.clearPurposeDataCarwash = function () {
    var wt = parseInt('0' + SC9L00228.washWaitTime);
    var s = '';
    if (wt > 60) {
        s = Math.floor(wt / 60) + '時間';
        wt = wt % 60;
    }
    s = s + wt + '分';
    $('#carwash-waittime').text(s);
    if (SC9L00228.rttCd > 0) {
        SC9L00228.setMatiGaisyutu(SC9L00228.CARWASH_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
        SC9L00228.setReturnDateTime(SC9L00228.CARWASH_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
    }
};

/**
 * 洗車にデータを設定します。
 * @param {Object} data - 洗車データ
 */
SC9L00228.setPurposeDataCarwash = function (data) {
    var wt = parseInt('0' + SC9L00228.washWaitTime);
    var s = '';
    if (wt > 60) {
        s = Math.floor(wt / 60) + '時間';
        wt = wt % 60;
    }
    s = s + wt + '分';
    $('#carwash-waittime').text(s);
    if (SC9L00228.rttCd > 0) {
        SC9L00228.matiGaisyutu = data.KbMatigaisyutu;
        SC9L00228.setMatiGaisyutu(SC9L00228.CARWASH_CLASS, data.KbMatigaisyutu, data.FgKyukeigaisyutu);
        SC9L00228.modoriDd = data.DdModori;
        SC9L00228.modoriTm = data.TmModori;
        SC9L00228.setReturnDateTime(SC9L00228.CARWASH_CLASS, data.DdModori, data.TmModori);
    } else {
        if (SC9L00228.matiGaisyutu != '') {
            SC9L00228.setMatiGaisyutu(SC9L00228.CARWASH_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
            if (SC9L00228.matiGaisyutu == '2' || SC9L00228.kyukeiGaisyutu == '1') {
                if (SC9L00228.modoriDd != '' && SC9L00228.modoriTm != '') {
                    SC9L00228.setReturnDateTime(SC9L00228.CARWASH_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
                }
            }
        }
    }
};

/**
 * 洗車のデータを取得します。
 * @return {Object} 洗車データ
 */
SC9L00228.getPurposeDataCarwash = function () {
    var data = SC9L00228.getCommonPurposeData();
    if (SC9L00228.rttCd > 0) {
        data.CdMokuteki = SC9L00228.CARWASH_CD;
    } else {
        data.CdMokuteki = SC9L00228.CARWASH_RAITEN_CD;
    }

    for (var i = 0; i < SC9L00228.purposeList.length; i++) {
        //来店目的リストに目的コード「SMB洗車」がある場合
        if (SC9L00228.purposeList[i].CdMokuteki == SC9L00228.CARWASH_CD) {
            if (SC9L00228.purposeList[i].KbTorokmot == SC9L00228.KB_TOROKUMOT_SMB
                || (SC9L00228.purposeList[i].KbTorokmot == null
                    && SC9L00228.purposeList[i].CdSmbYoyaku > 0
                )
            ) {
                data.CdMokuteki = SC9L00228.CARWASH_CD;
                data.KbTorokmot = SC9L00228.KB_TOROKUMOT_SMB;
            }
        }
    }

    data.MjMokua = SC9L00228.getPurposeName(data.CdMokuteki);
    data.MjMokup = SC9L00228.getPurposeName(data.CdMokuteki);
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.getMatiGaisyutu(SC9L00228.CARWASH_CLASS);
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.getReturnDate(SC9L00228.CARWASH_CLASS);
            data.TmModori = SC9L00228.getReturnTime(SC9L00228.CARWASH_CLASS);
        }
    }
    return data;
};

/**
 * 洗車にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataCarwash = function () {
    if (SC9L00228.rttCd > 0) {
        if (SC9L00228.getMatiGaisyutu(SC9L00228.CARWASH_CLASS)) {
            return true;
        }
    }
    return false;
};

/**
 * 洗車予約を取得
 */
SC9L00228.getCarWashReservation = function () {
    if (!SC9L00228.rttCd || SC9L00228.rttCd == 0) {
        return;
    }

    var action = function () {

        SC9L00228.showLoading();

        SC9L00228.tryAjax({
            type: 'POST',
            url: SC9L00228.controllerPath + '/GetCarWashReservation',
            data: {
                'kaisyaCd': SC9L00228.kaisyaCd,
                'tenpoCd': SC9L00228.tenpoCd,
                'rttCd': SC9L00228.rttCd,
            },
            success: function (msg) {
                if (msg.ResultCode == 'OK') {
                    // 正常終了
                } else if (msg.ResultCode == 'HAITA') {
                    // 排他エラー発生
                    SC9L00228.confirmDialog('洗車予約に失敗', msg.Message, SC9L00228.closeCancel, null);
                } else {
                    // エラー
                    SC9L00228.confirmDialog('洗車予約に失敗', msg);
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                SC9L00228.confirmDialog('洗車予約に失敗', Common.getDispErrorMsg(1, '洗車予約', ''));
            }
        }, SC9L00228.hideLoading);
    };

    var error = SC9L00228.hideLoading;

    SC9L00228.tryAction.call(this, action, error);
};

/**
 * 洗車予約をキャンセル
 */
SC9L00228.cancelCarWashReservation = function () {

    if (!SC9L00228.rttCd || SC9L00228.rttCd == 0) {
        SC9L00228.closeCancel();
        return;
    }

    var action = function () {

        SC9L00228.showLoading();

        SC9L00228.tryAjax({
            type: 'POST',
            url: SC9L00228.controllerPath + '/CancelCarWashReservation',
            data: {
                'kaisyaCd': SC9L00228.kaisyaCd,
                'tenpoCd': SC9L00228.tenpoCd,
                'rttCd': SC9L00228.rttCd,
            },
            success: function (msg) {
                if (msg.ResultCode == 'OK') {
                    // 正常終了
                    SC9L00228.closeCancel();
                } else if (msg.ResultCode == 'HAITA') {
                    // 排他エラー発生
                    SC9L00228.confirmDialog('洗車予約キャンセルに失敗', msg.Message, SC9L00228.closeCancel, null);
                } else {
                    // エラー
                    SC9L00228.confirmDialog('洗車予約キャンセルに失敗', msg.Message);
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                SC9L00228.confirmDialog('洗車予約キャンセルに失敗', Common.getDispErrorMsg(2, '洗車予約', ''));
            }
        }, SC9L00228.hideLoading);
    };

    var error = SC9L00228.hideLoading;

    SC9L00228.tryAction.call(this, action, error);
};

// ========================================================
// L利用関連処理
// ========================================================

/**
 * ラウンジリスト
 */
SC9L00228.LoungeList = new Array();

/**
 * 編集中のラウンジ予約リスト
 */
SC9L00228.LoungeReservationList = new Array();

/**
 * 編集中以外のラウンジ予約リスト
 */
SC9L00228.LoungeOtherReservationList = new Array();

/**
 * L利用の初期化を行います。
 */
SC9L00228.initDataLuse = function (data) {
    if (data.LoungeList) {
        SC9L00228.LoungeList = data.LoungeList;
    }
    if (data.LoungeReservationList) {
        SC9L00228.LoungeOtherReservationList = data.LoungeReservationList;
    }
};

/**
 * L利用ボックスの初期化を行います。
 */
SC9L00228.initDataLuseBox = function (date) {
    initFacilityReservationBox('luse-facility', date, SC9L00228.LoungeList, SC9L00228.LoungeReservationList, SC9L00228.LoungeOtherReservationList, SC9L00228.loadPurposeDataLuse, SC9L00228.checkPurposeDataLuse);
};

/**
 * ラウンジリストを取得します。
 */
SC9L00228.loadPurposeDataLuse = function (date) {
    SC9L00228.loadFacilityReservation(date, SC9L00228.LUSE_CD);
};

/**
 * L利用のデータを消去します。
 */
SC9L00228.clearPurposeDataLuse = function () {
    SC9L00228.LoungeReservationList = new Array();

    SC9L00228.initDataLuseBox(SC9L00228.raitenDateTime);
};

/**
 * L利用にデータを設定します。
 * @param {Object} data - L利用データ
 */
SC9L00228.setPurposeDataLuse = function (data) {
    if (data.FacilityReservationList) {
        SC9L00228.LoungeReservationList = data.FacilityReservationList;
    }

    SC9L00228.initDataLuseBox(SC9L00228.raitenDateTime);
};

/**
 * L利用のデータを取得します。
 * @return {Object} L利用データ
 */
SC9L00228.getPurposeDataLuse = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.LUSE_CD;
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.LUSE_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.LUSE_CD);
    //data.KbMatigaisyutu = '1'
    data.FacilityReservationList = SC9L00228.LoungeReservationList;
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.matiGaisyutu;
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.modoriDd;
            data.TmModori = SC9L00228.modoriTm;
        }
    }
    return data;
};

/**
 * ラウンジ予約が重複しているか確認します。
 */
SC9L00228.checkPurposeDataLuse = function (date, index, facilityId, kaisiDd, kaisiTm, syuryoDd, syuryoTm) {
    $.ajax({
        type: 'POST',
        url: SC9L00228.controllerPath + '/CheckFacilityReservation',
        data: {
            'kaisyaCd': SC9L00228.kaisyaCd,
            'tenpoCd': SC9L00228.tenpoCd,
            'yoyakuId': SC9L00228.yoyakuId,
            'mokutekiCd': SC9L00228.LUSE_CD,
            'facilityId': facilityId,
            'kaisiDd': kaisiDd,
            'kaisiTm': kaisiTm,
            'syuryoDd': syuryoDd,
            'syuryoTm': syuryoTm,
            'rttCd': SC9L00228.rttCd,
        },
        success: function (data) {
            if (data == 'OK') {
                // リスト更新
                if (index == null) {
                    var data = new Object();
                    data.YoyakuId = 0;
                    data.FacilityId = facilityId;
                    data.DdKaisi = kaisiDd;
                    data.TmKaisi = kaisiTm;
                    data.DdSyuryo = syuryoDd;
                    data.TmSyuryo = syuryoTm;
                    SC9L00228.LoungeReservationList.push(data);
                } else {
                    SC9L00228.LoungeReservationList[index].DdKaisi = kaisiDd;
                    SC9L00228.LoungeReservationList[index].TmKaisi = kaisiTm;
                    SC9L00228.LoungeReservationList[index].DdSyuryo = syuryoDd;
                    SC9L00228.LoungeReservationList[index].TmSyuryo = syuryoTm;
                }
                // 表示更新
                SC9L00228.initDataLuseBox(date);
                $('#pop-facility').hide();
                $('#overlay').hide();
            } else {
                alert(data);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            // エラーが発生
            console.error(XMLHttpRequest);
            SC9L00228.confirmDialog('確認に失敗', 'ラウンジ予約の重複確認に失敗しました。');
        }
    });
};

/**
 * L利用にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataLuse = function () {
    // ラウンジ予約入力判定
    if (SC9L00228.LoungeReservationList.length) {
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
SC9L00228.clearPurposeDataPuse = function () {
    SC9L00228.setDatetimeDrumroll('pusereturntime-ctrl', '', '', '1');
    SC9L00228.puseDataExists = false;
};

/**
 * P利用にデータを設定します。
 * @param {Object} data - P利用データ
 */
SC9L00228.setPurposeDataPuse = function (data) {
    SC9L00228.setDatetimeDrumroll('pusereturntime-ctrl', data.DdPModori, data.TmPModori, '1');
    SC9L00228.puseDataExists = true;
};

/**
 * P利用のデータを取得します。
 * @return {Object} P利用データ
 */
SC9L00228.getPurposeDataPuse = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.PUSE_CD;
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.PUSE_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.PUSE_CD);
    var datetime = $('#pusereturntime-value').val();
    data.DdPModori = datetime.substr(0, 4) + datetime.substr(5, 2) + datetime.substr(8, 2);
    data.TmPModori = datetime.substr(11, 2) + datetime.substr(14, 2);
    return data;
};

/**
 * P利用の戻り時間が変更された
 */
SC9L00228.changePuseReturnTime = function () {
    SC9L00228.puseDataExists = true;
};

/**
 * P利用にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataPuse = function () {
    if (SC9L00228.puseDataExists) {
        return true;
    }
};

// ========================================================
// その他関連処理
// ========================================================

/**
 * その他目的入力補助ボタンを初期化します。
 * @param {Object} otherMokutekiMasterList - その多目的入力補助マスタリスト
 */
SC9L00228.initOtherButtons = function (otherMokutekiMasterList) {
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
SC9L00228.addPurposeDataOther = function (value) {
    var mem = $('#' + SC9L00228.OTHER_CLASS + '-memo').val();
    if (mem) {
        mem = mem + ' ';
    }
    mem = mem + value;
    $('#' + SC9L00228.OTHER_CLASS + '-memo').focus();
    $('#' + SC9L00228.OTHER_CLASS + '-memo').val(mem);
    $('#' + SC9L00228.OTHER_CLASS + '-memo').focus();
};

/**
 * その他のデータを消去します。
 */
SC9L00228.clearPurposeDataOther = function () {
    $('#' + SC9L00228.OTHER_CLASS + '-memo').val('');
    if (SC9L00228.rttCd > 0) {
        SC9L00228.setMatiGaisyutu(SC9L00228.OTHER_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
        SC9L00228.setReturnDateTime(SC9L00228.OTHER_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
    }
};

/**
 * その他にデータを設定します。
 * @param {Object} data - その他データ
 */
SC9L00228.setPurposeDataOther = function (data) {
    $('#' + SC9L00228.OTHER_CLASS + '-memo').val(data.MjMem);
    if (SC9L00228.rttCd > 0) {
        SC9L00228.matiGaisyutu = data.KbMatigaisyutu;
        SC9L00228.setMatiGaisyutu(SC9L00228.OTHER_CLASS, data.KbMatigaisyutu, data.FgKyukeigaisyutu);
        SC9L00228.modoriDd = data.DdModori;
        SC9L00228.modoriTm = data.TmModori;
        SC9L00228.setReturnDateTime(SC9L00228.OTHER_CLASS, data.DdModori, data.TmModori);
    } else {
        SC9L00228.setMatiGaisyutu(SC9L00228.OTHER_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
        if (SC9L00228.matiGaisyutu == '2' || SC9L00228.kyukeiGaisyutu == '1') {
            if (SC9L00228.modoriDd != '' && SC9L00228.modoriTm != '') {
                SC9L00228.setReturnDateTime(SC9L00228.OTHER_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
            }
        }
    }
};

/**
 * その他のデータを取得します。
 * @return {Object} その他データ
 */
SC9L00228.getPurposeDataOther = function () {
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
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.getMatiGaisyutu(SC9L00228.OTHER_CLASS);
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.getReturnDate(SC9L00228.OTHER_CLASS);
            data.TmModori = SC9L00228.getReturnTime(SC9L00228.OTHER_CLASS);
        }
    }
    return data;
};

/**
 * その他にデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataOther = function () {
    // メモ入力判定
    if ($('#' + SC9L00228.OTHER_CLASS + '-memo').val()) {
        return true;
    }
    if (SC9L00228.rttCd > 0) {
        if (SC9L00228.getMatiGaisyutu(SC9L00228.OTHER_CLASS)) {
            return true;
        }
    }
    return false;
};

// ========================================================
// サービス飛び込み関連処理
// ========================================================

/**
 * サービス飛び込みのデータを消去します。
 */
SC9L00228.clearPurposeDataService = function () {
    $('#' + SC9L00228.SERVICE_CLASS + '-memo').val('');
    if (SC9L00228.rttCd > 0) {
        SC9L00228.setMatiGaisyutu(SC9L00228.SERVICE_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
        SC9L00228.setReturnDateTime(SC9L00228.SERVICE_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
    }
};

/**
 * サービス飛び込みにデータを設定します。
 * @param {Object} data - サービス飛び込みデータ
 */
SC9L00228.setPurposeDataService = function (data) {
    $('#' + SC9L00228.SERVICE_CLASS + '-memo').val(data.MjMem);
    if (SC9L00228.rttCd > 0) {
        SC9L00228.matiGaisyutu = data.KbMatigaisyutu;
        SC9L00228.setMatiGaisyutu(SC9L00228.SERVICE_CLASS, data.KbMatigaisyutu, data.FgKyukeigaisyutu);
        SC9L00228.modoriDd = data.DdModori;
        SC9L00228.modoriTm = data.TmModori;
        SC9L00228.setReturnDateTime(SC9L00228.SERVICE_CLASS, data.DdModori, data.TmModori);
    } else {
        if (SC9L00228.matiGaisyutu != '') {
            SC9L00228.setMatiGaisyutu(SC9L00228.SERVICE_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
            if (SC9L00228.matiGaisyutu == '2' || SC9L00228.kyukeiGaisyutu == '1') {
                if (SC9L00228.modoriDd != '' && SC9L00228.modoriTm != '') {
                    SC9L00228.setReturnDateTime(SC9L00228.SERVICE_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
                }
            }
        }
    }
};

/**
 * サービス飛び込みのデータを取得します。
 * @return {Object} サービス飛び込みデータ
 */
SC9L00228.getPurposeDataService = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.SERVICE_CD;
    data.MjMem = $('#' + SC9L00228.SERVICE_CLASS + '-memo').val();
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.SERVICE_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.SERVICE_CD);
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.getMatiGaisyutu(SC9L00228.SERVICE_CLASS);
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.getReturnDate(SC9L00228.SERVICE_CLASS);
            data.TmModori = SC9L00228.getReturnTime(SC9L00228.SERVICE_CLASS);
        }
    }
    return data;
};

/**
 * サービス飛び込みにデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataService = function () {
    // メモ入力判定
    if ($('#' + SC9L00228.SERVICE_CLASS + '-memo').val()) {
        return true;
    }
    if (SC9L00228.rttCd > 0) {
        if (SC9L00228.getMatiGaisyutu(SC9L00228.SERVICE_CLASS)) {
            return true;
        }
    }
    return false;
};

// ========================================================
// Miraieｶﾌｪ関連処理
// ========================================================

/**
 * Miraieｶﾌｪのデータを消去します。
 */
SC9L00228.clearPurposeDataMiraieCafe = function () {
};

/**
 * Miraieｶﾌｪにデータを設定します。
 * @param {Object} data - Miraieｶﾌｪデータ
 */
SC9L00228.setPurposeDataMiraieCafe = function (data) {
};

/**
 * Miraieｶﾌｪのデータを取得します。
 * @return {Object} Miraieｶﾌｪデータ
 */
SC9L00228.getPurposeDataMiraieCafe = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.MIRAIECAFE_CD;
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.MIRAIECAFE_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.MIRAIECAFE_CD);
    return data;
};

/**
 * Miraieｶﾌｪにデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataMiraieCafe = function () {
    return false;
};

// ========================================================
// Miraieイベント関連処理
// ========================================================

/**
 * Miraieイベントのデータを消去します。
 */
SC9L00228.clearPurposeDataMiraieEvent = function () {
};

/**
 * Miraieイベントにデータを設定します。
 * @param {Object} data - Miraieイベントデータ
 */
SC9L00228.setPurposeDataMiraieEvent = function (data) {
};

/**
 * Miraieイベントのデータを取得します。
 * @return {Object} Miraieイベントデータ
 */
SC9L00228.getPurposeDataMiraieEvent = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.MIRAIEEVENT_CD;
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.MIRAIEEVENT_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.MIRAIEEVENT_CD);
    return data;
};

/**
 * Miraieイベントにデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataMiraieEvent = function () {
    return false;
};

// ========================================================
// Keeper関連処理
// ========================================================

/**
 * Keeperのデータを消去します。
 */
SC9L00228.clearPurposeDataKeeper = function () {
    $('#' + SC9L00228.KEEPER_CLASS + '-memo').val('');
    if (SC9L00228.rttCd > 0) {
        SC9L00228.setMatiGaisyutu(SC9L00228.KEEPER_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
        SC9L00228.setReturnDateTime(SC9L00228.KEEPER_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
    }
};

/**
 * Keeperにデータを設定します。
 * @param {Object} data - Keeperデータ
 */
SC9L00228.setPurposeDataKeeper = function (data) {
    $('#' + SC9L00228.KEEPER_CLASS + '-memo').val(data.MjMem);
    if (SC9L00228.rttCd > 0) {
        SC9L00228.matiGaisyutu = data.KbMatigaisyutu;
        SC9L00228.setMatiGaisyutu(SC9L00228.KEEPER_CLASS, data.KbMatigaisyutu, data.FgKyukeigaisyutu);
        SC9L00228.modoriDd = data.DdModori;
        SC9L00228.modoriTm = data.TmModori;
        SC9L00228.setReturnDateTime(SC9L00228.KEEPER_CLASS, data.DdModori, data.TmModori);
    } else {
        if (SC9L00228.matiGaisyutu != '') {
            SC9L00228.setMatiGaisyutu(SC9L00228.KEEPER_CLASS, SC9L00228.matiGaisyutu, SC9L00228.kyukeiGaisyutu);
            if (SC9L00228.matiGaisyutu == '2' || SC9L00228.kyukeiGaisyutu == '1') {
                if (SC9L00228.modoriDd != '' && SC9L00228.modoriTm != '') {
                    SC9L00228.setReturnDateTime(SC9L00228.KEEPER_CLASS, SC9L00228.modoriDd, SC9L00228.modoriTm);
                }
            }
        }
    }
};

/**
 * Keeperのデータを取得します。
 * @return {Object} Keeperデータ
 */
SC9L00228.getPurposeDataKeeper = function () {
    var data = SC9L00228.getCommonPurposeData();
    data.CdMokuteki = SC9L00228.KEEPER_CD;
    data.MjMem = $('#' + SC9L00228.KEEPER_CLASS + '-memo').val();
    data.MjMokua = SC9L00228.getPurposeName(SC9L00228.KEEPER_CD);
    data.MjMokup = SC9L00228.getPurposeName(SC9L00228.KEEPER_CD);
    if (SC9L00228.rttCd > 0) {
        data.KbMatigaisyutu = SC9L00228.getMatiGaisyutu(SC9L00228.KEEPER_CLASS);
        data.FgKyukeigaisyutu = SC9L00228.kyukeiGaisyutu;
        if (data.KbMatigaisyutu == '2' || data.FgKyukeigaisyutu == '1') {
            data.DdModori = SC9L00228.getReturnDate(SC9L00228.KEEPER_CLASS);
            data.TmModori = SC9L00228.getReturnTime(SC9L00228.KEEPER_CLASS);
        }
    }
    return data;
};

/**
 * Keeperにデータが入力されているか判定します。
 * @return {boolean} データが入力されている場合は true
 */
SC9L00228.isInputedPurposeDataKeeper = function () {
    // メモ入力判定
    if ($('#' + SC9L00228.KEEPER_CLASS + '-memo').val()) {
        return true;
    }
    if (SC9L00228.rttCd > 0) {
        if (SC9L00228.getMatiGaisyutu(SC9L00228.KEEPER_CLASS)) {
            return true;
        }
    }
    return false;
};


/**
 * 情報テーブルを生成します。
 * @return {Element} テーブル
 */
SC9L00228.createInfoTable = function () {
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
SC9L00228.addInfoRow = function (table, title, text, titleClass, textClass) {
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
 * 施設予約ボックスを初期化します。
 */
SC9L00228.initFacilityReservationBox = function (id, facilityList) {
    var box = $('#' + id);
    box.empty();
    var startTime = 9;
    var endTime = 20;

    // 時間ヘッダ
    var header = $('<div></div>');
    header.addClass('facility-reservation-header');

    for (var i = 0; i < facilityList.length; i++) {

    }
};

/**
 * 施設予約を読み込みます。
 */
SC9L00228.loadAllFacilityReservation = function () {
    SC9L00228.loadFacilityReservation(SC9L00228.raitenDateTime, null);
};

/**
 * 施設予約を読み込みます。
 */
SC9L00228.loadFacilityReservation = function (date, mokutekiCd) {

    var action = function () {
        SC9L00228.showParentLoading();
        // 施設予約を読み込み
        SC9L00228.tryAjax({
            type: 'POST',
            url: SC9L00228.controllerPath + '/GetFacilityReservation',
            data: {
                'kaisyaCd': SC9L00228.kaisyaCd,
                'tenpoCd': SC9L00228.tenpoCd,
                'yoyakuId': SC9L00228.yoyakuId,
                'date': OC9L00231.formatDate(date),
                'mokutekiCd': mokutekiCd,
                'rttCd': SC9L00228.rttCd,
            },
            success: function (data) {
                // 施設予約の読み込みが完了
                if (mokutekiCd == null) {
                    // 全て更新
                    SC9L00228.initDataTestdrive(data);
                    SC9L00228.initDataDeliverycar(data);
                    SC9L00228.initDataLuse(data);
                    SC9L00228.initDataTestdriveBox(date);
                    SC9L00228.initDataDeliverycarBox(date);
                    SC9L00228.initDataLuseBox(date);
                } else if (mokutekiCd == SC9L00228.TESTDRIVE_CD) {
                    // 試乗車を更新
                    SC9L00228.initDataTestdrive(data);
                    SC9L00228.initDataTestdriveBox(date);
                } else if (mokutekiCd == SC9L00228.DELIVERYCAR_CD) {
                    // 納車を更新
                    SC9L00228.initDataDeliverycar(data);
                    SC9L00228.initDataDeliverycarBox(date);
                } else if (mokutekiCd == SC9L00228.LUSE_CD) {
                    // ラウンジを更新
                    SC9L00228.initDataLuse(data);
                    SC9L00228.initDataLuseBox(date);
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                SC9L00228.confirmDialog('読込に失敗', SC9L00228.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
            }
        }, SC9L00228.hideParentLoading);
    };

    var error = SC9L00228.hideParentLoading;

    SC9L00228.tryAction.call(this, action, error);
};

/**
 * 日時にパースします。
 * @param {string} DD - yyyyMMdd
 * @param {string} TM - HHmm
 * @return {object} 日時
 */
SC9L00228.parseDate = function (DD, TM) {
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
SC9L00228.formatDateTime = function (dateTime) {
    return SC9L00228.formatDate(dateTime) + ' ' + SC9L00228.formatTime(dateTime);
}

/**
 * 日付けを yy'MM/dd の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 日付け文字列
 */
SC9L00228.formatDate = function (dateTime) {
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
SC9L00228.formatTime = function (dateTime) {
    var hour = dateTime.getHours();
    var minute = dateTime.getMinutes();
    var s = ('0' + hour).substr(-2) + ':' + ('0' + minute).substr(-2);
    return s;
};

/**
 * 全表示ボタンの表示処理
 */
SC9L00228.OkonomiShowAllDisplay = function (okonomiText) {
    let len = 0;
    for (let i = 0; i < okonomiText.length; i++) {
        (okonomiText[i].match(/[ -~]/)) ? len += 1 : len += 2;
    }

    // 72バイト以上の場合は全表示ボタンを表示
    if (len > 71) {
        $("#okonomiView").css("background-size", "679px 45px");
        $("#okonomiView").css("width", "679px");
        $("#okonomiEdit").css("width", "679px");
        $('#btnOkonomiShowAll').css('display', '');
    } else {
        $("#okonomiView").css("background-size", "771px 45px");
        $("#okonomiView").css("width", "771px");
        $("#okonomiEdit").css("width", "771px");
        $('#btnOkonomiShowAll').css('display', 'none');
    }
}

$(function () {
    // 来店日時を変更
    $('#visitdatetime-value').change(function () {
        SC9L00228.changeRaitenDateTime();
    });

    // 商談を選択
    $('.' + SC9L00228.OPPORTUNITY_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.OPPORTUNITY_CLASS);
    });

    // 試乗を選択
    $('.' + SC9L00228.TESTDRIVE_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.TESTDRIVE_CLASS);
    });

    // 納車を選択
    $('.' + SC9L00228.DELIVERYCAR_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.DELIVERYCAR_CLASS);
    });

    // 洗車来店を選択
    $('.' + SC9L00228.CARWASH_CLASS).click(function () {

        for (var i = 0; i < SC9L00228.purposeList.length; i++) {
            //来店目的リストに目的コード「SMB洗車」がある場合
            if (SC9L00228.purposeList[i].CdMokuteki == SC9L00228.CARWASH_CD) {
                if (SC9L00228.purposeList[i].KbTorokmot == SC9L00228.KB_TOROKUMOT_SMB
                    || (SC9L00228.purposeList[i].KbTorokmot == null
                        && SC9L00228.purposeList[i].CdSmbYoyaku > 0
                    )
                ) {
                    SC9L00228.confirmDialog('削除できません', $("#MSG00228004").val(), function () { }, null);
                    return;
                }
            }
        }
        if (!SC9L00228.getPurposeButton(SC9L00228.SERVICE_CLASS).hasClass(SC9L00228.ACTIVE_CLASS)) {
            SC9L00228.selectPurpose(SC9L00228.CARWASH_CLASS);
            if (SC9L00228.getPurposeButton(SC9L00228.CARWASH_CLASS).hasClass(SC9L00228.ACTIVE_CLASS)) {
                SC9L00228.getPurposeButton(SC9L00228.SERVICE_CLASS).attr("disabled", "disabled");
            } else {
                SC9L00228.getPurposeButton(SC9L00228.SERVICE_CLASS).removeAttr("disabled");
            }
        }
    });

    // L利用を選択
    $('.' + SC9L00228.LUSE_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.LUSE_CLASS);
    });

    // P利用を選択
    $('.' + SC9L00228.PUSE_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.PUSE_CLASS);
    });

    // その他を選択
    $('.' + SC9L00228.OTHER_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.OTHER_CLASS);
    });

    // サービス飛び込みを選択
    $('.' + SC9L00228.SERVICE_CLASS).click(function () {
        if (!SC9L00228.getPurposeButton(SC9L00228.CARWASH_CLASS).hasClass(SC9L00228.ACTIVE_CLASS)) {
            SC9L00228.selectPurpose(SC9L00228.SERVICE_CLASS);
            if (SC9L00228.getPurposeButton(SC9L00228.SERVICE_CLASS).hasClass(SC9L00228.ACTIVE_CLASS)) {
                SC9L00228.getPurposeButton(SC9L00228.CARWASH_CLASS).attr("disabled", "disabled");
            } else {
                SC9L00228.getPurposeButton(SC9L00228.CARWASH_CLASS).removeAttr("disabled");
            }
        }
    });


    // Miraieカフェを選択
    $('.' + SC9L00228.MIRAIECAFE_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.MIRAIECAFE_CLASS);
    });

    // Miraieイベントを選択
    $('.' + SC9L00228.MIRAIEEVENT_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.MIRAIEEVENT_CLASS);
    });

    // Keeperを選択
    $('.' + SC9L00228.KEEPER_CLASS).click(function () {
        SC9L00228.selectPurpose(SC9L00228.KEEPER_CLASS);
    });

    // CustomPurposeを選択
    $(".custom-purpose-button").click(function () {
        var customPurposeClass = "customPurpose" + $(this).data("custom-purpose-button");
        SC9L00228.selectPurpose(customPurposeClass);
    });

    // SMB：待ちを選択
    $('#' + SC9L00228.SMB_CLASS + '-mati').click(function () {
        SC9L00228.clickMati(SC9L00228.SMB_CLASS);
    });

    // SMB：外出を選択
    $('#' + SC9L00228.SMB_CLASS + '-gaisyutu').click(function () {
        SC9L00228.clickGaisyutu(SC9L00228.SMB_CLASS);
    });

    // SMB：休憩外出を選択
    $('#' + SC9L00228.SMB_CLASS + '-kyukeigaisyutu').click(function () {
        SC9L00228.clickKyukeiGaisyutu(SC9L00228.SMB_CLASS);
    });

    // 洗車：待ちを選択
    $('#' + SC9L00228.CARWASH_CLASS + '-mati').click(function () {
        SC9L00228.clickMati(SC9L00228.CARWASH_CLASS);
    });

    // 洗車：外出を選択
    $('#' + SC9L00228.CARWASH_CLASS + '-gaisyutu').click(function () {
        SC9L00228.clickGaisyutu(SC9L00228.CARWASH_CLASS);
    });

    // 洗車：休憩外出を選択
    $('#' + SC9L00228.CARWASH_CLASS + '-kyukeigaisyutu').click(function () {
        SC9L00228.clickKyukeiGaisyutu(SC9L00228.CARWASH_CLASS);
    });

    // その他：待ちを選択
    $('#' + SC9L00228.OTHER_CLASS + '-mati').click(function () {
        SC9L00228.clickMati(SC9L00228.OTHER_CLASS);
    });

    // その他：外出を選択
    $('#' + SC9L00228.OTHER_CLASS + '-gaisyutu').click(function () {
        SC9L00228.clickGaisyutu(SC9L00228.OTHER_CLASS);
    });

    // その他：休憩外出を選択
    $('#' + SC9L00228.OTHER_CLASS + '-kyukeigaisyutu').click(function () {
        SC9L00228.clickKyukeiGaisyutu(SC9L00228.OTHER_CLASS);
    });

    // サービス飛び込み：待ちを選択
    $('#' + SC9L00228.SERVICE_CLASS + '-mati').click(function () {
        SC9L00228.clickMati(SC9L00228.SERVICE_CLASS);
        SC9L00228.getCarWashReservation();
    });

    // サービス飛び込み：外出を選択
    $('#' + SC9L00228.SERVICE_CLASS + '-gaisyutu').click(function () {
        SC9L00228.clickGaisyutu(SC9L00228.SERVICE_CLASS);
        SC9L00228.getCarWashReservation();
    });

    // サービス飛び込み：休憩外出を選択
    $('#' + SC9L00228.SERVICE_CLASS + '-kyukeigaisyutu').click(function () {
        SC9L00228.clickKyukeiGaisyutu(SC9L00228.SERVICE_CLASS);
        SC9L00228.getCarWashReservation();
    });

    // Keeper：待ちを選択
    $('#' + SC9L00228.KEEPER_CLASS + '-mati').click(function () {
        SC9L00228.clickMati(SC9L00228.KEEPER_CLASS);
        SC9L00228.getCarWashReservation();
    });

    // Keeper：外出を選択
    $('#' + SC9L00228.KEEPER_CLASS + '-gaisyutu').click(function () {
        SC9L00228.clickGaisyutu(SC9L00228.KEEPER_CLASS);
        SC9L00228.getCarWashReservation();
    });

    // Keeper：休憩外出を選択
    $('#' + SC9L00228.KEEPER_CLASS + '-kyukeigaisyutu').click(function () {
        SC9L00228.clickKyukeiGaisyutu(SC9L00228.KEEPER_CLASS);
        SC9L00228.getCarWashReservation();
    });

    // 商談：追加を選択
    $('#opportunity-addBtn').click(function () {
        SC9L00228.opportunityAddBtnClick();
    });

    // Tab押下
    $('.detailsbox-info ul.tab li').click(function () {
        SC9L00228.purposeClick(this);
    });

    $('.returntime-box input[type="hidden"]').change(function () {
        SC9L00228.changeReturnDateTime(this);
    });

    // 登録
    $('.SC9L00228-commit').click(function () {
        if (SC9L00228.checkInputData()) {
            var data = SC9L00228.getData();
            var result = SC9L00228.tryAjax({
                type: 'POST',
                url: SC9L00228.controllerPath + '/CheckAlive',
                data: JSON.stringify(data),
                success: function (msg) {
                    if (msg.ResultCode == "NG" || msg.ResultCode == "NEW") {
                        // エラーが発生
                        console.error(msg);
                        SC9L00228.confirmDialog('登録に失敗', msg.Message);
                    }
                    else if (msg.ResultCode == "SAME") {
                        SC9L00228.confirmDialog("同時刻に同車両の予約情報が存在します", msg.Message,
                            function () { SC9L00228.commitAll() }, function () { })
                    }
                    else {
                        SC9L00228.commitAll();
                    }
                }
            });
        }
    });

    // キャンセル
    $('.SC9L00228-cancel').click(function () {
        SC9L00228.cancelCarWashReservation();
    });

    // お好みボタン押下
    $('#btnFavorite').click(function () {
        if ($('#okonomiView').css('display') == 'none') {
            $('#okonomiView').text($('#okonomiEdit').val());
            $('#okonomiView').css('display', '');
            $('#okonomiEdit').css('display', 'none');
            SC9L00228.OkonomiShowAllDisplay($('#okonomiEdit').val());
        } else {
            $('#okonomiView').css('display', 'none');
            $('#okonomiEdit').css('display', '');
            $('#okonomiEdit').focus();
            document.getElementById("okonomiEdit").value += '';
        }
    });

    // 全表示ボタン押下
    $(document).on("click", "#btnOkonomiShowAll", function () {
        $('.okonomi-popup-overlay').show();
        $('.okonomi-popup').show();
        $('.okonomi-popup-text').text($('#okonomiEdit').val());
    });

    // お好み全表示ポップアップを閉じる
    $(document).ready(function () {
        const $closeButton = $('#okonomi-popup-close');
        const $overlay = $('.okonomi-popup-overlay');
        const $popup = $('.okonomi-popup');
        function closePopup() {
            $overlay.hide();
            $popup.hide();
        }

        $closeButton.on('click', closePopup);
        $overlay.on('click', closePopup);
    });
});

/**
 * 確認ダイアログを表示します。
 * @param {string} title - タイトル
 * @param {string} message - メッセージ
 * @param {Object} okResponse - OK時に実行される処理
 * @param {Object} cancelResponse - Cancel時に実行される処理
 */
SC9L00228.confirmDialog = function (title, message, okResponse, cancelResponse) {
    var dlg = $('<div>' + message + '</div>');
    var buttons;

    if (okResponse && cancelResponse) {
        buttons = [
            {
                text: 'キャンセル',
                class: 'confirm-cancel-button',
                click: function () {
                    $(this).dialog('close');
                    if (cancelResponse) {
                        cancelResponse();
                    }
                }
            },
            {
                text: 'O K',
                class: 'confirm-ok-button',
                click: function () {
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
                click: function () {
                    $(this).dialog('close');
                    if (okResponse) {
                        okResponse();
                    }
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
        open: function (event, ui) { $('.ui-dialog-titlebar-close').hide(); }
    });
};

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L00228.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
    if (errorThrown && errorThrown.message) {
        return errorThrown.message;
    }
    if (XMLHttpRequest.statusText) {
        return XMLHttpRequest.statusText;
    }
};


/**
 * 待ち外出区分、休憩外出フラグが含まれる来店目的クラスリスト
 */
SC9L00228.matiGaisyutuAndKyukeiGaisyutupurposeClassList = new Array(
    SC9L00228.CARWASH_CLASS,
    SC9L00228.OTHER_CLASS,
    SC9L00228.SERVICE_CLASS,
    SC9L00228.KEEPER_CLASS
);


/**
  * 待ち外出区分、休憩外出フラグが含まれる目的を一つも選択していない場合、待ち外出区分、休憩外出フラグを初期化
  */
SC9L00228.initializeMatiGaisyutuAndKyukeiGaisyutu = function (purposeClass) {

    for (var i = 0; i < SC9L00228.matiGaisyutuAndKyukeiGaisyutupurposeClassList.length; i++) {
        if (SC9L00228.matiGaisyutuAndKyukeiGaisyutupurposeClassList[i] == purposeClass) {
            continue;
        }

        var btn = SC9L00228.getPurposeButton(SC9L00228.matiGaisyutuAndKyukeiGaisyutupurposeClassList[i]);

        // 待ち外出区分、休憩外出フラグが含まれる目的を選択している
        if (btn.hasClass(SC9L00228.ACTIVE_CLASS)) {
            return;
        }
    }
    SC9L00228.matiGaisyutu = '';
    SC9L00228.kyukeiGaisyutu = '';

};