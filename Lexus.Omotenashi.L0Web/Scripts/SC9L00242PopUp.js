/**
 * @fileoverview SC9L00242_特徴、行先登録で利用するJavaScript
 */

SC9L00242 = function () {
}

/**
 * 特徴、行先登録を管理するコントローラへのパスを設定します。
 */
SC9L00242.setControllerPath = function (path) {
    SC9L00242.controllerPath = path;
}

/**
 * 特徴、行先登録を管理するコントローラへのパス
 */
SC9L00242.controllerPath = '/SC9L00242';

/**
 * 顧客選択時のコールバック関数
 */
SC9L00242.CallBackSelectCustomer = null;

/**
 * 閉じるボタン押下時のコールバック関数
 */
SC9L00242.CallBackCancel = null;

// 
var frame = null;

/**
 * 特徴、行先登録の表示処理
 * @param {string} displayMode - 画面表示モード
 * @param {object} callBackLoadComplete - 画面表示完了に実行するコールバック関数
 * @param {object} callBackSelectCustomer - 顧客選択時のコールバック関数
 * @param {object} callBackCancel - 閉じるボタン押下時のコールバック関数
 */
//SC9L00242.Show = function (displayMode, cdRtt, callBackLoadComplete, callBackSelectCustomer, callBackCancel) {
SC9L00242.Show = function (displayMode, RaitenTutiId, callBackLoadComplete, callBackSelectCustomer, callBackCancel) {

    // callback関数を保持
    SC9L00242.CallBackSelectCustomer = callBackSelectCustomer;
    SC9L00242.CallBackCancel = callBackCancel;

    // 表示除外カメラコードリストを取得する
    var camera = null;

    if (displayMode == "1")
    {
        camera = $.cookie("EXCLUDED_GATE_CAMERA_LIST");
    }

    // iFrame生成
    frame = $('<iframe id="POPUP_SC9L00242" class="popup" src="' + SC9L00242.controllerPath + '/Index?displayMode=' + displayMode + '&CameraList=' + camera + '&RaitenTutiId=' + RaitenTutiId + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');
    
    // Css設定
    SetCss();

    $("body").append(frame)

    frame.load(function () {
        $(this).show();
        if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
            //LoadFaceArea(false);
            //LoadLinkedFaceChipData(cdRtt); // showのI/Fをあわせたらコメントアウト解除
            //LoadTenpoFloorData();

            callBackLoadComplete();
        }
    });
}

/**
 * 顧客選択時の処理
 * @param {string} cstId - 顧客ID
 * @param {string} vclId - 車両ID
 */
SC9L00242.SelectCustomer = function (cstId, vclId) {
    if (SC9L00242.CallBackSelectCustomer && (typeof SC9L00242.CallBackSelectCustomer === 'function')) {
        SC9L00242.CallBackSelectCustomer(cstId, vclId);
    }
    SC9L00242.Hide();
}

/**
 * 閉じるボタン押下時の処理
 */
SC9L00242.Cancel = function () {
    if (SC9L00242.CallBackCancel && (typeof SC9L00242.CallBackCancel === 'function')) {
        SC9L00242.CallBackCancel();
    }
    SC9L00242.Hide();
}

/**
 * 特徴、行先登録の閉じる処理
 */
SC9L00242.Hide = function () {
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

function SetCss() {
    frame.css("position", "absolute");
    frame.css("z-index", "501");
    frame.css("width", "1195px");
    frame.css("height", "620px");
    frame.css("top", "272px");
    frame.css("left", "360px");
    frame.css("display", "none");
}

// 顔情報エリア非同期更新
function LoadFaceArea(isDispLoading) {

    // ローディングアイコン
    if (!isDispLoading) {
        $("#faceListLoading").show();
    }

    // 顔情報エリア情報取得        
    var postParam = {
        cameraList: GetDispFaceCameraInfo()
    };

    L2Common.executePost(
        "/SC9L00242/ReloadFaceArea",
        postParam
    ).done(function (data) {
        $("#FaceListArea").html(data);
    }).fail(function (data) {
    }).always(function (data) {
        $("#faceListLoading").hide();
    });
}


// 来店通知に紐づく顔画像情報をロード
function LoadFaceArea(cdRtt) {

    // 顔情報エリア情報取得        
    var postParam = {
        cameraList: GetDispFaceCameraInfo()
    };

    L2Common.executePost(
        "/SC9L00242/ReloadFaceArea",
        postParam
    ).done(function (data) {
        $("#PopupFaceListArea").html(data);
    }).fail(function (data) {
    }).always(function (data) {
        $("#faceListLoading").hide();
    });
}


// 紐付済みの顔画像情報をロード
function LoadLinkedFaceChipData(cdRtt) {

    L2Common.executePost(
        "/SC9L00242/ReloadLinkedFaceInfo"
    ).done(function (data) {
        //$("#FaceListArea").html(data); //HTMLファイル作成後コメントアウト解除
    }).fail(function (data) {
    }).always(function (data) {
        //$("#faceListLoading").hide(); //HTMLファイル作成後コメントアウト解除
    });
}


// 店内フロア一覧をロード
function LoadTenpoFloorData() {

    // 顔情報エリア情報取得        
    var postParam = {
    };

    L2Common.executePost(
        "/SC9L00242/ReloadTenpoFloorInfo",
        postParam
    ).done(function (data) {
        //$("#FaceListArea").html(data); //HTMLファイル作成後コメントアウト解除
    }).fail(function (data) {
    }).always(function (data) {
        //$("#faceListLoading").hide(); //HTMLファイル作成後コメントアウト解除
    });
}

// cookieに保持している表示対象の顔カメラ情報を取得する
function GetDispFaceCameraInfo() {

    var camera = $.cookie("EXCLUDED_FACE_CAMERA_LIST");

    if (camera == null || camera == "") {
        return [];
    }

    return camera.split(",");
}
