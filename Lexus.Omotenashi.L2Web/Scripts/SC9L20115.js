$.ajaxSetup({
    cache: false, // こいつを追加
});

/////////////////////////////////////////////////////////////////////////
// 変数
/////////////////////////////////////////////////////////////////////////
// Push通知受信時の処理内容を保持
var tutiSetting = new Object();

// 操作中フラグ
var isOperation = false;

// 操作中フラグ
var isDeleteFaceChip = false;

var task;

SC9L20115 = {
    CONST: {
        // Cookieのキー名称(表示対象ゲートカメラ)
        KEY_GATE_CAMERA: "EXCLUDED_GATE_CAMERA_LIST",

        // Cookieのキー名称(表示対象顔カメラ)
        KEY_FACE_CAMERA: "EXCLUDED_FACE_CAMERA_LIST",

        // ローディングアイコン種別：画面全体
        LOAD_TYPE_ALL: "1",

        // ローディングアイコン種別：来店通知エリア
        LOAD_TYPE_VISIT: "2",

        // ローディングアイコン種別：顔画像エリア
        LOAD_TYPE_FACE: "3",

        FG_RUIJIYOYAKU_Have:""
    },
    ACTIONS : {
        // 受付詳細を開く際の排他制御
        CAN_OPEN_DETAILS: "",
        // 来店通知チップ削除取消
        DELETE_CANCEL_VISITCHIP: "",
        // 来店通知チップ削除
        DELETE_VISITCHIP: "",
        // 顔写真削除
        FACECHIP_DELETE: "",
        // ゲートカメラ情報取得
        GET_GATECAMERAINFO: "",
        // 来店通知チップ非通知解除
        GET_FACECAMERAINFO: "",
        // 来店通知チップ非通知解除
        HITUTICANCEL_VISITCHIP: "",
        // 受付完了
        RECEPTION_COMPLETION: "",
        // アンドンエリアのリロード
        RELOAD_ANDON_AREA: "",
        // 顔認識エリアのリロード
        RELOAD_FACE_AREA: "",
        // 来店通知情報エリアのリロード
        RELOAD_NOTIFYVISIT_AREA: "",
        // 来店通知チップの検索
        SEARCH_RAITENCHIP: "",
        // 顔画像ドラッグ＆ドロップ
        UPDATE_FACEDRAG: "",
        // 顔画像ドラッグ＆ドロップ
        FACECHIP_NON_NOTIFY_SETTING: "",
        // 洗車待ち時間
        RELOAD_CAR_WASH_WAIT_TIME: "",
        // 戻り時間
        GET_MODORI_TIME: "",
        // 洗車予約をキャンセルするか判断
        IS_DELETE_CAR_WASH_RESERV: ""
    },
    SC9L20116ControllerPath: "/SC9L20116",
    SC9L20124ControllerPath: "/SC9L20124",
    SC9L20145ControllerPath: "/SC9L20145"
}

