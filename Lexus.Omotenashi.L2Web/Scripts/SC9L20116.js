$(function(){

    //active
    $('.bookinfodetail').children('.inputRowBox1').on('click', function(e){
        if(!$(this).hasClass('activebtn')){
            $(this).addClass('activebtn');
            $(this).siblings('.inputRowBox1').removeClass('activebtn');
        }
    });
    $('.inputRowBoxArea').children('.inputRowBox1').on('click', function(e){
        if(!$(this).hasClass('activebtn')){
            $(this).addClass('activebtn');
            $(this).siblings('.inputRowBox1').removeClass('activebtn');
        }
    });

    //tab
    $('.tabArea').children('.inputRowTab').on('click', function(e){
        if(!$(this).hasClass('activetab')){
            $(this).addClass('activetab');
            $(this).siblings('.inputRowTab').removeClass('activetab');
            var index = $('.tabArea li.contentTab').index(this);
            var html = "";
            switch(index){
                case 0:
                case 5:
                    html = '出迎え';
                    break;
                case 1:
                case 6:
                    html = '店内';
                    break;
                case 2:
                case 7:
                    html = '回送';
                    break;
                case 3:
                case 8:
                    html = '引渡し';
                    break;
                case 4:
                case 10:
                    html = '全て';
                    break;
                case 9:
                    html = '共通';
                    break;
            }
            if($(this).parents('.popupChip').hasClass('todoChip')){
                html = '<ul class="inputRow"><li><div class="inputRowCol8">' + html + '</div></li></ul>';
                for(i=1;i<10;i++){
                    html = html + '<ul class="inputRow"><li><div class="inputRowCol8">&nbsp</div></li></ul>';
                }
                $('.todoTabContents').html(html);
            }
            if($(this).parents('.popupChip').hasClass('attenChip')){
                $('.acttentionInfo').html(html);
            }
        }
    });

    //button
    $('.closebtn').on('click', function(e){
        //parent.Common.closePopUp('00',true);

        if ((typeof window.parent.SC9L20116ClosePopUp) !== "function") {
            return;
        }
        window.parent.SC9L20116ClosePopUp()
    });

    $('.popupbtn').on('click', function(e){
        //parent.Common.closePopUp('00',true);

        if ((typeof window.parent.SC9L20116ClosePopUp) !== "function") {
            return;
        }
        window.parent.SC9L20116ClosePopUp()
    });

    //face
    $('.faceList span:not(.pac)').on('click', function (e) {
        if ($(this).hasClass('faceAdd')) {
            $('#overlay').show();
            $('.popupAddCompanion').show();
        }else{
            if(!$(this).hasClass('FSelected')){
                $(this).addClass('FSelected');
                $(this).siblings().removeClass('FSelected');
                $('.visitorImg001').css('background-image',$(this).css('background-image'));
                $('.visitorImg001').css('background-repeat','no-repeat');
            }
        }
    });

    //閉じるボタン
    $('.closeButton').on('click', function (e) {
        $('.popupAddCompanion').hide();
        $('#overlay').hide();
    });

    $('.defaultTab').click();
});