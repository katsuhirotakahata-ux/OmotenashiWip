$(function () {
    // 検索ボタン押下
    $('#searchCstVcl').on('click', function (e) {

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

        if ($("#flgToho").val() == "0")
        {
            if (noSeiriNo == "" && KnOkyakuse == "" && KnOkyakume == "" && KjOkyakum == "" && NoTel == "") {
                alert($("#MSG20123014").val());
                CloseLoading();
                return false;
            }
        } else {
            if (KnOkyakuse == "" && KnOkyakume == "" && KjOkyakum == "" && NoTel == "") {
                alert($("#MSG20123013").val());
                CloseLoading();
                return false;
            }
        }

        $.ajax({
            type: "POST",
            cache: false,
            url: "../SC9L00402/Search",
            data: {
                rikusimKj: rikusimKj,
                noSyasyuKb: noSyasyuKb,
                noGyotaiCd: noGyotaiCd,
                noSeiriNo: noSeiriNo,
                KnOkyakuse: KnOkyakuse,
                KnOkyakume: KnOkyakume,
                KjOkyakum: KjOkyakum,
                NoTel: NoTel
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
            $(".regnumTxt").prop('disabled', false);
            $(".carinfoTxt").prop('disabled', false);
            $("#flgToho").val(0);
        } else {
            $(this).addClass('active');
            $(".regnumTxt").prop('disabled', true);
            $(".carinfoTxt").prop('disabled', true);
            $("#flgToho").val(1);
        }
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
        var flgToho = $("#flgToho").val();
        var visitPurposeSel = $("#visitPurposeSel").val();
        var mode = $("#displayMode").val();
        var NotifyVisitID = $("#NotifyVisitID").val();

        $.ajax({
            type: "POST",
            cache: false,
            url: "../SC9L00402/CreateNew",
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
                visitPurposeSel: visitPurposeSel,
                mode: mode,
                NotifyVisitID: NotifyVisitID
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
});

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
        var KbDb = $("#item_KbDb", this).val();
        var flgToho = $("#flgToho").val();
        var visitPurposeSel = $("#visitPurposeSel").val();
        var mode = $("#displayMode").val();
        var NotifyVisitID = $("#NotifyVisitID").val();

        $.ajax({
            type: "POST",
            cache: false,
            url: "../SC9L00402/SelctCstVdlListRow",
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
                KbDb: KbDb,
                flgToho: flgToho,
                visitPurposeSel: visitPurposeSel,
                mode: mode,
                NotifyVisitID: NotifyVisitID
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
        if (window.parent.SC9L00402 == undefined || (typeof window.parent.SC9L00402.Cancel) !== "function") {
            return;
        }
        window.parent.SC9L00402.Cancel();
    }
    else {
        if (window.parent.SC9L00402 == undefined || (typeof window.parent.SC9L00402.SelectCustomer) !== "function") {
            return;
        }
        window.parent.SC9L00402.SelectCustomer(data.CdCstmr, data.CdVcl);
    }
}

// ローディングアイコン表示
function ShowLoading() {
    $("#SC9L00402_Loading").show();

    setTimeout(function () {
        $("#SC9L00402_Loading").css("z-index", "5000");
    }, 100);
}

// ローディングアイコン非表示
function CloseLoading() {
    $("#SC9L00402_Loading").hide();

    setTimeout(function () {
        $("#SC9L00402_Loading").css("z-index", "0");
    }, 100);
}