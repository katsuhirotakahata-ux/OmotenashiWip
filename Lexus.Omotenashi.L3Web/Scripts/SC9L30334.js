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

        /**
         * 検索情報
         * @classdesc 検索情報
         */
        SearchInfo: {
            /**
             * 検索状況
             * @type {boolean}
             */
            status: false,
            /**
             * 検索対象
             * @type {number}
             */
            target: '',
            /**
             * 検索文字列
             * @type {number}
             */
            word: ''
        },

        /**
         * 並び替え情報
         * @classdesc 並び替え情報
         */
        SortInfo: {
            /**
             * 来店時間の並び順
             * @type {string}
             */
            currentSort: "leave",
            /**
             * 来店時間の並び順
             * @type {string}
             */
            visit: "DESC",
            /**
             * 退店時間の並び順
             * @type {string}
             */
            leave: "DESC"
        }

    }


    /////////
    // ビジネスロジック
    /////////

    L30334Biz = {

        //--------------------------------
        //初期データ取得
        //--------------------------------
        GetData: function () {

            var dfd = $.Deferred();

            //初期データ取得
            L3Common.get(L30334Model.Setting.Action.GetClosedCustomerData + '?' + (new Date().getTime()),
                function (response) {

                    if (response != "" && !L3Common.isNullOrEmpty(response)) {
                        var updateTag = null;
                        updateTag = $("#chip-customer-info-board-listbox");

                        updateTag.html(response);

                        //正常終了
                        dfd.resolve(response);
                    }
                    else {
                        Common.errorLog("GetData 失敗");
                        L3Common.ErrDailog("退店リスト取得に失敗しました。" + response);

                        //異常終了
                        dfd.reject(response);
                    }

                    //リスト押下時
                    $('#resultTblDetail tbody tr').on("click", L30334Biz.onclickList);

                    //並び替えボタン押下時
                    $(".sortBtn").on("click", L30334Biz.onclickSort);

                    //並び替え状況初期化
                    L30334Biz.clearSortStatus();

                    //並び替え状況をDOMへ格納
                    L30334Biz.setSortStatus();

                    //選択データチェック
                    L30334Biz.checkSelectInData();

                },
                function (response) {
                    // リスト選択色解除
                    L30334Biz.tr_default("#resultTblDetail");

                    // エラー処理
                    Common.errorLog('退店リスト表示失敗');
                    L3Common.ErrDailog("退店リスト取得に失敗しました。" + response);

                    //初期化
                    L30334Biz.clearSortStatus();        //並び替え状況
                    L30334Biz.clearSearchInfo();        //検索情報
                    L30334Biz.clearSelectVisitor();     //選択情報

                    //並び替え状況をDOMへ格納
                    L30334Biz.setSortStatus();

                    //異常終了
                    dfd.reject(response);
                });

            return dfd.promise();
        },

        //プッシュ通知受信処理
        pushRecv: function (pushData) {

            pushData.forEach(function (elm) {

                log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);

                //通知ID分岐
                switch (elm.id) {
                    case 4190:  // 退店通知
                        //検索中の場合
                        $.when(
                            //並び替え後リスト取得
                            L30334Biz.sortClosedCustomer()
                        ).done(function () {
                            /* 処理中パネル非表示 */
                            L3Common.LoadComplete();
                        }).fail(function () {
                            /* 処理中パネル非表示 */
                            L3Common.LoadComplete();
                        });
                        break;
                }

            });

        },

        //------------------------------
        //退店キャンセル処理
        //------------------------------
        CustomerCancel: function () {

            // ボタン非活性(画像切替)
            $("#hukki").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
            $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');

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

            $("#hukki").prop('disabled', false).removeClass('btn-box-left').addClass('btn-box-left_active');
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
            $("#hukki").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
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
         * 検索ボタン　クリック処理
         *
         * @param {number} type - 検索対象　(1: 名前、2: 車番)
         * @param {string} word - 検索条件
         */
        onclickSearch: function (type, word) {

            /* 処理中パネル表示 */
            L3Common.Loading();

            //検索条件チェック
            if (word != "") {
                //テキストボックスに記述あり

                //検索情報保持
                L30334Biz.setSearchInfo(type, word);

                $.when(
                    //データ検索表示
                    L30334Biz.searchClosedCustomer()
                ).done(function () {
                    //検索状態をタブに保存
                    L30336.setSearch(word),
                    /* 処理中パネル非表示 */
                    L3Common.LoadComplete()
                }).fail(function () {
                    //検索状態解除をタブに保存
                    L30336.setSearchClear();
                    /* 処理中パネル非表示 */
                    L3Common.LoadComplete();
                });

            } else {
                //テキストボックスに記述なし
                $.when(
                    //データ全件表示
                    L30334Biz.GetData()
                ).done(function () {
                    /* 処理中パネル非表示 */
                    L3Common.LoadComplete();
                }).fail(function () {
                    //検索状態解除をタブに保存
                    L30336.setSearchClear();
                    /* 処理中パネル非表示 */
                    L3Common.LoadComplete();
                });
            }
        },

        /**
         * 取消ボタン　クリック処理
         */
        onclickSearchClear: function () {

            /* 処理中パネル表示 */
            L3Common.Loading();

            //検索情報初期化
            L30334Biz.clearSearchInfo();

            $.when(
                //データ全件表示
                L30334Biz.GetData()
            ).done(function () {
                //検索状態解除をタブに保存
                L30336.setSearchClear(),
                /* 処理中パネル非表示 */
                L3Common.LoadComplete()
            }).fail(function () {
                //検索状態解除をタブに保存
                L30336.setSearchClear();
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });

        },

        /**
         * 退店リスト検索処理
         */
        searchClosedCustomer: function () {

            var dfd = $.Deferred();

            var p = L30334Biz.getSearchClosedCustomerData(L30334Model.SearchInfo);

            //通信完了時
            p.done(function (response) {
                //検索結果表示
                if (response != "" && !L3Common.isNullOrEmpty(response)) {
                    var updateTag = null;
                    updateTag = $("#chip-customer-info-board-listbox");

                    updateTag.html(response);

                    //正常終了
                    dfd.resolve(response);
                }
                else {
                    // リスト選択色解除
                    L30334Biz.tr_default("#resultTblDetail");
                    Common.errorLog("searchClosedCustomer 失敗");
                    L3Common.ErrDailog("退店リスト検索に失敗しました。" + response);
                    //初期化
                    L30334Biz.clearSortStatus();        //並び替え状況
                    L30334Biz.clearSearchInfo();        //検索情報
                    L30334Biz.clearSelectVisitor();     //選択情報

                    //異常終了
                    dfd.reject(response);
                }

                //リスト押下時
                $('#resultTblDetail tbody tr').on("click", L30334Biz.onclickList);

                //並び替えボタン押下時
                $(".sortBtn").on("click", L30334Biz.onclickSort);

                //並び替え状況初期化
                L30334Biz.clearSortStatus();

                //並び替え状況をDOMへ格納
                L30334Biz.setSortStatus();

                //選択データチェック
                L30334Biz.checkSelectInData();

                //検索状態をタブに保存
                L30336.setSearch(L30334Model.SearchInfo.word);

            });
            //通信失敗時
            p.fail(function (response) {
                // リスト選択色解除
                L30334Biz.tr_default("#resultTblDetail");
                // エラー処理
                Common.errorLog('退店リスト検索処理API失敗');
                L3Common.ErrDailog("退店リスト検索に失敗しました。" + response);
                //初期化
                L30334Biz.clearSortStatus();        //並び替え状況
                L30334Biz.clearSearchInfo();        //検索情報
                L30334Biz.clearSelectVisitor();     //選択情報

                //並び替え状況をDOMへ格納
                L30334Biz.setSortStatus();

                //異常終了
                dfd.reject(response);
            });

            return dfd.promise();

        },

        /**
         * 退店リスト検索結果取得
         * 
         * @param {object} sInfo - 検索情報オブジェクト
         */
        getSearchClosedCustomerData: function (sInfo) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30334Model.Setting.Action.GetSearchClosedCustomerData,
                {
                    target: sInfo.target,
                    word  : sInfo.word
                });
            return p;
        },

        /**
         * 検索情報保持
         * @param {number} type - 検索対象(1: 名前,2: 車番)
         * @param {string} word - 検索文字列
         */
        setSearchInfo: function (type, word) {

            //検索情報
            L30334Model.SearchInfo = {
                //検索状況(検索文字列が空の場合はfalse)
                status: (word) ? true : false,
                //検索対象
                target: type,
                //検索文字列
                word: word
            }
        },

        /**
         * 検索情報初期化
         */
        clearSearchInfo: function () {
            //検索情報
            L30334Model.SearchInfo = {
                //検索状況
                status: false,
                //検索対象
                target: '',
                //検索文字列
                word: ''
            }
        },

        /**
         * 選択データ初期化
         */
        clearSelectVisitor: function () {
            // 退店者情報
            L30334Model.SelectVisitor = {
                //来店通知ID
                    cdRtt: '',
                //チップNO
                    chipNo:'',
                //顧客ID
                    cstmerCd: '',
            }

            // ボタン非活性
            $("#hukki").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
            $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');
        },

        /**
         * 並び替え押下時処理
         */
        onclickSort: function () {

            /* 処理中パネル表示 */
            L3Common.Loading();


            //エレメントをキャッシュ
            var $elm = $(this);

            //押下されたボタンのID
            var btnId = $elm.attr("id");

            //押下された列
            var sortTarget = $elm.parent("th").attr("class");

            //来店時間・退店時間の並び変え情報をキャッシュ
            var sortStat = L30334Model.SortInfo;
            
            //並び順切り替え
            sortStat.currentSort = btnId;
            sortStat[btnId] = (sortStat[btnId] == "ASC") ? "DESC" : "ASC";

            $.when(
                //並び替え後リスト取得
                L30334Biz.sortClosedCustomer()
            ).done(function () {
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            }).fail(function () {
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });

        },

        /**
         * 退店リスト並び替え・検索中通知受信時処理
         */
        sortClosedCustomer: function () {

            var dfd = $.Deferred();

            //キャッシュ
            var sInfo = L30334Model.SearchInfo; //検索情報
            var sStat = L30334Model.SortInfo;   //並び替え情報

            //検索状態によって引数を変更
            var p = (sInfo.status) ? L30334Biz.getSortAndSearchClosedCustomerData(sStat, sInfo)
                                    : L30334Biz.getSortClosedCustomerData(sStat);

            //通信完了時
            p.done(function (response) {
                //検索結果表示
                if (response != "" && !L3Common.isNullOrEmpty(response)) {
                    var updateTag = null;
                    updateTag = $("#chip-customer-info-board-listbox");

                    updateTag.html(response);

                    //正常終了
                    dfd.resolve(response);
                }
                else {
                    // リスト選択色解除
                    L30334Biz.tr_default("#resultTblDetail");
                    Common.errorLog("sortClosedCustomer 失敗");
                    L3Common.ErrDailog("退店リスト並び替えに失敗しました。" + response);
                    //初期化
                    L30334Biz.clearSortStatus();        //並び替え状況
                    L30334Biz.clearSearchInfo();        //検索情報
                    L30334Biz.clearSelectVisitor();     //選択情報
                    //異常終了
                    dfd.reject(response);
                }

                //リスト押下時
                $('#resultTblDetail tbody tr').on("click", L30334Biz.onclickList);

                //並び替え押下時
                $(".sortBtn").on("click", L30334Biz.onclickSort);

                //並び替え状況をDOMへ格納
                L30334Biz.setSortStatus();

                //選択データチェック
                L30334Biz.checkSelectInData();

            });
            //通信失敗時
            p.fail(function (response) {
                // リスト選択色解除
                L30334Biz.tr_default("#resultTblDetail");
                // エラー処理
                Common.errorLog('退店リスト並び替え処理API失敗');
                L3Common.ErrDailog("退店リスト並び替えに失敗しました。" + response);
                //初期化
                L30334Biz.clearSortStatus();        //並び替え状況
                L30334Biz.clearSearchInfo();        //検索情報
                L30334Biz.clearSelectVisitor();     //選択情報

                //並び替え状況をDOMへ格納
                L30334Biz.setSortStatus();

                //異常終了
                dfd.reject(response);
            });

            return dfd.promise();

        },

        /**
         * 退店リスト並び替え結果取得
         * 
         * @param {object} sTarget - 並び替え対象
         * @param {object} sTarget - 並び替え状態
         */
        getSortClosedCustomerData: function (sStat) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30334Model.Setting.Action.GetSortClosedCustomerData, {
                sortTarget: sStat.currentSort,
                order: sStat[sStat.currentSort],
            });
            return p;
        },

        /**
         * 退店リスト並び替え結果取得(検索状態)
         * 
         * @param {object} sTarget - 並び替え対象
         * @param {object} sStat   - 並び替え状態
         * @param {object} sInfo   - 検索情報
         */
        getSortAndSearchClosedCustomerData: function (sStat, sInfo) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30334Model.Setting.Action.GetSortAndSearchClosedCustomerData, {
                sortTarget: sStat.currentSort,
                order: sStat[sStat.currentSort],
                searchTarget: sInfo.target,
                word: sInfo.word
            });
            return p;
        },

        /**
         * 並び替え状況をDOMへ格納
         */
        setSortStatus: function () {
            //並び替え情報をキャッシュ
            var sStat = L30334Model.SortInfo;

            Object.keys(sStat).forEach(function (item, key) {
                //状態変更と矢印変更
                $("#" + item).attr("data-sort", sStat[item])
                             .text((sStat[item] == "DESC") ? "▼" : "▲");
            }, sStat);
        },

        /**
         * 並び替え状況初期化
         */
        clearSortStatus: function () {

            /**
             * 並び替え情報
             */
            L30334Model.SortInfo = {
                /**
                 * 来店時間の並び順
                 */
                currentSort: "leave",
                /**
                 * 来店時間の並び順
                 */
                    visit: "DESC",
                /**
                 * 退店時間の並び順
                 */
                    leave: "DESC"
            }

        },

        /**
         * 選択データチェック
         */
        checkSelectInData: function () {
            //選択データキャッシュ
            var sData = L30334Model.SelectVisitor;

            //データを選択していない場合は処理を抜ける
            if (!sData.cdRtt) return;

            //選択データのエレメントを取得
            var elm = $("[rttid='" + sData.cdRtt + "']");

            if (elm.length) {
                //選択データを選択色へ変更
                L30334Biz.tr_click(elm);
                //ボタンを切り替え
                $("#hukki").prop('disabled', false).removeClass('btn-box-left').addClass('btn-box-left_active');
                $("#shosai").prop('disabled', false).removeClass('btn-box-right').addClass('btn-box-right_active');
            } else {
                //選択データが検索対象でない場合は選択データを初期化
                L30334Biz.clearSelectVisitor();
            }

            return;

        },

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
        L30334Biz.pushRecv(pushData);
        L30336.load();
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
    $.when(
        L30334Biz.GetData()
    ).done(function () {
        /* 処理中パネル非表示 */
        L3Common.LoadComplete();
    }).fail(function () {
        /* 処理中パネル非表示 */
        L3Common.LoadComplete();
    });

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
        $("#hukki").prop('disabled', true).removeClass('btn-box-left_active').addClass('btn-box-left');
        $("#shosai").prop('disabled', true).removeClass('btn-box-right_active').addClass('btn-box-right');

        // 検索コールバック関数登録
        L30336.setSearchCallBack(L30334Biz.onclickSearch);
        L30336.setSearchClearCallBack(L30334Biz.onclickSearchClear);

    })

});
