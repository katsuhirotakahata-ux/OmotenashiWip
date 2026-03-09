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

// 選択中の顔画像リスト
var selectFaceChipList = [];

// 選択中の来店目的リスト
var selectVisitPurposeList = [];

// ドラッグ中の来店チップの来店通知ID
var selectVisitChipCdRtt = null;

// ドラッグ中の来店チップの顧客ID
var selectVisitChipCdCstmr = null;

// ドラッグ中の来店チップの予約ID
var selectVisitChipCdYoyaku = null;

// 操作中フラグ
var isPortalOpen = false;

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

        // SessionStorageのキー名称(来店目的追加リスト)
        KEY_ADD_VISIT_PURPOSE_CHIPS: "ADD_VISIT_PURPOSE_CHIPS",

        // 来店目的(洗車)
        CD_MOKUTEKI_CAR_WASH: "",

        // 来店目的(サービス飛び込み)
        CD_MOKUTEKI_WAARK_IN: "",

        // HurryUp!表示までの時間(単位:秒)
        HURRY_UP_DISPLAY_TIME: 10
    },
    ACTIONS: {
        //CreateNew
        CREATE_NEW: "",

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

        // 受付完了
        RECEPTION_COMPLETION: "",

        // アンドンエリアのリロード
        RELOAD_ANDON_AREA: "",

        // 顔認識エリアのリロード
        RELOAD_FACE_AREA: "",

        // 来店通知情報エリアのリロード
        RELOAD_NOTIFYVISIT_AREA: "",

        // 顔画像ドラッグ＆ドロップ
        FACECHIP_NON_NOTIFY_SETTING: "",

        // 洗車待ち時間
        RELOAD_CAR_WASH_WAIT_TIME: "",

        // 洗車予約をキャンセルするか判断
        IS_DELETE_CAR_WASH_RESERV: "",

        // 削除リスト取得処理
        GET_DELETE_LIST: "",

        // 店内エリアのリロード
        RELOAD_INSTORE_AREA: "",

        // 来店通知チップへの顔画像・来店目的ドロップ処理
        DROP_VISIT_CHIP: "",

        // 来店通知チップへの来店チップドロップ処理
        COMBINE_DROP_VISIT_CHIP: "",

        // 来店履歴リスト取得処理
        GET_VIS_HISTORY_LIST: "",

        // 顔グループリスト取得
        GET_FACE_GROUP_LIST: "",

        // 顔グループ優先表示設定
        SET_FACE_DISP_PRIORITY: "",

        //予約候補リスト取得
        GET_OPTION_RESERVATION_LIST: "",

        //紐づけ解除処理
        INIT_RAITENTUTI: "",

        //選択した予約候補を来店チップに反映
        REFLECTION_OPTION_RESERVATION: ""
    },
    SC9L20116ControllerPath: "/SC9L20116",
    SC9L20124ControllerPath: "/SC9L20124",
    SC9L20125ControllerPath: "/SC9L20125",
    SC9L20145ControllerPath: "/SC9L20145",
    CustomerList: null,
    SC9L20118ControllerPath: "/SC9L20118",
    PushSoundFilePath: "../Sound/003.mp3"
}

SC9L20115.showPortalInModal = function () {
    var url = ($('#SC9L20115-portal-modal').attr('data-open-url') || '').toString().trim();
    if (!url) {
        console.log('[portal] data-open-url is empty (attr)');
        console.log('[portal] SC9L20115-portal-modal exists=', $('#SC9L20115-portal-modal').length);
        console.log('[portal] outerHTML=', $('#SC9L20115-portal-modal').get(0)?.outerHTML);
        return;
    }

    console.log('[portal] open url=', url);
    $('#SC9L20115-portal-iframe').attr('src', url);
    $('#SC9L20115-portal-modal-overlay').show();
    $('#SC9L20115-portal-modal').show();
};

SC9L20115.hidePortalInModal = function () {
    $('#SC9L20115-portal-modal').hide();
    $('#SC9L20115-portal-modal-overlay').hide();
    $('#SC9L20115-portal-iframe').attr('src', 'about:blank');
};

// 閉じる
$(document).off('click.portalClose', '#SC9L20115-portal-modal-close').on('click.portalClose', '#SC9L20115-portal-modal-close', function (e) {
    e.preventDefault();
    e.stopPropagation();
    SC9L20115.hidePortalInModal();
});

// 枠外クリックで閉じない
$(document).off('click.portalOverlay', '#SC9L20115-portal-modal-overlay').on('click.portalOverlay', '#SC9L20115-portal-modal-overlay', function (e) {
    e.preventDefault();
    e.stopPropagation();
    return false;
});

