/**
 * @fileoverview SC9L20117_洗車待ち時間表示画面で利用するJavaScript
 */

SC9L20117 = function () {
}

/**
 * 洗車待ち時間表示画面コントローラへのパスを設定します。
 */
SC9L20117.setControllerPath = function (path) {
    SC9L20117.controllerPath = path;
}

/**
 * 洗車待ち時間表示画面を管理するコントローラへのパス
 */
SC9L20117.controllerPath = '/SC9L20117';

/**
 * 閉じるボタン押下時のコールバック関数
 */
SC9L20117.CallBackCancel = null;

// 
var frame = null;

/**
 * 洗車待ち時間表示画面表示処理
 */
SC9L20117.Show = function (callBackLoadComplete, callBackCancel) {

    // callback関数を保持
    SC9L20117.CallBackCancel = callBackCancel;

    // iFrame生成
    frame = $('<iframe id="POPUP_SC9L20117" class="popup" src="' + SC9L20117.controllerPath + '/Index" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

    // Css設定
    SC9L20117.SetCss();

    $("body").append(frame);

    frame.load(function () {
        $(this).show();
        if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
            callBackLoadComplete();
        }
    });
}

/**
 * 閉じるボタン押下時の処理
 */
SC9L20117.Cancel = function () {
    if (SC9L20117.CallBackCancel && (typeof SC9L20117.CallBackCancel === 'function')) {
        SC9L20117.CallBackCancel();
    }
    SC9L20117.Hide();
}

/**
 * 洗車待ち時間表示画面閉じる処理
 */
SC9L20117.Hide = function () {
    frame.hide();

    // 削除する前にフォーカスをセットする
    var dummyText = $('<input type="text" />');
    $('body').append(dummyText);
    dummyText.focus();
    dummyText.remove();

    setTimeout(function () {
        frame.remove();
    }, 500);
}

SC9L20117.SetCss=function() {
    frame.css("position", "absolute");
    frame.css("z-index", "501");
    frame.css("width", "1890px");
    frame.css("height", "720px");
    frame.css("top", "50%");
    frame.css("left", "50%");
    frame.css("margin", "-520px 0 0 -945px");
    frame.css("display", "none");
}