$(function () {

    // 初期表示処理
    init();
    
    /////////////////////////////////////////////////////////////////////////
    // 初期表示関連
    /////////////////////////////////////////////////////////////////////////
    
    // 初期表示処理
    function init() {   
        // 来店エリア更新
        ReloadChipArea("1", "", false);

        // アンドン更新
        ReloadAndonArea();

        // 顔認証更新
        ReloadFaceArea(false);

        // 洗車待ち時間更新
        ReloadCarWaitTime();

        // 通知ID毎の各エリアのリロード有無を設定
        tutiSetting['2100'] = "0,0,1,0,0,0,1";
        tutiSetting['2110'] = "0,0,1,0,0,0,1";
        tutiSetting['2120'] = "0,1,1,0,0,1,1";
        tutiSetting['2130'] = "0,0,1,0,0,1,1";
        tutiSetting['2140'] = "1,0,1,1,0,0,1";
        tutiSetting['2150'] = "0,1,1,1,1,1,1";
        tutiSetting['2160'] = "0,1,0,0,0,0,1";
        tutiSetting['2170'] = "0,0,1,0,0,1,1";
        tutiSetting['2180'] = "1,1,1,1,1,0,1";
        tutiSetting['2190'] = "0,1,1,0,0,1,1";
        tutiSetting['2200'] = "0,0,1,0,0,0,1";
        tutiSetting['2210'] = "0,0,1,0,0,0,1";
        tutiSetting['2220'] = "0,1,0,0,0,0,1";
        tutiSetting['2230'] = "0,0,1,1,0,0,1";
        tutiSetting['2240'] = "0,0,0,1,1,0,1";
        tutiSetting['2250'] = "0,0,0,1,1,0,1";
        tutiSetting['2260'] = "0,0,1,0,0,1,1";
        tutiSetting['2270'] = "0,1,0,0,0,0,1";
        tutiSetting['2280'] = "0,1,0,0,0,0,1";
        tutiSetting['2290'] = "0,1,0,0,0,0,1";
        tutiSetting['2320'] = "0,0,1,0,0,0,1";

        var GetCarWashWaitTime = function () {
            ReloadCarWaitTime();
        }

        //setInterval(GetCarWashWaitTime, 60000);
    }

    /////////////////////////////////////////////////////////////////////////
    // オーバーレイイベント
    /////////////////////////////////////////////////////////////////////////
    // オーバーレイ押下
    $("#overlay").on("click", function () {

        // ゲートカメラ設定画面
        if ($('#GateCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#GateCameraSetting').hide();
            $('#overlay').hide();
        }

        // 顔カメラ設定画面
        if ($('#FaceCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#FaceCameraSetting').hide();
            $('#overlay').hide();
        }

        // 非通知表示設定画面
        if ($('#POPUP_SC9L20124').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L20124ClosePopUp();
        }

        // 受付詳細画面
        if ($('#POPUP_SC9L20116').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L20116ClosePopUp();
        }

        // 顧客車両検索画面
        if ($('#POPUP_SC9L00402').is(':visible')) {
            $('#overlay').hide();
            // 表示中の場合は閉じる
            SC9L00402.Hide();
        }

        // 非通知設定管理(顔認証)
        if ($('#POPUP_SC9L20145').is(':visible')) {
            $('#overlay').hide();
            // 表示中の場合は閉じる
            SC9L20145ClosePopUp();
        }

        // 非通知設定管理(顔認証)
        if ($('#POPUP_SC9L20117').is(':visible')) {
            $('#overlay').hide();
            // 表示中の場合は閉じる
            SC9L20117.Hide();
        }
    });

    /////////////////////////////////////////////////////////////////////////
    // 管理ボタン操作イベント
    /////////////////////////////////////////////////////////////////////////
    // 来店チップ作成ボタン押下
    $(document).on("click", "#MngBtnAdd", function () {

        $('#divLoadingIcon').show();

        SC9L00402.Show("1",
            function () {
                $('#divLoadingIcon').hide();
                $('#overlay').show();
            },
            function (cstId, vclId) {
                $('#overlay').hide();

                // エリア更新
                ReloadAll();
            },
            function () {
                $('#overlay').hide();

                // エリア更新
                ReloadAll();
            });
    });

    //洗車待ち時間表示
    $(document).on("click", "#MngBtnCarWash", function () {

        $('#divLoadingIcon').show();

        SC9L20117.Show(function () {
            $('#divLoadingIcon').hide();
            $('#overlay').show();
        },
            function () {
                $('#overlay').hide();

                // エリア更新
                ReloadAll();
            });
    });

    /////////////////////////////////////////////////////////////////////////
    // 検索エリア操作イベント
    /////////////////////////////////////////////////////////////////////////
    // 検索ボタン押下
    $("#SeachBtn").on("click", function () {

        if (isOperation) {
            return;
        }

        if ($("#SeachText").val() == "") {
            return;
        }

        isOperation = true;

        // タブの検索CSSを削除
        $(".tabHeader.seach").removeClass("seach");

        // ゲートカメラ情報取得
        var gkList = GetDispGateCameraInfo();

        // 来店通知リスト取得
        var postParam = {
            cameraList: gkList,
            searchType: $("#SeachTypeSel").val(),
            searchValue: $("#SeachText").val()
        };

        L2Common.executePost(
            SC9L20115.ACTIONS.SEARCH_RAITENCHIP,
            postParam
        ).done(function (data) {

            var selectTub = $(".tabHeader.active").data("idx") + "";

            if (data != "") {
                var areaList = data.split(",");
                for (var i = 0; i < areaList.length; i++) {
                    if (areaList[i] != selectTub) {
                        $("[data-idx='" + areaList[i] + "']").addClass("seach");
                    }
                }
            }

            ReloadChipArea(selectTub, "", false);
        }).fail(function (data) {

            alert(data);
        }).always(function (data) {
        });
    });

    // クリアボタン押下
    $("#SeachClearBtn").on("click", function () {

        // 検索条件を初期化
        $("#SeachTypeSel").val("1");
        $('#SeachText').val("");

        // タブの検索CSSを削除
        $(".tabHeader.seach").removeClass("seach");

        // 来店エリア更新
        isOperation = true;
        ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);
    });

    /////////////////////////////////////////////////////////////////////////
    // 設定ボタン操作イベント
    /////////////////////////////////////////////////////////////////////////
    // カメラ設定ボタン押下
    $("#CameraSettingBtn").on("click", function () {
        if ($('#GateCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#GateCameraSetting').hide();
            $('#overlay').hide();
        }
        else
        {
            // ゲートカメラ情報取得
            var gkList = GetDispGateCameraInfo();

            // アンドン情報取得        
            var postParam = {
                cameraList: gkList
            };

            L2Common.executePost(
                SC9L20115.ACTIONS.GET_GATECAMERAINFO,
                postParam
            ).done(function (data) {
                $("#GateCameraSetting").html(data);
                $("#GateCameraSetting").show();
                $('#overlay').show();
            });
        }
    });

    //顔カメラ設定ボタン押下
    $("#FaceCameraSettingBtn").on("click", function () {
        if ($('#FaceCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#FaceCameraSetting').hide();
            $('#overlay').hide();
        }
        else {
            // 顔カメラ情報取得
            var gkList = GetDispFaceCameraInfo();

            // アンドン情報取得        
            var postParam = {
                cameraList: gkList
            };

            L2Common.executePost(
                SC9L20115.ACTIONS.GET_FACECAMERAINFO,
                postParam
            ).done(function (data) {
                $("#FaceCameraSetting").html(data);
                $("#FaceCameraSetting").show();
                $('#overlay').show();
            });
        }
    });

    // 登録ボタン押下(カメラ設定)
    $(document).on("click", "#CameraRegistBtn", function () {

        var cameraList = "";

        var isfast = true;
        $("#GateCameraSetting .settingChkBox").each(function (i, elem) {
            if (!$(elem).is(":checked")) {
                var per = $(elem).parents('.settingChip').find(".CdGcamera").val();

                if (isfast) {
                    cameraList = cameraList + per;
                    isfast = false;
                }
                else
                {
                    cameraList = cameraList + ',' + per;
                }
            }
        });

        // cookieへ保持
        $.cookie(SC9L20115.CONST.KEY_GATE_CAMERA, cameraList, { expires: 3000 });

        $("#GateCameraSetting").hide();
        $('#overlay').hide();

        // 来店エリア更新
        ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);
    });

    /////////////////////////////////////////////////////////////////////////
    $(document).on("click", "#FaceCameraRegistBtn", function () {

        var cameraList = "";

        var isfast = true;
        $("#FaceCameraSetting .settingChkBox").each(function (i, elem) {
            if (!$(elem).is(":checked")) {
                var per = $(elem).parents('.settingChip').find(".CdGcamera").val();

                if (isfast) {
                    cameraList = cameraList + per;
                    isfast = false;
                }
                else {
                    cameraList = cameraList + ',' + per;
                }
            }
        });

        // cookieへ保持
        $.cookie(SC9L20115.CONST.KEY_FACE_CAMERA, cameraList, { expires: 3000 });

        $("#FaceCameraSetting").hide();
        $('#overlay').hide();

        // 顔認証更新
        ReloadFaceArea(false);
    });

    /////////////////////////////////////////////////////////////////////////
    // 来店通知チップ表示エリア
    /////////////////////////////////////////////////////////////////////////
    // タブ選択
    $(".tabHeader").on("click", function (aEvent) {
        if ($(this).hasClass("active")) {
            return;
        }

        isOperation = true;

        // 現在表示中のエリアを非表示にする
        var nowShowArea = $("[data-detail='" + $(".tabHeader.active").data("idx") + "']");
        nowShowArea.hide();
        nowShowArea.html("");

        // 選択されたエリアを表示する。
        $(".tabHeader.active").removeClass("active").removeClass("seach").removeClass("newNotified");

        $(this).removeClass("active").removeClass("seach").removeClass("newNotified");
        $(this).addClass("active");
        var idx = $(this).data("idx");
        $("[data-detail='" + idx + "']").show();

        // カメラ設定ボタンの表示切替
        if (idx == 1) {
            $("#CameraSettingBtn").show();
        }
        else {
            $("#CameraSettingBtn").hide();
        }

        // 非同期更新処理
        ReloadChipArea(idx + '', "");
    });

    // 待ち/外出押下
    $(document).on("click", ".mokutekiTub", function () {
        var parent = $(this).parents(".visPurposeArea");
        $(parent).find(".mokutekiTub").removeClass("active");
        $(this).addClass("active");

        // 戻り時間の設定
        var targetChip = $(this).parents(".visitChip");
        GetModoriTime(targetChip);
    });

    // 来店目的変更
    $(document).on("change", ".visitPurposeSel", function () {

        // 戻り時間の設定
        var targetChip = $(this).parents(".visitChip");
        GetModoriTime(targetChip);
    });

    // お客様名押下
    $(document).on("click", "[class*='visCstName']", function () {
        if ($(this).hasClass("visCstName-Company")) {
            $(this).removeClass("visCstName-Company").addClass("visCstName-Person");
            $(this).find(".meigimei").hide();
            $(this).find(".siyomei").show();
        } else {
            $(this).removeClass("visCstName-Person").addClass("visCstName-Company");
            $(this).find(".meigimei").show();
            $(this).find(".siyomei").hide();
        }
    });

    // 受付完了ボタン押下
    $(document).on("click", ".finshBtn", function () {
        var targetChip = $(this).parents(".visitChip");

        // 来店目的の選択チェック
        var mokutekiCd = $(targetChip).find(".visitPurposeSel").val();
        if (mokutekiCd == "00")
        {
            alert($("#MSG20115009").val());
            return;
        }

        // 待ち・外出区分の選択チェック
        var matiazuAct = $(targetChip).find(".mokutekiTub.active");
        if (matiazuAct.length == 0) {
            alert($("#MSG20115012").val());
            return;
        }

        if ($("#item_FgRuijiyoyaku", targetChip).val() == SC9L20115.CONST.FG_RUIJIYOYAKU_Have) {
            if ($("input[name='cstNameRdo']:checked", targetChip).length == 0) {
                alert($("#MSG20115010").val());
                return;
            }
        }

        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        isOperation = true;

        // パラメータ作成

        var postParam = {
            RaitenTutiId: $(targetChip).find("#RaitenTutiId").val(),
            KokyakuId: $(targetChip).find("#KokyakuId").val(),
            SyaryoId: $(targetChip).find("#SyaryoId").val(),
            CameraCode: $(targetChip).find("#GCameraCode").val(),
            RaitenMokutekiCd: $(targetChip).find(".visitPurposeSel").val(),
            RaitenMokutekiName: $(targetChip).find(".visitPurposeSel option:selected").text(),
            MatiAzukariKbn: $(targetChip).find(".mokutekiTub.active").data("matiazukbn"),
            ModoriDate: $(targetChip).find(".hkYoteiDate").val(),
            ModoriTime: $(targetChip).find(".hkYoteiTime").val(),
            RaitenMokutekiKbn: $(targetChip).find(".visitPurposeSel option:selected").data("kbmokuteki"),
            YoteiFlg: $(targetChip).find("#YoyokuFlg").val(),
            FgRuijiyoyaku: $(targetChip).find("#FgRuijiyoyaku").val(),
            YoyakuCd: $(targetChip).find("input[type='radio']:checked").data("yoyakucd")
        };

        L2Common.executePost(
            SC9L20115.ACTIONS.RECEPTION_COMPLETION,
            postParam
        ).done(function (data) {
            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);
            }

            // 来店エリア更新
            ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

            // アンドンエリア更新
            ReloadAndonArea();

        }).fail(function (data) {

        }).always(function (data) {

        });
    });

    // 詳細ボタン押下
    $(document).on("click", ".detailBtn", function () {

        isOperation = true;

        // パラメータ作成
        var targetChip = $(this).parents(".visitChip");
        var RaitenTutiId = $(targetChip).find("#RaitenTutiId").val();
        var DispArea = $(".tabHeader.active").data("idx") + "";

        var postParam = {
            areaCode: DispArea,
            RaitenTutiId: RaitenTutiId,
            RaitenMokutekiCd: $(targetChip).find(".visitPurposeSel").val(),
            RaitenMokutekiName: $(targetChip).find(".visitPurposeSel option:selected").text(),
            MatiAzukariKbn: $(targetChip).find(".mokutekiTub.active").data("matiazukbn"),
            ModoriDate: $(targetChip).find(".hkYoteiDate").val(),
            ModoriTime: $(targetChip).find(".hkYoteiTime").val(),
            FgRuijiyoyaku: $(targetChip).find("#FgRuijiyoyaku").val(),
            YoyakuCd: $("input[name='cstNameRdo']:checked", targetChip).data("yoyakucd")
        };

        L2Common.executePost(
            SC9L20115.ACTIONS.CAN_OPEN_DETAILS,
            postParam
        ).done(function (data) {
            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);

                // 来店エリア更新
                ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);
            }
            else
            {
                // 受付詳細表示
                OpenReceptionDetail(targetChip);
            }
        });
    });

    // 削除ボタン押下
    $(document).on("click", ".delete", function () {

        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        isOperation = true;

        var targetChip = $(this).parents(".visitChip");

        L2Common.executePost(
            SC9L20115.ACTIONS.IS_DELETE_CAR_WASH_RESERV,
            {
                cdRtt: $(targetChip).find("#RaitenTutiId").val()
            }
        ).done(function (data) {
            var isDelete = true;
            if (data.Result == "TURE") {
                myRet = confirm($("#MSG20115011").val());
                if (myRet == false) {
                    CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
                    isOperation = false;
                    isDelete = false;
                }
            }

            if (isDelete) {
                // パラメータ作成
                var postParam = {
                    RaitenTutiId: $(targetChip).find("#RaitenTutiId").val(),
                    CameraCode: $(targetChip).find("#GCameraCode").val(),
                    KokyakuId: $(targetChip).find("#KokyakuId").val()
                };

                L2Common.executePost(
                    SC9L20115.ACTIONS.DELETE_VISITCHIP,
                    postParam
                ).done(function (data) {
                    if (data.ResultCode != "0") {
                        // 異常終了時
                        ShowMessage(data.Message);
                    }

                    // 来店エリア更新
                    ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

                    // 顔画像エリア更新
                    ReloadFaceArea(false);

                    // 洗車待ち時間更新
                    ReloadCarWaitTime();

                }).fail(function (data) {
                    ShowMessage(data.Message);
                });
            }
        });
    });

    // 非通知ボタン押下
    $(document).on("click", ".stop", function () {

        var targetChip = $(this).parents(".visitChip");

        // 洗車の場合
        L2Common.executePost(
            SC9L20115.ACTIONS.IS_DELETE_CAR_WASH_RESERV,
            {
                cdRtt: $(targetChip).find("#RaitenTutiId").val()
            }
        ).done(function(data) {
            var isDelete = true;
            if (data.Result == "TURE") {
                myRet = confirm($("#MSG20115011").val());
                if (myRet == false) {
                    CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
                    isOperation = false;
                    isDelete = false;
                }
            }
            if (isDelete) {
                // パラメータ作成
                var RaitenTutiId = $(targetChip).find("#RaitenTutiId").val();

                var frame = $('<iframe id="POPUP_SC9L20124" class="popup" src="' +
                    SC9L20115.SC9L20124ControllerPath +
                    '/Index?NotifyVisitId=' +
                    RaitenTutiId +
                    '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

                $("#mainArea").append(frame);
                $('#divLoadingIcon').show();

                frame.load(function() {
                    $('#divLoadingIcon').hide();
                    $('#overlay').show();
                    $(this).show();
                });
            }
        });
    });

    // 削除解除ボタン押下
    $(document).on("click", ".deleteCancel", function () {

        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        isOperation = true;

        // パラメータ作成
        var targetChip = $(this).parents(".visitChip");

        var postParam = {
            RaitenTutiId: $(targetChip).find("#RaitenTutiId").val(),
            CameraCode: $(targetChip).find("#GCameraCode").val(),
            KokyakuId: $(targetChip).find("#KokyakuId").val()
        };

        L2Common.executePost(
            SC9L20115.ACTIONS.DELETE_CANCEL_VISITCHIP,
            postParam
        ).done(function (data) {
            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);
            }

            // 来店エリア更新
            ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

        }).fail(function (data) {
            ShowMessage(data.Message);
        });
    });

    // 非通知解除ボタン押下
    $(document).on("click", ".hitutiCancel", function () {

        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        isOperation = true;

        // パラメータ作成
        var targetChip = $(this).parents(".visitChip");

        var postParam = {
            RaitenTutiId: $(targetChip).find("#RaitenTutiId").val(),
            HtSyaryoId: $(targetChip).find("#HtSyaryoId").val(),
            CameraCode: $(targetChip).find("#GCameraCode").val(),
            KokyakuId: $(targetChip).find("#KokyakuId").val()
        };

        L2Common.executePost(
            SC9L20115.ACTIONS.HITUTICANCEL_VISITCHIP,
            postParam
        ).done(function (data) {
            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);
            }

            // 来店エリア更新
            ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

        }).fail(function (data) {
            ShowMessage(data.Message);
        }).always(function (data) {

        });
    });

    // 戻り日付変更
    $(document).on("change", ".hkYoteiDateActive", function () {
        var inputData = $(this).val();
        var date = new Date();
        var nowDate = ('00' + (date.getMonth() + 1)).slice(-2) + "/" + ('00' + (date.getDate())).slice(-2);

        var timeInput = $(this).parents(".visPurposeArea").find(".hkYoteiTime");
        if (inputData == nowDate)
        {
            // 選択されて日付が本日の場合、戻り時間の表示を現在時刻以降にする
            OC9L00221.setTimebox(timeInput, $("#ModoriTimeInterval").val(), true);
        }
        else
        {
            // 選択されて日付が本日以外の場合、戻り時間の表示を全部にする
            OC9L00221.setTimebox(timeInput, $("#ModoriTimeInterval").val(), false);
        }
    });

    /////////////////////////////////////////////////////////////////////////
    // 顔認証エリア
    /////////////////////////////////////////////////////////////////////////
    $('#raitenKbn').change(function () {
        // 顔認証更新
        ReloadFaceArea(false);
    });

    //顔非通知設定ボタンへの顔画像チップdroppableイベント
    $(".faceChipNonNotifyBtn").droppable({
        accept: ".faceChip",
        tolerance: "touch",
        classes: {
            "ui-droppable-hover": "draggableIn"
        },
        drop: function (event, ui) {
            FaceDragNonNotifySettingBtn($("#KaoTutiId", ui.draggable).val());
        }
    });

    // 削除押下
    $(document).on("mousedown", ".faceChipDelImg", function () {

        // パラメータ作成
        var targetChip = $(this).parents(".faceChip");

        FaceDragDeleteBtn(targetChip.find("#KaoTutiId").val());
    });

    // 非通知ボタン押下
    $(document).on("click", ".faceChipNonNotifyListBtn", function () {

        // パラメータ作成
        var targetChip = $(this).parents(".visitChip");
        var RaitenTutiId = $(targetChip).find("#RaitenTutiId").val();

        var frame = $('<iframe id="POPUP_SC9L20145" class="popup" src="' + SC9L20115.SC9L20145ControllerPath + '/Index" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

        $("#mainArea").append(frame);
        $('#divLoadingIcon').show();

        frame.load(function () {
            $('#divLoadingIcon').hide();
            $('#overlay').show();
            $(this).show();
        });

    });
});

