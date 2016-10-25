$.ajaxSetup({
    cache: false, // こいつを追加
});

/////////////////////////////////////////////////////////////////////////
// 定数
/////////////////////////////////////////////////////////////////////////
// cookieのキー名称(表示対象ゲートカメラ)
var KEY_GATE_CAMERA = "DISP_GATE_CAMERA";


// Push通知受信時の処理内容を保持
var tutiSetting = new Object();


$(function () {

    // 初期表示処理
    init();
    
    /////////////////////////////////////////////////////////////////////////
    // 管理ボタン操作イベント
    /////////////////////////////////////////////////////////////////////////
    
    /////////////////////////////////////////////////////////////////////////
    // 初期表示関連
    /////////////////////////////////////////////////////////////////////////
    
    // 初期表示処理
    function init() {

        // TODO:仮実装後で消す
        $.cookie(KEY_GATE_CAMERA, "A,B", { expires: 3000 });

        // 来店エリア更新
        ReloadChipArea("1", "", false);

        // アンドン更新
        ReloadAndonArea();

        // 顔認証更新
        ReloadFaceArea(false);

        // 通知ID毎の各エリアのリロード有無を設定
        tutiSetting['2100'] = "0,0,1,0,0,0";
        tutiSetting['2110'] = "0,0,1,0,0,0";
        tutiSetting['2120'] = "0,0,1,0,0,1";
        tutiSetting['2130'] = "0,0,1,0,0,1";
        tutiSetting['2140'] = "1,0,1,1,0,0";
        tutiSetting['2150'] = "0,1,1,1,1,1";
        tutiSetting['2160'] = "1,0,1,1,0,0";
        tutiSetting['2170'] = "0,0,1,0,0,1";
        tutiSetting['2180'] = "0,0,1,0,0,0";
        tutiSetting['2190'] = "0,0,1,0,0,0";
        tutiSetting['2200'] = "0,1,0,0,0,0";
        tutiSetting['2210'] = "0,0,1,1,0,0";
        tutiSetting['2220'] = "0,0,0,1,1,0";
    }

    /////////////////////////////////////////////////////////////////////////
    // 来店通知チップ表示エリア
    /////////////////////////////////////////////////////////////////////////
    // タブ選択
    $(".tabHeader").on("click", function (aEvent) {
        if ($(this).hasClass("active")) {
            return;
        }

        $(".tabHeader.active").removeClass("active").removeClass("seach");

        $(this).addClass("active");

        $(".visitScroll").hide();
        var idx = $(this).data("idx");
        $("[data-detail='" + idx + "']").show();

        // 非同期更新処理
        ReloadChipArea(idx + '', "");
    });

    // 目的ボタン押下
    $(document).on("click", ".mokutekiTub", function () {

        var parent = $(this).parents(".visPurposeArea");
        $(parent).find(".mokutekiTub").removeClass("active");
        $(this).addClass("active");
    });

    //お客様名押下
    $(document).on("click", "[class*='visCstName']", function () {
        if ($(this).hasClass("visCstName-Company")) {
            $(this).removeClass("visCstName-Company").addClass("visCstName-Person");
            $(this).find(".meigimei").hide();
            $(this).find(".siyomei").show();
        } else {
            $(this).removeClass("visCstName-Person").addClass("visCstName-Company");
            $(this).find(".meigimei").show();
            $(this).find(".siyomei").hide();
        }
    });

    // 受付完了ボタン押下
    $(document).on("click", ".finshBtn", function () {
        alert("Click finshBtn !!!");
    });

    // 詳細ボタン押下
    $(document).on("click", ".detailBtn", function () {
        alert("Click detailBtn !!!");
    });

    // 削除ボタン押下
    $(document).on("click", ".delete", function () {
        alert("Click delete !!!");
    });

    // 非通知ボタン押下
    $(document).on("click", ".stop", function () {
        alert("Click stop !!!");
    });

    // 削除解除ボタン押下
    $(document).on("click", ".deleteCancel", function () {
        alert("Click deleteCancel !!!");
    });

    /////////////////////////////////////////////////////////////////////////
    // 顔認証エリア
    /////////////////////////////////////////////////////////////////////////
    $('#raitenKbn').change(function () {
        // 顔認証更新
        ReloadFaceArea(false);
    });

    // 顔認証チップホールド 
    $(document).on("chipHold", ".faceChip", function (aEvent, options) {
        options.target.addClass('selectArea').css({ opacity: 0.3 });
        options.target.dragAndDrop({
            event: options.event,
            zIndex: 40,
            dragOpacity: 0.7,
            dropOptionList: [
                { dropElement: $('.visitChipInner') }
            ],
            dragEnd: function (aEvent, targetChip, dropChip) {
                if (dropChip == null) {
                    options.target.removeClass('selectArea').css({ opacity: 1 });
                    return;
                }
                // 顔紐づけ処理
                FaceDrag(targetChip.find("#KaoTutiId").val(), dropChip.find("#RaitenTutiId").val(), dropChip.find("#KokyakuId").val(), dropChip.find("#GCameraCode").val());

                options.target.removeClass('selectArea').css({ opacity: 1 });
            }
        });
    });
});

// チャイム
var audio = new Audio("../Sound/003.mp3");

