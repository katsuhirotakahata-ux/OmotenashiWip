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
 * @param {number} cdCstmr - 顧客ID
 * @param {number} cdVcl - 車両ID
 * @param {string} backUrl - 戻りURL（クエリ付き）
 * @param {object} callBackLoadComplete - 画面表示完了に実行するコールバック関数
 * @param {object} callBackRegist - 登録ボタン押下時のコールバック関数
 * @param {object} callBackCancel - キャンセルボタン押下時のコールバック関数
 */
SC9L00248.Show = function (rttId, cdCstmr, cdVcl, backUrl, callBackLoadComplete, callBackRegist, callBackCancel) {

    // callback関数を保持
    SC9L00248.CallBackRegist = callBackRegist;
    SC9L00248.CallBackCancel = callBackCancel;

    // iFrame生成
    frame = $('<iframe id="POPUP_SC9L00248" class="popup" src="' + SC9L00248.controllerPath + '/Index?rttId=' + rttId + '&cdCstmr=' + cdCstmr + '&cdVcl=' + cdVcl + '&backUrl=' + backUrl + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

    // Css設定
    SC9L00248.SetCss();

    $("body").append(frame);
    //$("body").append("<div id='hoge'></div>");
    //$("#hoge").append(frame);

    frame.load(function () {
      //$(this).show();
      if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
        callBackLoadComplete();
      }
    });

    $("#POPUP_SC9L00248").dialog({
      modal: true,
      overlay: { backgroundColor: '#000', opacity: '0.7' },
      draggable: true,
      width: 480,
      height: 811,
      open: function (event, ui) {
        $(this).css('width', '465px');
        $(this).css('height', '811px');
        $(this).css('position', '');
        $('.ui-dialog  .ui-dialog-content').css('padding', ''); // TODO:アクセスできないのか、paddingを削除できない
        $('.ui-dialog-titlebar-close').hide();
        $("#POPUP_SC9L00248").show();
      }
    });

//    $("#POPUP_SC9L00248").draggable({ scroll: false, containment: "document" });

    // $(".SC9L00248-pop").draggable({ scroll: false, containment: "document" });

    //var html = [];
    //html.push('<div id="SC9L00248-pop">');
    //html.push('        <div class="SC9L00248-title">');
    //html.push('            <div class="tit infoIconShin">メモ</div>');
    //html.push('        </div>');
    //html.push('        <div class="inner">');
    //html.push('            <div class="choice-list">');
    //html.push('                <div style="float: left;">');
    //html.push('                    <ul id="SC9L00248-pop-choice-ul">');
    //html.push('                    <li><input class="settingChkBox" type="checkbox" value="0">GM挨拶</li><li><input class="settingChkBox" type="checkbox" value="1">書類受け取り</li><li><input class="settingChkBox" type="checkbox" value="2">カレンダーお渡し</li></ul>');
    //html.push('                </div>');
    //html.push('                <div class="SC9L00248-free">フリー項目</div>');
    //html.push('                <div style="float: left;">');
    //html.push('                    <ul id="SC9L00248-pop-free-ul">');
    //html.push('                    <li><input class="settingChkBox" type="checkbox" checked="checked" value="0">来店時のメモ</li>');
    //html.push('                    <li><input class="settingChkBox" type="checkbox" checked="checked" value="1">そうでしたっけ　うふふ・・・</li>');
    //html.push('                    <li><input class="settingChkBox" type="checkbox" checked="checked" value="2">あｓｄふぁｓｆｄ</li>');
    //html.push('                    </ul>');
    //html.push('                </div>');
    //html.push('            </div>');
    //html.push('            <div class="edit">');
    //html.push('                <input class="edit-text" type="text" maxlength="20">');
    //html.push('                <div>');
    //html.push('                    <input class="next" type="button">');
    //html.push('                </div>');
    //html.push('            </div>');
    //html.push('        </div>');
    //html.push('        <div class="edit-button">');
    //html.push('            <input class="SC9L00248-cancel" type="button" value="キャンセル">');
    //html.push('            <input class="SC9L00248-commit" type="button" value="登録">');
    //html.push('        </div>');
    //html.push('</div>');
    //$('body').append(html.join(''));
    //$("#POPUP_SC9L00248").draggable({ scroll: false, containment: "document" });

    //var sample = "<div id='sample'>あいやあああああああああああああああああああああああ</div>"
    //$("body").append(sample);
    //$("#sample").draggable({ scroll: false, containment: "document" });

    //var sample2 = "<div id='sample2'>あいやあああああああああああああああああああああああ</div>"
    //$("body").append(sample2);
    //$("#sample2").css("position", "absolute");
    //$("#sample2").css("width", "465px");
    //$("#sample2").css("height", "811px");
    //$("#sample2").css("top", "0px");
    //$("#sample2").css("left", "0px");
    //$("#sample2").draggable({ scroll: false, containment: "document" });
   // frame.draggable({ iframeFix: true });
   //$("#hage").draggable({ iframeFix: true });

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
//  frame.css("position", "relative");
//  frame.css("position", "absolute");
//    frame.css("z-index", "900");
    frame.css("width", "465px");
    frame.css("height", "811px");
    frame.css("top", "0px");
    frame.css("left", "0px");
    //frame.css("margin", "-450px 0 0 -650px");
    //frame.css("border-radius", "20px");
    frame.css("display", "none");
}