$(function () {

    SC9L20115.portalUrl = ($('#SC9L20115-portal-modal').attr('data-open-url') || '').toString().trim();
    console.log('[portal] portalUrl=', SC9L20115.portalUrl);
    SC9L20115.showPortalInModal();
    document.querySelectorAll('#SC9L20115-portal-modal').length

    // 初期表示処理
    init();

    /////////////////////////////////////////////////////////////////////////
    // 初期表示関連
    /////////////////////////////////////////////////////////////////////////

    // 初期表示処理
    function init() {
        // 洗車待ち時間更新
        ReloadCarWaitTime();

        // HurryUp表示判定
        HuryyUpDisplayJudgment();

        // 通知ID毎の各エリアのリロード有無を設定
        tutiSetting['2100'] = "0,0,1,0,0,0,1,0";
        tutiSetting['2110'] = "0,0,1,0,0,0,1,0";
        tutiSetting['2120'] = "0,1,1,0,0,1,1,0";
        tutiSetting['2130'] = "0,0,1,0,0,1,1,0";
        tutiSetting['2140'] = "1,0,1,1,0,0,1,0";
        tutiSetting['2150'] = "0,1,1,1,1,1,1,0";
        tutiSetting['2160'] = "0,1,0,0,0,0,1,0";
        tutiSetting['2170'] = "0,0,1,0,0,1,1,0";
        tutiSetting['2180'] = "1,1,1,1,1,0,1,0";
        tutiSetting['2190'] = "0,1,1,0,0,1,1,0";
        tutiSetting['2200'] = "0,0,1,0,0,0,1,0";
        tutiSetting['2210'] = "1,0,1,0,0,0,1,0";
        tutiSetting['2220'] = "0,1,0,0,0,0,1,0";
        tutiSetting['2230'] = "0,0,1,1,0,0,1,0";
        tutiSetting['2240'] = "0,0,1,1,1,0,1,0";
        tutiSetting['2250'] = "0,0,0,1,1,0,1,0";
        tutiSetting['2260'] = "0,0,1,0,0,1,1,0";
        tutiSetting['2270'] = "0,1,0,0,0,0,1,0";
        tutiSetting['2280'] = "0,1,0,0,0,0,1,0";
        tutiSetting['2290'] = "0,1,0,0,0,0,1,0";
        tutiSetting['2320'] = "0,0,1,0,0,0,1,0";
        tutiSetting['2340'] = "0,0,0,0,0,0,1,0";
        tutiSetting['4030'] = "0,0,0,0,0,0,0,1";
        tutiSetting['4120'] = "0,0,0,0,0,0,0,1";
        tutiSetting['4150'] = "0,0,0,0,0,0,0,1";

        var getCarWashWaitTime = function () {
            var isDisp = $("#KbWashManage").val();
            if (isDisp !== "1") {
                return;
            }
            ReloadCarWaitTime();
        }

        setInterval(getCarWashWaitTime, 60000);

        // HurryUp表示判定
        var displayJudgment = function () {
            HuryyUpDisplayJudgment();
        }
        setInterval(displayJudgment, 1000);
    }

    /////////////////////////////////////////////////////////////////////////
    // オーバーレイイベント
    /////////////////////////////////////////////////////////////////////////
    // オーバーレイ押下
    $(".SC9L20115-Overlay").on("click", function () {

        // ゲートカメラ設定画面
        if ($('#GateCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#GateCameraSetting').hide();
        }

        // 顔カメラ設定画面
        if ($('#FaceCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#FaceCameraSetting').hide();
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
        if ($('#POPUP_SC9L00225').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L00225.Hide();
        }

        // 非通知設定管理(顔認証)
        if ($('#POPUP_SC9L20145').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L20145ClosePopUp();
        }

        // 非通知設定管理(顔認証)
        if ($('#POPUP_SC9L20117').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L20117.Hide();
        }

        // メニュー
        if ($('#MenuListArea').is(':visible')) {
            $('#MenuListArea').hide();
        }

        // 削除一覧
        if ($('#DeleteListArea').is(':visible')) {
            $('#DeleteListArea').hide();
        }

        // 予約候補一覧
        if ($('#OptionReservationListArea').is(':visible')) {
            $('#OptionReservationListArea').hide();
        }

        // 特徴・行先登録
        if ($('#POPUP_SC9L00242').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L00242.Hide();
            InitSelectChips();
        }

        // 来店通知履歴一覧
        if ($('#VisitHistoryListArea').is(':visible')) {
            $('#VisitHistoryListArea').hide();
        }

        // 来店通知チップ統合ポップアップ
        if ($('#combine-pop').is(':visible')) {
            $('#combine-pop').hide();
        }

        isOperation = false;

        // オーバーレイ表示中の場合は非表示へ
        if ($('.SC9L20115-Overlay').is(':visible')) {
            $('.SC9L20115-Overlay').hide();
        }

        // エリア更新
        ReloadAll();

    });

    /////////////////////////////////////////////////////////////////////////
    // 管理ボタン操作イベント
    /////////////////////////////////////////////////////////////////////////

    // メニューボタン押下
    $(document).on("click", "#MngBtnMenu", function () {

        if (isOperation) {
            return;
        }

        $("#SC9L20115-MainOverlay").show();
        $("#MenuListArea").show();
    });

    // アンドン来店数押下メニューボタン押下
    $(document).on("click", "#andonVisitCount", function () {

        if (isOperation) {
            return;
        }

        isOperation = true;

        // 来店履歴一覧を表示
        ReloadVisitHistoryList(SC9L20115.CONST.LOAD_TYPE_ALL);
    });

    // 来店履歴一覧閉じるボタン押下
    $(document).on("click", "#VisitHistoryListClosebtn", function () {
        if ($('#VisitHistoryListArea').is(':visible')) {
            // 表示中の場合は閉じる
            $('#VisitHistoryListArea').hide();
            $('#SC9L20115-MainOverlay').hide();

            isOperation = false;

            // エリア更新
            ReloadAll();
        }
    });


    // 予約候補一覧閉じるボタン押下
    $(document).on("click", "#ReservationListClosebtn", function () {
        if ($('#OptionReservationListArea').is(':visible')) {
            // 表示中の場合は閉じる
            $('#OptionReservationListArea').hide();
            $('#SC9L20115-MainOverlay').hide();

            isOperation = false;

            // エリア更新
            ReloadAll();
        }
    });

    // 予約候補一覧キャンセルボタン押下
    $(document).on("click", "#ReservationListCancelbtn", function () {
        if ($('#OptionReservationListArea').is(':visible')) {
            // 表示中の場合は閉じる
            $('#OptionReservationListArea').hide();
            $('#SC9L20115-MainOverlay').hide();

            isOperation = false;

            // エリア更新
            ReloadAll();
        }
    });


    /////////////////////////////////////////////////////////////////////////
    // メニュー関連イベント
    /////////////////////////////////////////////////////////////////////////
    // 来店チップ作成ボタン押下
    $(document).on("click", "#MenuBtnAddVisitNotify", function () {

        $('#MenuListArea').hide();
        $('#SC9L20115-MainOverlay').hide();
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);

        SC9L00225.Show("1",
            function () {
                CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
                isOperation = true;
                $('#SC9L20115-MainOverlay').show();
            },
            function (cstId, vclId) {
                $('#SC9L20115-MainOverlay').hide();
                isOperation = false;
                // エリア更新
                ReloadAll();
            },
            function () {
                $('#SC9L20115-MainOverlay').hide();
                isOperation = false;
                // エリア更新
                ReloadAll();
            });
    });

    // 削除一覧ボタン押下
    $(document).on("click", "#MenuBtnDeleteList", function () {

        $('#MenuListArea').hide();
        $('#SC9L20115-MainOverlay').hide();
        isOperation = true;

        ReloadDeleteList(SC9L20115.CONST.LOAD_TYPE_ALL);
    });

    // 削除一覧閉じるボタン押下
    $(document).on("click", "#DeleteListClosebtn", function () {
        if ($('#DeleteListArea').is(':visible')) {
            // 表示中の場合は閉じる
            $('#DeleteListArea').hide();
            $('#SC9L20115-MainOverlay').hide();

            isOperation = false;

            // エリア更新
            ReloadAll();
        }
    });

    // 非通知一覧ボタン押下
    $(document).on("click", "#MenuBtnNonNotifyList", function () {
        $('#MenuListArea').hide();
        $("#SC9L20115_Loading").show();
        location.href = SC9L20115.SC9L20125ControllerPath;
    });

    // ゲートカメラ設定ボタン押下
    $(document).on("click", "#MenuBtnGateCameraSetting", function () {

        try {
            $('#MenuListArea').hide();

            OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);

            // ゲートカメラ情報取得
            var gkList = GetDispGateCameraInfo();

            // アンドン情報取得        
            var postParam = {
                cameraList: gkList
            };

            var hideLoading = function () {
                CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
            };

            var action = L2Common.createTryAction(function (data) {
                $("#GateCameraSetting").html(data);
                $("#GateCameraSetting").show();
                isOperation = true;
            }, null, hideLoading);

            L2Common.executePost(
                SC9L20115.ACTIONS.GET_GATECAMERAINFO,
                postParam
            ).done(action)
                .fail(hideLoading);
        } catch (ex) {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        }
    });

    // ゲートカメラ設定閉じるボタン押下
    $(document).on("click", "#gateCameraClosebtn", function () {
        if ($('#GateCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#GateCameraSetting').hide();
            $('#SC9L20115-MainOverlay').hide();

            // エリア更新
            ReloadAll();

            isOperation = false;
        }
    });

    // ゲートカメラ設定登録ボタン押下(カメラ設定)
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
                else {
                    cameraList = cameraList + ',' + per;
                }
            }
        });

        // cookieへ保持
        $.cookie(SC9L20115.CONST.KEY_GATE_CAMERA, cameraList, { expires: 3000 });

        $("#GateCameraSetting").hide();
        $('#SC9L20115-MainOverlay').hide();

        isOperation = false;

        // 来店エリア更新
        ReloadChipArea("", false, false);
    });

    // 顔カメラ設定ボタン押下
    $(document).on("click", "#MenuBtnFaceCameraSetting", function () {
        try {
            $('#MenuListArea').hide();

            OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);

            // 顔カメラ情報取得
            var gkList = GetDispFaceCameraInfo();

            // アンドン情報取得        
            var postParam = {
                cameraList: gkList
            };

            var hideLoading = function () {
                CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
            };

            var action = L2Common.createTryAction(function (data) {
                $("#FaceCameraSetting").html(data);
                $("#FaceCameraSetting").show();
                isOperation = true;
            }, null, hideLoading);

            L2Common.executePost(
                SC9L20115.ACTIONS.GET_FACECAMERAINFO,
                postParam
            ).done(action)
                .fail(hideLoading);
        } catch (ex) {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        }
    });

    // 顔カメラ設定閉じるボタン押下
    $(document).on("click", "#FaceCameraClosebtn", function () {
        if ($('#FaceCameraSetting').is(':visible')) {
            // 表示中の場合は閉じる
            $('#FaceCameraSetting').hide();
            $('#SC9L20115-MainOverlay').hide();

            // エリア更新
            ReloadAll();

            isOperation = false;
        }
    });

    // 顔カメラ設定登録ボタン押下(カメラ設定)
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
        $('#SC9L20115-MainOverlay').hide();

        isOperation = false;

        InitSelectChips();

        // 顔認証更新
        ReloadFaceArea(false);
    });

    /////////////////////////////////////////////////////////////////////////
    // 来店通知チップ関連イベント
    /////////////////////////////////////////////////////////////////////////
    // 受付完了ボタン押下
    $(document).on("click", ".finshBtn", function () {

        // 受付完了処理
        ReceptionComplete($(this).parents(".visitChip"));
    });

    //候補押下
    $(document).on("click", ".kohoBtn", function () {

        // 候補一覧Open
        OpenOptionReservationList($(this).parents(".visitChip"));
    });

    // 紐づけ解除ボタン押下
    $(document).on("click", ".BtnInitTuti", function () {

        // 紐づけ解除処理
        InitRaitenTuti($(this).parents(".visitChip"));
    });

    // 削除ボタン押下
    $(document).on("click", ".delete", function () {

        try {

            OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
            isOperation = true;

            var targetChip = $(this).parents(".visitChip");

            var hideLoading = function () {
                CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
            };

            var action = L2Common.createTryAction(function (data) {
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

                    var hideLoading = function () {
                        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
                    };

                    var action = L2Common.createTryAction(function (data) {
                        if (data.ResultCode != "0") {
                            // 異常終了時
                            ShowMessage(data.Message);
                        }

                        // 来店エリア更新
                        ReloadChipArea("", false, false);

                        // 顔画像エリア更新
                        ReloadFaceArea(false);

                        // 洗車待ち時間更新
                        ReloadCarWaitTime();

                    }, hideLoading, null);

                    L2Common.executePost(
                        SC9L20115.ACTIONS.DELETE_VISITCHIP,
                        postParam
                    ).done(action).fail(function (data) {
                        ShowMessage(data.Message);
                    });
                }
            }, hideLoading, null);

            L2Common.executePost(
                SC9L20115.ACTIONS.IS_DELETE_CAR_WASH_RESERV,
                {
                    cdRtt: $(targetChip).find("#RaitenTutiId").val()
                }
            ).done(action)
                .fail(hideLoading);
        } catch (ex) {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        }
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
                var RaitenTutiId = $(targetChip).find("#RaitenTutiId").val();

                var frame = $('<iframe id="POPUP_SC9L20124" class="popup" src="' +
                    SC9L20115.SC9L20124ControllerPath +
                    '/Index?NotifyVisitId=' +
                    RaitenTutiId +
                    '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

                $("#mainArea").append(frame);
                $('#SC9L20115_Loading').show();

                frame.load(function () {
                    $('#SC9L20115_Loading').hide();
                    $('#SC9L20115-MainOverlay').show();
                    $(this).show();
                });
            }
        });
    });

    // 削除解除ボタン押下
    $(document).on("click", ".deleteCancel", function () {

        try {
            OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
            isOperation = true;

            // パラメータ作成
            var targetChip = $(this).parents(".visitChip");

            var postParam = {
                RaitenTutiId: $(targetChip).find("#RaitenTutiId").val(),
                CameraCode: $(targetChip).find("#GCameraCode").val(),
                KokyakuId: $(targetChip).find("#KokyakuId").val()
            };

            var hideLoading = function () {
                CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
            };

            var action = L2Common.createTryAction(function (data) {
                if (data.ResultCode != "0") {
                    // 異常終了時
                    ShowMessage(data.Message);
                }

                // 来店エリア更新
                ReloadDeleteList(SC9L20115.CONST.LOAD_TYPE_VISIT);

            }, hideLoading, null);

            L2Common.executePost(
                SC9L20115.ACTIONS.DELETE_CANCEL_VISITCHIP,
                postParam
            ).done(action).fail(function (data) {
                ShowMessage(data.Message);
            });
        } catch (ex) {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        }
    });

    // 左矢印押下
    $(document).on("click", ".chip-reaction-red-box03", function () {
        var target = $(this).parent(".chip-reaction-red");
        if ($(target).hasClass("active")) {
            var width = target.width() - 19;
            target.animate({ left: '-' + width + 'px' }, { queue: false, duration: 500 });
            $(target).removeClass("active");
        }
        else {
            target.animate({ left: '0px' }, { queue: false, duration: 500 });
            $(target).addClass("active");
        }
    });

    // 右矢印押下
    $(document).on("click", ".chip-reaction-blue-box01", function () {
        var target = $(this).parent(".chip-reaction-blue");
        if ($(target).hasClass("active")) {
            var width = target.width() - 19;
            target.animate({ right: '-' + width + 'px' }, { queue: false, duration: 500 });
            $(target).removeClass("active");
        }
        else {
            target.animate({ right: '0px' }, { queue: false, duration: 500 });
            $(target).addClass("active");
        }
    });

    /////////////////////////////////////////////////////////////////////////
    // 顔認証エリア
    /////////////////////////////////////////////////////////////////////////
    //顔非通知設定ボタンへの顔画像チップdroppableイベント
    $(".faceChipNonNotifyBtn").droppable({
        accept: ".faceDragChip",
        tolerance: "touch",
        classes: {
            "ui-droppable-hover": "draggableIn"
        },
        drop: function (event, ui) {
            FaceDragNonNotifySettingBtn();
        }
    });

    // 顔削除ボタン押下
    $(document).on("mousedown", ".faceChipDelImg", function () {
        // パラメータ作成
        var targetChip = $(this).parents(".faceChip");

        FaceDragDeleteBtn(targetChip.find("#KaoTutiId").val());
    });

    // 顔非通知リストボタン押下
    $(document).on("click", ".faceChipNonNotifyListBtn", function () {
        var frame = $('<iframe id="POPUP_SC9L20145" class="popup" src="' + SC9L20115.SC9L20145ControllerPath + '/Index" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

        $("#mainArea").append(frame);
        $('#SC9L20115_Loading').show();

        frame.load(function () {
            $('#SC9L20115_Loading').hide();
            $('#SC9L20115-MainOverlay').show();
            $(this).show();
        });

    });
});

