//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 伊藤
// 作成日：2016/12/14
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/12/14       NTPS 伊藤        新規作成
//

/**
 * グローバル変数
 */

// 画面処理
var L30402;
// ビジネスロジック
var L30402Biz;
// 画面データモデル
var L30402Model;

(function () {
    "use strict";

    L30402 = {
        MIXIN: 'App',
        FUNC_ID: 'SC9L30402',
        POPUP: 'popupFrame',

        /**
         * 車両検索結果一覧から呼び出される
         */
        sendSelectedViechleInfo: function (cdParea, vehicleId) {
            if (L3Common.isNullOrEmpty(cdParea)) {
                cdParea = biz.getDeliveredArea();
            }
            var p = biz.updateAreaData([cdParea]);
            p.done(function () {
                biz.app.ev.trigger('FocusCar', {
                    parea: cdParea,
                    carId: vehicleId
                });
            });
            this.closePopup();
        },

        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup(L30402.POPUP);
            gPushQueue.StartMonitor();
        }
    };

    L30402Model = {
        Setting: {
            /**
             * 会社コード
             */
            CdKaisya: '',
            /**
             * 店舗コード
             */
            CdTenpo: '',
            /**
             * 遷移元来店通知ID
             */
            RttId: 0,
            /**
             * 遷移元チップNo
             */
            ChipNo: 1,
            /**
             * PUSH通知ログインユーザー名
             */
            PushUser: '',
            /**
             * 自動更新間隔(分)
             */
            AutoRefreshInterval: 5,
            /**
             * 固定表示用の駐車場エリアコード
             */
            FixedAreaCode: '',
            /**
             * 外出エリアの店内エリアコード
             */
            OutsideAreaCode: '',

            Screen: {
                /**
                 * 詳細画面
                 */
                Detail: '',
                /**
                 * 駐車不可台数設定
                 */
                Setting: '',
                /**
                 * 車両検索
                 */
                Search: '',
                /**
                 * 動作選択
                 */
                Select: ''
            }
        },

        API: {
            /**
             * エリア情報取得
             */
            GetAreaInfo: '',
            /**
             * エリアデータ取得
             */
            GetAreaData: '',
            /**
             * 回送車情報取得
             */
            GetKaisoList: '',
            /**
             * 車両検索
             */
            SearchVehicle: ''
        }
    };

    /**
     * ビジネスロジック
     * @typedef {object} L30302Biz
     * @constructor
     */
    L30402Biz = function (app) {
        // thisのバインド
        var self = this;

        // ログ出力初期化
        self.log = new L3Log(L30402.FUNC_ID, L30402Model.Setting.PushUser);

        // アプリケーションデータ設定
        self.app = app;

        /**
         * Ajax[GET]通信をします
         * @param {string} url - 取得URL
         * @param {function} successCallback - 成功時コールバック
         * @param {function} errorcallback - 失敗時コールバック
         */
        self._get = function (url) {
            var promise = $.ajax({
                url: url + '?_=' + (new Date()).getTime(),
                contentType: 'application/json; charset=utf-8',
                type: 'GET',
                async: true
            });
            promise.always(function () {
                self.log.info('0000', 'GET:' + url);
            });
            return promise;
        };

        /*
         * 全データ更新
         */
        self.updateAll = function () {
            var d = new $.Deferred();

            d.promise();
            self.updateAreaList()
            .done(function () {
                var areas = [L30402Model.Setting.FixedAreaCode];
                areas.push($('#L30402-select-area-tag').attr('area'));

                self.updateAreaData(areas);
            })
            .done(function () {
                var p = self.updateKaisoList();
                p.done(function () {
                    d.resolve();
                });
            });

            return d;
        };

        /**
         * 配列の内容を同期
         * @param {Array.<Object>} src - 同期元配列
         * @param {Array.<Object>} dst - 同期先配列
         * @param {function} eql - 同一ID判定処理
         */
        self._syncList = function(src, dst, eql) {
            for (var i = 0; i < src.length; i++) {
                var c = dst.find(function(elm, index, array) {
                    return eql(elm, src[i]);
                });
                if (c == null) {
                    // 存在しないものを追加
                    dst.push(src[i]);
                }
                else {
                    // 存在するものは上書き
                    for (var key in src[i]) {
                        c[key] = src[i][key];
                    }
                }
            }

            for (var i = 0; i < dst.length; i++) {
                var c = src.find(function(elm, index, array) {
                    return eql(elm, dst[i]);
                });
                // 削除を反映
                if (c == null) {
                    dst.splice(i, 1);
                }
            }
        };

        /**
         * 車両チップのキー一致判定処理
         */
        self._isEqlCar = function(a, b) {
            return a.carId == b.carId;
        };

        /**
         * エリアデータ更新
         * @param {Array.<string>} areaCd - エリアコード配列
         */
        self.updateAreaData = function (areas) {
            var p = L3Common.post(L30402Model.API.GetAreaData, areas);
            p.done(function (res) {
                for(var key in res) {
                    var resList = res[key];
                    var dstList = self.app.areas[key].carList;
                    self._syncList(resList, dstList, self._isEqlCar);
                }
                $.each(areas, function (index, item) {
                    self.app.ev.trigger('UpdateCarList', item);
                });
            });

            var dl = biz.getDeliveredArea();
            for (var i = 0; i < areas.length; i++) {
                if (dl == areas[i]) {
                    var q = L3Common.post(L30402Model.API.GetDeliveredData);
                    q.done(function (res) {
                        self._syncList(res, app.areas[dl].carList, self._isEqlCar);
                        self.app.ev.trigger('UpdateCarList', dl);
                    });
                    return $.when(p, q);
                }
            }
            
            return p;
        };

        /**
         * 駐車エリアリスト更新
         */
        self.updateAreaList = function() {
            var p = L3Common.post(L30402Model.API.GetAreaInfo);
            p.done(function (res) {
                var selArea = $('#L30402-select-area-tag');
                if (selArea.attr('area') == '') {
                    selArea.attr('area', res[0].areaCd);
                }
                $.each(res, function (index, item) {
                    if (item.areaCd in self.app.areas) {
                        for (var key in item) {
                            self.app.areas[item.areaCd][key] = item[key];
                        }
                    }
                    else {
                        self.app.areas[item.areaCd] = item;
                    }
                });
                // 削除されたエリアをローカルデータから削除
                for (var key in self.app.areas) {
                    var a = res.find(function(elm, index, array) {
                        return elm.areaCd == key;
                    });
                    if (a == null) {
                        delete self.app.areas[key];
                    }
                }
                self.app.ev.trigger('UpdateAreaList');
            });
            return p;
        };

        /**
         * 回送車リスト更新
         */
        self.updateKaisoList = function() {
            var p = L3Common.post(L30402Model.API.GetKaisoList);
            p.done(function (res) {
                self._syncList(res, self.app.redirects, self._isEqlCar);
                self.app.ev.trigger('UpdateRedirectList');
            });
            return p;
        };

        /*
         * 駐車不可台数設定画面表示
         */
        self.popupSetting = function () {
            gPushQueue.StopMonitor();
            var url = L30402Model.Setting.Screen.Setting;
            L3Common.openPopup({
                id: L30402.POPUP,
                size: [917, 630],
                posi: ['10', '33'],
                src: url,
                zidx: 999
            });
        };

        /**
         * 車両検索ポップアップ
         */
        self.popupSearch = function (seiriNo) {
            gPushQueue.StopMonitor();
            var url = L30402Model.Setting.Screen.Search +
                '?NoNoseiri=' + seiriNo;
            L3Common.openPopup({
                id: L30402.POPUP,
                size: [490, 1400],
                posi: ['27', '13'],
                src: url,
                zidx: 999
            });
            $('#L30402-search-input').blur();
        };

        /**
         * 動作選択ダイアログ表示
         * @param {string} vclId - 車両ID
         * @param {string} prev - 移動元駐車場エリアコード
         * @param {string} next - 移動先駐車場エリアコード
         */
        self.popupOperationSelect = function(vclId, prev, next) {
            gPushQueue.StopMonitor();
            var url = L30402Model.Setting.Screen.Select +
                '?vclCd=' + vclId +
                '&prevPArea=' + prev +
                '&nextPArea=' + next;
            L3Common.openPopup({
                id: L30402.POPUP,
                size: [500, 506],
                posi: ['25', '35'],
                src: url,
                zidx: 999
            });
        };

        /**
         * お客様詳細ポップアップ
         * @param {string} cdKaisya - 会社コード
         * @param {string} cdTenpo - 店舗コード
         * @param {string} cdRtt - 来店通知ID
         * @param {string} chipNo - チップNo
         */
        self.popupVisitorDetail = function (cdKaisya, cdTenpo, cdRtt, chipNo) {
            gPushQueue.StopMonitor();
            var url = L30402Model.Setting.Screen.Detail +
                '?cdKaisya=' + encodeURIComponent(cdKaisya) +
                '&cdTenpo=' + encodeURIComponent(cdTenpo) +
                '&cdRtt=' + encodeURIComponent(cdRtt) +
                '&chipNo=' + encodeURIComponent(chipNo);
            L3Common.openPopup({
                id: L30402.POPUP,
                size: [1080, 1920],
                posi: ['0', '0'],
                src: url,
                zidx: 999
            });
        };

        /**
         * 回送車情報ダイアログ表示
         * @param {string} vclId - 車両ID
         */
        self.popupDeliveryInfo = function(cdKaisya, cdTenpo, vclId) {
            gPushQueue.StopMonitor();
            var url = L30402Model.Setting.Screen.Order +
                '?cdKaisya=' + encodeURIComponent(cdKaisya) +
                '&cdTenpo=' + encodeURIComponent(cdTenpo) +
                '&vclId=' + encodeURIComponent(vclId);
            L3Common.openPopup({
                id: L30402.POPUP,
                size: [404, 506],
                posi: ['27', '35'],
                src: url,
                zidx: 999
            });
        };

        /**
         * 車両検索
         * @param {string} noSeiri - 車両No
         */
        self.searchVehicle = function (noSeiri) {
            if (typeof(noSeiri) === 'undefined' || noSeiri === null || noSeiri === '')
                return;

            var p = L3Common.post(L30402Model.API.SearchVehicle, 
                {
                    noSeiri: noSeiri
                });
            p.done(function (response) {
                if (response != null) {
                    var deliveryArea = biz.getDeliveredArea();
                    if (response.length == 1) {
                        if (L3Common.isNullOrEmpty(response[0].parea)) {
                            response[0].parea = deliveryArea;
                        }
                        var p = biz.updateAreaData([response[0].parea]);
                        p.done(function () {
                            self.app.ev.trigger('FocusCar', response[0]);
                        });
                    }
                    else if (response.length > 1) {
                        biz.popupSearch(noSeiri);
                    }
                    else {
                        alert('該当車両が見つかりませんでした。');
                    }
                }
            });
        };

        self.delivery = function(arg) {
            var a = L3Common.post(L30402Model.API.GetVisitorPosition, {
                rttId: arg.rttId
            });
            a.done(function (res) {
                if (res == 1) {
                    L3Common.openDialog(
                        'お客様退店選択',
                        '車両に紐づくお客様が在店中です。<br>お客様の退店も行いますか？',
                        function () {
                            // 納車&退店
                            var p = L3Common.post(L30402Model.API.Exit, {
                                vclId: arg.carId,
                                rttId: arg.rttId
                            });
                        },
                        function () {
                            // 納車のみ
                            var p = L3Common.post(L30402Model.API.Delivery, {
                                vclId: arg.carId
                            });
                        });
                }
                else {
                    var p = L3Common.post(L30402Model.API.Delivery, {
                        vclId: arg.carId
                    });
                }
            });
        };

        self.cancelDelivery = function (arg) {
            var a = L3Common.post(L30402Model.API.GetVisitorPosition, {
                rttId: arg.rttId
            });
            a.done(function (res) {
                if (res == 0) {
                    L3Common.openDialog(
                        'お客様退店取消選択',
                        '車両に紐づくお客様が退店中です。<br>お客様の退店取り消しも行いますか？',
                        function () {
                            // 納車&退店キャンセル
                            var p = L3Common.post(L30402Model.API.Enter, {
                                vclId: arg.carId,
                                rttId: arg.rttId,
                                parea: arg.toAreaCd
                            });
                        },
                        function () {
                            // 納車キャンセルのみ
                            var p = L3Common.post(L30402Model.API.CancelDelivery, {
                                vclId: arg.carId,
                                parea: arg.toAreaCd
                            });
                        });
                }
                else {
                    var p = L3Common.post(L30402Model.API.CancelDelivery, {
                        vclId: arg.carId,
                        parea: arg.toAreaCd
                    });
                }
            });
        };

        /**
         * 納車エリアコード取得
         */
        self.getDeliveredArea = function () {
            for (var k in app.areas) {
                if (app.areas[k].areaKb == '03') {
                    return k;
                }
            }
        };
    };
})();

