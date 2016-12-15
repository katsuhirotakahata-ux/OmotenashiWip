$(function(){
    $('.inputRowBox1').on('click', function (e) {
        if ($(this).hasClass('activebtn')) {
            return false;
        } else {
            $("#SC9L20145_Loading").show();
            setTimeout(function () {
                $("#SC9L20145_Loading").css("z-index", "5000")
            }, 100);

            $('.inputRowBox1').removeClass('activebtn');
            $(this).addClass('activebtn');
            $.post("../SC9L20145/SearchFaceInfo",
                {
                    searchType: $(".inputRowBox1.activebtn").data("kbn")
                },
                function (data) {
                    $('.searchResultDetail').html(data);
                    BindResetBtnCliceEvent();
                    $("#SC9L20145_Loading").hide();
                    setTimeout(function () {
                        $("#SC9L20145_Loading").css("z-index", "0")
                    }, 100);
                });
        }
    });
    
    $('.closebtn').on('click', function (e) {
        if ((typeof window.parent.SC9L20145ClosePopUp) !== "function") {
            return;
        }
        window.parent.SC9L20145ClosePopUp();
    });

    BindResetBtnCliceEvent();
});

function BindResetBtnCliceEvent() {
    //行click
    $('.faceChipCancelImg').off('click');
    $('.faceChipCancelImg').on('click', function (e) {
        $("#SC9L20145_Loading").show();
        var chip = $(this).closest('.faceChip');
        $.ajax({
            url: "../SC9L20145/ResetFaceInfo",
            type: 'POST',
            data:
                {
                    searchType: $(".inputRowBox1.activebtn").data("kbn"),
                    KaoTutiId: $("#KaoTutiId", chip).val(),
                    KaoTourokuId: $("#KaoTourokuId", chip).val(),
                    KaoTouHttId: $("#KaoTouHttId", chip).val(),
                },
            success:
                function (data) {
                    $('.searchResultDetail').html(data);
                    BindResetBtnCliceEvent();
                    $("#SC9L20145_Loading").hide();
                },
            error:
                function (e) {
                    $("#SC9L20145_Loading").hide();
                    alert($("#MSG20145001").val());
                    $("#SC9L20145_Loading").show();
                    $.post("../SC9L20145/SearchFaceInfo",
                        {
                            searchType: $(".inputRowBox1.activebtn").data("kbn")
                        },
                        function (data) {
                            $('.searchResultDetail').html(data);
                            BindResetBtnCliceEvent();
                            $("#SC9L20145_Loading").hide();
                        });
                }
        });
    });

}