// チャイム
var audio = new Audio("../Sound/003.mp3");

/////////////////////////////////////////////////////////////////////////
// 画面操作関連
/////////////////////////////////////////////////////////////////////////
// 顔写真ドラッグ処理(来店通知チップ)
function FaceDragVisitChip(kaoTutiId, raitenTutiId, kokyakuId, useKokyakuId, cameraCode) {

    // ロードアイコン表示
    OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
    OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    isOperation = true;

    var postParam = {
        KaoTutiId: kaoTutiId,
        RaitenTutiId: raitenTutiId,
        KokyakuId: kokyakuId,
        UseKokyakuId: useKokyakuId,
        CameraCode: cameraCode,
        DropChipArea: $(".tabHeader.active").data("idx") + ""
    };

    L2Common.executePost(
        SC9L20115.ACTIONS.UPDATE_FACEDRAG,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            // 異常終了時
            ShowMessage(data.Message);
        }

        // 来店エリア更新
        ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

        // 顔エリア更新
        ReloadFaceArea(false);
    }).fail(function (data) {
        ShowMessage(data.Message);

    }).always(function (data) {

    });
}

// 顔写真ドラッグ処理(削除ボタン)
function FaceDragDeleteBtn(kaoTutiId) {

    // ロードアイコン表示
    OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    isOperation = true;

    var postParam = {
        KaoTutiId: kaoTutiId
    };

    L2Common.executePost(
        SC9L20115.ACTIONS.FACECHIP_DELETE,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            // 異常終了時
            ShowMessage(data.Message);
        }

        // 顔エリア更新
        ReloadFaceArea(false);
    }).fail(function (data) {
    }).always(function (data) {
    });
}

