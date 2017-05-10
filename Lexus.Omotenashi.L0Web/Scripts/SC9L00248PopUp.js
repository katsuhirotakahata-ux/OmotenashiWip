/**
 * @fileoverview SC9L00248_メモ情報登録・編集で利用するJavaScript
 */

SC9L00248 = function () {
}

/**
 * メモ情報登録・編集を管理するコントローラへのパスを設定します。
 */
SC9L00248.setControllerPath = function (path) {
    SC9L00248.controllerPath = path;
}

/**
 * メモ情報登録・編集を管理するコントローラへのパス
 */
SC9L00248.controllerPath = '/SC9L00248';

/**
 * 登録時のコールバック関数
 */
SC9L00248.CallBackRegist = null;

/**
 * キャンセルボタン押下時のコールバック関数
 */
SC9L00248.CallBackCancel = null;

// 
var frame = null;

/**
 * メモ情報登録・編集の表示処理
 * @param {number} rttId - 来店通知ID
 * @param {number} chipNo - チップNO
 * @param {number} cdCstmr - 顧客ID
 * @param {number} cdVcl - 車両ID
 * @param {string} backUrl - 戻りURL（クエリ付き）
 * @param {object} callBackLoadComplete - 画面表示完了に実行するコールバック関数
 * @param {object} callBackRegist - 登録ボタン押下時のコールバック関数
 * @param {object} callBackCancel - キャンセルボタン押下時のコールバック関数
 */
SC9L00248.Show = function (rttId, chipNo, cdCstmr, cdVcl, backUrl, callBackLoadComplete, callBackRegist, callBackCancel) {

    // callback関数を保持
    SC9L00248.CallBackRegist = callBackRegist;
    SC9L00248.CallBackCancel = callBackCancel;

    // iFrame生成
    frame = $('<iframe id="POPUP_SC9L00248" class="popup" src="' + SC9L00248.controllerPath + '/Index?rttId=' + rttId + '&chipNo=' + chipNo + '&cdCstmr=' + cdCstmr + '&cdVcl=' + cdVcl + '&backUrl=' + backUrl + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

    // Css設定
    SC9L00248.SetCss();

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
 */
SC9L00248.Regist = function (cstId, vclId) {
    if (SC9L00248.CallBackRegist && (typeof SC9L00248.CallBackRegist === 'function')) {
        SC9L00248.CallBackRegist();
    }
    SC9L00248.Hide();
}

/**
 * キャンセルボタン押下時の処理
 */
SC9L00248.Cancel = function () {
    if (SC9L00248.CallBackCancel && (typeof SC9L00248.CallBackCancel === 'function')) {
        SC9L00248.CallBackCancel();
    }
    SC9L00248.Hide();
}

/**
 * メモ情報登録・編集の閉じる処理
 */
SC9L00248.Hide = function () {
    frame.hide();

    // 削除する前にフォーカスをセットする
    var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
    $('body').append(dummyText);
    dummyText.focus();
    dummyText.remove();

    setTimeout(function () {
        frame.remove();
    }, 500);
}

/**
 * メモ情報登録・編集のCSS設定
 */
SC9L00248.SetCss = function () {
    frame.css("position", "absolute");
    frame.css("z-index", "900");
    frame.css("width", "465px");
    frame.css("height", "811px");
    frame.css("top", "200px");
    frame.css("left", "700px");
    //frame.css("margin", "-450px 0 0 -650px");
    //frame.css("border-radius", "20px");
    frame.css("display", "none");
}