// チャイム
var audio = null;

/////////////////////////////////////////////////////////////////////////
// 画面操作関連
/////////////////////////////////////////////////////////////////////////

//アンドンエリアへのドラッグ処理（顔写真・来店目的）
function DragVisitChipToAndonArea(isDropOperation) {
    try {
        // 目的追加の場合
        if (selectVisitPurposeList.length > 0) {
            var carWash = selectVisitPurposeList.indexOf(SC9L20115.CONST.CD_MOKUTEKI_CAR_WASH);
            var warkIn = selectVisitPurposeList.indexOf(SC9L20115.CONST.CD_MOKUTEKI_WAARK_IN);

            // 洗車とサービス飛び込みが共に選択されている場合はエラーメッセージを表示
            if (carWash >= 0 && warkIn >= 0) {
                alert($("#MSG20115013").val());
                return;
            }
        }
        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        };

        if (!isDropOperation) {
            // ロードアイコン表示
            OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
            isOperation = true;

            var postParam = {
                rikusimKj: "",
                noSyasyuKb: "",
                noGyotaiCd: "",
                noSeiriNo: "",
                KnOkyakuse: "ｼﾝｷ",
                KnOkyakume: "",
                KjOkyakum: "新規お客様",
                NoTel: "",
                flgToho: "1",
                mode: "1",
                NoSaysyu: "",
                CdTantoSc: ""
            };

            var action = L2Common.createTryAction(function (data) {
                var isRefresh = false;
                data = eval(data);
                if (data.ResultCode == "0") {
                    isRefresh = true;

                    DropVisitChipToAndonArea(data.CdRtt, selectFaceChipList, selectVisitPurposeList, hideLoading);
                } else {
                    // 異常終了時
                    ShowMessage(data.Message);
                }

                //if (isRefresh) {

                //    $(".visitChipDrop").droppable("enable");
                //    // 顔エリア更新
                //    ReloadFaceArea(false);

                //    // 来店エリア更新
                //    ReloadChipArea("", false, false);

                //    // 洗車待ち時間更新
                //    ReloadCarWaitTime();

                //    // チップの選択状態解除
                //    InitSelectChips();
                //}

            }, null);
            L2Common.executePost(
                SC9L20115.ACTIONS.CREATE_NEW,
                postParam
            ).done(action)
                .fail(hideLoading);
        }
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
    }

    //$(".dragChipSelected").css({ opacity: 1 });
};

