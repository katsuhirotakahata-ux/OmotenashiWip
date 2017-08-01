
SC9L10108POPUP = function() {
};

/**
 * 来店グラフ画面を管理するコントローラへのパス
 */
SC9L10108POPUP.controllerPath = '/SC9L10108';

/**
 * 閉じるボタン押下時のコールバック関数
 */
SC9L10108POPUP.CallBackCancel = null;

/**
 * IFrameのオブジェクト
 */
SC9L10108POPUP.Frame = null;

/**
 * 来店グラフ画面を管理するコントローラへのパスを設定します。
 */
SC9L10108POPUP.setControllerPath = function (path) {
  SC9L10108POPUP.controllerPath = path;
}

/**
 * 来店グラフ画面の表示処理
 * @param {string} displayDate - 表示対象日
 * @param {object} callBackLoadComplete - 画面表示完了に実行するコールバック関数
 * @param {object} callBackCancel - 閉じるボタン押下時のコールバック関数
 */
SC9L10108POPUP.Show = function (displayDate, callBackLoadComplete, callBackCancel) {

  // callback関数を保持
  SC9L10108POPUP.CallBackCancel = callBackCancel;

  // 表示除外カメラコードリストを取得する
  var camera = null;

  // iFrame生成
  SC9L10108POPUP.Frame = $('<iframe id="POPUP_SC9L10108" class="popup" src="' + SC9L10108POPUP.controllerPath + '/Index?displayDate=' + displayDate + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

  // Css設定
  SC9L10108POPUP.SetCss();

  $("body").append(SC9L10108POPUP.Frame);

  SC9L10108POPUP.Frame.load(function () {
    $(this).show();
    if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
      callBackLoadComplete();
    }
  });
}

/**
 * 来店グラフ画面の閉じる処理
 */
SC9L10108POPUP.Hide = function () {
  SC9L10108POPUP.Frame.hide();
  $(SC9L10108POPUP.Frame).addClass("remove");

  // 削除する前にフォーカスをセットする
  var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  setTimeout(function () {
    // 非表示になっている場合のみ削除する
    if ($('#POPUP_SC9L10108').is(':hidden')) {
      //SC9L10108POPUP.Frame.remove();
        $("#POPUP_SC9L10108.remove").remove();
  }
  }, 200);
}

/**
 * 来店グラフ画面のCss設定処理
 */
SC9L10108POPUP.SetCss = function () {
  SC9L10108POPUP.Frame.css("position", "absolute");
  SC9L10108POPUP.Frame.css("top", "0px");
  SC9L10108POPUP.Frame.css("left", "0px");
  SC9L10108POPUP.Frame.css("width", "1920px");
  SC9L10108POPUP.Frame.css("height", "1080px");
  SC9L10108POPUP.Frame.css("z-index", "501");
  SC9L10108POPUP.Frame.css("display", "none");
}
