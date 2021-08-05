/**
 * @fileoverview SC9L00225_顧客車両情報検索で利用するJavaScript
 */

SC9L00225 = function () {
}

/**
 * URL定義 ※本スクリプトの呼出元で設定すること
 */
SC9L00225.URL = {
    /* 想定値 = Url.Content(WebUtil.PathPrefix + "/SC9L09912") */
    AI21_UNAVAILABLE: null
};

/**
 * 顧客車両情報検索を管理するコントローラへのパスを設定します。
 */
SC9L00225.setControllerPath = function (path) {
    SC9L00225.controllerPath = path;
}

/**
 * 顧客車両情報検索を管理するコントローラへのパス
 */
SC9L00225.controllerPath = '/SC9L00225';

/**
 * 顧客選択時のコールバック関数
 */
SC9L00225.CallBackSelectCustomer = null;

/**
 * 閉じるボタン押下時のコールバック関数
 */
SC9L00225.CallBackCancel = null;

// 
var frame = null;

/**
 * 顧客車両情報検索の表示処理
 * @param {string} displayMode - 画面表示モード
 * @param {object} callBackLoadComplete - 画面表示完了に実行するコールバック関数
 * @param {object} callBackSelectCustomer - 顧客選択時のコールバック関数
 * @param {object} callBackCancel - 閉じるボタン押下時のコールバック関数
 */
SC9L00225.Show = function (displayMode, callBackLoadComplete, callBackSelectCustomer, callBackCancel) {

    // ai21稼働判定(稼働中の時のみPOP表示を実行)
    $.ajax({
        type: 'POST',
        url: SC9L00225.controllerPath + "/IsAi21Usable",
        data: null,
        success: function (data) {
            if (data.IsAi21Usable) {
                // callback関数を保持
                SC9L00225.CallBackSelectCustomer = callBackSelectCustomer;
                SC9L00225.CallBackCancel = callBackCancel;

                // 表示除外カメラコードリストを取得する
                var camera = null;

                if (displayMode == "1") {
                    camera = $.cookie("EXCLUDED_GATE_CAMERA_LIST");
                }

                // iFrame生成
                frame = $('<iframe id="POPUP_SC9L00225" class="popup" src="' + SC9L00225.controllerPath + '/Index?displayMode=' + displayMode + '&CameraList=' + camera + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

                // Css設定
                SC9L00225.SetCss();

                $("body").append(frame);

                frame.load(function () {
                    $(this).show();
                    if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
                        callBackLoadComplete();
                    }
                });
            } else {
                location.href = SC9L00225.URL.AI21_UNAVAILABLE + '/index';
            }
        },
        error: function (data) { }
    });
}

/**
 * 顧客選択時の処理
 * @param {string} cstId - 顧客ID
 * @param {string} vclId - 車両ID
 */
SC9L00225.SelectCustomer = function (cstId, vclId) {
    if (SC9L00225.CallBackSelectCustomer && (typeof SC9L00225.CallBackSelectCustomer === 'function')) {
        SC9L00225.CallBackSelectCustomer(cstId, vclId);
    }
    SC9L00225.Hide();
}

/**
 * 閉じるボタン押下時の処理
 */
SC9L00225.Cancel = function () {
    if (SC9L00225.CallBackCancel && (typeof SC9L00225.CallBackCancel === 'function')) {
        SC9L00225.CallBackCancel();
    }
    SC9L00225.Hide();
}

/**
 * 顧客車両情報検索の閉じる処理
 */
SC9L00225.Hide = function () {
    frame.hide();
    frame.addClass("remove");

    // 削除する前にフォーカスをセットする
    var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
    $('body').append(dummyText);
    dummyText.focus();
    dummyText.remove();

    setTimeout(function () {
        //frame.remove();
        $(".remove#POPUP_SC9L00225").remove();
    }, 500);
}

SC9L00225.SetCss = function () {
    frame.css("position", "absolute");
    frame.css("z-index", "501");
    frame.css("width", "1300px");
    frame.css("height", "1035px");
    frame.css("top", "50%");
    frame.css("left", "50%");
    frame.css("margin", "-510px 0 0 -650px");
    //frame.css("border-radius", "20px");
    frame.css("display", "none");
}