//リストへドロップ時の目的・画像紐づけ
function DropVisitChipToAndonArea(CdRtt, selectFaceChipList, selectVisitPurposeList, hideLoading) {
    try {

        var postParam = {
            cdRtt: CdRtt,
            cdKaoTutiList: selectFaceChipList,
            cdMokutekiList: selectVisitPurposeList,
            cdCamera: ""
        };


        var action = L2Common.createTryAction(function (data) {
            if (data.ResultCode == "0") {
                isRefresh = true;
                // 目的追加の場合
                if (selectVisitPurposeList.length > 0) {
                    SC9L20115.AddPurposeAddChips(CdRtt);
                }
            } else {
                // おもてなし-1094 sh.ka 2019/08/22 START
                if (data.ResultCode == "9999" || data.ResultCode == "7000") {
                    isRefresh = true;
                }
                // おもてなし-1094 sh.ka 2019/08/22 END

                // 異常終了時
                ShowMessage(data.Message);
            }
            // 顔エリア更新
            ReloadFaceArea(false);

            // 来店エリア更新
            ReloadChipArea("", false, false);

            // 洗車待ち時間更新
            ReloadCarWaitTime();

            // チップの選択状態解除
            InitSelectChips();
        }, null, hideLoading);

        L2Common.executePost(
            SC9L20115.ACTIONS.DROP_VISIT_CHIP,
            postParam
        ).done(action)
            .fail();
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
    }
};