// 顔写真ドラッグ処理(非通知ボタン)
function FaceDragNonNotifySettingBtn(kaoTutiId) {

    // ロードアイコン表示
    OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    isOperation = true;

    var postParam = {
        KaoTutiId: kaoTutiId
    };

    L2Common.executePost(
        SC9L20115.ACTIONS.FACECHIP_NON_NOTIFY_SETTING,
        postParam
    ).done(function (data) {
        if (data.ResultCode != "0") {
            // 異常終了時
            ShowMessage(data.Message);
        }

        // 顔エリア更新
        ReloadFaceArea(false);
    }).fail(function (data) {
    }).always(function (data) {
    });
}

// 受付詳細表示
function OpenReceptionDetail(targetChip)
{
    // パラメータ作成
    var KaisyaCode = $(targetChip).find("#KaisyaCode").val();
    var TenpoCode = $(targetChip).find("#TenpoCode").val();
    var RaitenTutiId = $(targetChip).find("#RaitenTutiId").val();
    var RaitenMokutekiCode = $(targetChip).find(".visitPurposeSel").val();
    var RaitenMokutekiName = $(targetChip).find(".visitPurposeSel option:selected").text();
    var MatiGaisyutuKbn = $(targetChip).find(".mokutekiTub.active").data("matiazukbn");
    var ModoriDate = $(targetChip).find(".hkYoteiDate").val();
    var ModoriTime = $(targetChip).find(".hkYoteiTime").val();
    var DisplayType = "";

    var selecttab = $(".tabHeader.active").data("idx") + "";
    if (selecttab == "1") {
        DisplayType = "0";
    }
    else {
        DisplayType = "1";
    }

    var frame =
        $('<iframe id="POPUP_SC9L20116" class="popup" src="' + SC9L20115.SC9L20116ControllerPath + '/Index?KaisyaCode=' + KaisyaCode
            + '&TenpoCode=' + TenpoCode
            + '&RaitenTutiId=' + RaitenTutiId
            + '&RaitenMokutekiCode=' + RaitenMokutekiCode
            + '&RaitenMokutekiName=' + RaitenMokutekiName
            + '&MatiGaisyutuKbn=' + MatiGaisyutuKbn
            + '&ModoriDate=' + ModoriDate
            + '&ModoriTime=' + ModoriTime
            + '&DisplayType=' + DisplayType
            + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

    $("#mainArea").append(frame);
    $('#divLoadingIcon').show();

    frame.load(function () {
        $('#overlay').show();
        $(this).show();
    });
}

/////////////////////////////////////////////////////////////////////////
// エリア更新関連
/////////////////////////////////////////////////////////////////////////
// 来店通知チップ非同期更新
function ReloadChipArea(areaType, cameraCode, isDispLoading) {

    var updateTag = null;
    var gkList = [];
    switch (areaType) {
        case '1':
            updateTag = $("#VisitListArea");
            // ゲートカメラ情報取得
            gkList = GetDispGateCameraInfo();
            break;
        case '2':
            updateTag = $("#StoreListArea");
            break;
        case '3':
            updateTag = $("#ClosedListArea");
            break;
        case '4':
            updateTag = $("#DeleteListArea");
            break;
    }

    // 来店タブを更新する場合は、表示対象のゲートカメラかどうかチェックする
    if (IsNotDisplayed(gkList, cameraCode)) {
        return;
    }

    // ローディングアイコン
    if (!isDispLoading) {
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
    }


    var param = {
        areaCode: areaType,
        cameraList: gkList,
        searchType: $("#SeachTypeSel").val(),
        searchValue: $("#SeachText").val()
    }

    // 来店通知リスト取得
    L2Common.executePost(
        SC9L20115.ACTIONS.RELOAD_NOTIFYVISIT_AREA,
        param
    ).done(function (data) {
        updateTag.html(data);
    }).fail(function () {

    }).always(function() {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
    });
}

// アンドン非同期更新
function ReloadAndonArea() {

    // アンドン情報取得      
    L2Common.executePost(
        SC9L20115.ACTIONS.RELOAD_ANDON_AREA,
        null
    ).done(function (data) {
        $("#VisitNotifyAndonArea").html(data);
    });
}

// 顔情報エリア非同期更新
function ReloadFaceArea(isDispLoading) {

    // ローディングアイコン
    if (!isDispLoading) {
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    }

    // 顔情報エリア情報取得        
    var postParam = {
        timeType: $("#raitenKbn").val(),
        cameraList: GetDispFaceCameraInfo()
    };

    L2Common.executePost(
        SC9L20115.ACTIONS.RELOAD_FACE_AREA,
        postParam
    ).done(function (data) {
        $("#FaceListArea").html(data);
    }).fail(function (data) {
    }).always(function (data) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    });

    //グループ顔ポップアップ閉じる
    $(".FacePopup").remove();
}

