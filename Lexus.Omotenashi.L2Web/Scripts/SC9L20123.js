$(function(){
    //searchCstVcl
    $('#searchCstVcl').on('click', function (e) {
        var rikusimKj = $("#rikusimKj").val();
        var noSyasyuKb = $("#noSyasyuKb").val();
        var noGyotaiCd = $("#noGyotaiCd").val();
        var noSeiriNo = $("#noSeiriNo").val();
        var KnOkyakuse = $("#KnOkyakuse").val();
        var KnOkyakume = $("#KnOkyakume").val();
        var KjOkyakum = $("#KjOkyakum").val();
        var NoTel = $("#NoTel").val();
        $.post("../SC9L20123/Search",
            {
                rikusimKj: rikusimKj,
                noSyasyuKb: noSyasyuKb,
                noGyotaiCd: noGyotaiCd,
                noSeiriNo: noSeiriNo,
                KnOkyakuse: KnOkyakuse,
                KnOkyakume: KnOkyakume,
                KjOkyakum: KjOkyakum,
                NoTel: NoTel
            },
            function (data) {
                $('.searchResultDetail').html(data);
                $('.resultTblDetail').show();
                BindRowCliceEvent();
            });
    });

    //searchCstVcl
    $('.popupButton').on('click', function(e){
        if($(this).hasClass('active')){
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
        $.post("../SC9L20123/Create",
            {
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
                mode: mode
            },
            function (data) {
                data = eval(data);
                if (data.ResultCode != "0") {
                    alert(data.Message);
                    return false;
                }
                if ((typeof window.parent.SC9L20123ClosePopUp) !== "function") {
                    return;
                }
                if ($("#displayMode").val() != "") {
                    //画面表示モードに指定あり（通知追加用）の場合
                    window.parent.SC9L20123ClosePopUp();
                } else {
                    //画面表示モードに指定なし（共通用）の場合
                    //登録した「車両ID」「顧客ID」を呼び出し元画面へ返却して終了する
                    window.parent.SC9L20123ClosePopUp(data.CdVcl, data.CdCstmr);
                }
            });
    });

    $('.closebtn').on('click', function (e) {
        if ((typeof window.parent.SC9L20123ClosePopUp) !== "function") {
            return;
        }
        if ($("#displayMode").val() != "") {
            //画面表示モードに指定あり（通知追加用）の場合
            window.parent.SC9L20123ClosePopUp();
        } else {
            //画面表示モードに指定なし（共通用）の場合
            //登録した「車両ID」「顧客ID」を呼び出し元画面へ返却して終了する
            window.parent.SC9L20123ClosePopUp(data.CdVcl, data.CdCstmr);
        }
    });
});

function BindRowCliceEvent() {
    //行click
    $('.resultTblDetail tr').on('click', function (e) {
        var rikusimKj = $("#item_KjRikusim", this).val().trim();
        var noSyasyuKb = $("#item_KbNosyasyu", this).val().trim();
        var noGyotaiCd = $("#item_CdNogyotaid", this).val().trim();
        var noSeiriNo = $("#item_NoNoseiri", this).val().trim();
        var KnOkyakuse = $("#item_KnOkyakuse", this).val().trim();
        var KnOkyakume = $("#item_KnOkyakume", this).val().trim();
        var KjOkyakum = $("#item_KjOkyakum", this).val().trim();
        var NoTel = $("#item_NoTel", this).val().trim();
        var CdDcstmr = $("#item_CdDcstmr", this).val();
        var flgToho = $("#flgToho").val();
        var visitPurposeSel = $("#visitPurposeSel").val();
        var mode = $("#displayMode").val();

        $.post("../SC9L20123/Create",
            {
                rikusimKj: rikusimKj,
                noSyasyuKb: noSyasyuKb,
                noGyotaiCd: noGyotaiCd,
                noSeiriNo: noSeiriNo,
                KnOkyakuse: KnOkyakuse,
                KnOkyakume: KnOkyakume,
                KjOkyakum: KjOkyakum,
                NoTel: NoTel,
                CdDcstmr: CdDcstmr,
                flgToho: flgToho,
                visitPurposeSel: visitPurposeSel,
                mode: mode
            },
            function (data) {
                data = eval(data);
                if (data.ResultCode != "0") {
                    alert(data.Message);
                    return false;
                }
                if ((typeof window.parent.SC9L20123ClosePopUp) !== "function") {
                    return;
                }
                if ($("#displayMode").val() != "") {
                    //画面表示モードに指定あり（通知追加用）の場合
                    window.parent.SC9L20123ClosePopUp();
                } else {
                    //画面表示モードに指定なし（共通用）の場合
                    //登録した「車両ID」「顧客ID」を呼び出し元画面へ返却して終了する
                    window.parent.SC9L20123ClosePopUp(data.CdVcl, data.CdCstmr);
                }
            });
    });

}