// 来店通知チップへのドラッグ処理(顔写真・来店目的・顔画像の存在する来店チップ)
function DragVisitChip(raitenTutiId, cameraCode, kokyakuId, yoyakuId, syaryoId) {
    try {
        isVisitChipDropOperation = true;
        $("#VisitListArea").droppable("disable");
        // 目的追加の場合
        if (selectVisitPurposeList.length > 0) {
            var carWash = selectVisitPurposeList.indexOf(SC9L20115.CONST.CD_MOKUTEKI_CAR_WASH);
            var warkIn = selectVisitPurposeList.indexOf(SC9L20115.CONST.CD_MOKUTEKI_WAARK_IN);

            // 洗車とサービス飛び込みが共に選択されている場合はエラーメッセージを表示
            if (carWash >= 0 && warkIn >= 0) {
                alert($("#MSG20115013").val());
                return;
            }
        }

        // ロードアイコン表示
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        isOperation = true;
        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        };

        var action = L2Common.createTryAction(function (data) {
            var isRefresh = false;
            if (data.ResultCode == "0") {
                isRefresh = true;
                // 目的追加の場合
                if (selectVisitPurposeList.length > 0) {
                    SC9L20115.AddPurposeAddChips(raitenTutiId);
                }
            } else {
                // おもてなし-1094 sh.ka 2019/08/22 START
                if (data.ResultCode == "9999" || data.ResultCode == "7000") {
                    isRefresh = true;
                }
                // おもてなし-1094 sh.ka 2019/08/22 END

                // 異常終了時
                ShowMessage(data.Message);
                isDropOperation = false;
            }

            if (isRefresh && selectVisitChipCdRtt != null) {
                // アンドンエリアの更新
                ReloadAndonArea();

                // 店内エリアリロード処理
                ReloadInStoreArea();

                // チップの選択状態解除
                InitSelectChips();
            }

            if (isRefresh) {
                $("#VisitNotifyAndonArea").droppable("enable");
                // 顔エリア更新
                ReloadFaceArea(false);

                // 来店エリア更新
                ReloadChipArea("", false, false);

                // 洗車待ち時間更新
                ReloadCarWaitTime();

                // チップの選択状態解除
                InitSelectChips();
                isVisitChipDropOperation = false;
            }
        }, null, hideLoading);

        // 来店チップ以外のドロップの場合
        if (selectVisitChipCdRtt == null) {

            var postParam = {
                cdRtt: raitenTutiId,
                cdKaoTutiList: selectFaceChipList,
                cdMokutekiList: selectVisitPurposeList,
                cdCamera: cameraCode,
            };

            L2Common.executePost(
                SC9L20115.ACTIONS.DROP_VISIT_CHIP,
                postParam
            ).done(action)
                .fail(hideLoading);

            // 来店チップをドロップした場合
        } else {

            var postParam = {
                cdRtt: raitenTutiId,
                cdKokyaku: kokyakuId,
                cdYoyaku: yoyakuId,
                cdSyaryo: syaryoId,
                cdCamera: cameraCode,
                cdDragRtt: selectVisitChipCdRtt,
                cdDragKokyaku: selectVisitChipCdCstmr,
                cdDragYoyaku: selectVisitChipCdYoyaku
            };

            L2Common.executePost(
                SC9L20115.ACTIONS.COMBINE_DROP_VISIT_CHIP,
                postParam
            ).done(action)
                .fail(hideLoading);
        }

    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
    }
}

// 顔写真ドラッグ処理(来店通知チップ)
function FaceDragVisitChip(raitenTutiId, cameraCode) {

    // ロードアイコン表示
    OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
    isOperation = true;

    var list = [];

    // ドロップ対象の顔リストに基づき客リストを作成する
    $.each(selectFaceChipList, function (i, val) {
        var cstInfo = {
            KaoTutiId: val,
            KokyakuId: 0,
            ZokugaraKb: "",
            ZokugaraMj: "",
            KaoPath: "",
            DrinkCdList: [],
            TFuyoFlag: ""
        }

        list.push(cstInfo);
    });

    var info = {
        ctRtt: raitenTutiId,
        KyakuList: list
    }

    SC9L20115.SetCustomerList(info);

    // 特徴・行先登録ポップアップ表示
    SC9L00242.Show("1", raitenTutiId,
        function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
            $('#SC9L20115-MainOverlay').show();
        },
        function () {
            isOperation = false;
            $('#SC9L20115-MainOverlay').hide();

            // エリア更新
            ReloadAll();
        },
        function () {
            isOperation = false;
            $('#SC9L20115-MainOverlay').hide();

            // エリア更新
            ReloadAll();
        });
}

// 顔写真ドラッグ処理(削除ボタン)
function FaceDragDeleteBtn(kaoTutiId) {

    try {
        // ロードアイコン表示
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
        isOperation = true;

        var postParam = {
            KaoTutiId: kaoTutiId
        };

        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
        };

        var action = L2Common.createTryAction(function (data) {
            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);
            }

            // 顔エリア更新
            ReloadFaceArea(false);

            InitSelectChips();
        }, hideLoading, null);

        L2Common.executePost(
            SC9L20115.ACTIONS.FACECHIP_DELETE,
            postParam
        ).done(action)
            .fail(hideLoading)
            .always(function (data) {
            });
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    }
}

// 顔写真ドラッグ処理(非通知ボタン)
function FaceDragNonNotifySettingBtn() {
    try {
        if (selectFaceChipList.length == 0) {
            return;
        }

        // ロードアイコン表示
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
        isOperation = true;

        var postParam = {
            KaoTutiIdList: selectFaceChipList
        };

        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
        };

        var action = L2Common.createTryAction(function (data) {

            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);
            }

            // 顔エリア更新
            ReloadFaceArea(false);

            InitSelectChips();
        }, hideLoading, null);

        L2Common.executePost(
            SC9L20115.ACTIONS.FACECHIP_NON_NOTIFY_SETTING,
            postParam
        ).done(action)
            .fail(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    }
}

// 詳細表示
function OpenDetail(targetChip) {
    var kbCtl = $(targetChip).find("#ControlKbn").val();
    // 処理タイプを判断
    if (kbCtl == "0" || kbCtl == "1") {
        // 来店目的未登録又は洗車来店時
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        isOperation = true;

        SC9L00228.show(
            $(targetChip).find("#KokyakuId").val(),
            $(targetChip).find("#SyaryoId").val(),
            $(targetChip).find("#YoyakuId").val(),
            $(targetChip).find("#RaitenTutiId").val(),
            "1",
            function () {
                CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
                $('#SC9L20115-MainOverlay').show();
            },
            function () {
                $('#SC9L20115-MainOverlay').hide();
                // エリア更新
                ReloadAll();
                isOperation = false;
            },
            function () {
                $('#SC9L20115-MainOverlay').hide();
                // エリア更新
                ReloadAll();
                isOperation = false;
            });
    }
    else {
        // 来店目的未登録又は洗車来店時
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        isOperation = true;

        SC9L00243.Show(
            $(targetChip).find("#RaitenTutiId").val(), // 来店通知ID
            1,   // チップNO
            $(targetChip).find("#KokyakuId").val(),//顧客ID
            "",  // 戻りURL（クエリ付き）
            "2", // 目的動作モード（1:参照、2:編集）
            "2", // 同伴者動作モード（1:参照、2:編集）
            "2", // ご用命動作モード（1:参照、2:編集）
            "2", // 申し送り作モード（1:参照、2:編集）
            "2", // 留意事項動作モード（1:参照、2:編集）
            "1", // 呈茶実績登録動作モード（1:参照、2:編集）
            function () {
                CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
                $('#SC9L20115-PopOverlay').show();
            },
            function () {
                $('#SC9L20115-PopOverlay').hide();
                // エリア更新
                ReloadAll();
                isOperation = false;
            },
            function () {
                $('#SC9L20115-PopOverlay').hide();
                // エリア更新
                ReloadAll();
                isOperation = false;
            });
    }
}

