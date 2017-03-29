$(function () {
    
    LoadFaceArea(false);

    LoadLinkedFaceChipData($("#displayMode").val());

    LoadTenpoFloorData();

    // キャンセルボタン押下
    $('.btn-box-left').on('click', function (e) {

        // ローディングアイコン表示
        ShowLoading();
        ClosePopUp(null);
        CloseLoading();

    });

    // 登録ボタン押下
    $('.btn-box-right').on('click', function (e) {
        // ローディングアイコン表示
        ShowLoading();

        CloseLoading();

    });

    // ご本人/お連れ様切り替えボタン押下
    $('.button').on('click', function (e) {
        var datailList = $("features-listbox").find("li")

        // ローディングアイコン表示
        ShowLoading();

        CloseLoading();
    });

    $('.closebtn').on('click', function (e) {
        // popUpクローズ処理
        ClosePopUp(null);
    });

    //顔認識エリアから紐付け済みエリアにdrag&drop
    $('.features-listbox').droppable({
        accept: ".UnLinkFaceChip",
        tolerance: 'intersect',
        hoverClass: 'dropTarget',
        drop: function (event, ui) {
            var draggableChip = ui.draggable;
            //紐付け動作
            //・・
            //・・・
            //・・・・
        }
    });
});


// popUpクローズ処理
function ClosePopUp(data) {
    if (data == null) {
        if (window.parent.SC9L00242 == undefined || (typeof window.parent.SC9L00242.Cancel) !== "function") {
            return;
        }
        window.parent.SC9L00242.Cancel();
    }
    else {
        if (window.parent.SC9L00242 == undefined || (typeof window.parent.SC9L00242.SelectCustomer) !== "function") {
            return;
        }
        window.parent.SC9L00242.SelectCustomer(data.CdCstmr, data.CdVcl);
    }
}

// ローディングアイコン表示
function ShowLoading() {
    $("#SC9L00242_Loading").show();

    setTimeout(function () {
        $("#SC9L00242_Loading").css("z-index", "5000");
    }, 100);
}

// ローディングアイコン非表示
function CloseLoading() {
    $("#SC9L00242_Loading").hide();

    setTimeout(function () {
        $("#SC9L00242_Loading").css("z-index", "0");
    }, 100);
}

// 顔情報エリア非同期更新
function LoadFaceArea(isDispLoading) {

    // ローディングアイコン
    if (!isDispLoading) {
        $("#faceListLoading").show();
    }

    if ($("#displayMode").val() == "1") {
        var customerList = parent.SC9L20115.GetCustomerList();
    }

    var kaoTutiIdList = [];
    if (customerList != null) {
        for (var i = 0; i < customerList.KyakuList.length; i++) {
            kaoTutiIdList.push(customerList.KyakuList[i].KaoTutiId);
        }
    }

    // 顔情報エリア情報取得        
    var postParam = {
        cameraList: GetDispFaceCameraInfo(),
        kaoTutiIdList: kaoTutiIdList
    };

    $.ajax({
        type: "POST",
        cache: false,
        url: "/SC9L00242/ReloadFaceArea",
        data: postParam,
        traditional: true,
        success: function (data) {
            $(".popup-comstore-listbox").html(data);
            $("#faceListLoading").hide();
        }
    });
}


// 紐付済みの顔画像情報をロード
function LoadLinkedFaceChipData(displayMode) {
    // ローディングアイコン
    $("#LinkedListLoading").show();

    if (displayMode == "1") {
        var customerList = parent.SC9L20115.GetCustomerList();
    }

    var kaoTutiIdList = [];
    if(customerList != null){
        for (var i = 0; i < customerList.KyakuList.length; i++) {
            kaoTutiIdList.push(customerList.KyakuList[i].KaoTutiId);
        }
    }

    var postParam = {
        cdRtt: customerList.ctRtt,
        kaoTutiIdList: kaoTutiIdList
    };

    $.ajax({
        type: "POST",
        cache: false,
        url: "/SC9L00242/ReloadLinkedFaceInfo",
        traditional: true,
        data: postParam,
        success: function (data) {
            $(".features-listbox").html(data);
            $("#LinkedListLoading").hide();
        }
    });
}


// 店内フロア一覧をロード
function LoadTenpoFloorData() {

    // 顔情報エリア情報取得        
    var postParam = {
    };

    $.ajax({
        type: "POST",
        cache: false,
        url: "/SC9L00242/ReloadTenpoFloorInfo",
        data: postParam,
        success: function (data) {
            //$(".features-listbox").html(data);
        }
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