function ReloadFaceAreaForPushReload(isDispLoading) {

    if ($(".FacePopup").length != 0) {
        setTimeout(function () {
            ReloadFaceAreaForPushReload(isDispLoading);
        }, 100);
        return false;
    }

    ReloadFaceArea(isDispLoading);
}

// 全エリアのリロード処理
function ReloadAll()
{
    // 来店エリア更新
    ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

    // 顔画像エリア更新
    ReloadFaceArea(false);

    // アンドンエリアの更新
    ReloadAndonArea();

    // 洗車待ち時間更新
    ReloadCarWaitTime();
}

// cookieに保持している表示対象のゲートカメラ情報を取得する
function GetDispGateCameraInfo() {

    var camera = $.cookie(SC9L20115.CONST.KEY_GATE_CAMERA);

    if (camera == null || camera == "") {
        return [];
    }

    return camera.split(",");
}

// cookieに保持している表示対象の顔カメラ情報を取得する
function GetDispFaceCameraInfo() {

    var camera = $.cookie(SC9L20115.CONST.KEY_FACE_CAMERA);

    if (camera == null || camera == "") {
        return [];
    }

    return camera.split(",");
}

// 表示除外カメラコードか判断
function IsNotDisplayed(gkList, cameraCode) {

    if (cameraCode == "" || cameraCode == null) {
        return false;
    }

    for (var i = 0; i < gkList.length; i++) {
        if (gkList[i] == cameraCode) {
            return true;
        }
    }

    return false;
}

