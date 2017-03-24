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

    /**
     * 来店者情報取得
     * @param {number} rttId - 来店通知ID
     * @param {number} chipNo - チップNo
     * @return {Visitor}
     */
    getVisitorInfo: function (rttId, chipNo) {
        var result = null;
        for (var areaCd in this.areas) {
            var area = this.areas[areaCd];
            result = area.visitors.find(function (item) {
                return rttId == item.id && chipNo == item.chipNo;
            });
            if (!L3Common.isNullOrEmpty(result)) {
                return result;
            }
        }
        return result;
    },

    areas: {
        'TAITEN': {
            visitors: [],
        }
    },

    isDragging: false,

    /**
     * ドラッグ状態設定
     * @param {bool} flag - ドラッグ状態フラグ
     */
    setDragging: function (flag) {
        this._isDragging = flag;
        if (flag) {
            gPushQueue.StopMonitor();
        }
        else {
            gPushQueue.StartMonitor();
        }
    }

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

        MIXIN: 'App',

        AREA_NAME: 'TAITEN',
        // イベント名称
        EVENT: {
            GET_CLOSEDDATA: 'GetClosedData',
        },

        // API
        API: {
            REGIST_INSIDE: 'RegistInside',
        },

        /**
         * 受信用 退店取消操作通知ID
         */
        RECEIVE_NOTIFY: {
            /**
             * 退店リスト[SC9L30334] 4190
             */
            VISITOR_TENPO_OUT_TAITEN: '4190'
        },

        POPUP: 'popupFrame',

        // 画像イメージなし
        NO_PICTURE: '/image/no_image.png',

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
             * アプリケーションのベースURL
             * @type {string}
             */
            BaseUrl: '',
            /**
             * Action URL
             */
            Action: {
                GetClosedData: "",
                RegistInside: "",
                PushVisitor: "",
                NofityNo: "",
                Detail: "",
            },
            /**
             * 他画面
             */
            Screen: {
                /**
                 * お客様行先画面
                 * クエリストリング
                 * cdKaisy: 会社コード
                 * cdTenpo: 店舗コード
                 */
                Main: ''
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


        /** 来店者＆移動前駐車エリア情報
         * @classdesc 来店者情報
         */
        Data: {},

        /** 来店者情報
        * @classdesc 来店者情報
        */
        Visitor: function () {
            /**
             * 来店通知ID
             * @type {number}
             */
            this.id = null;
            /**
            * チップNo
            * @type {number}
            */
            this.chipNo = 0;
            /**
             * チップ区分(1:親/2:子)
             * @type {number}
             */
            this.chipType = 0;
            /**
             * 顧客ID
             * @type {number}
             */
            this.cstmrId = 0;
            /*
             * お客様名同一フラグ(0:別/1:同一)
             * @type {string}
             */
            this.same = '1';
            /**
            * お客様カナ姓
            * @type {string}
            */
            this.kanaSei = '';
            /**
             * お客様カナ名
             * @type {string}
             */
            this.kanaMei = '';
            /**
             * 使用者カナ姓
             * @type {string}
             */
            this.userSei = '';
            /**
             * 使用者カナ名
             * @type {string}
             */
            this.userMei = '';
            /**
             * 来店時間
             * @type {string}
             */
            this.entryDate = '';
            /**
             * 退店予定時間
             * @type {string}
             */
            this.outsideDate = '';
            /**
             * 車両
             * @type {string}
             */
            this.vehicle = '';
            /**
             * 色
             * @type {string}
             */
            this.color = '';
            /**
             * 整理番号
             * @type {string}
             */
            this.number = '0000';
            /**
             * 同伴者
             * @type {string}
             */
            this.companion = '';
            /**
             * 来店目的コード
             * @type {string}
             */
            this.purposeCode = '';
            /**
             * 来店目的/入庫区分
             * @type {string}
             */
            this.purpose = '';
            /**
             * 作業ステータスコード
             * @type {string}
             */
            this.statusCode = '';
            /**
             * テーブルNo
             * @type {number}
             */
            this.tableNo = null;
            /**
             * 応対SC社員コード
             * @type {string}
             */
            this.scId = '';
            /**
             * 応対SC社員名
             * @type {string}
             */
            this.scName = '';
            /**
             * 来店者写真へのパス
             * @type {string}
             */
            this.facePix = '';
            /**
             * 呈茶指示(0:指示なし/1:指示あり)
             * @type {number}
             */
            this.teaServing = 0;
            /**
             * 呈茶不要区分
             * @type {number}
             */
            this.teaRequire = 1;
            /**
             * 最終呈茶実績日時
             * @type {string}
             */
            this.lastTeicyaDate = '';
            /** 納車時駐車エリアコード [直前の駐車エリアコード]
            * @type {string}
            */
            this.panousya = '';
            /**
            * 特記事項有無フラグ
            * @type {string}
            */
            this.reportsFlag = '';
            /**
             * 特記事項
             * @type {string}
             */
            this.reports = '';
            /**
            * 留意事項有無フラグ
            * @type {string}
            */
            this.notesFlag = '';
            /**
             * 留意事項
             * @type {string}
             */
            this.notes = '';
            /**
             * TODO ID (NULL:TODOなし/その他:TODO ID)
             * @type {number}
             */
            this.todo = null;
            /**
             * メモ
             * @type {string}
             */
            this.memo = '';
            /**
             * 誕生日フラグ
             * @type {string}
             */
            this.birthdayFlag = '';
            /**
             * 新規フラグ
             * @type {string}
             */
            this.newFlag = '';
            /**
             * 退店フラグ
             * @type {bool}
             */
            this.isTaiten = false;
            /**
            * 同伴者画像リスト;
            * @type{Array.<string>}
            */
            this.companionImages = [];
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
        // アプリケーションのベースURL
        baseUrl: '',

        //--------------------------------
        //初期データ取得
        //--------------------------------
        GetData: function (flgMount) {
            //初期データ取得
            L3Common.get(L30334Model.Setting.Action.GetClosedCustomerData + '?' + (new Date().getTime()),
                function (response) {

                    //if (!L3Common.isNullOrEmpty(response.TaitenCustomer))
                    if (!L3Common.isNullOrEmpty(response) || response != "")
                    {
                        var updateTag = null;
                        updateTag = $("#CustomerListArea");
                        updateTag.html(response);
                    }
                    else
                    {
                        // 
                    }

                    $('#resultTblDetail tbody tr').on("click", L30334Biz.onclickList);
                })
        },


        //------------------------------
        //ドロップ処理
        //------------------------------
        onDropCustomer: function (e) {

            /* 処理中パネル表示 */
            //L30334._Loading();

            var text = e.dataTransfer.getData('text');
            var data = JSON.parse(text);

            //退店キャンセル処理のAPI実行
            var p = L3Common.post(L30334Model.Setting.Action.RegistInside,
                    {
                        id: data.rttId,
                        chipNo: data.chipNo,
                        cstmrId: data.cstmr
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
                //L30334._LoadComplete();
            });
        },

        //------------------------------
        //退店キャンセル処理
        //------------------------------
        CustomerCancel: function () {

            /* 処理中パネル表示 */
            //L30334._Loading();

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
                //L30334._LoadComplete();
            });
        },

        //------------------------------
        //戻るボタン　クリック処理
        //------------------------------
        onclick: function (e) {

            L30334._Loading();

            window.location.href = L30334Model.Setting.Screen.Main;
        },

        //------------------------------
        //退店リスト　クリック処理
        //------------------------------
        onclickList: function (e) {

            L30334Biz.tr_default("#resultTblDetail");
            L30334Biz.tr_click($(this));

            // クリックがされたら活性
            $("#hukki").prop('disabled', false);
            $("#shosai").prop('disabled', false);
            //$("#hukki").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');
            //$("#shosai").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');


            L30334Model.SelectVisitor.cdRtt = $(this).attr("rttid");
            L30334Model.SelectVisitor.chipNo = $(this).attr("chipNo");
            L30334Model.SelectVisitor.cstmerCd = $(this).attr("cstmerCd");
        },


        //------------------------------
        // 標準色に戻す
        //------------------------------
        tr_default: function (tblID) {
            var vTR = tblID + " tr";
            $(vTR).css("background-color", "#ffffff");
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
    app.ev = riot.observable();
    app.pathPrefix = L30334Model.Setting.PathPrefix;
    //app.faceCameraImagePrefix = L30334Model.Setting.FaceCameraImagePathBase // 顔画像パス基準位置
    riot.mixin(L30334Const.MIXIN, app);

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
        //戻る
        //------------------------------
        $('#back').on("click", function () {
            L30334Biz.onclick();
        });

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

    })

    /**
     * お客様詳細ポップアップ
     * @event {PopupVisitorDetail}
     * @type {object}
     * @property {number} rttId - 来店通知ID
     */
    app.ev.on('PopupVisitorDetail', function (data) {
        L30334Biz.popupVisitorDetail(L30334Model.Setting.CdKaisya, L30334Model.Setting.CdTenpo, data.rttId, data.chipNo);

        /*
            来店詳細画面を開くときのパラメータ
            来店通知：rttId
            チップNO：chipNo
            戻りURL（クエリ付き）：backUrl
            目的動作モード（1:参照、2:編集）：modeM
            同伴者動作モード（1:参照、2:編集）：modeD
            ご用命動作モード（1:参照、2:編集）：modeG
            申し送り作モード（1:参照、2:編集）：modeT
            留意事項動作モード（1:参照、2:編集）：modeR        
        */
    });

    /* 処理中パネル非表示 */
    L30334._LoadComplete();
});
