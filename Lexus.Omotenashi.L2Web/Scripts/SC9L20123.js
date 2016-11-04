$(function(){
    //searchCstVcl
    $('#searchCstVcl').on('click', function (e) {
        $.post("SC9L20123/Search", {}, function (data) {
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
        //TODO
        
        parent.Common.closePopUp("04", true);
    });

    $('.closebtn').on('click', function(e){
        parent.Common.closePopUp('04',true);
    });
});