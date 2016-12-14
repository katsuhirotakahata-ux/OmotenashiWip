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
    };
})();

var CarInfo = function() {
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
};

/**
 * アプリケーションデータ格納オブジェクト
 */
var app = {
    areas: { }
};

$(function () {
    app.ev = riot.observable();

    // test data
    app.areas['01'] = { carList: [] };
    var testChip = new CarInfo();
    testChip.name = 'ノダ ヒロアキ';
    testChip.carModel = 'LS';
    testChip.carColor = '黒';
    testChip.carNo = '0200';
    testChip.purpose = '洗車';
    testChip.status = '待';
    testChip.date = '12/14';
    testChip.time = '10:00';
    app.areas['01'].carList.push(testChip);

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
