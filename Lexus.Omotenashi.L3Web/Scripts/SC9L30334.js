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
         * 処理中パネル表示
         */
        _Loading: function () {
            $("#L30334-divLoadingIcon").css("visibility", "visible");
        },

        /**
         * 処理中パネル非表示
         */
        _LoadComplete: function () {
            $("#L30334-divLoadingIcon").css("visibility", "hidden");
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
         * 受信用 退店取消操作通知ID
         */
        RECEIVE_NOTIFY: {
            /**
             * 退店リスト[SC9L30334] 4190
             */
            VISITOR_TENPO_OUT_TAITEN: '4190'
        },

        // いずれ消す
        POPUP: 'popupFrame',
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
                        updateTag = $("#CustomerListArea");
                        updateTag.html(response);
                    }

                    $('#resultTblDetail tbody tr').on("click", L30334Biz.onclickList);
                })
        },

        //------------------------------
        //退店キャンセル処理
        //------------------------------
        CustomerCancel: function () {

            // ボタン非活性
            $("#hukki").prop('disabled', true);
            $("#shosai").prop('disabled', true);

            /* 処理中パネル表示 */
            L30334._Loading();

            //退店キャンセル処理のAPI実行
            var p = L3Common.post(L30334Model.Setting.Action.RegistInside,
                    {
                        id: L30334Model.SelectVisitor.cdRtt,
                        chipNo: L30334Model.SelectVisitor.chipNo,
                        cstmrId: L30334Model.SelectVisitor.cstmerCd
                    });

            //API実行成功の場合
            p.done(function (response) {
                if (response === L3Const.ERR_CODE.SUCCESS) {
                }
                else {
                    log.error(response, '退店キャンセル処理API失敗');
                    alert(L30334Model.Setting.ErrMsg + response);
                }
            });
            p.fail(function (response) {
                log.error(response, '退店キャンセル処理API失敗');
                alert(L30334Model.Setting.ErrMsg + response);
            });
            p.always(function (response) {
                /* 処理中パネル非表示 */
                L30334._LoadComplete();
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

            $("#hukki").prop('disabled', false);
            $("#shosai").prop('disabled', false);
        },


        //------------------------------
        // 標準色に戻す
        //------------------------------
        tr_default: function (tblID) {
            var vTR = tblID + " tr";
            $(vTR).css("background-color", "#1E1E1E");
        },


        //------------------------------
        // 選択色を設定する
        //------------------------------
        tr_click: function (trID) {

            trID.css("background-color", "#e49e61");
        },


        /**
         * お客様詳細ポップアップ
         * @param {string} cdKaisya - 会社コード
         * @param {string} cdTenpo - 店舗コード
         * @param {string} cdRtt - 来店通知ID
         * @param {string} chipNo - チップNo
         */
        popupVisitorDetail: function (cdKaisya, cdTenpo, cdRtt, chipNo) {
            gPushQueue.StopMonitor();
            var url = L30334Model.Setting.Action.Detail +
                '?cdKaisya=' + encodeURIComponent(cdKaisya) +
                '&cdTenpo=' + encodeURIComponent(cdTenpo) +
                '&cdRtt=' + encodeURIComponent(cdRtt) +
                '&chipNo=' + encodeURIComponent(chipNo);
            L3Common.openPopup({
                id: L30334Const.POPUP,
                size: [1080, 1920],
                posi: ['0', '0'],
                src: url,
                zidx: 999
            });
        }
    }
})();


// ログ出力初期化
var log = new L3Log(L30334Const.FUNC_ID, L30334Model.Setting.PushUser);


$(function () {

    /* 処理中パネル表示 */
    L30334._Loading();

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
        L30334Biz.GetData(false);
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
    L30334Biz.GetData(true);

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
            L30334Biz.popupVisitorDetail(L30334Model.Setting.CdKaisya, L30334Model.Setting.CdTenpo, L30334Model.SelectVisitor.cdRtt, L30334Model.SelectVisitor.chipNo);
        });

        // ボタン非活性
        $("#hukki").prop('disabled', true);
        $("#shosai").prop('disabled', true);
    })

    /* 処理中パネル非表示 */
    L30334._LoadComplete();
});
