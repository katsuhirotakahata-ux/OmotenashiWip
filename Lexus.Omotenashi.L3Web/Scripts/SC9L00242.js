/**
 * @fileoverview 特徴、行先登録で利用するJavaScript
 */
SC9L00242 = {
    CONST: {
        // SC9L20115からの呼び出し
        PARENT_SC9L20115: '1',

        // SC9L00149からの呼び出し
        PARENT_SC9L00243: '2',

        // 続柄(本人)
        KB_ZOKUGARA_HONNIN: '0',

        // 続柄(お連れ様)
        KB_ZOKUGARA_OTURE: '9',

        // 続柄(本人)表示名称
        KB_ZOKUGARA_HONNIN_NAME: 'ご本人様',

        // 続柄(お連れ様)表示名称
        KB_ZOKUGARA_OTURE_NAME: 'お連れ様',

        // アバターアイコンの最大顔通知ID
        AVATAR_ICON_MAX_ID: 99
    }
};

/**
 * エラートラップ用の関数を定義する
 * @param {object} ns - 名前空間(namespace)
 */
(function (ns) {
    /**
      * エラートラップを行いつつ引数で指定されたアクションを実行します
      * @param {function} action - 実行したいアクション
      * @param {function} error - 例外発生時に行う処理
      * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
      */
    ns.tryAction = ns.tryAction || function (action, error, complete) {

        try {

            if (action) {

                action.call(this);
            }

        } catch (e) {

            console.log("tryAction Error: " + e.message, e);

            if (error) {

                error.call(this, e);
            }

        } finally {

            if (complete) {

                complete.call(this);
            }
        }
    };

    /**
      * エラートラップを行いつつ引数で指定されたアクションを実行する関数を作成します
      * @param {function} action - 実行したいアクション
      * @param {function} error - 例外発生時に行う処理
      * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
      */
    ns.createTryAction = ns.createTryAction || function (action, error, complete) {

        return function () {

            var args = arguments;

            ns.tryAction.call(this, function () { action.apply(this, args) }, error, complete)
        };
    };

    /**
      * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
      * @param {object} params - Ajaxのパラメータ
      * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
      */
    ns.tryAjax = ns.tryAjax || function (params, finallyAction) {

        var innerSuccess = params.success;
        var innerError = params.error;
        var innerComplete = params.complete;

        if (params.success) {

            params.success = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerSuccess.apply(this, args); });
            };
        }

        if (params.error) {

            params.error = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerError.apply(this, args); });
            };
        }

        params.complete = function () {

            var args = arguments;

            ns.tryAction.call(this, function () {

                if (innerComplete) {

                    innerComplete.apply(this, args);
                }

            }, null, finallyAction);
        };

        return $.ajax(params);
    };

    /** 
     * エラートラップを行いつつ引数で指定されたパラメータでAjaxによるPOSTアクセスを実行します 
     * @param {string} url - POST先URL 
     * @param {object} data - 送信データ 
     * @param {function} resultAction - サーバーからの応答に対する処理関数 
     * @param {string} dataType - サーバー応答のデータ種別 
     * @param {function} finallyAction - POSTアクセス後の処理完了後に行う後処理用関数 
     */
    ns.tryPost = ns.tryPost || function (url, data, resultAction, dataType, finallyAction) {

        var innerAction = resultAction;

        if (resultAction) {

            resultAction = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerAction.apply(this, args); }, null, finallyAction);
            };

        } else {

            resultAction = finallyAction;
        }

        return $.post(url, data, resultAction, dataType);
    };
})(SC9L00242);


var isLoadedFace = false;
var isLoadedLinked = false;
var isLoadedFloor = false;

