$.ajaxSetup({
    cache: false, // こいつを追加
});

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

        // 来店エリア更新
        ReloadChipArea("1");

        // アンドン更新
        ReloadAndonArea();

        // 顔認証更新
        ReloadFaceArea();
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
        ReloadChipArea(idx + '');
    });

    /////////////////////////////////////////////////////////////////////////
    // 顔認証エリア
    /////////////////////////////////////////////////////////////////////////
    $('#raitenKbn').change(function () {
        // 顔認証更新
        ReloadFaceArea();
    });
});

// チャイム
var audio = new Audio("../Sound/003.mp3");

/////////////////////////////////////////////////////////////////////////
// ajax更新関連
/////////////////////////////////////////////////////////////////////////
// 来店通知チップ非同期更新
function ReloadChipArea(areaType) {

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

    // ローディングアイコン
    $("#visitListLoading").show();

    // 来店通知リスト取得
    $.ajax({
        type: "POST",
        cache: false,
        url: "ReloadNotifyVisitArea",
        data: {
            areaCode: areaType,
            cameraList: ["A", "B"]
        },
        traditional: true,
        success: function (data) {
            updateTag.html(data);
            $("#visitListLoading").hide();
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
function ReloadFaceArea() {

    // ローディングアイコン
    $("#faceListLoading").show();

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
            $("#faceListLoading").hide();
        }
    });
}

/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
function ReceiveXML(aXmlDocument){
    
    var xml = null;
    try
    {
        // jQueryオブジェクトに変換
        xml = $.parseXML(aXmlDocument);
        // 来店通知リスト取得
        $.post("GetRaitenList",
                null,
                function (data) {
                    // チャイム再生
                    audio.play();
                    // 来店通知リスト更新
                    $("#NotifyVisitListArea").html(data);
                },
                "html");
    }
    catch (e)
    {
        // パースできない場合は終了
        return;
    }
}