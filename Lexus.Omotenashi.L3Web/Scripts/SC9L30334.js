//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 野田
// 作成日：2017/03/23
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/03/23       NTPS 野田        新規作成
//

/**
 *グローバル変数
 */

// 画面処理
var L30334;
// 画面内定数
var L30334Const;
// ビジネスロジック
var L30334Biz;
// 画面データモデル
var L30334Model;

var app = {
};


(function () {

    L30334 = {
        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup(L30334Const.POPUP);
            gPushQueue.StartMonitor();
        },
    },

    /////////
    // 定数
    /////////

    L30334Const = {
        /**
         * 機能ID
         */
        FUNC_ID: 'SC9L30334',

        /**
         * 画面名
         */
        POPUP: 'SC9L30334',

        /** 復元・詳細ボタン状態定数
         * @type {string, number}
         */
        BUTTON_STATUS: {
            ACTIVE: 1,
            NON_ACTIVE: 0
        },
    }

    /////////
    // 画面データモデル
    /////////
    L30334Model = {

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
             * エラーメッセージ
             */
            ErrMsg: '',

        },

        /** PUSH通知No情報
         * @type {string, string}
         */
        NofityNo: {},

        /** 退店者情報
        * @classdesc 退店者情報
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
            chipNo:'',
            /**
             * 顧客ID
             * @type {number}
             */
            cstmerCd: '',
        },

    }


    /////////
    // ビジネスロジック
    /////////

    L30334Biz = {

        //--------------------------------
        //初期データ取得
        //--------------------------------
        GetData: function () {

            //初期データ取得
            L3Common.get(L30334Model.Setting.Action.GetClosedCustomerData + '?' + (new Date().getTime()),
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

                    $('#resultTblDetail tbody tr').on("click", L30334Biz.onclickList);
                })
        },

        //------------------------------
        //退店キャンセル処理
        //------------------------------
        CustomerCancel: function () {

            // ボタン非活性(画像切替)
            L30334Biz.updateButtonStatus(L30334Const.BUTTON_STATUS.NON_ACTIVE);

            /* 処理中パネル表示 */
            L3Common.Loading();

            //退店キャンセル処理のAPI実行
            var p = L3Common.post(L30334Model.Setting.Action.RegistInside,
                    {
                        id: L30334Model.SelectVisitor.cdRtt,
                        chipNo: L30334Model.SelectVisitor.chipNo,
                        cstmrId: L30334Model.SelectVisitor.cstmerCd
                    });

            //API実行成功の場合
            p.done(function (response) {
                if (response === L3Const2.ERR_CODE.SUCCESS) {
                }
                else {

                    // リスト選択色解除
                    L30334Biz.tr_default("#resultTblDetail");

                    // エラー処理
                    Common.errorLog('退店キャンセル処理API失敗');
                    L3Common.ErrDailog(L30334Model.Setting.ErrMsg + response);
                }
            });
            p.fail(function (response) {

                // リスト選択色解除
                L30334Biz.tr_default("#resultTblDetail");

                // エラー処理
                Common.errorLog('退店キャンセル処理API失敗');
                L3Common.ErrDailog(L30334Model.Setting.ErrMsg + response);
            });
            p.always(function (response) {
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });
        },

        //------------------------------
        //退店リスト　クリック処理
        //------------------------------
        onclickList: function (e) {

            L30334Biz.tr_default("#resultTblDetail");
            L30334Biz.tr_click($(this));
            L30334Model.SelectVisitor.cdRtt = $(this).attr("rttid");
            L30334Model.SelectVisitor.chipNo = $(this).attr("chipNo");
            L30334Model.SelectVisitor.cstmerCd = $(this).attr("cstmerCd");
            if (L30334Biz.isPastData($(this).attr("rttid"))) {
                //検知日が過去日である場合
                L30334Biz.updateButtonStatus(L30334Const.BUTTON_STATUS.NON_ACTIVE);
            } else {
                //検知日が当日である場合
                L30334Biz.updateButtonStatus(L30334Const.BUTTON_STATUS.ACTIVE);
            }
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
            L30334Biz.detailReStart();
        },

        //------------------------------
        // 詳細画面のキャンセルボタンが押された時の処理
        //------------------------------
        detailCancel: function () {
            L30334Biz.detailReStart();
        },

        //------------------------------
        // 詳細画面の復帰処理
        //------------------------------
        detailReStart: function () {

            // お客様情報取得
            L30334Biz.GetData();

            // ボタン非活性(画像切替)
            L30334Biz.updateButtonStatus(L30334Const.BUTTON_STATUS.NON_ACTIVE);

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
                "1", "1", "2", "2", "2", "1",
                L30334Biz.detailLoadComp,
                L30334Biz.detailRegist,
                L30334Biz.detailCancel);
        },

        /**
         * 過去日データ確認
         * @param {number}   rttId - 来店通知ID
         * @return {boolean} 過去日: true , 本日: false
         */
        isPastData: function (rttId) {
            //検知日時取得
            var tDateStr = $("[rttid='" + rttId + "']").find(".visitingtime").data("dt");
                //現在日付取得
            var nDate    = new Date();
            var year     = nDate.getFullYear();
            var month    = nDate.getMonth();
            var day      = nDate.getDate();
            return (new Date(Date.parse(tDateStr)) < new Date(year, month, day)) ? true : false;
        },

        /**
         * 復元・ボタン状態変更
         * @param {number} bStat - 変更後ボタン状態 0: 非活性, 1: 活性 
         */
        updateButtonStatus: function (bStat) {
            var STATUS = L30334Const.BUTTON_STATUS;

            switch (bStat) {
                case STATUS.ACTIVE:
                    $("#hukki").prop('disabled', false).removeClass('btn-box-left').addClass('btn-box-left_active');
                    $("#shosai").prop('disabled', false).removeClass('btn-box-right').addClass('btn-box-right_active');
                    break;
                case STATUS.NON_ACTIVE:
                    $("#hukki").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
                    $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');
                    break;
                default:
                    break;

            }
        }
    }
})();


