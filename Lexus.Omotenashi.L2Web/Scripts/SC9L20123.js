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
        $.post("SC9L20123/Search",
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
            });
    });

    //行click
    $('.resultTblDetail tr').on('click', function(e){
        //TODO

    });

    //searchCstVcl
    $('.popupButton').on('click', function(e){
        if($(this).hasClass('active')){
            $(this).removeClass('active');
            $(".regnumTxt").prop('disabled', false);
            $(".carinfoTxt").prop('disabled', false);
        } else {
            $(this).addClass('active');
            $(".regnumTxt").prop('disabled', true);
            $(".carinfoTxt").prop('disabled', true);
        }
    });
    
    // 新規ボタン押下
    $('#createVcl').on('click', function(e){
        if ((typeof window.parent.SC9L20123ClosePopUp) !== "function") {
            return;
        }
        window.parent.SC9L20123ClosePopUp();
    });

    $('.closebtn').on('click', function (e) {
        if ((typeof window.parent.SC9L20123ClosePopUp) !== "function") {
            return;
        }
        window.parent.SC9L20123ClosePopUp();
    });
});