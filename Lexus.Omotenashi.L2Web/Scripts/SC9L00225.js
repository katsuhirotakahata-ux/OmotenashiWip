$(function () {
    // 検索ボタン押下
    $('#searchCstVcl').on('click', function (e) {

        // ローディングアイコン表示
        ShowLoading();

        var noSeiriNo = $("#noSeiriNo").val();
        var KnOkyakuse = $("#KnOkyakuse").val();
        var KnOkyakume = $("#KnOkyakume").val();
        var NoTel = $("#NoTel").val();
        var NoSaysyu = $("#NoSaysyu").val();
        var CdTantoSc = $("#CdTantoSc").val();

        $.ajax({
            type: "POST",
            cache: false,
            url: "../SC9L00225/Search",
            data: {
                noSeiriNo: noSeiriNo,
                KnOkyakuse: KnOkyakuse,
                KnOkyakume: KnOkyakume,
                NoSaysyu: NoSaysyu,
                NoTel: NoTel,
                CdTantoSc: CdTantoSc
            },
            success: function (data) {
                // ローディングアイコン非表示
                CloseLoading();

                $('.searchResultDetail').html(data);
                $('.resultTblDetail').show();
                BindRowCliceEvent();
            }
        });
    });

    // 徒歩ボタン押下
    $('.popupButton').on('click', function (e) {
        if ($(this).hasClass('active')) {
            $(this).removeClass('active');
            $("#flgToho").val(0);
        } else {
            $(this).addClass('active');
            $("#flgToho").val(1);
        }
    });

    // キャンセルボタン押下
    $('#cancelBtn').on('click', function (e) {
        $('.popupInputArea').show();
        $('.popupResultArea').hide();
    });

    // 新規ボタン押下
    $('#createVcl').on('click', function (e) {

        // ローディングアイコン表示
        ShowLoading();

        var rikusimKj = $("#rikusimKj").val();
        var noSyasyuKb = $("#noSyasyuKb").val();
        var noGyotaiCd = $("#noGyotaiCd").val();
        var noSeiriNo = $("#noSeiriNo").val();
        var KnOkyakuse = $("#KnOkyakuse").val();
        var KnOkyakume = $("#KnOkyakume").val();
        var KjOkyakum = $("#KjOkyakum").val();
        var NoTel = $("#NoTel").val();
        var flgToho = $("input[name='flgToho']:checked").val();
        var mode = $("#displayMode").val();
        var NoSaysyu = $("#NoSaysyu").val();
        var CdTantoSc = $("#CdTantoSc").val();

        $.ajax({
            type: "POST",
            cache: false,
            url: "../SC9L00225/CreateNew",
            data: {
                rikusimKj: rikusimKj,
                noSyasyuKb: noSyasyuKb,
                noGyotaiCd: noGyotaiCd,
                noSeiriNo: noSeiriNo,
                KnOkyakuse: KnOkyakuse,
                KnOkyakume: KnOkyakume,
                KjOkyakum: KjOkyakum,
                NoTel: NoTel,
                flgToho: flgToho,
                mode: mode,
                NoSaysyu: NoSaysyu,
                CdTantoSc: CdTantoSc
            },
            success: function (data) {
                // ローディングアイコン非表示
                CloseLoading();

                data = eval(data);
                if (data.ResultCode != "0") {
                    alert(data.Message);
                    return false;
                }

                // popUpクローズ処理
                ClosePopUp(data);
            }
        });
    });

    $('.closebtn').on('click', function (e) {
        // popUpクローズ処理
        ClosePopUp(null);
    });

    $('#noSeiriNo').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#KnOkyakuse').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#KnOkyakume').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#NoTel').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#NoSaysyu').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#CdTantoSc').bind('change', function () {
        ChangeButtonActive();
    });
});

