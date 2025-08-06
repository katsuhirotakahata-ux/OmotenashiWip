/**
 * @fileoverview iPhone_PopUpで使用するJavaScript
 */

SC9L09916 = function () { }

/**
 * iPhone用ポップアップ表示
 * @param {string} popUpTitle タイトル
 * @param {string} popUpMessage メッセージ
 * @param {string} callBackOk OK時のコールバック関数
 */
SC9L09916.Show = function (popUpTitle, popUpMessage, callBackOk) {

    SC9L09916.callBackOk = callBackOk;

    // 背景
    let popUpOverlay = "";
    popUpOverlay += '<div class=popUp-overlay></div>'
    $('body').append(popUpOverlay);

    // ポップアップ
    let popUp = "";
    popUp += '<div class="popUp">';
    popUp += '<div class="popUp-header">' + popUpTitle + '</div>';
    popUp += '<div class="popUp-message">' + popUpMessage + '</div>';
    popUp += '<div class="popUp-btn-area">'
    popUp += '<button class="popUpCancelButton" onclick=SC9L09916.cancel()>キャンセル</button>'
    popUp += '<button class="popUpOkButton" onclick="SC9L09916.ok()">OK</button>'
    popUp += '</div>';
    popUp += '</div>';
    $('body').append(popUp);
}

/**
* OKボタン押下時の処理
*/
SC9L09916.ok = function () {
    if (SC9L09916.callBackOk && (typeof SC9L09916.callBackOk === 'function')) {
        SC9L09916.callBackOk();
    }
    $('.popUp-overlay').hide();
    $('.popUp').hide();
}

/**
 * キャンセル時の処理
 */
SC9L09916.cancel = function () {
    $('.popUp-overlay').hide();
    $('.popUp').hide();
}