// 洗車待ち時間非同期更新
function ReloadCarWaitTime() {
    // アンドン情報取得      
    L2Common.executePost(
        SC9L20115.ACTIONS.RELOAD_CAR_WASH_WAIT_TIME,
        null
    ).done(function (data) {
        $('#CarWashWaitTime').html(data.WaitTimeMin);
        $('#hdnCarWashTime').val(data.WaitTime);
    });
}

// 戻り予定時間の取得
function GetModoriTime(targetChip) {

    // 予約有の場合は処理しない
    if ($(targetChip).find("#YoyokuFlg").val() == "1") {
        return;
    }

    var matiazuAct = $(targetChip).find(".mokutekiTub.active");
    if (matiazuAct.length == 0) {
        return;
    }

    var mokutekiCd = $(targetChip).find(".visitPurposeSel option:selected").data("kbmokuteki");
    var matiazukbn = $(targetChip).find(".mokutekiTub.active").data("matiazukbn");

    // 来店目的分類が"1"サービス 又は "2"洗車の場合
    if (mokutekiCd == "1" || mokutekiCd == "2")
    {
        // 待ち/外出区分により「戻り予定日」「戻り予定時間」の活性・非活性を切り替える
        if (matiazukbn == "1") {
            $(targetChip).find(".hkYoteiDate").prop('disabled', true);
            $(targetChip).find(".hkYoteiTime").prop('disabled', true);
        }
        else {
            $(targetChip).find(".hkYoteiDate").prop('disabled', false);
            $(targetChip).find(".hkYoteiTime").prop('disabled', false);
        }

        // 戻り予定日時を取得する
        var postParam = {
            RaitenTutiId: $(targetChip).find("#RaitenTutiId").val(),
            KokyakuId: $(targetChip).find("#KokyakuId").val(),
            SyaryoId: $(targetChip).find("#SyaryoId").val(),
            RaitenMokutekiCd: $(targetChip).find(".visitPurposeSel").val(),
            RaitenMokutekiName: $(targetChip).find(".visitPurposeSel option:selected").text(),
            MatiAzukariKbn: $(targetChip).find(".mokutekiTub.active").data("matiazukbn")
        };

        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        isOperation = true;

        L2Common.executePost(
            SC9L20115.ACTIONS.GET_MODORI_TIME,
            postParam
        ).done(function (data) {
            if (data.ResultCode == "0")
            {
                $(targetChip).find("#NoWash").val(data.WashNo);
                $(targetChip).find(".hkYoteiDate").val(data.ModoriDate);
                $(targetChip).find(".hkYoteiTime").val(data.ModoriTime);
            }

            // 来店エリア更新
            ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);

            // 洗車待ち時間更新
            ReloadCarWaitTime();
        });
    }
    else
    {
        $(targetChip).find(".hkYoteiDate").prop('disabled', false);
        $(targetChip).find(".hkYoteiTime").prop('disabled', false);
    }
}