var AreaInfo = function(name, code, rest) {
    /**
     * エリア名
     */
    this.areaName = name;
    /**
     * エリアコード
     * @type {string}
     */
    this.areaCd = code;
    /**
     * 空き台数
     */
    this.rest = rest;
    /**
     * 表示順
     * @type {number}
     */
    this.order = parseInt(code, 10);
    /**
     * 車両IDリスト
     */
    this.carList = [];
};

var CarInfo = function() {
    /**
     * 車両ID
     */
    this.carId = 0;
    /**
     * 車名
     */
    this.carModel = '';
    /**
     * 車色
     */
    this.carColor = '';
    /**
     * 整理番号
     */
    this.carNo = '';
    /**
     * お客様名
     */
    this.firstName = '';
    /**
     * お客様姓
     */
    this.lastName = '';
    /**
     * 引渡予定日
     */
    this.date = '';
    /**
     * 引渡予定時間
     */
    this.time = '';
    /**
     * 目的
     */
    this.purpose = '';
    /**
     * 作業状態
     */
    this.status = '';
    /**
     * 作業状態コード
     */
    this.workStatusCode = 0;
    /**
     * 回送指示日
     */
    this.orderDate = '';
    /**
     * 回送指示時間
     */
    this.orderTime = '';
    /**
     * 回送者
     */
    this.staffName = '';
};