// 予約候補ボタン押下
function OpenOptionReservationList(targetChip) {
    if (isOperation) {
        return;
    }

    isOperation = true;

    // 来店履歴一覧を表示
    ReloadOptionReservationList(SC9L20115.CONST.LOAD_TYPE_ALL, targetChip);
};

//予約候補ラジオボタン押下
$(document).on("click", "#OptionReservation", function () {
    ChangeButtonActive();
});

//反映ボタンの活性非活性を切り替え
function ChangeButtonActive() {

    $('#Reflectionbtn').removeClass("graybutton");

}

//反映ボタン押下
$(document).on("click", "#Reflectionbtn", function () {
    var optionyoyaku = $("input[name='option-reservation']:checked");
    var parentdiv = optionyoyaku.parent();
    var cdYoyaku = optionyoyaku.val();
    var cdRtt = $("#CdRtt").val();
    var cdKaisya = $(parentdiv).find("#CdKaisya").val();
    var cdTenpo = $(parentdiv).find("#CdTenpo").val();
    var dtYoyaku = $(parentdiv).find("#DtYoyaku").val();
    var cdVcl = $(parentdiv).find("#CdVcl").val();
    var cdCstmr = $(parentdiv).find("#CdCstmr").val();

    try {
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        var param = {
            cdYoyaku: cdYoyaku,
            cdRtt: cdRtt,
            cdKaisya: cdKaisya,
            cdTenpo: cdTenpo,
            dtYoyaku: dtYoyaku,
            cdVcl: cdVcl,
            cdCstmr: cdCstmr
        }

        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
        };
        var action = L2Common.createTryAction(function (data) {
            if (data.ResultCode != "0" && data.Message != "") {
                alert(data.Message);
                $("#OptionReservationListArea").hide();
                $('#SC9L20115-MainOverlay').hide();
            }
            else {
                $("#OptionReservationListArea").hide();
                $('#SC9L20115-MainOverlay').hide();
            }
            ReloadAll();
        }, hideLoading, null);

        //反映処理
        L2Common.executePost(
            SC9L20115.ACTIONS.REFLECTION_OPTION_RESERVATION,
            param
        ).done(action
        ).fail(function (data) {
        }).always(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_ALL);
    }
});


// 受付完了処理
function ReceptionComplete(targetChip) {

    try {
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        isOperation = true;

        // パラメータ作成
        var postParam = {
            RaitenTutiId: $(targetChip).find("#RaitenTutiId").val(),
            KokyakuId: $(targetChip).find("#KokyakuId").val(),
            SyaryoId: $(targetChip).find("#SyaryoId").val(),
            CameraCode: $(targetChip).find("#GCameraCode").val()
        };

        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        };

        var action = L2Common.createTryAction(function (data) {
            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);
            }

            // 来店エリア更新
            ReloadChipArea("", false, false);

            // アンドンエリア更新
            ReloadAndonArea();
        }, hideLoading, null);

        // 受付完了処理
        L2Common.executePost(
            SC9L20115.ACTIONS.RECEPTION_COMPLETION,
            postParam
        ).done(action)
            .fail(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
    }
}

// 紐づけ解除処理
function InitRaitenTuti(targetChip) {

    try {
        OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        isOperation = true;

        // パラメータ作成
        var postParam = {
            CdRtt: $(targetChip).find("#RaitenTutiId").val(),
        };

        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        };

        var action = L2Common.createTryAction(function (data) {
            data = eval(data);
            if (data.ResultCode != "0") {
                // 異常終了時
                ShowMessage(data.Message);
            }

            // 来店エリア更新
            ReloadChipArea("", false, false);

            // アンドンエリア更新
            ReloadAndonArea();
        }, hideLoading, null);

        // 紐づけ解除処理
        L2Common.executePost(
            SC9L20115.ACTIONS.INIT_RAITENTUTI,
            postParam
        ).done(action)
            .fail(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
    }
}


// 顔グループリスト表示処理
function OpenFaceGroupList(chip) {

    isOperation = true;

    // グループID取得
    var cdGroup = $(chip).find("#GroupCd").val();

    var postParam = {
        cdGroup: cdGroup
    };

    L2Common.executePost(
        SC9L20115.ACTIONS.GET_FACE_GROUP_LIST,
        postParam
    ).done(function (data) {
        isOperation = false;
        var chipClone = $(data);
        var offset = chip.offset();
        chipClone.css({ "position": "absolute", "margin": 0, "top": offset.top, "left": offset.left });
        chipClone.find(".faceChipResetImg").show().click(function () {
            $(this).closest("#FacePopup").remove();
        });
        chipClone.appendTo("body");

        var imgs = chipClone.find("img");
        imgs.show();
    });
}

// 顔グループ優先表示設定処理
function SetFaceGroupDispPriority(chip) {

    isOperation = true;
    var cdGroup = $("#GroupCd", chip).val();
    var cdKaoTuti = $("#KaoTutiId", chip).val();
    var mjSkaoimg = $("#MjSkaoimg", chip).val();
    var orgChip = $("[data-group='" + cdGroup + "']");
    var cdKaoTutiOld = $("#KaoTutiId", orgChip).val();

    var postParam = {
        cdGroup: cdGroup,
        cdKaotuti: cdKaoTuti
    };

    // 顔グループ優先表示設定処理
    L2Common.executePost(
        SC9L20115.ACTIONS.SET_FACE_DISP_PRIORITY,
        postParam
    ).done(function (data) {
        isOperation = false;
    });

    var index = selectFaceChipList.indexOf(cdKaoTutiOld);
    if (index > -1) {
        selectFaceChipList[index] = cdKaoTuti;
    }

    $("#KaoTutiId", orgChip).val(cdKaoTuti);
    $("#MjSkaoimg", orgChip).val(mjSkaoimg);
    $(".faceimg", orgChip).attr("src", mjSkaoimg);
    $(".FacePopup").remove();

}

/////////////////////////////////////////////////////////////////////////
// エリア更新関連
/////////////////////////////////////////////////////////////////////////
// 来店通知チップ非同期更新
function ReloadChipArea(cameraCode, isDispLoading, isSound, rtt) {

    try {
        // ゲートカメラ情報取得
        var gkList = [];
        gkList = GetDispGateCameraInfo();

        // 来店タブを更新する場合は、表示対象のゲートカメラかどうかチェックする
        if (IsNotDisplayed(gkList, cameraCode)) {
            return;
        }

        // ローディングアイコン
        if (!isDispLoading) {
            OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        }

        var param = {
            cameraList: gkList
        }

        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
        };

        var action = L2Common.createTryAction(function (data) {

            $("#VisitListArea").html(data);

            if (isSound) {
                execSound(rtt);
            }
        }, null, hideLoading);

        // 来店通知リスト取得
        L2Common.executePost(
            SC9L20115.ACTIONS.RELOAD_NOTIFYVISIT_AREA,
            param
        ).done(action).always(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_VISIT);
    }
}

