$(function () {
    // キャンセルボタン押下
    $('#cancelBtn').on('click', function (e) {

        // ローディングアイコン表示
        ShowLoading();

        CloseLoading();

    });


    // 登録ボタン押下
    $('#registBtn').on('click', function (e) {

        // ローディングアイコン表示
        ShowLoading();

        CloseLoading();

    });

    $('.closebtn').on('click', function (e) {
        // popUpクローズ処理
        ClosePopUp(null);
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