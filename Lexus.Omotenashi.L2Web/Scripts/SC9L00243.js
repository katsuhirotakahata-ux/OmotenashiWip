/**
 * @fileoverview 来店詳細画面で利用するJavaScript
 */
SC9L00243 = function () {
}

$.ajaxSetup({
    cache: false, // こいつを追加
});

/////////////////////////////////////////////////////////////////////////
// 変数
/////////////////////////////////////////////////////////////////////////

/**
 * 来店詳細画面呼び出しパラメータ
 */
SC9L00243.rttId = 0;
SC9L00243.chipNo = 0;
SC9L00243.backUrl = '';
SC9L00243.modeM = '';
SC9L00243.modeD = '';
SC9L00243.modeG = '';
SC9L00243.modeT = '';
SC9L00243.modeR = '';

/**
 * その他退避変数
 */
// 顧客ID
SC9L00243.cstmrCd = 0;

/**
 * 来店詳細画面と他画面とのやり取りに使用するJSON
 */
SC9L00243.jsonObj = {};

/**
 * 来店詳細画面を管理するコントローラへのパス
 */
SC9L00243.controllerPath = 'SC9L00243';

/**
 * ローディングアイコン表示
 */
SC9L00243.showLoading = function () {
    $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L00243.hideLoading = function () {
    $('#divLoadingIcon').hide();
};

/////////////////////////////////////////////////////////////////////////
// 画面操作関連
/////////////////////////////////////////////////////////////////////////
/**
 * 来店者編集呼び出し
 */
SC9L00243.CallSC9L00242 = function () {

    // ロードアイコン表示
    SC9L00243.showLoading();

    // Jsonをセット
    SC9L00243.SetCustomerList(SC9L00243.jsonObj);

    // 特徴・行先登録ポップアップ表示
    // TODO:仮実装
    SC9L00242.Show("2", SC9L00243.rttId,
        function () {
            SC9L00243.hideLoading();
            $('#overlay').show();
        },
        function () {
            $('#overlay').hide();
            // 書き換え
        },
        function () {
            $('#overlay').hide();
        });
}

/**
 * 予約情報リロード
 */
SC9L00243.reloadReservation = function (cdRtt) {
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
        CdRtt: SC9L00243.rttId,
        CstmrCd: SC9L00243.cstmrCd,
        Teicya: {
            Okonomi: "おこのみ！"
        },
        Json: SC9L00243.jsonObj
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

// 来店通知に紐づく顧客リスト取得関数
SC9L00243.GetCustomerList = function () {
    return SC9L00243.jsonObj;
}

// 来店通知に紐づく顧客リスト設定関数
SC9L00243.SetCustomerList = function (obj) {
    SC9L00243.jsonObj = obj;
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
        SC9L00243.CallSC9L00242();
    });

    // 呈茶登録ボタン押下
    $(document).on("click", "#btnRegistTeicya", function () {
        SC9L00243.showLoading();
        alert(jsonObj);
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
        window.parent.SC9L00243.Cancel();
    });

    // 登録ボタン押下
    $(document).on("click", "#btnRegist", function () {
        SC9L00243.commit();
        window.parent.SC9L00243.Regist();
    });
});