// ログ出力初期化
var log = new L3Log(L30334Const.FUNC_ID, L30334Model.Setting.PushUser);


$(function () {

    /* 処理中パネル表示 */
    L3Common.Loading();

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30334Const.FUNC_ID + '@' + L30334Model.Setting.CdKaisya + L30334Model.Setting.CdTenpo;
        };
    }
    gPushQueue.pushIntervalTimer = 10;


    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        L30334Biz.GetData();
        L30336.load()
    });


    // PUSH通知番号の取得
    L3Common.get(L30334Model.Setting.Action.NofityNo + '?' + (new Date().getTime()),
        function (data) {
            L30334Model.NofityNo = data;

            // 監視対象IDを設定
            var pushIds = [];   // IDリスト
            for (var id in L30334Model.NofityNo) {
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
    L30334Biz.GetData();

    ///////////////////
    /// 初期化
    ///////////////////
    $(document).ready(function (e) {

        //------------------------------
        //復帰ボタン
        //------------------------------
        $('#hukki').on("click", function () {
            L30334Biz.CustomerCancel();
        });

        //------------------------------
        //詳細ボタン
        //------------------------------
        $('#shosai').on("click", function () {
            L30334Biz.dispVisitorDetail(L30334Model.Setting.CdKaisya, L30334Model.Setting.CdTenpo, L30334Model.SelectVisitor.cdRtt, L30334Model.SelectVisitor.chipNo);
        });

        // ボタン非活性
        L30334Biz.updateButtonStatus(L30334Const.BUTTON_STATUS.NON_ACTIVE);
    })

    /* 処理中パネル非表示 */
    L3Common.LoadComplete();
});