// 来店通知チップ非同期更新(削除チップ)
function ReloadDeleteList(loadType) {
    try {
        OpenLoadingIcon(loadType);

        var gkList = GetDispGateCameraInfo();

        var param = {
            cameraList: gkList
        }

        var hideLoading = function () {
            CloseLoadingIcon(loadType);
        };

        var action = L2Common.createTryAction(function (data) {
            $("#DeleteList").html(data);
            $("#DeleteListArea").show();
            $('#SC9L20115-MainOverlay').show();
        }, null, hideLoading);

        // 来店通知リスト取得
        L2Common.executePost(
            SC9L20115.ACTIONS.GET_DELETE_LIST,
            param
        ).done(action).always(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(loadType);
    }
}

// 来店通知チップ非同期更新(来店から退店)
function ReloadVisitHistoryList(loadType) {
    try {
        OpenLoadingIcon(loadType);

        var gkList = GetDispGateCameraInfo();

        var param = {
            cameraList: gkList
        }

        var hideLoading = function () {
            CloseLoadingIcon(loadType);
        };

        var action = L2Common.createTryAction(function (data) {
            $("#VisitHistoryList").html(data);
            $("#VisitHistoryListArea").show();
            $('#SC9L20115-MainOverlay').show();
            VisitHistoryList
        }, null, hideLoading);

        // 来店通知リスト取得
        L2Common.executePost(
            SC9L20115.ACTIONS.GET_VIS_HISTORY_LIST,
            param
        ).done(action).always(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(loadType);
    }
}

//予約候補非同期更新
function ReloadOptionReservationList(loadType, targetChip) {

    var kaisyaCode = $(targetChip).find("#KaisyaCode").val();
    var tenpoCode = $(targetChip).find("#TenpoCode").val();
    var noSeiriNo = $(targetChip).find("#Noseiri").val();
    var cdRtt = $(targetChip).find("#RaitenTutiId").val();
    var cstmrImg = $(targetChip).find('.VisitChipFace').children('img').attr('src');
    if (cstmrImg == null) {
        cstmrImg = $(targetChip).find('.picArea').children('img').attr('src');
    }
    var kjRikusim = $(targetChip).find("#KjRikusim").val();
    var kbNosyasyu = $(targetChip).find("#KbNosyasyu").val();
    var cdNogyotai = $(targetChip).find("#CdNogyotai").val();
    var firstli = $(targetChip).find('.visCstInfoArea').children('li')[0];
    var firstCstName = $(targetChip).find('.visCstInfoArea').children('li')[0].textContent;
    var secondCstName = $(targetChip).find('.visCstInfoArea').children('li')[1].textContent;

    try {
        OpenLoadingIcon(loadType);
        var param = {
            kaisyaCode: kaisyaCode,
            tenpoCode: tenpoCode,
            noSeiriNo: noSeiriNo,
            cstmrImg: cstmrImg
        }
        var hideLoading = function () {
            CloseLoadingIcon(loadType);
        };
        var action = L2Common.createTryAction(function (data) {
            $(".popupMainArea").empty();
            $(".popupMainArea").html(data);
            $("#OptionReservationListArea").show();
            $('#SC9L20115-MainOverlay').show();

            //選択中の来店通知チップの情報を表示
            document.getElementById("cstmr-visittime").innerHTML = '<div>ご来店時間：' + $(targetChip).find(".visitTime").text() + '</div>';
            if (!$(firstli).find('.cstName-Mei').text()) {
                document.getElementById("cstmr-name").innerHTML += secondCstName;
            } else {
                document.getElementById("cstmr-name").innerHTML += firstCstName + '<br>' + secondCstName;
            }
            document.getElementById("cstmr-carnum").innerHTML += '<div>車両登録No：' + kjRikusim + ' ' + kbNosyasyu + ' ' + cdNogyotai + ' ' + noSeiriNo + '</div>';
            document.getElementById("cstmr-detailinfo").innerHTML += '<input type="hidden" id="CdRtt" value="' + cdRtt + '" />'

        }, null, hideLoading);

        // 来店通知リスト取得
        L2Common.executePost(
            SC9L20115.ACTIONS.GET_OPTION_RESERVATION_LIST,
            param
        ).done(action).always(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(loadType);
    }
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

// 店内エリア状況非同期更新
function ReloadInStoreArea() {
    var isDisp = $("#IsDispLoungeAndon").val();
    if (isDisp !== "1") {
        return;
    }

    // アンドン情報取得      
    L2Common.executePost(
        SC9L20115.ACTIONS.RELOAD_INSTORE_AREA,
        null
    ).done(function (data) {
        $("#InStoreInformationAndonArea").html(data);
    });
}

// 顔情報エリア非同期更新
function ReloadFaceArea(isDispLoading) {
    try {
        // ローディングアイコン
        if (!isDispLoading) {
            OpenLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
        }

        // 顔情報エリア情報取得        
        var postParam = {
            cameraList: GetDispFaceCameraInfo()
        };

        var hideLoading = function () {
            CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
        };

        var action = L2Common.createTryAction(function (data) {

            // 顔選択情報を解除する
            InitSelectChips();

            $("#FaceListArea").html(data);
        }, null, hideLoading);

        L2Common.executePost(
            SC9L20115.ACTIONS.RELOAD_FACE_AREA,
            postParam
        ).done(action).fail(function (data) {
        }).always(hideLoading);
    } catch (ex) {
        CloseLoadingIcon(SC9L20115.CONST.LOAD_TYPE_FACE);
    }
}

// 全エリアのリロード処理
function ReloadAll() {
    isOperation = true;

    // 来店エリア更新
    ReloadChipArea("", false, false);

    // 顔画像エリア更新
    ReloadFaceArea(false);

    // アンドンエリアの更新
    ReloadAndonArea();

    // 洗車待ち時間更新
    ReloadCarWaitTime();

    // 店内エリアリロード処理
    ReloadInStoreArea();

    // 顔選択情報を解除する
    InitSelectChips();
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

// チップの選択状態を解除する
function InitSelectChips() {
    selectFaceChipList = [];
    selectVisitPurposeList = [];
    selectVisitChipCdRtt = null;
    selectVisitChipCdCstmr = null;
    selectVisitChipCdYoyaku = null;

    $(".purposeChip").each(function (i, elem) {
        if ($(elem).hasClass("dragChipSelected")) {
            $(elem).removeClass("dragChipSelected");
        }
    });
}

// HurryUp表示判定
function HuryyUpDisplayJudgment() {
    $(".visitChip").each(function (index, element) {

        if ($(element).find("#hurryUp").length == 0) {
            return;
        }

        try {
            var nowTime = new Date();
            var kentiTime = new Date($(element).find("#KentiDate").val());
            var elapsedTime = (nowTime.getTime() - kentiTime.getTime()) / 1000;

            if (elapsedTime > SC9L20115.CONST.HURRY_UP_DISPLAY_TIME) {
                $(element).find("#hurryUp").show();
            }
        } catch (e) {
            // エラーが出ても何もしない。
        }
    });
}


/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
// Push受信
function ReceiveXML(aXmlDocument) {

    // 画面操作中は処理しない
    if (isOperation) {
        return;
    }

    var xml = null;
    try {
        // jQueryオブジェクトに変換
        xml = $.parseXML(aXmlDocument);

        var tutiId = "";
        var cameraCode = "";
        var rtt = "";
        if ($(xml) != null && $(xml).length > 0) {

            tutiId = $(xml).find("TutiID").text();

            $(xml).find("item").each(function (i, elem) {
                var key = $(elem).find("key").text();
                if (key === "CAMERACODE") {
                    cameraCode = $(elem).find("value").text();
                }
                else if (key === "TUTI") {
                    rtt = $(elem).find("value").text();
                }
            });
        }

        cameraCode = cameraCode.replace(/^\s+|\s+$/g, "");

        // 通知IDによって処理を振り分ける
        if (tutiId != "") {
            PushReload(tutiId, cameraCode, rtt);
        }
    }
    catch (e) {
        // パースできない場合は終了
        return;
    }
}

// Push受信リロード処理
function PushReload(tutiId, cameraCode, rtt) {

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
        ReloadFaceArea(true);
    }

    // 「来店」タブ更新
    if (setList[2] == "1") {
        var gkList = GetDispGateCameraInfo();
        if (tutiId == "2100" && !IsNotDisplayed(gkList, cameraCode)) {
            ReloadChipArea(cameraCode, true, true, rtt);
        } else {
            ReloadChipArea(cameraCode, true, false, rtt);
        }
    }

    // 洗車待ち時間更新
    if (setList[6] == "1") {
        ReloadCarWaitTime();
    }

    // 店内エリアリロード処理
    if (setList[7] == "1") {
        ReloadInStoreArea();
    }
}

// 鳴音
function execSound(rtt) {
    //通知音ファイルの取得
    var sound = new Audio(SC9L20115.PushSoundFilePath);

    var id = 0;
    var count = 0;

    sound.addEventListener('ended', function (event) {

        //再生が完了した場合
        if (sound.ended) {
            //タイマー停止
            clearInterval(id);
        }
    });

    //タイマー開始。100m秒間隔で通知音ファイルを再生する
    id = setInterval(function () {
        count++;

        //通知音ファイル再生
        sound.play().catch(_ => { });

        //50回(5秒)以上再生が完了しなかった場合は、再生を諦める
        if (count >= 50) {
            Common.warnLog('通知音再生処理失敗:' + rtt);
            //タイマー停止
            clearInterval(id);
        }
    }, 100);
}

/////////////////////////////////////////////////////////////////////////
// ローディングアイコン制御関連
/////////////////////////////////////////////////////////////////////////
// ローディングアイコン表示
function OpenLoadingIcon(dispAreaType) {

    isOperation = true;
    switch (dispAreaType) {
        case SC9L20115.CONST.LOAD_TYPE_ALL:
            $("#SC9L20115_Loading").show();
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
            $("#SC9L20115_Loading").hide();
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
    if ($('#SC9L20115_Loading').is(':hidden') && $('#visitListLoading').is(':hidden') && $('#faceListLoading').is(':hidden')) {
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
    $(iframe).addClass("iframeRemove");
    // オーバーレイ非表示
    $('#SC9L20115-MainOverlay').hide();

    // iFrameを削除する前にフォーカスを移動
    $('#SeachText').focus();

    // iFrameを削除
    setTimeout(function () {
        //iframe.remove();
        $(".iframeRemove").remove();
    }, 1000);
}

// 来店通知チップ統合ポップアップ表示関数
function dispRttCombinePopup(cdRtt, cdCamera, kokyakuId, yoyakuId, syaryoId) {
    $('#SC9L20115-PopOverlay').show();
    $('#combine-pop').show();
    $('#combine-cancel').off('click').on('click', function () {
        $('#SC9L20115-PopOverlay').hide();
        $('#combine-pop').hide();
        isOperation = false;
        selectVisitChipCdRtt = null;
        selectVisitChipCdCstmr = null;
        selectVisitChipCdYoyaku = null;
        ReloadAll();
    });
    $('#combine-close').off('click').on('click', function () {
        $('#SC9L20115-PopOverlay').hide();
        $('#combine-pop').hide();
        isOperation = false;
        selectVisitChipCdRtt = null;
        selectVisitChipCdCstmr = null;
        selectVisitChipCdYoyaku = null;
        ReloadAll();
    });
    $('#combine-ok').off('click').on('click', function () {
        DragVisitChip(cdRtt, cdCamera, kokyakuId, yoyakuId, syaryoId)
        $('#SC9L20115-PopOverlay').hide();
        $('#combine-pop').hide();
        isOperation = false;
        $("#VisitListArea").droppable("enable");
    });
}

// 来店通知に紐づく顧客リスト取得関数
SC9L20115.GetCustomerList = function () {
    return SC9L20115.CustomerList;
}

// 来店通知に紐づく顧客リスト設定関数
SC9L20115.SetCustomerList = function (list) {
    SC9L20115.CustomerList = list;
}

/////////////////////////////////////////////////////////////////////////
// SessionStorage操作関連
/////////////////////////////////////////////////////////////////////////
// セッションストレージから、目的追加済み来店通知IDを取得
SC9L20115.GetPurposeAddChips = function () {

    var addVisitPurposeChipList = sessionStorage.getItem(SC9L20115.CONST.KEY_ADD_VISIT_PURPOSE_CHIPS);

    if (!addVisitPurposeChipList) {

        return { data: {} };
    }

    return JSON.parse(addVisitPurposeChipList);
};

// 目的追加済かを判定する
SC9L20115.ExistsPurposeAddChips = function (cdRtt) {
    var purposeAddChips = SC9L20115.GetPurposeAddChips();

    if (purposeAddChips.data[cdRtt]) {

        return true;

    } else {

        return false;
    }
};

// 目的追加した来店通知IDをセッションストレージに設定
SC9L20115.AddPurposeAddChips = function (cdRtt) {

    var purposeAddChips = SC9L20115.GetPurposeAddChips();

    if (purposeAddChips.data[cdRtt]) {

        return false;
    }

    purposeAddChips.data[cdRtt] = true;

    sessionStorage.setItem(SC9L20115.CONST.KEY_ADD_VISIT_PURPOSE_CHIPS,
        JSON.stringify(purposeAddChips));

    return true;
};