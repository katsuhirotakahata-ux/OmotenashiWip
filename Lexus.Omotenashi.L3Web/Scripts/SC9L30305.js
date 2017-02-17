//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 倉橋
// 作成日：2016/09/29
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/09/29       NTPS 倉橋        新規作成
//

/**
 *グローバル変数
 */

// 画面処理
var L30305;
// 画面内定数
var L30305Const;
// ビジネスロジック
var L30305Biz;
// 画面データモデル
var L30305Model;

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

    L30305 = {
        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup(L30305Const.POPUP);
            gPushQueue.StartMonitor();
        },

        /**
         * 処理中パネル表示
         */
        _Loading: function () {
            $("#L30305-divLoadingIcon").css("visibility", "visible");
        },

        /**
         * 処理中パネル非表示
         */
        _LoadComplete: function () {
            $("#L30305-divLoadingIcon").css("visibility", "hidden");
        },
    },

    /////////
    // 定数
    /////////

    L30305Const = {
        /**
         * 機能ID
         */
        FUNC_ID: 'SC9L30305',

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
             * 退店リスト[SC9L30305] 4190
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
    L30305Model = {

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
                GetVehicleNousyaStatus: "", // 車両ステータス取得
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

            /**
             * 作業遅延時間
             */
            DelayAlertTime: 0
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
             * 車両ID
             * @type {number}
             */
            this.idVehicle = null;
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
             * 車両ステータス
             * @type {decimal}
             */
            this.vehicleStatus = '';
            /**
             * 整理番号
             * @type {string}
             */
            this.uketukeStatus = '';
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

    }


    /////////
    // ビジネスロジック
    /////////

    L30305Biz = {
        // アプリケーションのベースURL
        baseUrl: '',

        //--------------------------------
        //初期データ取得
        //--------------------------------
        GetData: function (flgMount) {
            //初期データ取得
            L3Common.get(L30305Model.Setting.Action.GetClosedCustomerData + '?' + (new Date().getTime()),
                function (response) {
                    if (!L3Common.isNullOrEmpty(response.TaitenCustomer)) {
                        response.TaitenCustomer.forEach(function (customer) {
                            var visitor = app.areas[L30305Const.AREA_NAME].visitors.find(function (elm) {
                                return elm.id == customer.CdRtt && elm.chipNo == customer.NoRchip;
                            });
                            if (L3Common.isNullOrEmpty(visitor)) {
                                visitor = new L30305Model.Visitor();
                                app.areas[L30305Const.AREA_NAME].visitors.push(visitor);
                            }
                            visitor.id = customer.CdRtt;
                            visitor.idVehicle = customer.CdVehicle;
                            visitor.chipNo = customer.NoRchip;
                            visitor.chipType = customer.KbRchip;
                            visitor.cstmrId = customer.CdCstmr;
                            visitor.same = customer.KbOnaji;
                            visitor.kanaSei = customer.KnMeigise;
                            visitor.kanaMei = customer.KnMeigime;
                            visitor.userSei = customer.KnSiyosei;
                            visitor.userMei = customer.KnSiyomei;
                            visitor.newFlag = customer.FgNew;
                            visitor.entryDate = customer.DtUketsike;
                            visitor.outsideDate = customer.TmUmodori;
                            visitor.vehicle = customer.MJSyasyu;
                            visitor.number = customer.NoNoseiri;
                            visitor.purposeCode = customer.CdUmokuteki
                            visitor.purpose = customer.MjMokuteki;
                            visitor.tableNo = customer.CdTableNo;
                            visitor.scName = customer.KjTanscmei;
                            visitor.isTaiten = true;
                            visitor.hkDate = customer.HkDate;
                            visitor.statusCode = customer.CdStatusWork;
                            visitor.uketukeStatus = customer.uketukeStatus;
                            visitor.vehicleStatus = customer.vehicleStatus;

                            visitor.facePix = customer.MjSkaoimg;

                            visitor.reportsFlag = customer.FgTakubetu;
                            visitor.notesFlag = customer.KbRyuui;
                            visitor.todo = customer.CdTodoId;
                            visitor.birthdayFlag = customer.FgTanjyobi;
                            visitor.taitenDate = customer.DdTaiten;

                            for (var i = 0; i < customer.MjSkaoimgs.length; i++) {
                                visitor.companionImages[i] = customer.MjSkaoimgs[i];
                            }
                        });
                        for (var i = 0; i < app.areas[L30305Const.AREA_NAME].visitors.length; i++) {
                            var v = response.TaitenCustomer.find(function (elm) {
                                return app.areas[L30305Const.AREA_NAME].visitors[i].id == elm.CdRtt &&
                                       app.areas[L30305Const.AREA_NAME].visitors[i].chipNo == elm.NoRchip;
                            });
                            if (L3Common.isNullOrEmpty(v)) {
                                app.areas[L30305Const.AREA_NAME].visitors.splice(i, 1);
                            }
                        }
                    }
                    else {
                        // 退店客リストが空の場合はリストを空にする
                        app.areas[L30305Const.AREA_NAME].visitors.splice(0, app.areas[L30305Const.AREA_NAME].visitors.length);
                    }

                    app.ev.trigger(L30305Const.EVENT.GET_CLOSEDDATA, null)

                    if (flgMount) {
                        riot.mount('*')
                    }
                })
        },


        //------------------------------
        //ドロップ処理
        //------------------------------
        onDropCustomer: function (e) {

            /* 処理中パネル表示 */
            //L30305._Loading();

            var text = e.dataTransfer.getData('text');
            var data = JSON.parse(text);

            // 納車キャンセルを初期化
            data.nousya = false;

            // メインチップ以外は退店処理のみ
            if (data.kbRchip != "1") {
                L30305Biz._TaitenCancel(data);
            }
            // メインチップは納車キャンセル確認をする
            else {

                L3Common.post(
                    L30305Model.Setting.Action.GetVehicleNousyaStatus,
                    {
                        rtt: data.rttId,
                        vcl: data.idVehicle
                    },
                    function (rdata, textStatus, xhr) {

                        if (rdata == true) {
                            L3Common.openDialog(
                                "車両退店選択",
                                "お客様に紐づく車両が退店中です。<br>車両の退店取消も行いますか？",
                                function () { // はい
                                    data.nousya = true;
                                    L30305Biz._TaitenCancel(data);
                                },
                                function () { // いいえ
                                    L30305Biz._TaitenCancel(data);
                                },
                                true
                            )
                        }
                        else {
                            L30305Biz._TaitenCancel(data);
                        }
                    });
            }
        },

        //------------------------------
        // 退店キャンセル
        //------------------------------
        _TaitenCancel: function (data) {

            //退店キャンセル処理のAPI実行
            var p = L3Common.post(L30305Model.Setting.Action.RegistInside,
                    {
                        id: data.rttId,
                        chipNo: data.chipNo,
                        cstmrId: data.cstmr,
                        vehicleId: data.idVehicle,
                        nousyaCancel: data.nousya,
                    });

            //API実行成功の場合
            p.done(function (response) {
                if (response === L3Const.ERR_CODE.SUCCESS) {
                }
                else {
                    log.error(response, '退店キャンセル処理API失敗');
                    alert(L30305Model.Setting.ErrMsg + response);
                }
            });
            p.fail(function (response) {
                log.error(response, '退店キャンセル処理API失敗');
                alert(L30305Model.Setting.ErrMsg + response);
            });
            p.always(function (response) {
            });
        },


        //------------------------------
        //戻るボタン　クリック処理
        //------------------------------
        onclick: function (e) {

            L30305._Loading();

            window.location.href = L30305Model.Setting.Screen.Main;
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
            var url = L30305Model.Setting.Action.Detail +
                '?cdKaisya=' + encodeURIComponent(cdKaisya) +
                '&cdTenpo=' + encodeURIComponent(cdTenpo) +
                '&cdRtt=' + encodeURIComponent(cdRtt) +
                '&chipNo=' + encodeURIComponent(chipNo);
            L3Common.openPopup({
                id: L30305Const.POPUP,
                size: [1080, 1920],
                posi: ['0', '0'],
                src: url,
                zidx: 999
            });
        }
    }
})();


