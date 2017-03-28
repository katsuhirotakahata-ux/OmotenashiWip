/**
 * @fileoverview 来店詳細画面で利用するJavaScript
 */

$.ajaxSetup({
    cache: false, // こいつを追加
});

/////////////////////////////////////////////////////////////////////////
// 変数
/////////////////////////////////////////////////////////////////////////

// 操作中フラグ
var isOperation = false;

// 操作中フラグ
var isDeleteFaceChip = false;

// 選択中の顔画像リスト
var selectFaceChipList = [];

SC9L00243 = {
    CONST: {
        // Cookieのキー名称(表示対象ゲートカメラ)
        KEY_GATE_CAMERA: "EXCLUDED_GATE_CAMERA_LIST",

        // Cookieのキー名称(表示対象顔カメラ)
        KEY_FACE_CAMERA: "EXCLUDED_FACE_CAMERA_LIST",

        // ローディングアイコン種別：画面全体
        LOAD_TYPE_ALL: "1",

        // ローディングアイコン種別：来店通知エリア
        LOAD_TYPE_VISIT: "2",

        // ローディングアイコン種別：顔画像エリア
        LOAD_TYPE_FACE: "3",

        FG_RUIJIYOYAKU_Have: ""
    },
    ACTIONS: {
        // 来店通知チップ削除取消
        DELETE_CANCEL_VISITCHIP: "",

        // 来店通知チップ削除
        DELETE_VISITCHIP: "",

        // 顔写真削除
        FACECHIP_DELETE: "",

        // ゲートカメラ情報取得
        GET_GATECAMERAINFO: "",

        // 来店通知チップ非通知解除
        GET_FACECAMERAINFO: "",

        // 受付完了
        RECEPTION_COMPLETION: "",

        // アンドンエリアのリロード
        RELOAD_ANDON_AREA: "",

        // 顔認識エリアのリロード
        RELOAD_FACE_AREA: "",

        // 来店通知情報エリアのリロード
        RELOAD_NOTIFYVISIT_AREA: "",

        // 顔画像ドラッグ＆ドロップ
        FACECHIP_NON_NOTIFY_SETTING: "",

        // 洗車待ち時間
        RELOAD_CAR_WASH_WAIT_TIME: "",

        // 洗車予約をキャンセルするか判断
        IS_DELETE_CAR_WASH_RESERV: "",

        // 削除リスト取得処理
        GET_DELETE_LIST: ""
    },
    OC9L00229ControllerPath: "/OC9L00229",
    CustomerList: null
};

/**
 * 来店詳細画面を管理するコントローラへのパス
 */
SC9L00243.controllerPath = 'SC9L00243';

/**
 * ローディングアイコン表示
 */
SC9L00243.showLoading = function() {
    $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L00243.hideLoading = function() {
    $('#divLoadingIcon').hide();
};

/**
 * 予約情報リロード
 */
SC9L00243.reloadReservation = function (cdRtt){
    // ローディングアイコン
    $("#LinkedListLoading").show();

    var postParam = {
        cdRtt: cdRtt
    };

    $.ajax({
        type: "POST",
        cache: false,
        url: SC9L00243.controllerPath + '/ReloadReservation',
        data: postParam,
        success: function (data) {
            $(".detailsbox-reservation").html(data);
            $("#LinkedListLoading").hide();
        }
    });
}

/**
 * 来店者情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
SC9L00243.commit = function () {

    var dfd = jQuery.Deferred();
    var data = {
        CdRtt: 100,
        Teicya: {
            Okonomi: "おこのみ！"
        }
    };
    var result = $.ajax({
        type: 'POST',
        url: SC9L00243.controllerPath + '/Commit',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: function (msg) {
            if (msg.ResultCode == 'OK' || msg.ResultCode == 'NOUPDATE') {
                dfd.resolve();
                //他部品との連携処理
                if (fCallBackCommit && (typeof fCallBackCommit === 'function')) {
                    var obA = [];
                    for (var i = 0; i < msg.FaceChipList.length; i++) {
                        var obit = {
                            cstmrId: msg.FaceChipList[i].CstmrId,
                            kaotutiId: msg.FaceChipList[i].KaoTutiId,
                        };
                        obA.push(obit);
                    }
                    var ob = JSON.stringify(obA);
                    fCallBackCommit(ob);
                }

            } else {
                console.error(msg);
                dfd.reject('来店者情報の保存に失敗: ' + msg);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            dfd.reject('来店者情報の保存に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        }
    });
    return dfd.promise();
}

$(function () {

    // 目的編集ボタン押下
    $(document).on("click", "#btnEditPurpose", function () {
        SC9L00243.showLoading();
        SC9L00243.reloadReservation(100001);
        SC9L00243.hideLoading();
    });
    
    // 来店者編集ボタン押下
    $(document).on("click", "#btnEditComstore", function () {
        SC9L00243.showLoading();
        alert(jsonObj);
        alert("来店者編集");
        SC9L00243.hideLoading();
    });

    // 呈茶登録ボタン押下
    $(document).on("click", "#btnRegistTeicya", function () {
        SC9L00243.showLoading();
        alert("呈茶登録");
        SC9L00243.hideLoading();
    });

    // お好みボタン押下
    $(document).on("click", "#btnFavorite", function () {
        SC9L00243.showLoading();
        alert("お好み");
        SC9L00243.hideLoading();
    });

    // キャンセルボタン押下
    $(document).on("click", "#btnCancel", function () {
        SC9L00243.showLoading();
        alert("キャンセル");
        SC9L00243.hideLoading();
    });

    // 登録ボタン押下
    $(document).on("click", "#btnRegist", function () {
        SC9L00243.showLoading();
        SC9L00243.commit();
        SC9L00243.hideLoading();
    });
});
