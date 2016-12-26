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
 *グローバル変数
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
        FUNC_ID: 'SC9L30402'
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
            PushUser: '',
            AutoRefreshInterval: 5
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
         * エリアデータ取得
         */
        self.getAreaData = function(areaCd) {

        };

        /**
         * 駐車エリアリスト取得
         */
        self.getAreaList = function() {

        };

        /**
         * 回送車リスト取得
         */
        self.getKaisoList = function() {

        };

        /*
         * 駐車不可台数設定画面表示
         */
        self.popupSetting = function() {
        };

        /**
         * 動作選択ダイアログ表示
         */
        self.popupOperationSelect = function() {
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
    areas: { },
    redirects: [],
    cars: {}
};

$(function () {
    app.ev = riot.observable();

    // test data
    app.areas['01'] = new AreaInfo('コイン', '01', 8);
    app.areas['02'] = new AreaInfo('1F', '02', 7);
    app.areas['03'] = new AreaInfo('2F', '03', 6);
    app.areas['04'] = new AreaInfo('第2工場', '04', 5);
    app.areas['05'] = new AreaInfo('洗車場', '05', 3);
    app.areas['06'] = new AreaInfo('第1工場ストール', '06', 2);
    app.areas['07'] = new AreaInfo('第2工場ストール', '07', 2);
    app.areas['08'] = new AreaInfo('タワー', '08', 2);
    app.areas['09'] = new AreaInfo('星ヶ丘', '09', 2);
    app.areas['10'] = new AreaInfo('服部', '10', 2);
    app.areas['11'] = new AreaInfo('退店・納車済', '11', 2);
    for (var i = 0; i < 20; i++) {
        var ci = new CarInfo();

        ci.carId = i;
        ci.firstName = '名前';
        ci.lastName = '苗字';
        ci.carModel = 'LS';
        ci.carColor = '黒';
        ci.carNo = '02' + L3Common.formatNumber(i, 2);
        ci.purpose = '洗車';
        ci.status = '待';
        ci.date = '12/14';
        ci.time = '10:' + L3Common.formatNumber(i, 2);
        ci.orderDate = '12/14';
        ci.orderTime = '10:' + L3Common.formatNumber(i, 2);
        ci.redirectTime = '12:' + L3Common.formatNumber(i, 2);
        ci.staffName = 'スタッフ'+i+'姓';

        app.cars[i] = ci;
        if (i < 5) {
            app.areas['01'].carList.push(i);
        }
        else {
            app.areas['02'].carList.push(i);
        }
    }
    for (var i = 0; i < 8; i++) {
        app.redirects.push(i);
    }

    // 画面自動更新
    setTimeout(function () {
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

    ///////////////////
    /// 初期化
    ///////////////////
    riot.mixin(L30402.MIXIN, app);
    riot.mount('*');
});