// ログ出力初期化
var log = new L3Log(L30305Const.FUNC_ID, L30305Model.Setting.PushUser);


$(function () {
    app.ev = riot.observable();
    app.pathPrefix = L30305Model.Setting.PathPrefix;
    app.delayAlertTime = L30305Model.Setting.DelayAlertTime;    // 設定値マスタから作業直前基準値を取得
    app.faceCameraImagePrefix = L30305Model.Setting.FaceCameraImagePathBase // 顔画像パス基準位置
    riot.mixin(L30305Const.MIXIN, app);

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30305Const.FUNC_ID + '@' + L30305Model.Setting.CdKaisya + L30305Model.Setting.CdTenpo;
        };
    }
    gPushQueue.pushIntervalTimer = 1000;


    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        //該当する処理IDで且つ画面操作中でなければデータ再取得および再描画を実施
        if (!this._isDragging) {
            L30305Biz.GetData(false);
        }
    });


    // PUSH通知番号の取得
    L3Common.get(L30305Model.Setting.Action.NofityNo + '?' + (new Date().getTime()),
        function (data) {
            L30305Model.NofityNo = data;

            // 監視対象IDを設定
            var pushIds = [];   // IDリスト
            for (var id in L30305Model.NofityNo) {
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
    L30305Biz.GetData(true);


    ///////////////////
    /// 初期化
    ///////////////////
    $(document).ready(function (e) {


        //------------------------------
        //戻る
        //------------------------------
        $('#back').on("click", function () {
            L30305Biz.onclick();
        });



        //------------------------------
        //入店処理
        //comestoreの要素をnyutenへ格納
        //------------------------------
        var nyuten = $(".L30305-comestore");

        nyuten.on("dragenter", function (e) {
            e.stopPropagation();
            e.preventDefault();
        });

        nyuten.on("dragover", function (e) {
            e.stopPropagation();
            e.preventDefault();
        });


        nyuten.on("drop", function (e) {
            e.stopPropagation();
            e.preventDefault();

            L30305Biz.onDropCustomer(e.originalEvent);
        });

    })

    /**
     * お客様詳細ポップアップ
     * @event {PopupVisitorDetail}
     * @type {object}
     * @property {number} rttId - 来店通知ID
     */
    app.ev.on('PopupVisitorDetail', function (data) {
        L30305Biz.popupVisitorDetail(L30305Model.Setting.CdKaisya, L30305Model.Setting.CdTenpo, data.rttId, data.chipNo);
    });

    /* 処理中パネル非表示 */
    L30305._LoadComplete();
});