$(function () {
    
    LoadFaceArea(false);

    LoadLinkedFaceChipData($("#displayMode").val());

    LoadTenpoFloorData();
     
    if ($("#displayMode").val() == "2") {
        $(".destination-box").hide();
        $(".tit_destination").hide();
        $("#features-destination-popup .tit_features").css("border-right", "0");
        $("#features-destination-popup.popup02").css("width", "735px");
        $("#features-destination-popup.popup02").css("background-size", "100% 100%");
        $(".inner").css("margin-left", "10px");
        $("#POPUP_SC9L00242", window.parent).css("left", "600px");
        $("#POPUP_SC9L00242", window.parent).css("width", "735px");
    }
    // キャンセルボタン押下
    $('.btn-box-left').on('click', function (e) {

        // ローディングアイコン表示
        var action = function () {

            ShowLoading();
            ClosePopUp(false);
        };

        SC9L00242.tryAction.call(this, action, null, CloseLoading);

    });

    // 登録ボタン押下
    $('.btn-box-right').on('click', function (e) {

        var action = function () {
            // ローディングアイコン表示
            ShowLoading();

            if ($("#displayMode").val() == "1") {
                var selected = $(".destination-listbox li.active");
                var tAreaCd = selected.find(".TAreaCd").val();
                var tFloorCd = selected.find(".TFloorCd").val();

                var data = {
                    LinkedFaceChipDataList: new Array(0),
                    CdRtt: $("#CdRtt").val(),
                    tAreaCd: tAreaCd,
                    tFloorCd: tFloorCd
                };
                var honninFlg = false;
                $(".features-list li div.active").parent().each(function () {
                    var detailInfo = {
                        CdKaotuti: $(this).find("#KaoTutiId").val(),
                        CdKaotoroku: $(this).find("#KaoTourokuId").val(),
                        MjSkaoimg: $(this).find("#MjSkaoimg").val(),
                        CdCstmr: $(this).find("#KaoKokyakuId").val(),
                        KbZokugara: $(this).find("#KbZokugara").val()
                    }
                    data["LinkedFaceChipDataList"].push(detailInfo);
                    honninFlg = true;
                });

                $(".features-list li").each(function () {
                    var KbZokugara = $(this).find("#KbZokugara").val();
                    if (KbZokugara != "0") {
                        if (!honninFlg) {
                            KbZokugara = "0"
                            honninFlg = true;
                        } else {
                            KbZokugara = "9"
                        }
                        var detailInfo = {
                            CdKaotuti: $(this).find("#KaoTutiId").val(),
                            CdKaotoroku: $(this).find("#KaoTourokuId").val(),
                            MjSkaoimg: $(this).find("#MjSkaoimg").val(),
                            CdCstmr: $(this).find("#KaoKokyakuId").val(),
                            KbZokugara: KbZokugara
                        }
                        data["LinkedFaceChipDataList"].push(detailInfo);
                    }
                });

                SC9L00242.tryAjax({
                    type: "POST",
                    cache: false,
                    url: window.parent.SC9L00242.controllerPath + "/Update",
                    contentType: 'application/json',
                    data: JSON.stringify(data),
                    success: function (data) {
                        data = eval(data);
                        if (data.ResultCode != 'OK') {
                            alert(data.Message);
                        }
                        ClosePopUp(true);
                    },
                    error: function (data) {
                        ClosePopUp(true);
                    }
                }, CloseLoading);
            } else if ($("#displayMode").val() == "2") {
                var data = {
                    RttId: $("#CdRtt").val(),
                    KyakuList: new Array(0)
                };

                $(".features-list li div.active").parent().each(function () {
                    var detailInfo = {
                        KaoTutiId: $(this).find("#KaoTutiId").val(),
                        KokyakuId: $(this).find("#KaoKokyakuId").val(),
                        ZokugaraKb: $(this).find("#KbZokugara").val(),
                        ZokugaraMj: $(this).find(".button").text(),
                        KaoPath: $(this).find("#MjSkaoimg").val(),
                        DrinkCdList: $(this).find("#DrinkCdList").val().split(','),
                        TFuyoFlag: $(this).find("#TFuyoFlag").val()
                    }
                    data["KyakuList"].push(detailInfo);
                });

                $(".features-list li").each(function () {
                    var KbZokugara = $(this).find("#KbZokugara").val();
                    if (KbZokugara != "0") {
                        var detailInfo = {
                            KaoTutiId: $(this).find("#KaoTutiId").val(),
                            KokyakuId: $(this).find("#KaoKokyakuId").val(),
                            ZokugaraKb: $(this).find("#KbZokugara").val(),
                            ZokugaraMj: $(this).find(".button").text(),
                            KaoPath: $(this).find("#MjSkaoimg").val(),
                            DrinkCdList: $(this).find("#DrinkCdList").val().split(','),
                            TFuyoFlag: $(this).find("#TFuyoFlag").val()
                        }
                        data["KyakuList"].push(detailInfo);
                    }
                });
                parent.SC9L00243.SetCustomerList(data);
                CloseLoading();
                ClosePopUp(true);
            }
        };

        var error = CloseLoading;

        SC9L00242.tryAction.call(this, action, CloseLoading);
    });

    // ご本人/お連れ様切り替えボタン押下
    $(document).on('click', '.button', function (e) {
        
        var list = $('.features-listbox').find('li');
        list.each(function () {
            $(this).find('#KbZokugara').val(SC9L00242.CONST.KB_ZOKUGARA_HONNIN);
            $(this).find('.button').text('');
            $(this).find('.button').removeClass('active');
        });

        $(this).text(SC9L00242.CONST.KB_ZOKUGARA_HONNIN_NAME);
        $(this).addClass('active');

        var count = 1;
        list.each(function () {
            if ($(this).find('.button').text() == '') {
                $(this).find('#KbZokugara').val(SC9L00242.CONST.KB_ZOKUGARA_OTURE);
                $(this).find('.button').text(SC9L00242.CONST.KB_ZOKUGARA_OTURE_NAME + count);
                count++;
            }
        });
    });

    $('.closebtn').on('click', function (e) {
        // popUpクローズ処理
        ClosePopUp(null);
    });

    //顔認識エリアから紐付け済みエリアにdrag&drop
    $('.features-listbox').droppable({
        accept: ".UnLinkFaceChip, .AvaIconChip",
        tolerance: 'intersect',
        hoverClass: 'dropTarget',
        drop: function (event, ui) {
            var draggableChip = ui.draggable;

            var kaoTutiId = $("#KaoTutiId", draggableChip).val();
            var kaoTourokuId = $("#KaoTourokuId", draggableChip).val();
            var kaoKokyakuId = $("#KaoKokyakuId", draggableChip).val();
            var groupCd = $("#GroupCd", draggableChip).val();
            var mjSkaoimg = $("#MjSkaoimg", draggableChip).val();

            AppendFeaturesChip(kaoTutiId, kaoTourokuId, kaoKokyakuId, groupCd, SC9L00242.CONST.KB_ZOKUGARA_OTURE, mjSkaoimg, "", "0");

            // アバターアイコン以外であれば、ドラッグしたチップを削除する
            if (kaoTutiId >= SC9L00242.CONST.AVATAR_ICON_MAX_ID) {
                draggableChip.remove();
            }
            SetZokugaraKubun();
        }
    });
});