/////////////////////////////////////////////////////////////////////////
// 画面操作関連
/////////////////////////////////////////////////////////////////////////
// 顔ドラッグ処理
function FaceDrag(kaoTutiId, raitenTutiId, kokyakuId, cameraCode) {

    $.ajax({
        type: "POST",
        cache: false,
        url: "UpdateFaceDrag",
        data: {
            KaoTutiId: kaoTutiId,
            RaitenTutiId: raitenTutiId,
            KokyakuId: kokyakuId,
            CameraCode: cameraCode
        },
        traditional: true,
        success: function (data) {
            if (data == "0") {
                // 正常終了時
                // 来店エリア更新
                ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

                // 顔エリア更新
                ReloadFaceArea(false);
            }
            else {
                // 異常終了時

            }
        }
    });
}

/////////////////////////////////////////////////////////////////////////
// エリア更新関連
/////////////////////////////////////////////////////////////////////////
// 来店通知チップ非同期更新
function ReloadChipArea(areaType, cameraCode, isPush) {

    var updateTag = null;
    switch (areaType) {
        case '1':
            updateTag = $("#VisitListArea");
            break;
        case '2':
            updateTag = $("#StoreListArea");
            break;
        case '3':
            updateTag = $("#ClosedListArea");
            break;
        case '4':
            updateTag = $("#DeleteListArea");
            break;
    }

    // ゲートカメラ情報取得
    var gkList = GetDispGateCameraInfo();

    // 来店タブを更新する場合は、表示対象のゲートカメラかどうかチェックする
    if (!IsDisplayed(gkList, cameraCode)) {
        return;
    }

    // ローディングアイコン
    if (!isPush) {
        $("#visitListLoading").show();
    }

    // 来店通知リスト取得
    $.ajax({
        type: "POST",
        cache: false,
        url: "ReloadNotifyVisitArea",
        data: {
            areaCode: areaType,
            cameraList: gkList
        },
        traditional: true,
        success: function (data) {
            updateTag.html(data);
            if (!isPush) {
                $("#visitListLoading").hide();
            }
        }
    });
}

// アンドン非同期更新
function ReloadAndonArea() {

    // アンドン情報取得
    $.ajax({
        type: "POST",
        cache: false,
        url: "ReloadAndonArea",
        data: null,
        traditional: true,
        success: function (data) {
            $("#VisitNotifyAndonArea").html(data);
        }
    });
}

// 顔情報エリア非同期更新
function ReloadFaceArea(isPush) {

    // ローディングアイコン
    if (!isPush) {
        $("#faceListLoading").show();
    }

    // 顔情報エリア情報取得
    $.ajax({
        type: "POST",
        cache: false,
        url: "ReloadFaceArea",
        data: {
            timeType: $("#raitenKbn").val()
        },
        traditional: true,
        success: function (data) {
            $("#FaceListArea").html(data);
            if (!isPush) {
                $("#faceListLoading").hide();
            }
        }
    });
}

// cookieに保持している表示対象のゲートカメラ情報を取得する
function GetDispGateCameraInfo() {

    var camera = $.cookie(KEY_GATE_CAMERA);

    if (camera == null) {
        return null;
    }

    return camera.split(",");
}

// 表示対象のゲートカメラ情報か判断
function IsDisplayed(gkList, cameraCode) {

    if (cameraCode == "" || cameraCode == null) {
        return true;
    }

    $(gkList).each(function (i, elem) {

        if (elem == cameraCode) {
            return true;
        }
    });

    return false;
}

/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
// Push受信
function ReceiveXML(aXmlDocument){
    
    var xml = null;
    try
    {
        // jQueryオブジェクトに変換
        xml = $.parseXML(aXmlDocument);

        var tutiId = "";
        var cameraCode = "";
        if ($(xml) != null && $(xml).length > 0) {
            $(xml).find("item").each(function (i, elem) {
                var key = $(elem).find("key").text();
                if (key === "TUTIID") {
                    tutiId = $(elem).find("value").text();
                }
                if (key === "CAMERACODE") {
                    cameraCode = $(elem).find("value").text();
                }
            });
        }

        // 通知IDによって処理を振り分ける
        if (tutiId != "") {
            PushReload(tutiId, cameraCode);
        }
    }
    catch (e)
    {
        // パースできない場合は終了
        return;
    }
}

// リロード処理
function PushReload(tutiId, cameraCode) {

    // リロード対象を取得する
    var setting = tutiSetting[tutiId];

    // 取得できない場合処理しない。
    if (setting == null || setting == "") {
        return;
    }

    var setList = setting.split(",");
    
    // アンドンを更新する場合
    if (setList[0] == "1") {
        ReloadAndonArea();
    }

    // 顔認識エリアを更新する場合
    if (setList[1] == "1") {
        ReloadFaceArea(true);
    }

    // 現在選択中の来店通知タブを取得
    var selectTub = $(".tabHeader.active").data("idx") + "";

    // 「来店」タブ更新
    if (setList[2] == "1" && selectTub == "1") {
        ReloadChipArea("1", cameraCode, true);
    }

    // 「店内」タブ更新
    if (setList[3] == "1" && selectTub == "2") {
        ReloadChipArea("2", cameraCode, true);
    }

    // 「退店」タブ更新
    if (setList[4] == "1" && selectTub == "3") {
        ReloadChipArea("3", cameraCode, true);
    }

    // 「来店」タブ更新
    if (setList[5] == "1" && selectTub == "4") {
        ReloadChipArea("4", cameraCode, true);
    }
}