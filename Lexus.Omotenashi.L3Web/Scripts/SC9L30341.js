//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 野田
// 作成日：2017/04/17
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/04/17       NTPS 野田        新規作成
//

/**
 *グローバル変数
 */

// 画面処理
var L30341;
// 画面内定数
var L30341Const;
// ビジネスロジック
var L30341Biz;
// 画面データモデル
var L30341Model;

var app = {
};


(function () {

    L30341 = {
        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup(L30341Const.POPUP);
            gPushQueue.StartMonitor();
        },

        // プッシュ通知受信処理
        pushRecv: function (pushData) {

            pushData.forEach(function (elm) {

                log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);

                switch (elm.id)
                {
                    case 4030:  // 人エリア移動
                        if (L3Common.isNullOrEmpty(elm.para.movePrevTenpoFloor) == true ||
                            L3Common.isNullOrEmpty(elm.para.moveNextTenpoFloor) == true ) {
                            return;
                        }

                        var orgTFloor = elm.para.movePrevTenpoFloor;
                        var dstTFloor = elm.para.moveNextTenpoFloor;

                        if (orgTFloor == L30341Model.Setting.CdOutTenpoFloor ||
                            dstTFloor == L30341Model.Setting.CdOutTenpoFloor) {
                            // リスト再取得
                            L30341Biz.GetData();
                        }

                        L30336.load()
                        break;

                    case 4120:  // 退店通知
                        var rtt = elm.para.rttCd;
                        if (L3Common.isNullOrEmpty(rtt) == true) {
                            return;
                        }

                        if (elm.para.operationKbn == "0") {
                            // 退店登録
                            if (elm.para.chipKb == "1") {
                                // リスト再取得
                                L30341Biz.GetData();
                            }
                        }

                        L30336.load()
                        break;

                    case 2030:  // 受付完了
                        var rtt = elm.para.rttCd;
                        if (L3Common.isNullOrEmpty(rtt) == true) {
                            return;
                        }
                        var tFloor = elm.para.tFloorCd;
                        if (tFloor == L30341Model.Setting.CdOutTenpoFloor) {
                            // リスト再取得
                            L30341Biz.GetData();
                        }

                        L30336.load()
                        break;

                    case 2040:  // 目的編集通知
                    case 4240:  // 受付詳細情報変更通知
                    case 4040:  // 作業状況通知

                    case 3350:  // 洗車待ち
                    case 3340:  // 洗車中
                    case 3360:  // 洗車完了

                    case 3450:  // 拭上待ち
                    case 3440:  // 拭上中
                    case 3460:  // 拭上完了

                        L30341Biz.GetData();
                        break;
                }
            })
        },
    },

    /////////
    // 定数
    /////////

    L30341Const = {
        /**
         * 機能ID
         */
        FUNC_ID: 'SC9L30341',

        /**
         * 画面名
         */
        POPUP: 'SC9L30341',
    }

    /////////
    // 画面データモデル
    /////////
    L30341Model = {

        /**
         * 設定
        */
        Setting: {
            /**
             * Action URL
             */
            Action: {
                RegistInside: "",
                NofityNo: "",
                Detail: "",
                GetFreeWash: "",
                CancelWash:"",
                RegistOutSide: "",
                SetMoveVisitor: "",
                GetOutTenpo: "",
            },

            /**
             * 会社コード
             */
            CdKaisya: '',
            /**
             * 店舗コード
             */
            CdTenpo: '',
            /**
             * 外出エリアコード
             */
            CdOutTenpoArea: '',
            /**
             * 外出フロアコード
             */
            CdOutTenpoFloor: ''


        },

        /**
         * エラーメッセージ
         */
        ErrMsg: [],

        /** PUSH通知No情報
         * @type {string, string}
         */
        NofityNo: {},

        /** 外出者情報
        * @classdesc 外出者情報
        */
        SelectVisitor:{
            /**
             * 来店通知ID
             * @type {number}
             */
            cdRtt: '',
            /**
             * チップNO
             * @type {number}
             */
            chipNo: '',
            /**
             * 顧客ID
             * @type {number}
             */
            cstmerCd: '',
            /**
             * 移動先エリアコード
             * @type {number}
             */
            tAreaShokiCd: '',
            /**
             * 移動先フロアコード
             * @type {number}
             */
            tFloorShokiCd: '',
        },

    }


    /////////
    // ビジネスロジック
    /////////

    L30341Biz = {

        //--------------------------------
        //初期データ取得
        //--------------------------------
        GetData: function () {

            //初期データ取得
            L3Common.get(L30341Model.Setting.Action.GetClosedCustomerData + '?' + (new Date().getTime()),
                function (response) {

                    if (response != "" && !L3Common.isNullOrEmpty(response))
                    {
                        var updateTag = null;
                        updateTag = $("#chip-customer-info-board-listbox");

                        updateTag.html(response);
                    }
                    else
                    {
                        Common.errorLog("GetData 失敗");
                    }

                    $('#resultTblDetail tbody tr').on("click", L30341Biz.onclickList);
                })

        },

        //--------------------------------
        // 外出の店内エリアコード、フロアコードを取得
        //--------------------------------
        GetOutTenpoCd: function () {

            L3Common.post(L30341Model.Setting.Action.GetOutTenpo,
                {
                },
                function (response) {

                    // 外出エリアの店内エリアコードとフロアコードを取得
                    if (response != "" && !L3Common.isNullOrEmpty(response)) {
                        if( !L3Common.isNullOrEmpty(response.CdTArea)) {
                            L30341Model.Setting.CdOutTenpoArea = response.CdTArea;
                        }
                        if (!L3Common.isNullOrEmpty(response.CdTFloor)) {
                            L30341Model.Setting.CdOutTenpoFloor = response.CdTFloor;
                        }
                    }
                    else {
                        Common.errorLog("GetOutTenpoCd 失敗");
                    }
                })
        },

        //------------------------------
        //外出リスト　クリック処理
        //------------------------------
        onclickList: function (e) {

            L30341Biz.tr_default("#resultTblDetail");
            L30341Biz.tr_click($(this));
            L30341Model.SelectVisitor.cdRtt = $(this).attr("rttid");
            L30341Model.SelectVisitor.chipNo = $(this).attr("chipNo");
            L30341Model.SelectVisitor.cstmerCd = $(this).attr("cstmerCd");
            L30341Model.SelectVisitor.tAreaShokiCd = $(this).attr("tAreaShokiCd");
            L30341Model.SelectVisitor.tFloorShokiCd = $(this).attr("tfloorCd");

            $("#kyuukei").prop('disabled', false).removeClass('btn-box-left').addClass('btn-box-left_active');
            $("#taiten").prop('disabled', false).removeClass('btn-box-center').addClass('btn-box-center_active');
            $("#shosai").prop('disabled', false).removeClass('btn-box-right').addClass('btn-box-right_active');
        },


        //------------------------------
        // 標準色に戻す
        //------------------------------
        tr_default: function (tblID) {

            var vTR = tblID + " tr td";
            $(vTR).removeClass('select');
        },


        //------------------------------
        // 選択色を設定する
        //------------------------------
        tr_click: function (trID) {

            trID.find('td').addClass('select');
        },


        //------------------------------
        // 詳細画面のロードが終わった時の処理
        //------------------------------
        detailLoadComp: function () {

            // ロードパネルを消す
            L3Common.LoadComplete();
        },

        //------------------------------
        // 詳細画面の登録ボタンが押された時の処理
        //------------------------------
        detailRegist: function () {
            L30341Biz.detailReStart();
        },

        //------------------------------
        // 詳細画面のキャンセルボタンが押された時の処理
        //------------------------------
        detailCancel: function () {
            L30341Biz.detailReStart();
        },

        //------------------------------
        // 詳細画面の復帰処理
        //------------------------------
        detailReStart: function () {

            // お客様情報取得
            L30341Biz.GetData();

            // ボタン非活性(画像切替)
            $("#kyuukei").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
            $("#taiten").prop('disabled', true).removeClass('btn-box-center_active').addClass('btn-box-center');
            $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');

            // キューをクリアする
            gPushQueue.queueClear();

            // キューの監視を再開する
            gPushQueue.StartMonitor();

        },

        /**
         * 詳細画面
         * @param {string} cdKaisya - 会社コード
         * @param {string} cdTenpo - 店舗コード
         * @param {string} cdRtt - 来店通知ID
         * @param {string} chipNo - チップNo
         ----------------------------------------------------
            来店詳細画面を開くときのパラメータ
            来店通知：rttId
            チップNO：chipNo
            戻りURL（クエリ付き）：backUrl
            目的動作モード（1:参照、2:編集）：modeM
            同伴者動作モード（1:参照、2:編集）：modeD
            ご用命動作モード（1:参照、2:編集）：modeG
            申し送り作モード（1:参照、2:編集）：modeT
            留意事項動作モード（1:参照、2:編集）：modeR
            呈茶実績動作モード（1:参照、2:編集）：modeC
         ----------------------------------------------------
         */
        dispVisitorDetail: function (cdKaisya, cdTenpo, cdRtt, chipNo) {

            // PUSH通知キュー監視停止
            gPushQueue.StopMonitor();

            // ロードパネルを出す
            L3Common.Loading();

            // 詳細画面を表示する
            SC9L00243.Show(cdRtt, chipNo,
                location.href,
                "2", "2", "2", "2", "2", "2",
                L30341Biz.detailLoadComp,
                L30341Biz.detailRegist,
                L30341Biz.detailCancel);
        },


        /**
         * 無料洗車情報取得
         */
        getFreeWash: function (id) {
            var p = L3Common.post(L30341Model.Setting.Action.GetFreeWash,
                {
                    rttId: id
                })
            return p
        },

        /**
         * 洗車キャンセル
         */
        cancelWash: function (washNo) {
            var p = L3Common.post(L30341Model.Setting.Action.CancelWash,
                {
                    washNo: washNo
                })
            return p
        },

        /**
         * 退店登録
         */
        registOutside: function (id, no, cstmr, chipType) {
            return L3Common.post(L30341Model.Setting.Action.RegistOutSide,
                {
                    rttId: id,
                    chipNo: no,
                    cstmrId: cstmr,
                    chipType: chipType
                })
        },

        /**
         * 店内エリア移動
         */
        SetMoveVisitor: function (id, no, orgFloor, orgTArea, tAreaShokiCd) {

            return L3Common.post(L30341Model.Setting.Action.SetMoveVisitor,
                {
                    rttid: id,
                    chipNo: no,
                    orgTFloor: orgFloor,
                    orgTArea: orgTArea,
                    tAreaShokiCd: tAreaShokiCd,
                })
        },

        /**
         * 外出戻り顧客 店内移動処理
         */
        SetReturnVisiter: function () {

            // ボタン非活性(画像切替)
            $("#kyuukei").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
            $("#taiten").prop('disabled', true).removeClass('btn-box-center_active').addClass('btn-box-center');
            $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');


            /* 処理中パネル表示 */
            L3Common.Loading();

            var d = L30341Biz.SetMoveVisitor(L30341Model.SelectVisitor.cdRtt,
                                             L30341Model.SelectVisitor.chipNo,
                                             L30341Model.Setting.CdOutTenpoFloor,
                                             L30341Model.Setting.CdOutTenpoArea,
                                             L30341Model.SelectVisitor.tAreaShokiCd)
            d.done(function (ret) {
                if (ret != "0") {
                    // エラー処理
                    Common.errorLog('外出戻処理API失敗');
                    L3Common.ErrDailog(L30341Model.ErrMsg[0] + ret);
                }

                // 処理中パネル非表示 
                L3Common.LoadComplete();

                // リスト選択色解除
                L30341Biz.tr_default("#resultTblDetail");
            });
            d.fail(function (response) {

                // エラー処理
                Common.errorLog('外出戻処理API失敗');
                L3Common.ErrDailog(L30341Model.ErrMsg[0] + response);

                // 処理中パネル非表示 
                L3Common.LoadComplete();

                // リスト選択色解除
                L30341Biz.tr_default("#resultTblDetail");
            });

        },

        //------------------------------
        //退店処理
        //------------------------------
        CustomerCancel: function () {

            // ボタン非活性(画像切替)
            $("#kyuukei").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
            $("#taiten").prop('disabled', true).removeClass('btn-box-center_active').addClass('btn-box-center');
            $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');


            /* 処理中パネル表示 */
            L3Common.Loading();

            var d = L30341Biz.getFreeWash(L30341Model.SelectVisitor.cdRtt)
            d.done(function (washNo) {
                if (washNo == -2)   // 異常終了
                {
                    // エラー処理
                    Common.errorLog('洗車枠解放API失敗');
                    L3Common.ErrDailog("洗車枠の解放に失敗しました");

                    // リスト選択色解除
                    L30341Biz.tr_default("#resultTblDetail");

                    // 処理中パネル非表示
                    L3Common.LoadComplete();

                }
                else if (washNo < 0) {
                    var q = L30341Biz.registOutside(
                             L30341Model.SelectVisitor.cdRtt,
                             L30341Model.SelectVisitor.chipNo,
                             L30341Model.SelectVisitor.cstmerCd)
                    q.done(function (ret) {
                        if (ret != "0") {
                            // エラー処理
                            Common.errorLog('退店処理API失敗');
                            L3Common.ErrDailog(L30341Model.ErrMsg[1] + ret);

                            // リスト選択色解除
                            L30341Biz.tr_default("#resultTblDetail");
                        }
                        // 処理中パネル非表示 
                        L3Common.LoadComplete();
                    });

                    q.fail(function (ret) {
                        // エラー処理
                        Common.errorLog('退店処理API失敗');
                        L3Common.ErrDailog(L30341Model.ErrMsg[1] + ret);

                        // 処理中パネル非表示 
                        L3Common.LoadComplete();

                        // リスト選択色解除
                        L30341Biz.tr_default("#resultTblDetail");
                    });
                }
                else {
                    // 処理中パネル非表示 
                    L3Common.LoadComplete();

                    L3Common.openDialog('洗車キャンセル確認', '未完了の洗車予約が存在します。<br>予約をキャンセルしますか？',
                        function () {
                            var cancel = L3Common.post(L30341Model.Setting.Action.CancelWash,
                                {
                                    rttId: L30341Model.SelectVisitor.cdRtt
                                });
                            cancel.done(function (ret) {
                                if (ret != "0") {
                                    // エラー処理
                                    Common.errorLog('退店処理API失敗');
                                    L3Common.ErrDailog(L30341Model.ErrMsg[1] + ret);
                                }
                                var regist =　L30341Biz.registOutside(
                                    L30341Model.SelectVisitor.cdRtt,
                                    L30341Model.SelectVisitor.chipNo,
                                    L30341Model.SelectVisitor.cstmerCd);
                                regist.done(function (ret) {
                                    if (ret != "0") {
                                        // エラー処理
                                        Common.errorLog('退店処理API失敗');
                                        L3Common.ErrDailog(L30341Model.ErrMsg[1] + ret);
                                    }
                                });

                            });
                        },
                        function () {
                            // リスト選択色解除
                            L30341Biz.tr_default("#resultTblDetail");
                        },
                        true);
                }
            });
            d.fail(function (response) {

                // リスト選択色解除
                L30341Biz.tr_default("#resultTblDetail");

                // エラー処理
                Common.errorLog('退店処理API失敗');
                L3Common.ErrDailog(L30341Model.ErrMsg[1] + response);

                // 処理中パネル非表示 
                L3Common.LoadComplete();
            });
        },

        /**
         * aJaxエラー時の処理
         * 
         * @Param {string} エラーログ用メッセージ
         */
        aJaxErr: function (msg) {
            console.error(msg);
            Common.errorLog(msg); // サーバーにエラーlog送信
            L3Common.ErrDailog(msg);
        }

    }
})();


