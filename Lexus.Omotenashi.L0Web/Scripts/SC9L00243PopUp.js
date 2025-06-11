/**
 * @fileoverview SC9L00243_来店詳細で利用するJavaScript
 */

SC9L00243 = function () {
}

/**
 * 来店詳細を管理するコントローラへのパスを設定します。
 */
SC9L00243.setControllerPath = function (path) {
    SC9L00243.controllerPath = path;
}

/**
 * 来店詳細を管理するコントローラへのパス
 */
SC9L00243.controllerPath = '/SC9L00243';

/**
 * 登録時のコールバック関数
 */
SC9L00243.CallBackRegist = null;

/**
 * キャンセルボタン押下時のコールバック関数
 */
SC9L00243.CallBackCancel = null;

// 
var frame = null;

/**
 * 来店詳細の表示処理
 * @param {number} rttId - 来店通知ID
 * @param {number} chipNo - チップNO
 * @param {number} kokyakuId - 顧客ID
 * @param {string} backUrl - 戻りURL（クエリ付き）
 * @param {string} modeM - 目的動作モード（1:参照、2:編集）
 * @param {string} modeD - 同伴者動作モード（1:参照、2:編集）
 * @param {string} modeG - ご用命動作モード（1:参照、2:編集）
 * @param {string} modeT - 申し送り作モード（1:参照、2:編集）
 * @param {string} modeR - 留意事項動作モード（1:参照、2:編集）
 * @param {string} modeC - 呈茶実績登録動作モード（1:参照、2:編集）
 * @param {object} callBackLoadComplete - 画面表示完了に実行するコールバック関数
 * @param {object} callBackRegist - 登録ボタン押下時のコールバック関数
 * @param {object} callBackCancel - キャンセルボタン押下時のコールバック関数
 */
SC9L00243.Show = function (rttId, chipNo, kokyakuId, backUrl, modeM, modeD, modeG, modeT, modeR, modeC, callBackLoadComplete, callBackRegist, callBackCancel) {

    // callback関数を保持
    SC9L00243.CallBackRegist = callBackRegist;
    SC9L00243.CallBackCancel = callBackCancel;

    // iFrame生成
    frame = $('<iframe id="POPUP_SC9L00243" class="popup" src="' + SC9L00243.controllerPath + '/Index?rttId=' + rttId + '&chipNo=' + chipNo + '&cstmrCd=' + kokyakuId + '&backUrl=' + backUrl + '&modeM=' + modeM + '&modeD=' + modeD + '&modeG=' + modeG + '&modeT=' + modeT + '&modeR=' + modeR + '&modeC=' + modeC + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

    // Css設定
    SC9L00243.SetCss();

    $("body").append(frame);

    frame.load(function () {
        $(this).show();
        if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
            callBackLoadComplete();
        }
    });
}

/**
 * 登録ボタン押下時の処理
 * @param {string} cstId - 顧客ID
 * @param {string} vclId - 車両ID
 */
SC9L00243.Regist = function (cstId, vclId) {
    if (SC9L00243.CallBackRegist && (typeof SC9L00243.CallBackRegist === 'function')) {
        SC9L00243.CallBackRegist(cstId, vclId);
    }
    SC9L00243.Hide();
}

/**
 * キャンセルボタン押下時の処理
 */
SC9L00243.Cancel = function () {
    if (SC9L00243.CallBackCancel && (typeof SC9L00243.CallBackCancel === 'function')) {
        SC9L00243.CallBackCancel();
    }
    SC9L00243.Hide();
}

/**
 * 来店詳細の閉じる処理
 */
SC9L00243.Hide = function () {
    frame.hide();
    frame.addClass("remove");

    // 削除する前にフォーカスをセットする
    var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
    $('body').append(dummyText);
    dummyText.focus();
    dummyText.remove();

    setTimeout(function () {
        //frame.remove();
        $("#POPUP_SC9L00243.remove").remove();
    }, 500);
}

SC9L00243.SetCss = function () {
    frame.css("position", "absolute");
    frame.css("z-index", "50");
    frame.css("width", "1920px");
    frame.css("height", "1080px");
    frame.css("top", "0px");
    frame.css("left", "0px");
    //frame.css("margin", "-450px 0 0 -650px");
    //frame.css("border-radius", "20px");
    frame.css("display", "none");
}