// 検索ボタン及び新規作成ボタンの活性非活性を切り替え
function ChangeButtonActive() {

    var seiriNum = $('#noSeiriNo').val();
    var okyakuSei = $('#KnOkyakuse').val();
    var okyakuMei = $('#KnOkyakume').val();
    var tel = $('#NoTel').val();
    var syasyu = $('#NoSaysyu').val();
    var sc = $("#CdTantoSc").val();

    // カナ姓が入力されている場合は新規登録ボタンを活性
    if (okyakuSei !== "") {
        $('#createVcl').removeClass("graybutton");
    } else {
        $('#createVcl').addClass("graybutton");
    }

    // いづれかの項目が入力されている場合は検索ボタンを活性
    if (seiriNum !== "" || okyakuSei !== "" || okyakuMei !== "" || tel !== "" || syasyu !== "" || sc !== "") {
        $('#searchCstVcl').removeClass("graybutton");
    } else {
        $('#searchCstVcl').addClass("graybutton");
    }
}

function BindRowCliceEvent() {
    //行click
    $('.resultTblDetail tr').on('click', function (e) {

        // ローディングアイコン表示
        ShowLoading();

        var rikusimKj = $("#item_KjRikusim", this).val().trim();
        var noSyasyuKb = $("#item_KbNosyasyu", this).val().trim();
        var noGyotaiCd = $("#item_CdNogyotaid", this).val().trim();
        var noSeiriNo = $("#item_NoNoseiri", this).val().trim();
        var KnOkyakuse = $("#item_KnOkyakuse", this).val().trim();
        var KnOkyakume = $("#item_KnOkyakume", this).val().trim();
        var KjOkyakum = $("#item_KjOkyakum", this).val().trim();
        var NoTel = $("#item_NoTel", this).val().trim();
        var CdDcstmr = $("#item_CdDcstmr", this).val();
        var CdCstmr = $("#item_CdCstmr", this).val();
        var CdVcl = $("#item_CdVcl", this).val();
        var flgToho = $("input[name='flgToho']:checked").val();
        var mode = $("#displayMode").val();

        $.ajax({
            type: "POST",
            cache: false,
            url: "../SC9L00225/SelctCstVdlListRow",
            data: {
                rikusimKj: rikusimKj,
                noSyasyuKb: noSyasyuKb,
                noGyotaiCd: noGyotaiCd,
                noSeiriNo: noSeiriNo,
                KnOkyakuse: KnOkyakuse,
                KnOkyakume: KnOkyakume,
                KjOkyakum: KjOkyakum,
                NoTel: NoTel,
                CdDcstmr: CdDcstmr,
                CdCstmr: CdCstmr,
                CdVcl: CdVcl,
                flgToho: flgToho,
                mode: mode
            },
            success: function (data) {
                // ローディングアイコン非表示
                CloseLoading();

                data = eval(data);
                if (data.ResultCode != "0") {
                    alert(data.Message);
                    return false;
                }

                // popUpクローズ処理
                ClosePopUp(data);
            }
        });
    });

}

// popUpクローズ処理
function ClosePopUp(data) {
    if (data == null) {
        if (window.parent.SC9L00225 == undefined || (typeof window.parent.SC9L00225.Cancel) !== "function") {
            return;
        }
        window.parent.SC9L00225.Cancel();
    }
    else {
        if (window.parent.SC9L00225 == undefined || (typeof window.parent.SC9L00225.SelectCustomer) !== "function") {
            return;
        }
        window.parent.SC9L00225.SelectCustomer(data.CdCstmr, data.CdVcl);
    }
}

// ローディングアイコン表示
function ShowLoading() {
    $("#SC9L00225_Loading").show();

    setTimeout(function () {
        $("#SC9L00225_Loading").css("z-index", "5000");
    }, 100);
}

// ローディングアイコン非表示
function CloseLoading() {
    $("#SC9L00225_Loading").hide();

    setTimeout(function () {
        $("#SC9L00225_Loading").css("z-index", "0");
    }, 100);
}