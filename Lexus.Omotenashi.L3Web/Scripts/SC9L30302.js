//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 伊藤
// 作成日：2016/09/29
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/09/29       NTPS 伊藤        新規作成
//

/**
 *グローバル変数
 */

// 画面処理
var L30302;
// ビジネスロジック
var L30302Biz;
// 画面データモデル
var L30302Model;

/**
 * 呈茶実績入力ウインドウを閉じる
 * @callback
 * @param {bool} updated - 更新フラグ
 */
var closePopUpTeicyaJisseki;

(function () {
    "use strict";

    /**
     * 画面処理
     * @namespace
     */
    L30302 = {
        /**
         * 機能ID
         */
        FUNC_ID: 'SC9L30302',

        MIXIN: 'App',

        POPUP: 'popupFrame',

        // イベント名称
        EVENT: {
            UPDATE_CHIP: 'UpdateChip',
            UPDATE_POS_CHIP: 'UpdatePosChip',
            UPDATE_AREA: 'UpdateArea',
            UPDATE_ALL: 'UpdateAll',
            UPDATE_SCHEDULE: 'UpdateSchedule'
        },

        // API名称
        API: {
            /**
             * 店内お客様位置登録
             */
            MOVE_VISITOR: 'MoveVisitor',
            /**
             * 退店登録
             */
            REGIST_OUTSIDE: 'RegistOutside',
            /**
             * 応対SC社員紐づけ
             */
            BIND_STAFF: 'BindStaff',
            /**
             * 応対SC社員紐づけ解除
             */
            UNBIND_STAFF: 'UnbindStaff',
            /**
             * 簡易スケジュール取得
             */
            GET_SCHEDULE: 'GetSchedule',
            /**
             * 満席フラグ設定
             */
            TOGGLE_MANSEKI: 'ToggleManseki'
        },

        /**
         * 通知ID
         */
        NOTIFY_ID: {
            ids: {},
            props: {},
        },

        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup(L30302.POPUP);
            gPushQueue.StartMonitor();
        },

        /**
         * 処理中パネル表示
         */
        _Loading: function () {
            $("#L30302-divLoadingIcon").css("visibility", "visible");
        },

    };

    /**
     * 画面データモデル
     * @namespace
     */
    L30302Model = {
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
             * @namespace
             */
            Action: {
                /**
                 * 全データ取得処理
                 * @type {string}
                 */
                GetAllData: '',
                /**
                 * エリア単位データ取得処理
                 * @type {string}
                 */
                GetAreaData: '',
                /**
                 * チップ単位データ取得処理
                 * @type {string}
                 */
                GetVisitorInfo: '',
                /**
                 * お客様エリア移動処理
                 * @type {string}
                 */
                MoveVisitor: '',
                /**
                 * 退店登録処理
                 * @type {string}
                 */
                RegistOutside: '',
                /**
                 * スタッフ紐づけ処理
                 * @type {string}
                 */
                BindStaff: '',
                /**
                 * スタッフ紐づけ解除処理
                 * @type {string}
                 */
                UnbindStaff: '',
                /**
                 * 簡易スケジュール取得
                 */
                GetSchedule: '',
                /**
                 * 満席フラグ設定
                 */
                SetMansekiFlag: '',
                /**
                 * チップ削除
                 */
                DeleteChip: '',
                /**
                 * TODOステータス設定
                 */
                SetTodoStatus: '',

                /**
                 * 納車ポップアップ表示チェック
                 */
                GetVehicleNousyaStatus: ''
            },
            /**
             * 他画面のURL
             * @namespace
             */
            Screen: {
                /**
                 * お客様詳細画面
                 * クエリストリング
                 * cdKaisy: 会社コード
                 * cdTenpo: 店舗コード
                 * cdRtt: 来店通知ID
                 */
                Detail: '',
                /**
                 * 退店客リスト画面
                 */
                Outside: '',
                /**
                 * 呈茶実績登録画面
                 */
                Teicya: '',
                /**
                 * スタッフ在店登録画面
                 */
                Staff: ''
            },

            Master: {
                /**
                 * スタッフ行動マスタ
                 */
                StaffAction: []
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
             * 作業完了直前通知基準(分)
             * @type {number}
             */
            DelayAlertTime: 5,
            /**
             * 高岳かのフラグ
             * @type {bool}
             */
            IsTakaoka: false,
            /**
             * 詳細表示フラグ
             */
            Detail: false,
            /**
             * 詳細表示対象来店通知ID
             */
            RttId: '',
            /**
             * 詳細表示対象チップNo
             */
            ChipNo: 1,

            /**
             * エラーメッセージ
             */
            ErrMsg: []
        },

        StaffAction: function (name, code, color, order) {
            this.name = name;
            this.code = code;
            this.color = color;
            this.order = parseInt(order);
        },

        /**
         * 来店者情報
         * @typedef {object} Visitor
         * @prop {number} id - 来店通知ID
         * @prop {string} name - 来店者氏名
         * @prop {string} entryTime - 来店時間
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
             * @type {Date}
             */
            this.entryDate = null;
            /**
             * 受付時待ち外出区分
             * @type {string}
             */
            this.kbOutsideDate = '';
            /**
             * 退店・戻り予定時間
             * @type {Date}
             */
            this.outsideDate = null;
            /**
             * 車両ID
             * @type {decimal}
             */
            this.idVehicle = -1;

            /**
             * 車両ステータス
             * @type {decimal}
             */
            this.vehicleStatus = '';
            /**
             * 車両
             * @type {string}
             */
            this.vehicle = '';
            /**
             * 整理番号
             * @type {string}
             */
            this.number = '0000';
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
             * @type {string}
             */
            this.tableNo = '';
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
             * メインに表示する来店者写真へのパス
             * @type {string}
             */
            this.facePix = '/image/no_image.png';
            /**
             * 呈茶指示(0:指示なし/1:指示あり)
             * @type {string}
             */
            this.teaServing = '0';
            /**
             * 呈茶不要区分(0:呈茶/1:不要)
             * @type {string}
             */
            this.teaRequire = '1';
            /**
             * 次回呈茶予定日時
             * @type {string}
             */
            this.nextTeicyaDate = '';
            /**
             * 納車時駐車エリアコード [直前の駐車エリアコード]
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
             * 遅延警告
             */
            this.isDelayWarning = false;
            /**
             * 遅延
             */
            this.isIncomplete = false;
            /**
             * 同伴者画像リスト;
             * @type{Array.<string>}
             */
            this.companionImages = [];
        },

        /**
         * 汎用エリア情報
         * @typedef {object} Area
         * @prop {string} areaCd - 店内エリアCD
         */
        Area: function () {
            /**
             * 店内エリアCD
             * @type {string}
             */
            this.areaCd = '';
            /**
             * 名称
             * @type {string}
             */
            this.name = '';
            /**
             * 区分
             * @type {string}
             * 01：店内エリア、02：来店、03：外出中、04：商談
             */
            this.category = '';
            /**
             * 空き席表示形式区分
             * @type {string}
             */
            this.dispCapacityCategory = '';
            /**
             * 最大席数
             * @type {number}
             */
            this.max = 0;
            /**
             * 空き席数
             * @type {number}
             */
            this.count = 0;
            /**
             * 来店者情報リスト
             * @type {Array.<Visitor>}
             */
            this.visitors = [];
            /**
             * 表示区画番号
             * @type {Array.<number>}
             */
            this.dispAreaNo = [];
            /**
             * 高さ
             * @type {number}
             */
            this.rowSpan = 1;
            /**
             * 幅
             * @type {number}
             */
            this.columnSpan = 1;
            /**
             * カメラID
             * @type {string}
             */
            this.cdCamera = '';
            /**
             * テーブル情報
             */
            this.tables = [];
            /**
             * 読み込み中フラグ
             */
            this.isLoading = false;
        },

        /**
         * 店内エリアテーブル情報
         * @typedef {object} Table
         * @prop {number} no - テーブルNo
         * @prop {number} people - 着席可能人数
         */
        Table: function () {
            /**
             * テーブルNo
             * @type {string}
             */
            this.no = '';
            /**
             * 着席可能人数
             * @type {number}
             */
            this.people = 0;
        },

        /**
         * スタッフ情報
         * @typedef {object} Staff
         * @prop {string} id - スタッフID
         */
        Staff: function () {
            /**
             * スタッフID
             * @type {string}
             */
            this.id = '';
            /**
             * スタッフ名称
             * @type {string}
             */
            this.name = '';
            /**
             * 出勤状況
             * @type {string}
             */
            this.status = '';
        }
    };

    /**
     * ビジネスロジック
     * @typedef {object} L30302Biz
     * @constructor
     */
    L30302Biz = function (app) {
        // thisのバインド
        var self = this;

        // ログ出力初期化
        self.log = new L3Log(L30302.FUNC_ID, L30302Model.Setting.PushUser);

        // アプリケーションのベースURL
        self.baseUrl = '';

        // アプリケーションデータ設定
        self.app = app;

        /**
         * ログ出力付きPOST
         */
        self.post = function (url, data) {
            var p = L3Common.post(url, data);
            p.always(function () {
                self.log.info('0000', 'POST:' + url, data);
            });
            return p;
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
            var url = L30302Model.Setting.Screen.Detail +
                '?cdKaisya=' + encodeURIComponent(cdKaisya) +
                '&cdTenpo=' + encodeURIComponent(cdTenpo) +
                '&cdRtt=' + encodeURIComponent(cdRtt) +
                '&chipNo=' + encodeURIComponent(chipNo);
            L3Common.openPopup({
                id: L30302.POPUP,
                size: [1080, 1920],
                posi: ['0', '0'],
                src: url,
                zidx: 999
            });
        };

        /**
         * 呈茶実績登録ポップアップ
         * @param {string} cdKaisya - 会社コード
         * @param {string} cdTenpo - 店舗コード
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.popupTeicya = function (cdKaisya, cdTenpo, rttId, chipNo) {
            gPushQueue.StopMonitor();
            var url = L30302Model.Setting.Screen.Teicya +
                '?cdKaisya=' + encodeURIComponent(cdKaisya) +
                '&cdTenpo=' + encodeURIComponent(cdTenpo) +
                '&cdRtt=' + encodeURIComponent(rttId) +
                '&chipNo=' + encodeURIComponent(chipNo);
            L3Common.openPopup({
                id: L30302.POPUP,
                size: [780, 650],
                posi: ['16', '32'],
                src: url,
                zidx: 999
            });
        };

        /**
         * スタッフ在店登録ポップアップ
         * @param {string} scId
         * @param {string} name
         */
        self.popupStaff = function (scId, name) {
            gPushQueue.StopMonitor();
            var url = L30302Model.Setting.Screen.Staff
                + '?cdSyain=' + scId
                + '&staffName=' + name;
            L3Common.openPopup({
                id: L30302.POPUP,
                size: [415, 960],
                posi: [34.5, 25],
                src: url,
                zidx: 999
            });
        };

        /**
         * エリア利用状況詳細ダイアログ表示
         * @param {string} areaCd - 店内エリアコード
         */
        self.popupAreaDetail = function (areaCd) {
            gPushQueue.StopMonitor();
            var url = L30302Model.Setting.Screen.AreaDetail
                + '?tareaCd=' + areaCd;
            L3Common.openPopup({
                id: L30302.POPUP,
                size: [458, 938],
                posi: [27.5, 25],
                src: url,
                zidx: 999
            });
        };

        /** お客様エリア移動
         * @param {number} id - 来店通知ID
         * @param {string} area - 移動先店内エリアCD
         * @return {Deferred}
         */
        self.moveVisitor = function (aId, aChipNo, aPrev, aNext, aTsiji, aTableNo, aIdVehicle) {
            // お客様位置登録API実行
            var p = self.post(L30302Model.Setting.Action.MoveVisitor,
                {
                    id: aId,
                    prev: aPrev,
                    next: aNext,
                    chipNo: aChipNo,
                    tsiji: aTsiji,
                    tableNo: aTableNo,
                    idVehicle: aIdVehicle
                });
            return p;
        };

        /** 担当SC紐づけ
         * @param {number} rttId - 来店通知ID
         * @param {string} scId - SC社員コード
         * @return {Deferred}
         */
        self.bindStaff = function (rttId, scId) {
            var p = self.post(L30302Model.Setting.Action.BindStaff,
                {
                    rttId: rttId,
                    scId: scId
                });
            return p;
        };

        /** 担当SC紐づけ解除
         * @param {number} rttId - 来店通知ID
         * @param {string} scId - SC社員コード
         * @return {Deferred}
         */
        self.unbindStaff = function (rttId, scId) {
            var p = self.post(L30302Model.Setting.Action.UnbindStaff,
                {
                    rttId: rttId,
                    scId: scId
                });
            return p;
        };

        /**
         * 配列の内容を同期
         * @param {Array.<Object>} src - 同期元配列
         * @param {Array.<Object>} dst - 同期先配列
         * @param {string} eql - 要素の引き当てを行なう関数
         */
        self._syncList = function (src, dst, eql) {
            for (var i = 0; i < src.length; i++) {
                var c = dst.find(function (elm, index, array) {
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
                var c = src.find(function (elm, index, array) {
                    return eql(elm, dst[i]);
                });
                // 削除を反映
                if (c == null) {
                    dst.splice(i, 1);
                }
            }
        };

        /** お客様チップ更新
         * @param {number} rttId - 来店通知ID
         * @param {number} aChipNo - チップNo
         * @return {Deferred}
         */
        self.updateVisitorChip = function (rttId, aChipNo) {
            var d = new $.Deferred();
            var p = self.post(L30302Model.Setting.Action.GetVisitorInfo,
                {
                    rttCd: rttId,
                    chipNo: aChipNo
                });
            p.done(function (visitors) {
                $.each(visitors, function(i) {
                    var visitor = visitors[i];
                    // 取得データを取り込み
                    var v = self.findChip(rttId, aChipNo);
                    for (var key in visitor) {
                        v[key] = visitor[key];
                    }
                    // 同伴者画像リストを取得
                    var q = biz.post(L30302Model.Setting.Action.GetCompanionImage,
                        {
                            rttId: visitor.id,
                            cstmrId: visitor.cstmrId
                        });
                    q.done(function (response) {
                        v.companionImages = response;
                        d.resolve();
                    });
                });
            });
            return d;
        };

        /**
         * 店内エリア更新
         * @param {string} areaCd - 店内エリアCD
         * @return {Deferred}
         */
        self.updateArea = function (areaCd) {
            var p = self.post(L30302Model.Setting.Action.GetAreaData,
                {
                    areaCd: areaCd
                });
            p.done(function (response) {
                if (response === '9300')
                    return;

                app.areas[areaCd].count = response.count;
                app.areas[areaCd].max = response.max;
                app.areas[areaCd].kbManseki = response.kbManseki;

                self._syncList(
                    response.visitors,
                    app.areas[areaCd].visitors,
                    function (a, b) {
                        return a.id == b.id && a.chipNo == b.chipNo
                    });

                $.each(app.areas[areaCd].visitors, function (i, v) {
                    var rttId = v.id;
                    var chipNo = v.chipNo;
                    var q = L3Common.post(L30302Model.Setting.Action.GetCompanionImage,
                        {
                            rttId: v.id,
                            cstmrId: v.cstmrId
                        });
                    q.done(function (res) {
                        if (res instanceof Array) {
                            var chip = self.findChip(rttId, chipNo);
                            if (chip != null) {
                                chip.companionImages = res;
                                app.ev.trigger(L30302.EVENT.UPDATE_CHIP,
                                    {
                                        rttId: rttId,
                                        chipNo: chipNo
                                    });
                            }
                        }
                    });
                });
            });
            return p;
        };

        /**
         * 全エリアデータ取得・更新
         */
        self.updateAllArea = function () {
            var p = self._get(L30302Model.Setting.Action.GetAllAreaData);
            p.done(function (response) {
                if (response instanceof Array) {
                    $.each(response, function (i, elm) {
                        var area = app.areas[elm.areaCd];

                        self._syncList(
                            elm.visitors,
                            area.visitors,
                            function (a, b) {
                                return a.id == b.id && a.chipNo == b.chipNo
                            });

                        area.isLoading = false;
                        $.each(area.visitors, function (i, v) {
                            var rttId = v.id;
                            var chipNo = v.chipNo;
                            var q = L3Common.post(L30302Model.Setting.Action.GetCompanionImage,
                                {
                                    rttId: rttId,
                                    cstmrId: v.cstmrId
                                });
                            q.done(function (res) {
                                if (res instanceof Array) {
                                    var chip = self.findChip(rttId, chipNo);
                                    if (chip != null) {
                                        chip.companionImages = res;
                                        app.ev.trigger(L30302.EVENT.UPDATE_CHIP,
                                            {
                                                rttId: rttId,
                                                chipNo: chipNo
                                            });
                                    }
                                }
                            });
                        });
                    });
                }
            });
            return p;
        };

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

        /**
         * 全データ更新
         * @return {Deferred}
         */
        self.updateAll = function () {
            self.log.info('9999', 'START: GetAllData()');
            var p = self._get(L30302Model.Setting.Action.GetAllData);
            p.done(function (data) {
                self.log.info('9999', 'DONE: GetAllData()');
                if (data === '9300')
                    return;
                // 取得した店内エリア情報を画面用クラスに詰め替え
                $.each(data, function (i, area) {
                    area.isLoading = true;
                    app.areas[area.areaCd] = area;
                    app.ev.trigger(L30302.EVENT.UPDATE_AREA, area.areaCd);
                });
                self.log.info('9999', 'START: updateAllArea');
                // 全チップ情報を取得
                var q = self.updateAllArea();
                q.always(function () {
                    self.log.info('9999', 'DONE: updateAllArea');
                    for (var key in app.areas) {
                        var area = app.areas[key];
                        area.isLoading = false;
                        app.ev.trigger(L30302.EVENT.UPDATE_AREA, area.areaCd);
                    }
                });
            });
            return p;
        };

        /**
         * スタッフ情報更新
         * @return {Deferred}
         */
        self.getSchedule = function () {
            var p = self._get(L30302Model.Setting.Action.GetSchedule);
            p.done(function (data) {
                // 取得したスケジュール情報を画面用クラスに詰め替え
                data.forEach(function (elm) {
                    self.app.staffs[elm.id] = elm;
                });
                self.app.ev.trigger(L30302.EVENT.UPDATE_SCHEDULE, false);
            });
            return p;
        };

        /**
         * 退店登録
         * @param {number} rttId - 来店通知ID
         * @param {number} aChipNo - チップNo
         * @param {number} cstmr - 顧客ID
         */
        self.registOutside = function (rttId, aChipNo, cstmr, vehicle, aKbRchip, isNousya) {

            var p = self.post(L30302Model.Setting.Action.RegistOutside,
                {
                    id: rttId,
                    chipNo: aChipNo,
                    kbRChip: aKbRchip,
                    cstmrId: cstmr,
                    idVehicle: vehicle,
                    nousya: isNousya
                });
            return p;


        };

        /**
         * 満席フラグ設定
         * @param {string} areaCd - 店内エリアコード
         * @param {string} flag - 満席フラグ(0:使用可能, 1:満席)
         */
        self.setMansekiFlag = function (areaCd, flag) {
            var p = self.post(L30302Model.Setting.Action.SetMansekiFlag,
                {
                    areaCd: areaCd,
                    flag: flag
                });
            return p;
        };

        /**
         * コピーチップ統合
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {string} areaCd - 店内エリアコード
         */
        self.mergeChip = function (rttId, chipNo, areaCd) {
            var p = self.post(L30302Model.Setting.Action.MergeChip,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    areaCd: areaCd
                });
            return p;
        };

        /**
         * 退店リスト遷移
         */
        self.moveOutsideVisitorList = function () {
            window.location.href = L30302Model.Setting.Screen.Outside;
        };

        /**
         * 映像表示ポップアップ
         * @param {string} areaCd - 店内エリアコード
         */
        self.popupCameraDisplay = function (areaCd) {
            // TODO: 映像表示ポップアップ画面表示
        };

        /**
         * 呈茶完了チェック
         * @param {number} rttId - 来店通知ID
         * @param {number} areaCd - 店内エリアコード
         * @param {number} tableNo - テーブルNo
         */
        self.checkTeaServing = function (rttId, areaCd, tableNo) {
            // TODO: サーバー処理
            var visitor = self.findChip(rttId);
            visitor.teaServing = '0';
            //
            // サイズが変わるため表示チップ数やスクロールの有無を変更する可能性が
            // ある為、エリア単位で更新する
            app.ev.trigger(L30302.EVENT.UPDATE_AREA, areaCd);
        };

        ///////////////////
        /// 内部汎用処理
        ///////////////////

        /**
         * 指定来店通知IDが存在する店内エリアを検索する
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @return {string} エリアコード
         */
        self.findChipArea = function (rttId, chipNo) {
            for (var areaCd in app.areas) {
                var area = app.areas[areaCd];
                var r = area.visitors.find(function (visitor) {
                    return visitor.id == rttId && visitor.chipNo == chipNo;
                });
                if (!L3Common.isNullOrEmpty(r)) {
                    return areaCd;
                }
            }
            return '';
        };

        /**
         * 指定エリアコードのエリアを検索する
         * @param {string} areaCd - エリアコード
         * @param {Object} areas - エリア情報
         * @return {Area} 該当エリアデータ
         */
        self.findArea = function (areaCd) {
            return app.areas[areaCd];
        };

        /**
         * 指定来店通知IDのチップを検索する
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @return {Visitor} 来店者情報
         */
        self.findChip = function (rttId, chipNo) {
            // 店内エリアから検索
            for (var areaCd in app.areas) {
                var area = app.areas[areaCd];
                var r = area.visitors.find(function (visitor) {
                    return visitor.id == rttId && visitor.chipNo == chipNo;
                });
                if (!L3Common.isNullOrEmpty(r))
                    return r;
            }
            return null;
        };

        /**
         * 指定来店通知IDに紐づくチップをすべて検索する
         * @param {number} rttId - 来店通知ID
         * @return {Array.<Visitor>} 来店者情報
         */
        self.findChips = function (rttId) {
            var result = [];
            for (var areaCd in app.areas) {
                var area = app.areas[areaCd];
                if (area instanceof Object) {
                    result = result.concat(area.visitors.filter(function (visitor) {
                        return visitor.id == rttId;
                    }));
                }
            }
            return result;
        };

        /**
         * 指定来店通知IDのチップを指定エリアに移動する
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {string} prev - 移動元店内エリアCD
         * @param {string} next - 移動先店内エリアCD
         */
        self.moveChip = function (rttId, chipNo, prev, next) {
            var target = self.findChip(rttId, chipNo);
            self.removeChip(rttId, chipNo);
            var area = self.findArea(next);
            area.visitors.push(target);
        };

        /**
         * チップが存在するエリアのリストを取得する
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @return {jQuery.Deferred}
         */
        self.getAreaCodeFromServer = function (rttId, includeOut) {
            var deferred = self.post(L30302Model.Setting.Action.GetAreaCode,
                {
                    rttId: rttId,
                    includeOut: includeOut
                });
            return deferred;
        };

        /**
         * TODOステータス設定
         * @param {number} rttId - 来店通知ID
         * @param {string} category - 設定区分(0:遅延報告/1:完了報告)
         * @param {bool} val - 設定値
         */
        self.setTodoStatus = function(rttId, category, val) {
            var deferred = self.post(L30302Model.Setting.Action.SetTodoStatus,
                {
                    rttId: rttId,
                    category: category
                });
            return deferred;
        };

        /**
         * 無料洗車予約有無確認
         */
        self.hasFreeWash = function(rttId) {
            var d = new $.Deferred();
            var p = self.post(L30302Model.Setting.Action.HasFreeWash,
                {
                    rttId: rttId
                });
            p.done(function(ret) {
                if (0 > ret) {
                    d.resolve();
                }
                else {
                    L3Common.openDialog('洗車キャンセル確認', '未完了の洗車予約が存在します。<br>予約をキャンセルしますか？',
                        function () {
                            // 予約キャンセル実行
                            var q = self.post(L30302Model.Setting.Action.CancelWash,
                                {
                                    cdVcl: ret.CdVcl,
                                    washPlan: ret.DdWashPlan,
                                    noWash: ret.NoWash
                                });
                            q.done(function (cancelRet) {
                                if (cancelRet != 0) {     // 登録ｴﾗｰの場合
                                    d.reject();
                                }
                                else {              // 正常終了の場合

                                    // 作業完了予定日時を初期化する
                                    var r = self.post(L30302Model.Setting.Action.ClearWorkEnd,
                                        {
                                            rttId: rttId
                                        });
                                    r.done(function (ClearRet) {
                                        if (0 == ClearRet) {      // 正常終了時
                                            d.resolve();
                                        }
                                        else {
                                            d.reject();
                                        }
                                    });
                                }
                            });
                        },
                        function () {
                            d.reject();
                        });
                }
            });
            return d;
        };

        /**
         * TODO警告状態更新
         * @param {string} areaKb - エリア区分
         * @param {Visitor} visitor - チップ情報
         */
        self.updateAlertStatus = function(areaKb, visitor) {
            var updateFlag = false;

            // 警告状態判定
            if (L3Common.isNullOrEmpty(visitor.outsideDate)) {
                // 引き渡し予定時間が空の場合は通常表示
                updateFlag = (visitor.isDelayWarning != false ||
                              visitor.isIncomplete != false);
            }
            else {
                var now = new Date();
                var deadline = L3Common.toDateFromCSStr(visitor.outsideDate);

                if (now.getTime() >= deadline.getTime()) {
                    // 遅延
                    updateFlag = visitor.isIncomplete == false;
                }
                else if (now.getTime() >= deadline.getTime() - 1000 * 60 * app.delayAlertTime) {
                    // 警告
                    updateFlag = visitor.isDelayWarning == false;
                }
                else {
                    // 正常
                    updateFlag = (visitor.isDelayWarning != false ||
                                  visitor.isIncomplete != false);
                }
            }

            // 明滅状態判定
            if (L3Common.isNullOrEmpty(visitor.hkDate)) {
                updateFlag = visitor.isAlert != false;
            }
            else {
                var now = new Date();
                var deadline = L3Common.toDateFromCSStr(visitor.hkDate);

                if (now.getTime() >= deadline.getTime()) {
                    // 明滅
                    updateFlag = visitor.isAlert == false;
                }
                else {
                    updateFlag = visitor.isAlert == true;
                }
            }

            // 状態が変更されたらチップを更新
            if (updateFlag) {
                app.ev.trigger('UpdateChip', {
                    rttId: visitor.id,
                    chipNo: visitor.chipNo
                });
            }
        };
    };
})();