// ログ出力初期化
var log = new L3Log(L30341Const.FUNC_ID, L30341Model.Setting.PushUser);


$(function () {

    /* 処理中パネル表示 */
    L3Common.Loading();

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30341Const.FUNC_ID + '@' + L30341Model.Setting.CdKaisya + L30341Model.Setting.CdTenpo;
        };
    }
    gPushQueue.pushIntervalTimer = 10;

    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        L30341.pushRecv(pushData);
    });

    // PUSH通知番号の取得
    L3Common.get(L30341Model.Setting.Action.NofityNo + '?' + (new Date().getTime()),
        function (data) {
            L30341Model.NofityNo = data;

            // 監視対象IDを設定
            var pushIds = [];   // IDリスト
            for (var id in L30341Model.NofityNo) {
                pushIds.push(Number(id));
            }
            // PUSH通知キュー監視へターゲットとなる通知IDをセット
            gPushQueue.SetPushAbleId(pushIds);
            // PUSH通知キュー監視開始
            gPushQueue.StartMonitor();

        });

    //---------------------
    //初期データ取得
    //---------------------
    L30341Biz.GetData();

    //---------------------
    //店内エリアコード、フロアコード取得
    //---------------------
    L30341Biz.GetOutTenpoCd();

    ///////////////////
    /// 初期化
    ///////////////////
    $(document).ready(function (e) {

        //------------------------------
        //休憩ボタン
        //------------------------------
        $('#kyuukei').on("click", function () {
            L30341Biz.SetReturnVisiter();
        });

        //------------------------------
        //退店ボタン
        //------------------------------
        $('#taiten').on("click", function () {
            //TODO: 関数の設定
            L30341Biz.CustomerCancel();
        });

        //------------------------------
        //詳細ボタン
        //------------------------------
        $('#shosai').on("click", function () {
            L30341Biz.dispVisitorDetail(L30341Model.Setting.CdKaisya, L30341Model.Setting.CdTenpo, L30341Model.SelectVisitor.cdRtt, L30341Model.SelectVisitor.chipNo);
        });

        // ボタン非活性
        $("#kyuukei").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
        $("#taiten").prop('disabled', true).removeClass('btn-box-center_active').addClass('btn-box-center');
        $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');
    })

    /* 処理中パネル非表示 */
    L3Common.LoadComplete();
});