/**
 * 回送情報
 */
var RedirectInfo = function() {
    /**
     * 車名
     */
    this.carModel = '';
    /**
     * 車色
     */
    this.carColor = '';
    /**
     * 整理番号
     */
    this.carNo = '';
    /**
     * お客様氏名
     */
    this.name = '';
};

/**
 * アプリケーションデータ格納オブジェクト
 */
var app = {
    /**
     * 駐車場
     */
    areas: {},
    /**
     * 回送車
     */
    redirects: [],
    /**
     * 回送指示警告時間(分)
     */
    warningTime: 1
};

/**
 * ページ読み込み完了時処理
 */
$(function () {
    app.ev = riot.observable();

    // 画面自動更新
    setInterval(function () {
        biz.updateAll();
    }, L30402Model.Setting.AutoRefreshInterval * 1000 * 60);

    // ビジネス処理クラス生成
    biz = new L30402Biz(app);

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30402.FUNC_ID + '@' + L30402Model.Setting.CdKaisya + L30402Model.Setting.CdTenpo;
        };
    }

    // キュー監視間隔
    gPushQueue.pushIntervalTimer = 100;
    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        pushData.forEach(function (elm) {
            biz.log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);
            switch (elm.id) {
                case L30402.NOTIFY_ID.ids.VISITOR_RECEPTION:            // 来店受付通知
                case L30402.NOTIFY_ID.ids.VEHICLE_AREA_UPDATE:          // 車両エリア更新
                case L30402.NOTIFY_ID.ids.VEHICLE_DELIVERY:             // 納車
                case L30402.NOTIFY_ID.ids.VISITOR_CANCEL_NOT_NOTIFY:    // 非通知設定
                    // 全体更新
                    var p = biz.updateAll();
                    break;
                case L30402.NOTIFY_ID.ids.VEHICLE_WORK_STATUS:          // 作業状況更新
                case L30402.NOTIFY_ID.ids.VISITOR_MODIFY_USER:          // 使用者変更通知
                    // 駐車場エリア更新
                    var areas = [L30402Model.Setting.FixedAreaCode];
                    areas.push($('#L30402-select-area-tag').attr('area'));
                    biz.updateAreaData(areas);
                    // 回送車リスト更新
                    var p = biz.updateKaisoList();
                    break;
                case L30402.NOTIFY_ID.ids.VEHICLE_KAISO_ORDER:          // 回送指示
                    // 回送車リスト更新
                    var p = biz.updateKaisoList();
                    break;
                case L30402.NOTIFY_ID.ids.VEHICLE_DISABLE_AMOUNT_SET:   // 駐車不可台数設定
                    // 駐車場エリアリスト更新
                    var p = biz.updateAreaList();
                    break;
                case 4030:  // 人エリア移動
                    if (e.param.prev == L30402Model.Setting.OutsideAreaCode ||
                        e.param.next == L30402Model.Setting.OutsideAreaCode) {
                        // 駐車場エリア更新
                        var areas = [L30402Model.Setting.FixedAreaCode];
                        areas.push($('#L30402-select-area-tag').attr('area'));
                        biz.updateAreaData(areas);
                    }
                    break;
                default:
                    // 全体更新
                    var p = biz.updateAll();
                    break;
            }
        });
    });
    var d = biz._get(L30402Model.API.GetPushNotificationInfo);
    d.done(function (data, status, xhr) {
        L30402.NOTIFY_ID = data;

        // 監視対象IDを設定
        var pushIds = [];   // IDリスト
        for (var notify in L30402.NOTIFY_ID.ids) {
            pushIds.push(L30402.NOTIFY_ID.ids[notify]);
        }
        gPushQueue.SetPushAbleId(pushIds);
        // PUSH通知キュー監視開始
        gPushQueue.StartMonitor();
    });

    var p = biz.updateAll();
    p.done(function () {
        ///////////////////
        /// 初期化
        ///////////////////
        riot.mixin(L30402.MIXIN, app);
        riot.mount('*');

        if (!L3Common.isNullOrEmpty(L30402Model.Setting.VclId)) {
            app.ev.trigger('FocusCar', L30402Model.Setting.VclId);
        }
    });

    /**
     */
    $('#L30402-search-input').on('keydown', function(e) {
        if(e.keyCode == 13){
            app.ev.trigger('SearchVehicle');
        }
    });

    app.ev.on('ClickArea', function (e) {
        $('#L30402-select-area-tag').attr('area', e.parea);
        var p = biz.updateAreaData([e.parea]);
        p.done(function(resp) {
            app.ev.trigger('ChangeCarList', e.parea);
        });
    });

    app.ev.on('DetailPopup', function (arg) {
        biz.popupVisitorDetail(L30402Model.Setting.CdKaisya, L30402Model.Setting.CdTenpo, arg.rttId, 1);
    });

    /**
     * 駐車不可台数
     */
    app.ev.on('SettingPopup', function () {
        biz.popupSetting();
    });

    /**
     * 車両検索
     */
    app.ev.on('SearchVehicle', function () {
        biz.searchVehicle($('#L30402-search-input').val());
    });

    /**
     * 戻る
     */
    app.ev.on('BackToDetail', function () {
        location.href = L30402Model.Setting.Screen.Visitor +
            '?Detail=true' +
            '&RttId=' + encodeURIComponent(L30402Model.Setting.RttId) +
            '&ChipNo=' + encodeURIComponent(L30402Model.Setting.ChipNo);
    });

    /**
     * 動作選択
     */
    app.ev.on('SelectAction', function (arg) {
        if ('carId' in arg && 'fromAreaCd' in arg && 'toAreaCd' in arg &&
            !L3Common.isNullOrEmpty(arg.carId) &&
            !L3Common.isNullOrEmpty(arg.fromAreaCd) &&
            !L3Common.isNullOrEmpty(arg.toAreaCd)) {
            biz.popupOperationSelect(arg.carId, arg.fromAreaCd, arg.toAreaCd);
        }
    });

    /**
     * 納車
     */
    app.ev.on('Delivery', function (arg) {
        biz.delivery(arg);
    });

    /**
     * 納車キャンセル
     */
    app.ev.on('CancelDelivery', function (arg) {
        biz.cancelDelivery(arg);
    });

    app.ev.on('PopupDeliveryInfo', function (arg) {
        biz.popupDeliveryInfo(L30402Model.Setting.CdKaisya, L30402Model.Setting.CdTenpo, arg.vclId);
    });
});