/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
// Push受信
function ReceiveXML(aXmlDocument){
    
    // 画面操作中は処理しない
    if (isOperation) {
        return;
    }

    var xml = null;
    try
    {
        // jQueryオブジェクトに変換
        xml = $.parseXML(aXmlDocument);

        var tutiId = "";
        var cameraCode = "";
        if ($(xml) != null && $(xml).length > 0) {

            tutiId = $(xml).find("TutiID").text();

            $(xml).find("item").each(function (i, elem) {
                var key = $(elem).find("key").text();
                if (key === "CAMERACODE") {
                    cameraCode = $(elem).find("value").text();
                }
            });
        }

        cameraCode = cameraCode.replace(/^\s+|\s+$/g, "");

        // 通知IDによって処理を振り分ける
        if (tutiId != "") {
            PushReload(tutiId, cameraCode);
        }
    }
    catch (e)
    {
        // パースできない場合は終了
        return;
    }
}

// Push受信リロード処理
function PushReload(tutiId, cameraCode) {

    // リロード対象を取得する
    var setting = tutiSetting[tutiId];

    // 取得できない場合処理しない。
    if (setting == null || setting == "") {
        return;
    }

    var setList = setting.split(",");
    
    // アンドンを更新する場合
    if (setList[0] == "1") {
        ReloadAndonArea();
    }

    // 顔認識エリアを更新する場合
    if (setList[1] == "1") {
        ReloadFaceAreaForPushReload(true);
    }

    // 現在選択中の来店通知タブを取得
    var selectTub = $(".tabHeader.active").data("idx") + "";

    // 「来店」タブ更新
    var gkList = GetDispGateCameraInfo();
    if (setList[2] == "1" && selectTub == "1") {
        ReloadChipArea("1", cameraCode, true);
        if (tutiId == "2100" && !IsNotDisplayed(gkList, cameraCode)) {
            audio.play();
        }
    }
    else if (setList[2] == "1" && selectTub != "1") {
        if (tutiId == "2100" && !IsNotDisplayed(gkList, cameraCode)) {
            audio.play()
            $("#VisitListAreaTab").addClass("newNotified");
        }
    }

    // 「店内」タブ更新
    if (setList[3] == "1" && selectTub == "2") {
        ReloadChipArea("2", cameraCode, true);
    }

    // 「退店」タブ更新
    if (setList[4] == "1" && selectTub == "3") {
        ReloadChipArea("3", cameraCode, true);
    }

    // 「来店」タブ更新
    if (setList[5] == "1" && selectTub == "4") {
        ReloadChipArea("4", cameraCode, true);
    }

    // 洗車待ち時間更新
    if (setList[6] == "1") {
        ReloadCarWaitTime();
    }
}