/**
 * アプリケーションデータ格納オブジェクト
 */
var app = {
    /**
     * 来店済+店内エリア＋外出中データ
     * @example {
     * // key: 店内エリアコード
     * // value: Areaクラス
     * areas: {\'TA01\': { areaCd: \'TA01' visitors: [{rttId: 101}, {}]}}
     * }
     */
    areas: {},

    /**
     * スタッフデータ
     */
    staffs: {},

    /**
     * ドラッグ操作中フラグ
     * @type {bool}
     */
    _isDragging: false,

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
    },

    /**
     * ドラッグ状態取得
     * @return {bool}
     */
    getDragging: function () {
        return this._isDragging;
    },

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

    /**
     * スタッフリスト読み込み中フラグ
     * @type {bool}
     */
    isLoadingStaffList: true,

    /**
     * 作業完了直前通知時間(分)
     */
    delayAlertTime: 5,
};

// ページ初期化時処理
$(function () {
    app.ev = riot.observable();
    app.delayAlertTime = L30302Model.Setting.DelayAlertTime;    // 設定値マスタから作業直前基準値を取得
    app.pathPrefix = L30302Model.Setting.PathPrefix;            // 共通パスPrefix
    app.faceCameraImagePrefix = L30302Model.Setting.FaceCameraImagePathBase // 顔画像パス基準位置
    app.isTakaoka = L30302Model.Setting.IsTakaoka;

    // 画面自動更新
    var interval = L30302Model.Setting.AutoRefreshInterval * 1000 * 60;
    var reload = function () {
        var d = new $.Deferred();
        d.promise();

        $.when(
            biz.updateAll(),
            biz.getSchedule()
        ).done(function () {
            d.resolve();
        }).fail(function () {
            d.reject();
        });
        return d;
    };
    var reloadLoop = function () {
        var p = reload();
        p.done(function () {
            setTimeout(reloadLoop, interval);
        });
        p.fail(function () {
            var result = alert(L30302Model.Setting.ErrMsg[5]);
            location.reload();
        });
    };
    setTimeout(function () {
        reloadLoop();
    }, interval);

    // ビジネス処理クラス生成
    biz = new L30302Biz(app);

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30302.FUNC_ID + '@' + L30302Model.Setting.CdKaisya + L30302Model.Setting.CdTenpo;
        };
    }

    /**
     * エリア更新
     * @param {string} areaCd - 更新対象エリアコード
     */
    var updateArea = function (areaCd) {
        var p = biz.updateArea(areaCd);
        p.done(function () {
            app.ev.trigger(L30302.EVENT.UPDATE_AREA, areaCd);
        });
    };

    /**
     * エリア更新(複数)
     * @param {Array.<string>} areas - 更新対象エリアコードリスト
     */
    var updateAreas = function (areas) {
        $.each(areas, function (index, areaCd) {
            updateArea(areaCd);
        });
    };

    /**
     * チップの作業ステータスを更新する
     * @param {Array.<string>} areas - 更新対象エリアコードリスト
     */
    var updateChipsWorkStatus = function (data) {

        var cnt = data[L30302.NOTIFY_ID.props.count];

        var sData = [];

        for (var i = 0 ; i < cnt ; i++) {
            var obj = {
                rttid: L3Common.getObjectValue(data, "rttCd" + (i + 1) ),
                idVehicle: L3Common.getObjectValue(data, "idVehicle" + (i + 1))
            }
            sData.push(obj);
        }

        var p = L3Common.post(L30302Model.Setting.Action.GetVehicleStatus,
        {
            VehicleInfo: sData
        });
        p.done(function (vehicleStatus) {

            // チップの作業状況を更新する
            for (var j = 0 ; j < vehicleStatus.length ; j++) {
                for (var areaCd in app.areas) {
                    var area = app.areas[areaCd];
                    for (var k = 0; k < area.visitors.length; k++) {
                        if (vehicleStatus[j].rttid == area.visitors[k].id) {

                            area.visitors[k].vehicleStatus = vehicleStatus[j].stVehicle; 
                            app.ev.trigger(L30302.EVENT.UPDATE_CHIP, { rttId: area.visitors[k].id, chipNo: area.visitors[k].chipNo });
                        }
                    }
                }
            }
        });
        return p;
    };

    /*
     * 来店通知IDに紐づく店内エリアを更新する
     * @param {number} rttCd - 更新対象来店通知ID
     * @param {bool} includeOut - 退店済チップを検索キーに含めるかのフラグ
     */
    var updateAreaWithRtt = function (rttCd, includeOut) {
        // サーバーから現在チップが存在するエリアを取得
        var d = biz.getAreaCodeFromServer(rttCd, includeOut);
        // ローカルデータ上で該当IDが存在するエリアを抽出
        var localChips = biz.findChips(rttCd);
        var areas = [];
        if (localChips != null) {
            $.each(localChips, function (index, val) {
                var areaCd = biz.findChipArea(val.id, val.chipNo);
                areas.push(areaCd);
            });
        }
        d.done(function (response) {
            var list = areas.concat(response).filter(function (x, i, self) {
                return self.indexOf(x) === i;
            });
            $.each(list, function (index, areaCd) {
                var p = biz.updateArea(areaCd);
                p.done(function () {
                    app.ev.trigger(L30302.EVENT.UPDATE_AREA, areaCd);
                });
            });
        });
    };

    gPushQueue.pushIntervalTimer = 100;
    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        pushData.forEach(function (elm) {
            biz.log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);
            switch (elm.id) {
                case 4180:                                                  // SC在店設定変更通知：SC_SCHEDULE_SET_VISITOR
                    var p = biz.getSchedule();
                    break;
                case 4130:                                                  // 満席通知：TENPO_AREA_FULL_VISITOR
                    var area = L30302.NOTIFY_ID.props.tAreaCd;
                    if (area in elm.para) {
                        updateArea(elm.para[area]);
                    }
                    break;
                case 4120:        　　　　　　　　　　　　　　　　　　     // 退店通知：VISITOR_TENPO_OUT_VISITOR
                case 4200:                                                  // 来店通知：VISITOR_INCOMING
                    // 来店通知IDからエリアを探索し更新
                    if (L30302.NOTIFY_ID.props.rttCd in elm.para) {
                        var rttCd = elm.para[L30302.NOTIFY_ID.props.rttCd];
                        updateAreaWithRtt(rttCd, true);
                    }
                    break;
                case L30302.NOTIFY_ID.ids.VISITOR_SET_SC_VISITOR:           // 担当者通知
                case L30302.NOTIFY_ID.ids.VISITOR_TODO:                     // TODO通知
                case L30302.NOTIFY_ID.ids.BEFORE_COMPLETE_TASK:             // 作業完了直前通知
                case L30302.NOTIFY_ID.ids.VISITOR_MODIFY_USER:              // 使用者変更通知
                case L30302.NOTIFY_ID.ids.VISITOR_MODIFY_PERSON:            // 本人変更通知
                case L30302.NOTIFY_ID.ids.FACE_PHOTO_BIND:                  // 顔写真紐づけ通知
                case L30302.NOTIFY_ID.ids.DELIVERY_TIME_CHANGE:             // 引渡時間変更通知
                case L30302.NOTIFY_ID.ids.VISITOR_TENPO_TABLE:              // テーブルNo変更通知
                case L30302.NOTIFY_ID.ids.VISITOR_CHIP_COPY_VISITOR:        // チップコピー通知
                case L30302.NOTIFY_ID.ids.TEICYA_VISITOR:                   // 呈茶通知
                case L30302.NOTIFY_ID.ids.NOSYA_REGISTER_CUSTOMER:          // 納車通知
                case L30302.NOTIFY_ID.ids.NOSYA_CANCEL_CUSTOMER:            // 納車キャンセル通知
                case L30302.NOTIFY_ID.ids.VISITOR_NOT_NOTIFY:               // 非通知設定
                case L30302.NOTIFY_ID.ids.VISTOR_INFO_CHANGE_VISITOR_DETAL: // 顧客詳細変更通知
                    // 来店通知IDからエリアを探索し更新
                    if (L30302.NOTIFY_ID.props.rttCd in elm.para) {
                        var rttCd = elm.para[L30302.NOTIFY_ID.props.rttCd];
                        updateAreaWithRtt(rttCd, false);
                    }
                    break;
                case 2030:                                                  // 来店受付通知：VISITOR_RECEPTION
                    // 来店通知IDから移動先エリアを探索し更新
                    if (L30302.NOTIFY_ID.props.rttCd in elm.para) {
                        var rttCd = elm.para[L30302.NOTIFY_ID.props.rttCd];
                        updateAreaWithRtt(rttCd, false);
                        for (var areaCd in app.areas) {
                            if (app.areas[areaCd].category == "02") {
                                updateArea(areaCd);
                            }
                        }
                    }
                    break;
                case 4030:                                                   // 人エリア移動通知：VISITOR_TENPO_POSITION
                    // 移動元・移動先の2エリアを更新
                    var areas = [];
                    var prev = L30302.NOTIFY_ID.props.movePrevTenpoArea;
                    if (prev in elm.para) {
                        areas.push(elm.para[prev]);
                    }
                    var next = L30302.NOTIFY_ID.props.moveNextTenpoArea;
                    if (next in elm.para) {
                        areas.push(elm.para[next]);
                    }
                    updateAreas(areas);
                    break;
                case L30302.NOTIFY_ID.ids.WASH_WAIT_TIME_UPDATE:    // 洗車待ち時間更新
                case L30302.NOTIFY_ID.ids.WASH_STATUS_UPDATE:       // 洗車ステータス更新
                    updateChip(parseInt(elm.para.rttCd));
                    break;
                case L30302.NOTIFY_ID.ids.VISTOR_CARWASH_WAIT:
                case L30302.NOTIFY_ID.ids.VISTOR_CARWASH_START:
                case L30302.NOTIFY_ID.ids.VISTOR_CARWASH_COMPLETE:
                case L30302.NOTIFY_ID.ids.VISTOR_WIPEUP_WAIT:
                case L30302.NOTIFY_ID.ids.VISTOR_WIPEUP_START:
                case L30302.NOTIFY_ID.ids.VISTOR_WIPEUP_COMPLETE:
                    updateChip(parseInt(elm.para.rttCd));
                    break;
                case L30302.NOTIFY_ID.ids.WORK_STATUS_UPDATE:       // 作業状況通知
                    var i = 1;
                    while ('rttCd' + i in elm.para) {
                        updateChip(parseInt(elm.para['rttCd' + i]));
                        i++;
                    }
                    break;
                case 4040:                                                   // 作業完了通知：VISITOR_TENPO_POSITION
                    updateChipsWorkStatus(elm.para);
                    break;
                default:
                    // 全体更新
                    var p = biz.updateAll();
                    p.done(function () {
                        app.ev.trigger(L30302.EVENT.UPDATE_ALL);
                    });
                    break;
            }
        });
    });
    var d = biz._get(L30302Model.Setting.Action.GetPushNotificationInfo);
    d.done(function (data, status, xhr) {
        L30302.NOTIFY_ID = data;

        L3Common.doServerTimeDif(new Date(xhr.getResponseHeader('Date')));

        // 監視対象IDを設定
        var pushIds = [];   // IDリスト
        for (var notify in L30302.NOTIFY_ID.ids) {
            pushIds.push(L30302.NOTIFY_ID.ids[notify]);
        }
        gPushQueue.SetPushAbleId(pushIds);
        // PUSH通知キュー監視開始
        gPushQueue.StartMonitor();
    });

    /**
     * 詳細表示フラグが有効な場合はポップアップを表示
     */
    if (L30302Model.Setting.Detail == 'True') {
        biz.popupVisitorDetail(L30302Model.Setting.CdKaisya,
            L30302Model.Setting.CdTenpo,
            L30302Model.Setting.RttId,
            L30302Model.Setting.ChipNo);
    }


    // 初回全エリア更新処理実行
    $.when(
        biz.updateAll()
    ).done(function () {
        ///////////////////
        /// 初期化
        ///////////////////
        riot.mixin(L30302.MIXIN, app);
        riot.mount('*');
        biz.getSchedule();
        
        // 警告状態監視タイマー
        var monitorAlertStatus = function() {
            for (var key in app.areas) {
                if (!app.areas[key].isLoading) {
                    $.each(app.areas[key].visitors, function(index, elm, array) {
                        biz.updateAlertStatus(app.areas[key].category, elm);
                    });
                }
            }
        };
        setInterval(monitorAlertStatus, 1000);
    });

    /**
     * お客様チップ表示更新
     */
    var updateChip = function (rttId, chipNo) {
        // チップNo指定が無い場合は全対象
        if (L3Common.isNullOrEmpty(chipNo)) {
            var nums = [];
            for (var key in app.areas) {
                var v = app.areas[key].visitors.filter(function(elm, index, arr) {
                    return elm.id == rttId;
                });
                if (!L3Common.isNullOrEmpty(v) && v.length > 0) {
                    for (var i = 0; i < v.length; i++) {
                        nums.push(v[i].chipNo);
                    }
                }
            }
            $.each(nums, function (i) {
                var cn = nums[i];
                var area = biz.findChipArea(rttId, cn);
                var p = biz.updateVisitorChip(rttId, cn);
                p.done(function (response) {
                    var index = app.areas[area].visitors.findIndex(function (elm, index, array) {
                        return elm.id == rttId && elm.chipNo == cn;
                    });
                    app.ev.trigger(L30302.EVENT.UPDATE_CHIP, { rttId: rttId, chipNo: cn });
                });
            });

        }
        else {
            // チップNo指定が有る場合は単一
            var p = biz.updateVisitorChip(rttId, chipNo);
            p.done(function (response) {
                var areaCd = biz.findChipArea(rttId, chipNo);
                if (!L3Common.isNullOrEmpty(areaCd)) {
                    var index = app.areas[areaCd].visitors.findIndex(function (elm, index, array) {
                        return elm.id == rttId && elm.chipNo == chipNo;
                    });
                    app.ev.trigger(L30302.EVENT.UPDATE_CHIP, { rttId: rttId, chipNo: chipNo });
                }
            });
        }
    };

    ///////////////////
    /// 内部イベントハンドラ
    ///////////////////

    /**
     * 退店登録API実行要求イベントハンドラ
     * @event {RegistOutside}
     */
    app.ev.on(L30302.API.REGIST_OUTSIDE, function (data) {
        // 納車初期化
        data.nousya = false;

        // メインチップ以外は退店処理のみ
        if (data.kbRchip != "1") {
            registOutside(data);
        }
        
        // 納車初期化
        data.nousya = false;

        // メインチップ以外は退店処理のみ
        if (data.kbRchip != "1") {
            registOutside(data);
        }
        // メインチップは納車確認をする
        else {

            L3Common.post(
                L30302Model.Setting.Action.GetVehicleNousyaStatus,
                {
                    rtt: data.rttId,
                    vcl: data.idVehicle
                },
                function (rdata, textStatus, xhr) {
                
                    if (rdata == true)
                    {
                        L3Common.openDialog(
                            "車両退店選択",
                            "お客様に紐づく車両が在店中です。<br>車両の退店も行いますか？",
                            function () { // はい
                                data.nousya = true;
                                registOutside(data);
                            },
                            function () { // いいえ
                                registOutside(data);
                            },
                            true
                        )
                    }
                    else
                    {
                        registOutside(data);
                    }
                });
        }
    });

    function registOutside(data) {
        var q = biz.hasFreeWash(data.rttId);
        q.done(function (ret) {
            var p = biz.registOutside(data.rttId, data.chipNo, data.cstmr);
            p.done(function (returnCode) {
                if (returnCode == 0) {
                }
                else {
                    biz.log.error(returnCode, L30302Model.Setting.ErrMsg[0], data.rttId);
                }
            });
            p.fail(function (jqXHR, textStatus, errorThrown) {
                biz.log.error(textStatus, L30302Model.Setting.ErrMsg[0] + ':' + L3Common.getAjaxErrorMessage(jqXHR, textStatus, errorThrown), data.rttId);
            });
    
            // メインチップ退店時にはスタッフ紐づけを解除する
            var chip = biz.findChip(data.rttId, data.chipNo);
            if (chip.chipType == '1') {
                var promise = biz.unbindStaff(data.rttId, chip.scId);
            }
        });
    };

    /**
     * お客様エリア移動要求イベントハンドラ
     * @event {MoveVisitor}
     */
    app.ev.on(L30302.API.MOVE_VISITOR, function (data) {
        // 同一エリアへの移動はしない
        if (data.prev == data.next)
            return;

        // お客様位置登録API実行
        var m = biz.moveVisitor(data.id, data.chipNo, data.prev, data.next, data.tsiji, data.tableNo, data.idVehicle);
        m.done(function (returnCode) {
            if (returnCode == 0) {
            }
            else {
                biz.log.error(returnCode, L30302Model.Setting.ErrMsg[1], data.id);
            }
        });
        m.fail(function (jqXHR, textStatus, errorThrown) {
            biz.log.error(textStatus, L30302Model.Setting.ErrMsg[1] + ':' + L3Common.getAjaxErrorMessage(jqXHR, textStatus, errorThrown), data.id);
        });
    });

    /**
     * SC社員紐づけ処理
     * @event {BindStaff}
     * @type {object}
     * @property {number} rttId - 来店通知ID
     * @property {string} scId - SC社員ID
     */
    app.ev.on(L30302.API.BIND_STAFF, function (data) {
        if (L3Common.isNullOrEmpty(data.scId))
            return;

        var promise = biz.bindStaff(data.rttId, data.scId);
        promise.done(function (returnCode) {
            if (returnCode == 0) {
            }
            else {
                biz.log.error(returnCode, L30302Model.Setting.ErrMsg[2], data.rttId);
            }
        });
        promise.fail(function (jqXHR, textStatus, errorThrown) {
            biz.log.error(textStatus, L30302Model.Setting.ErrMsg[2] + ':' + L3Common.getAjaxErrorMessage(jqXHR, textStatus, errorThrown), data.rttId);
        });
    });

    /**
     * SC社員紐づけ解除処理
     * @event {UnbindStaff}
     * @type {object}
     * @property {number} rttId - 来店通知ID
     */
    var onUnbindStaff = function (data) {
        var visitor = biz.findChip(data.rttId, data.chipNo);
        if (visitor.scId == '')
            return;

        var promise = biz.unbindStaff(data.rttId, visitor.scId);
        promise.done(function (response) {
            if (response == 0) {
            }
            else {
                biz.log.error(response, L30302Model.Setting.ErrMsg[3], data.rttId);
            }
        });
        promise.fail(function (jqXHR, textStatus, errorThrown) {
            biz.log.error(textStatus, L30302Model.Setting.ErrMsg[3] + ':' + L3Common.getAjaxErrorMessage(jqXHR, textStatus, errorThrown), data.rttId);
        });
    };
    app.ev.on(L30302.API.UNBIND_STAFF, onUnbindStaff);

    /**
     * 満席状態登録
     * @event {ToogleManseki}
     * @type {object}
     * @property {string} kbManseki - 満席フラグ
     */
    var onToggleManseki = function (data) {
        var p = biz.setMansekiFlag(data.areaCd, data.kbManseki);
        p.done(function (pr) {
            if (pr == 0) {
            }
            else {
                biz.log.error(pr, L30302Model.Setting.ErrMsg[4], data.areaCd);
            }
        });
        p.fail(function (jqXHR, textStatus, errorThrown) {
            biz.log.error(textStatus, L30302Model.Setting.ErrMsg[4] + ':' + L3Common.getAjaxErrorMessage(jqXHR, textStatus, errorThrown), data.areaCd);
        });
    };
    app.ev.on(L30302.API.TOGGLE_MANSEKI, onToggleManseki);

    /**
     * お客様詳細ポップアップ
     * @event {PopupVisitorDetail}
     * @type {object}
     * @property {number} rttId - 来店通知ID
     */
    app.ev.on('PopupVisitorDetail', function (data) {
        biz.popupVisitorDetail(L30302Model.Setting.CdKaisya, L30302Model.Setting.CdTenpo, data.rttId, data.chipNo);
    });

    /**
     * 退店客リスト画面遷移
     */
    app.ev.on('SC9L30305', function () {
        L30302._Loading();
        biz.moveOutsideVisitorList();
    });

    /**
     * カメラポップアップ
     */
    app.ev.on('CameraPopup', function (data) {
        biz.popupCameraDisplay(data.areaCd);
    });

    /**
     * 呈茶完了チェックイベントハンドラ
     */
    app.ev.on('CheckTeaServing', function (data) {
        biz.checkTeaServing(data.rttId, data.areaCd, data.tableNo);
    });

    /**
     * 呈茶実績登録ダイアログ表示イベントハンドラ
     */
    app.ev.on('TeicyaPopup', function (data) {
        biz.popupTeicya(L30302Model.Setting.CdKaisya, L30302Model.Setting.CdTenpo, data.rttId, data.chipNo);
    });

    /**
     * スタッフ在店登録ダイアログ表示
     */
    app.ev.on('StaffPopup', function (data) {
        biz.popupStaff(data.scId, data.name);
    });

    /**
     * コピーチップ合流
     */
    app.ev.on('CombineVisitor', function (data) {
        var dlg = $('#L30302-confirm-dialog').dialog({
            dialogClass: 'L30302-dialog-frame',
            title: 'Confirm',
            resizable: false,
            height: 'auto',
            width: 400,
            modal: true,
            buttons: {
                'いいえ': function () {
                    // 同一エリアへの移動はしない
                    if (data.next == data.prev) {
                        $(this).dialog('close');
                        return;
                    }

                    // お客様位置登録API実行
                    var m = biz.moveVisitor(data.id, data.chipNo, data.prev, data.next, data.tsiji, data.tableNo, data.idVehicle);
                    m.done(function (returnCode) {
                        if (returnCode == 0) {
                        }
                        else {
                            biz.log.error(returnCode, L30302Model.Setting.ErrMsg[1], data);
                        }
                    });
                    m.fail(function (jqXHR, textStatus, errorThrown) {
                        biz.log.error(textStatus, L30302Model.Setting.ErrMsg[1] + ':' + L3Common.getAjaxErrorMessage(jqXHR, textStatus, errorThrown), data);
                    });
                    $(this).dialog('close');
                },
                'はい': function () {
                    gPushQueue.StopMonitor();

                    // お客様位置登録API実行
                    var m = biz.moveVisitor(data.id, data.chipNo, data.prev, data.next, data.tsiji, data.tableNo, data.idVehicle);
                    m.done(function (returnCode) {
                        if (returnCode == 0) {
                            var mp = biz.mergeChip(data.id, data.chipNo, data.next);
                            mp.always(function () {
                                gPushQueue.StartMonitor();
                            });
                        }
                        else {
                            biz.log.error(returnCode, L30302Model.Setting.ErrMsg[1], data);
                        }
                    });
                    m.fail(function (jqXHR, textStatus, errorThrown) {
                        biz.log.error(textStatus, L30302Model.Setting.ErrMsg[1] + ':' + L3Common.getAjaxErrorMessage(jqXHR, textStatus, errorThrown), data);
                    });

                    $(this).dialog('close');
                }
            }
        });
    });

    /**
     * TODO応答設定処理
     */
    app.ev.on('SetTodoStatus', function(data) {
        biz.setTodoStatus(data.rttId, data.category);
    });

    /**
     * 呈茶実績クローズ
     */
    closePopUpTeicyaJisseki = function(bool) {
        L3Common.closePopup(L30302.POPUP);
        gPushQueue.StartMonitor();
    };

    /**
     * 店内利用状況詳細画面表示
     */
    app.ev.on('AreaDetailPopup', function(data) {
        biz.popupAreaDetail(data.areaCd);
    });
});
