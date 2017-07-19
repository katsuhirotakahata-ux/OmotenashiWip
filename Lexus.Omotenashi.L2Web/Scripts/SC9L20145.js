$(function(){
    $('.inputRowBox1').on('click', function (e) {
        if ($(this).hasClass('activebtn')) {
            return false;
        } else {
            $("#SC9L20145_Loading").show();
            setTimeout(function () {
                $("#SC9L20145_Loading").css("z-index", "5000");
            }, 100);

            $('.inputRowBox1').removeClass('activebtn');
            $(this).addClass('activebtn');

            var hideLoading = function () {
                $("#SC9L20145_Loading").hide();
                setTimeout(function () {
                    $("#SC9L20145_Loading").css("z-index", "0");
                }, 100);
            };

            L2Common.tryPost("../SC9L20145/SearchFaceInfo",
                {
                    searchType: $(".inputRowBox1.activebtn").data("kbn")
                },
                function (data) {
                    $('.searchResultDetail').html(data);
                    BindResetBtnCliceEvent();
                    $("#resetButton").removeClass('inactive').addClass("inactive");
                },
                null,
                hideLoading);
        }
    });
    
    $('.popupResetButton').on('click', function (e) {

        // 非活性の場合は無効
        if ($("#resetButton").hasClass('inactive')) {
            return;
        }

        var selectedChipCount = 0;
        
        var kaoTutiIdList = [];
        var kaoTourokuIdList = [];
        var kaoTouHttIdList = [];
        
        // 選択状態の顔チップ情報をリスト化
        $(".faceChip").each(function(i, elem) {
            var chip = $(this).closest('.faceChip');
            
            if ($(chip).hasClass('faceSelected')) {            
                kaoTutiIdList.push($("#KaoTutiId", chip).val());
                kaoTourokuIdList.push($("#KaoTourokuId", chip).val());
                kaoTouHttIdList.push($("#KaoTouHttId", chip).val());
                
                selectedChipCount++;
            }
        });
        
        // 選択状態の顔チップがある場合、顔情報リセット処理を実施
        if (selectedChipCount > 0) {

            var hideLoading = function () {
                $("#SC9L20145_Loading").hide();
            };

            var action = function () {
                $("#SC9L20145_Loading").show();
                setTimeout(function () {
                    $("#SC9L20145_Loading").css("z-index", "5000")
                }, 100);

                L2Common.tryAjax({
                    url: "../SC9L20145/ResetFaceInfo",
                    type: 'POST',
                    traditional: true,
                    data:
                        {
                            searchType: $(".inputRowBox1.activebtn").data("kbn"),
                            KaoTutiIdList: kaoTutiIdList,
                            KaoTourokuIdList: kaoTourokuIdList,
                            KaoTouHttIdList: kaoTouHttIdList,
                        },
                    success:
                        function (data) {
                            $('.searchResultDetail').html(data);
                            BindResetBtnCliceEvent();
                            $("#resetButton").removeClass('inactive').addClass("inactive");
                        },
                    error:
                        function (e) {
                            $("#SC9L20145_Loading").hide();
                            alert($("#MSG20145001").val());
                            $("#SC9L20145_Loading").show();

                            var hideLoading = function () {
                                $("#SC9L20145_Loading").hide();
                            };

                            L2Common.tryPost("../SC9L20145/SearchFaceInfo",
                                {
                                    searchType: $(".inputRowBox1.activebtn").data("kbn")
                                },
                                function (data) {
                                    $('.searchResultDetail').html(data);
                                    BindResetBtnCliceEvent();
                                    $("#resetButton").removeClass('inactive').addClass("inactive");
                                },
                                null,
                                hideLoading);
                        }
                }, hideLoading);
            };

            var error = hideLoading;

            L2Common.tryAction.call(this, action, error);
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
    // 顔チップクリックで選択状態を切り替え
    $('.faceChip').on('click', function (e) {
        if (!$(this).hasClass('faceSelected')) {
            $(this).addClass('faceSelected');
        } else {
            $(this).removeClass('faceSelected');
        }

        // 復元ボタンの活性/非活性切替
        if ($(".faceSelected").length > 0) {
            $("#resetButton").removeClass('inactive');
        } else {
            $("#resetButton").removeClass('inactive').addClass("inactive");
        }
    });
}