/////////////////////////////////////////////////////////////////////////
// ローディングアイコン制御関連
/////////////////////////////////////////////////////////////////////////
// ローディングアイコン表示
function OpenLoadingIcon(dispAreaType) {

    switch (dispAreaType) {
        case SC9L20115.CONST.LOAD_TYPE_ALL:
            $("#divLoadingIcon").show();
            break;
        case SC9L20115.CONST.LOAD_TYPE_VISIT:
            $("#visitListLoading").show();
            break;
        case SC9L20115.CONST.LOAD_TYPE_FACE:
            $("#faceListLoading").show();
            break;
        default:
            break;
    }
}

// ローディングアイコン非表示
function CloseLoadingIcon(dispAreaType) {
    switch (dispAreaType) {
        case SC9L20115.CONST.LOAD_TYPE_ALL:
            $("#divLoadingIcon").hide();
            break;
        case SC9L20115.CONST.LOAD_TYPE_VISIT:
            $("#visitListLoading").hide();
            break;
        case SC9L20115.CONST.LOAD_TYPE_FACE:
            $("#faceListLoading").hide();
            break;
        default:
            break;
    }

    // ローディングアイコンがすべて非表示になった場合、操作中フラグを落とす
    if ($('#divLoadingIcon').is(':hidden') && $('#visitListLoading').is(':hidden') && $('#faceListLoading').is(':hidden')) {
        isOperation = false;
    }
}

/////////////////////////////////////////////////////////////////////////
// メッセージ関連処理
/////////////////////////////////////////////////////////////////////////
function ShowMessage(message) {

    // ロードアイコン削除
    CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
    CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
    CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);

    // Message表示
    alert(message);
}

/////////////////////////////////////////////////////////////////////////
// PopUp画面との連携メソッド
/////////////////////////////////////////////////////////////////////////
// SC9L20124 非通知追加確認画面クローズ
function SC9L20124ClosePopUp() {

    // iFrameを非表示
    CommonColsePopUp($("#POPUP_SC9L20124"));

    // エリア更新
    ReloadAll();
}

// SC9L20115 受付詳細画面クローズ
function SC9L20116ClosePopUp() {

    // iFrameを非表示
    CommonColsePopUp($("#POPUP_SC9L20116"));

    // エリア更新
    ReloadAll();
}

// SC9L20145_非通知設定管理(顔認証)画面クローズ
function SC9L20145ClosePopUp() {

    // iFrameを非表示
    CommonColsePopUp($("#POPUP_SC9L20145"));

    // エリア更新
    ReloadAll();
}

function CommonColsePopUp(iframe) {

    // iFrameを非表示
    iframe.hide();

    // オーバーレイ非表示
    $('#overlay').hide();

    // iFrameを削除する前にフォーカスを移動
    $('#SeachText').focus();

    // iFrameを削除
    setTimeout(function () {
        iframe.remove();
    }, 1000);
}

//来店通知チップの顧客検索ボタン押下
function ShowSC9L00402Popup() {

    $('#divLoadingIcon').show();

    SC9L00402.Show("1",
        function () {
            $('#divLoadingIcon').hide();
            $('#overlay').show();
        },
        function (cstId, vclId) {
            $('#overlay').hide();
            // 来店エリア更新
            ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);
        },
        function () {
            $('#overlay').hide();
            // 来店エリア更新
            ReloadChipArea($(".tabHeader.active").data("idx") + "", "", false);
        });
}