// popUpクローズ処理
function ClosePopUp(regist) {
    if (regist == false) {
        if (window.parent.SC9L00242 == undefined || (typeof window.parent.SC9L00242.Cancel) !== "function") {
            return;
        }
        window.parent.SC9L00242.Cancel();
    }
    else {
        if (window.parent.SC9L00242 == undefined || (typeof window.parent.SC9L00242.SelectCustomer) !== "function") {
            return;
        }
        window.parent.SC9L00242.SelectCustomer();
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

    var action = function () {
        // ローディングアイコン
        if (!isDispLoading) {
            $("#faceListLoading").show();
        }

        var customerList;
        if ($("#displayMode").val() == SC9L00242.CONST.PARENT_SC9L20115) {
            customerList = parent.SC9L20115.GetCustomerList();
        } else if ($("#displayMode").val() == SC9L00242.CONST.PARENT_SC9L00243) {
            customerList = parent.SC9L00243.GetCustomerList();
            customerList.ctRtt = customerList.RttId;
        }

        var kaoTutiIdList = [];
        if (customerList != null) {
            for (var i = 0; i < customerList.KyakuList.length; i++) {
                kaoTutiIdList.push(customerList.KyakuList[i].KaoTutiId);
            }
        }

        // 顔情報エリア情報取得        
        var postParam = {
            cdRtt: customerList.ctRtt,
            displayMode: $("#displayMode").val(),
            cameraList: GetDispFaceCameraInfo(),
            kaoTutiIdList: kaoTutiIdList
        };

        $.ajax({
            type: "POST",
            cache: false,
            url: window.parent.SC9L00242.controllerPath + "/ReloadFaceArea",
            data: postParam,
            traditional: true,
            success: function (data) {
                $(".popup-comstore-listbox").html(data);
                $("#faceListLoading").hide();
                isLoadedFace = true;
                if (isLoadedFace && isLoadedLinked && isLoadedFloor) {
                    CloseLoading();
                }
            },
            error: function (data) {
                CloseLoading();
            }
        });
    };

    var error = CloseLoading;

    SC9L00242.tryAction.call(this, action, error);
}


// 紐付済みの顔画像情報をロード
function LoadLinkedFaceChipData(displayMode) {

    var action = function () {
        // ローディングアイコン
        $("#LinkedListLoading").show();

        var customerList;
        if (displayMode == "1") {
            customerList = parent.SC9L20115.GetCustomerList();
        } else if (displayMode == "2") {
            customerList = parent.SC9L00243.GetCustomerList();
            customerList.ctRtt = customerList.RttId;
        }

        var kaoTutiIdList = [];
        if (customerList != null) {
            for (var i = 0; i < customerList.KyakuList.length; i++) {
                kaoTutiIdList.push(customerList.KyakuList[i].KaoTutiId);
            }
        }

        var postParam = {
            cdRtt: customerList.ctRtt,
            displayMode: displayMode,
            kaoTutiIdList: kaoTutiIdList
        };

        $.ajax({
            type: "POST",
            cache: false,
            url: window.parent.SC9L00242.controllerPath + "/ReloadLinkedFaceInfo",
            traditional: true,
            data: postParam,
            success: function (data) {
                $(".features-listbox").html(data);

                if (displayMode == "2" && customerList != null) {
                    var kyakuCount = 0;
                    $(".features-listbox li").each(function () {
                        if ($(this).find("#KaoTutiId").val() == customerList.KyakuList[kyakuCount].KaoTutiId.toString()) {
                            $(this).find("#KaoKokyakuId").val(customerList.KyakuList[kyakuCount].KokyakuId);
                            $(this).find("#KbZokugara").val(customerList.KyakuList[kyakuCount].ZokugaraKb);
                            if (customerList.KyakuList[kyakuCount].ZokugaraKb == SC9L00242.CONST.KB_ZOKUGARA_HONNIN) {
                                $(this).find(".button").addClass('active');
                            }
                            else {
                                $(this).find(".button").removeClass('active');
                            }
                            $(this).find(".button").text(customerList.KyakuList[kyakuCount].ZokugaraMj);
                            $(this).find("#DrinkCdList").val(customerList.KyakuList[kyakuCount].DrinkCdList);
                            $(this).find("#TFuyoFlag").val(customerList.KyakuList[kyakuCount].TFuyoFlag);
                            kyakuCount++;
                        }
                    });
                }
                $("#LinkedListLoading").hide();
                SetZokugaraKubun();
                isLoadedLinked = true;
                if (isLoadedFace && isLoadedLinked && isLoadedFloor) {
                    CloseLoading();
                }

                //顔画像差し替え
                SetChangeFeaturesFaceChipEvent();
            },
            error: function (data) {
                CloseLoading();
            }
        });
    };

    var error = CloseLoading;

    SC9L00242.tryAction.call(this, action, error);
}


// 店内フロア一覧をロード
function LoadTenpoFloorData() {

    // 顔情報エリア情報取得        
    var postParam = {
        cdRtt: $("#CdRtt").val()
    };

    $.ajax({
        type: "POST",
        cache: false,
        url: window.parent.SC9L00242.controllerPath + "/ReloadTenpoFloorInfo",
        data: postParam,
        success: function (data) {
            $(".destination-listbox").html(data);
            isLoadedFloor = true;
            if (isLoadedFace && isLoadedLinked && isLoadedFloor) {
                CloseLoading();
            }
        },
        error: function (data) {
            CloseLoading();
        }
    });
}

function clickTenpoFloor(obj) {
    $(obj).parent().children().each(function () {
        $(this).removeClass("active");
    });
    $(obj).addClass("active");
}

// cookieに保持している表示対象の顔カメラ情報を取得する
function GetDispFaceCameraInfo() {

    var camera = getCookie("EXCLUDED_FACE_CAMERA_LIST");

    if (camera == null || camera == "") {
        return [];
    }

    return camera.split(",");
}

function getCookie(name) {
    var value = "; " + window.parent.document.cookie;
    var parts = value.split("; " + name + "=");
    if (parts.length == 2) return parts.pop().split(";").shift();
}


// 特徴表示エリアにチップを追加する
function AppendFeaturesChip(kaoTutiId, kaoTourokuId, kaoKokyakuId, groupCd, kbZokugara, mjSkaoimg, drinkCdList, tFuyoFlag) {
    var html = "";
    var list = $('.features-listbox').find('li');
    var otureCount = list.length + 1;
    list.each(function () {
        if ($(this).find('#KbZokugara').val() == SC9L00242.CONST.KB_ZOKUGARA_HONNIN) {
            otureCount--;
        }
    });

    html = $('<li class="FeatureFaceChip" data-group="' + groupCd + '">'
         + '<input type="hidden" id="KaoTutiId" value="' + kaoTutiId + '" />'
         + '<input type="hidden" id="KaoTourokuId" value="' + kaoTourokuId + '" />'
         + '<input type="hidden" id="KaoKokyakuId" value="' + kaoKokyakuId + '" />'
         + '<input type="hidden" id="GroupCd" value="' + groupCd + '" />'
         + '<input type="hidden" id="KbZokugara" value="' + kbZokugara + '" />'
         + '<input type="hidden" id="MjSkaoimg" value="' + mjSkaoimg + '" />'
         + '<input type="hidden" id="DrinkCdList" value="' + drinkCdList + '" />'
         + '<input type="hidden" id="TFuyoFlag" value="' + tFuyoFlag + '" />'
         + '<div class="photo">'
         + '    <img src=\'' + mjSkaoimg + '\' class="faceimg" onerror=\'this.src = "../Image/Common/FaceNoImage.jpg"\' alt="">'
         + '    <img src="../Image/Common/featuresListIcon.png" class="icon" hidden alt="">'
         + '</div>'
         + '<div class="button">' + SC9L00242.CONST.KB_ZOKUGARA_OTURE_NAME + otureCount + '</div>'
         + '<div class="close" onclick=\"FaceCancel(this);\">'
         + '    <img src="../Image/Common/close_button2.png" alt="">'
         + '</div>'
         + '</li>');

    $('.features-list').append(html);

    var postParam = {
        GroupId: groupCd
    };

    $.ajax({
        type: "POST",
        cache: false,
        url: window.parent.SC9L00242.controllerPath + "/HasFaceGroup",
        data: postParam,
        success: function (data) {
            if (data == "True") {
                $(".icon", html).show();
                $(".icon", html).bind("click", function () {
                    OpenFaceGroup(this);
                });
            } else {
                $(".icon", html).remove();
            }
        }
    });

    //顔画像差し替え
    SetChangeFeaturesFaceChipEvent();
}

function SetZokugaraKubun() {
    if ($(".button").length != 0 && $(".features-list li div.active").length == 0) {
        $(".button").eq(0).addClass("active");
        $(".button").eq(0).html("ご本人様");
        var li = $(".button").eq(0).closest("li");
        $("#KbZokugara", li).val(SC9L00242.CONST.KB_ZOKUGARA_HONNIN);
        var i = 1;
        $(".button").each(function () {
            if (!$(this).hasClass("active")) {
                $(this).html("お連れ様" + i);
                $(this).find("#KbZokugara").val(SC9L00242.CONST.KB_ZOKUGARA_OTURE);
                i++;
            }
        });
    }
}
// 特徴表示エリアの顔をD&Dした顔に差し替える
function ChangeFeaturesFaceChip(event, ui, thisobj, NoImageFlg) {
    var chip = $(thisobj).closest("li");
    var KaoTutiId = $("#KaoTutiId", chip).val();
    var groupCd = $("#GroupCd", chip).val();
    var mjSkaoimg = $("#MjSkaoimg", chip).val();

    // 元々、特徴表示エリアに表示されていた顔を顔紐付けエリアに戻す
    // (NoImage、アバターアイコンは戻さない)
    if (KaoTutiId >= SC9L00242.CONST.AVATAR_ICON_MAX_ID) {
        var errorImg = "../Image/Common/FaceNoImage.jpg";
        var html = $("<li class=\"UnLinkFaceChip\">" +
                        "<input type=\"hidden\" id=\"KaoTutiId\"/>" +
                        "<input type=\"hidden\" id=\"KaoTourokuId\" />" +
                        "<input type=\"hidden\" id=\"KaoKokyakuId\" />" +
                        "<input type=\"hidden\" id=\"GroupCd\" />" +
                        "<input type=\"hidden\" id=\"MjSkaoimg\" value=\"" + mjSkaoimg + "\" />" +
                        "<img onerror='this.src = \"" + errorImg + "\"' class=\"faceimg\">" +
                    "</li>");
        $("#GroupCd", html).val(groupCd);
        $("#KaoTutiId", html).val(KaoTutiId);
        $("#KaoTourokuId", html).val("0");
        $("#KaoKokyakuId", html).val("0");
        $(".faceimg", html).attr("src", mjSkaoimg);
        html.draggable({
            helper: "clone",
            containment: "document",
            scroll: false,
            start: function (event, ui) {
                // ﾄﾞﾗｯｸﾞ対象を半透明へ
                $(this).css({ opacity: 0.3 });
                $(this).parent().css('z-index', '5002');
                $(ui.helper).css('z-index', '999999');
            },
            stop: function (event, ui) {
                // ﾄﾞﾗｯｸﾞ対象を半透明から解除
                $(this).css({ opacity: 1 });
                $(this).parent().css('z-index', '4999');
            }
        }
        );
        $(".popup-comstore-listbox ul").append(html);
    }

    // 顔画像、通知ID、グループコードを差し替える
    var draggableChip = ui.draggable;

    var kaoTutiId = $("#KaoTutiId", draggableChip).val();
    var groupCd = $("#GroupCd", draggableChip).val();
    var mjSkaoimg = $("#MjSkaoimg", draggableChip).val();

    $("#KaoTutiId", chip).val(kaoTutiId);
    $("#GroupCd", chip).val(groupCd);
    $("#MjSkaoimg", chip).val(mjSkaoimg);
    $(".faceimg", chip).attr("src", mjSkaoimg);
    $(chip).attr("data-group", groupCd);

    var postParam = {
        GroupId: groupCd
    };
    
    // グルーピングボタン追加
    $.ajax({
        type: "POST",
        cache: false,
        url: window.parent.SC9L00242.controllerPath + "/HasFaceGroup",
        data: postParam,
        success: function (data) {
            var grouping_html = $('<img src="../Image/Common/featuresListIcon.png" class="icon" hidden alt="">');
            $(".photo", chip).append(grouping_html);
            if (data == "True") {
                $(".icon", chip).show();
                $(".icon", chip).bind("click", function () {
                    OpenFaceGroup(this);
                });
            } else {
                $(".icon", chip).remove();
            }
        }
    });

    // ドラッグ&ドロップしたチップを顔紐付けエリアから削除
    if ($(draggableChip).hasClass("AvaIconChip") == false) {
        draggableChip.remove();
    }
}

function SetChangeFeaturesFaceChipEvent() {
    //顔画像差し替え
    $('.FeatureFaceChip .photo').droppable({
        accept: ".UnLinkFaceChip,.AvaIconChip",
        tolerance: 'intersect',
        //hoverClass: 'dropTargetFace',
        greedy: true,
        over: function (event, ui) {
            var chip = $(this).closest("li");
            var KaoTutiId = $("#KaoTutiId", chip).val();
            // NoImage、アバターアイコンであれば差し替え可能にする
            if (KaoTutiId < SC9L00242.CONST.AVATAR_ICON_MAX_ID && $(ui.draggable).hasClass("AvaIconChip") == false) {
                $(this).addClass('dropTargetFace');
            }
            if ($(".faceimg", chip).attr("src").indexOf("NoImage") != -1 && $("img", ui.draggable).attr("src").indexOf("NoImage") == -1) {
                $(this).addClass('dropTargetFace');
            }
        },
        out: function (event, ui) {
            $(this).removeClass('dropTargetFace');
        },
        drop: function (event, ui) {
            $(this).removeClass('dropTargetFace');

            var chip = $(this).closest("li");
            var KaoTutiId = $("#KaoTutiId", chip).val();
            // NoImage、アバターアイコンであれば差し替え可能にする
            if (KaoTutiId < SC9L00242.CONST.AVATAR_ICON_MAX_ID && $(ui.draggable).hasClass("AvaIconChip") == false && $(".faceimg", ui.draggable).attr("src").indexOf("NoImage") == -1) {
                ChangeFeaturesFaceChip(event, ui, this, false);
            }
            if ($(".faceimg", chip).attr("src").indexOf("NoImage") != -1 && $("img", ui.draggable).attr("src").indexOf("NoImage") == -1) {
                ChangeFeaturesFaceChip(event, ui, this, true);
            }
        }
    });
}
