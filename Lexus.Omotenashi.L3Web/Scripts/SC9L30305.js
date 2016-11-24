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
// ビジネスロジック
var L30305Biz;
// 画面データモデル
var L30305Model;

var app = {
    areas: {
        'TAITEN': {
            visitors: [],
        }
    },

    //panousyas: [],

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

    /////////
    // 定数
    /////////

    L30305 = {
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
             * 退店通知
             */
            OUTSIDE: 3042
        },

        POPUP: 'popupFrame',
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
            CdTenpo: ''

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
              * 来店者氏名
              * @type {string}
              */
             this.name = '';
             /**
              * カナ氏名
              * @type {string}
              */
             this.kanaName = '';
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
              * 留意事項区分
              * @type {string}
              */
             this.notice = '';
             /**
              * 呈茶指示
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
                function (data) {
                    app.areas[L30305.AREA_NAME].visitors = []
                    L30305Model.Data = {}
                    data.forEach(function (a) {
                        var visitor = new L30305Model.Visitor()
                        visitor.id = a.CdRtt;
                        visitor.name = a.KnMeigime
                        visitor.kanaName = a.KjMeigime
                        visitor.entryDate = a.DtRtyotei
                        visitor.outsideDate = a.TmOut
                        visitor.number = a.NoNoseiri
                        //visitor.companion = '男' + a.NuDhdansei + '女' + a.NuDhjosei + '子' + a.NuDhkodomo  //2016-10-25 仕様変更により削除
                        visitor.vehicle = a.MJSyasyu
                        visitor.purpose = a.MjMokuteki
                        visitor.purposeCode = a.CdMokuteki
                        visitor.statusCode = '10'
                        visitor.scName = ''
                        visitor.color = a.MjColor
                        visitor.vehicle = a.MJSyasyu
                        visitor.facePix = a.MjShasin  
                        //visitor.notice = a.KbRyuui    //2016-10-25 仕様変更により削除
                        visitor.panousya = a.CdPanousya
                        L30305Model.Data[a.CdRtt] = a.CdPanousya    //hashへ保持
                        app.areas[L30305.AREA_NAME].visitors.push(visitor)
                    })
                    app.ev.trigger(L30305.EVENT.GET_CLOSEDDATA, null)

                    if (flgMount) {
                        riot.mount('*')
                    }
                })
            },           
  

        //------------------------------
        //ドロップ処理
        //------------------------------
        onDropCustomer: function (e) {
            var text = e.dataTransfer.getData('text');
            var data = JSON.parse(text);

            //退店キャンセル処理のAPI実行
            var p = L3Common.post(L30305Model.Setting.Action.RegistInside,
                    {
                        id: data.rttId
                    });

            //API実行成功の場合
            p.done(function (response) {
                if (response == 0) {

                    //PUSH通知　　
                    var ps = L3Common.post(L30305Model.Setting.Action.PushVisitor,
                        {
                            cdRtt:data.rttId,
                            panousya:L30305Model.Data[data.rttId]
                        });
                    ps.done(function (res) {
                        if (res != 0) {
                            log.error(res, '退店リスト通知失敗');
                        }
                    });

                    ps.fail(function (res) {
                        log.error(res, '退店リスト通知失敗');
                    });
                }
                else {
                    log.error(res, '退店キャンセル処理API失敗');
                }
            });
            p.fail(function (response) {
                log.error(res, '退店キャンセル処理API失敗');
            });
        },


        //------------------------------
        //戻るボタン　クリック処理
        //------------------------------
        onclick: function (e) {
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
            var url = L30305Model.Setting.Screen.Detail +
                '?cdKaisya=' + encodeURIComponent(cdKaisya) +
                '&cdTenpo=' + encodeURIComponent(cdTenpo) +
                '&cdRtt=' + encodeURIComponent(cdRtt) +
                '&chipNo=' + encodeURIComponent(chipNo);
            L3Common.openPopup({
                id: L30305.POPUP,
                size: [1080, 1920],
                posi: ['0', '0'],
                src: url,
                zidx: 999
            });
        }

    }



})();


// ログ出力初期化
var log = new L3Log(L30305.FUNC_ID, L30305Model.Setting.PushUser);


$(function () {
    app.ev = riot.observable();
    riot.mixin(L30305.MIXIN, app);

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30305.FUNC_ID + '@' + L30305Model.Setting.CdKaisya + L30305Model.Setting.CdTenpo;
        };
    }
    gPushQueue.pushIntervalTimer = 100;


    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        pushData.forEach(function (elm) {
            if (!L3Common.isNullOrEmpty(L30305Model.NofityNo[elm.id])) {
                //該当する処理IDで且つ画面操作中でなければデータ再取得および再描画を実施
                if (!this._isDragging)
                    L30305Biz.GetData(false);
            }
        });
    });


    // PUSH通知番号の取得
    L3Common.get(L30305Model.Setting.Action.NofityNo + '?' + (new Date().getTime()),
        function (data) {
            L30305Model.NofityNo = data;

            // 監視対象IDを設定
            var pushIds = [];   // IDリスト

            //pushIds.push(L30305.RECEIVE_NOTIFY.OUTSIDE);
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
});
