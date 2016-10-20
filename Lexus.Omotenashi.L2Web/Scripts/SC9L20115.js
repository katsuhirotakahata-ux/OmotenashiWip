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
        reloadChipArea("1");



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
        reloadChipArea(idx + '');
    });
});

// チャイム
var audio = new Audio("../Sound/003.mp3");

/////////////////////////////////////////////////////////////////////////
// ajax更新関連
/////////////////////////////////////////////////////////////////////////
// 来店通知チップ非同期更新
function reloadChipArea(areaType) {

    var methodName = "";
    var updateTag = null;
    switch (areaType) {
        case '1':
            methodName = "ReloadVisitArea";
            updateTag = $("#VisitListArea");
            break;
        case '2':
            methodName = "ReloadStoreArea";
            updateTag = $("#StoreListArea");
            break;
        case '3':
            methodName = "ReloadCloseArea";
            updateTag = $("#ClosedListArea");
            break;
        case '4':
            methodName = "ReloadDeleteArea";
            updateTag = $("#DeleteListArea");
            break;
    }

    // ローディングアイコン
    $("#visitListLoading").show();

    var data = {"areaType": "1", "cameraList[]":["A","B"]};

    // 来店通知リスト取得
    $.ajax({
        type: "POST",
        cache: false,
        url: methodName,
        data: {
            areaType: "1",
            cameraList: ["A", "B"]
        },
        traditional: true,
        success: function (data) {
            updateTag.html(data);
            $("#visitListLoading").hide();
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