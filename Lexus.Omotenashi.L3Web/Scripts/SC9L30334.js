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

        /**
         * 1ページあたりの最大表示件数
         * @type {number}
         */
        ROWS_PER_PAGE: 100,

        /**
         * 最大ページ数
         * @type {number}
         */
        TOTAL_COUNT: 0,

        /**
         * 先頭ページ
         * @type {number}
         */
        FIRST_PAGE: 1,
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

            /**
             * ページ
             * @type {number}
             */
            currentPage: 1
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
            word: '',
            /**
             * 来店通知ID
             * @type {number}
             */
            rttId: '',
            /**
             * チップ番号
             * @type {number}
             */
            chipNo: '',
            /**
             * 開始日
             * @type {string}
             */
            dateFrom: formatDateForCSharp(new Date()),
             /**
             * 終了日
             * @type {string}
             */
            dateTo: formatDateForCSharp(new Date())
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
             * お名前の並び順
             * @type {string}
             */
            name: "DESC",
            /**
             * 担当SCの並び順
             * @type {string}
             */
            responsible: "DESC",
            /**
            * 車種の並び順
            * @type {string}
            */
            model: "DESC",
            /**
            * 登録NOの並び順
            * @type {string}
            */
            registrationNumber: "DESC",
            /**
             * 来店目的の並び順
             * @type {string}
             */
            visitPurpose: "DESC",
            /**
             * 退店時間の並び順
             * @type {string}
             */
            leave: "DESC"
        }

    }

    function formatDateForCSharp(date) {
        const yyyy = date.getFullYear();
        const mm = String(date.getMonth() + 1).padStart(2, '0'); // 月は0始まり
        const dd = String(date.getDate()).padStart(2, '0');
        return `${yyyy}/${mm}/${dd}`;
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

            const dateFrom = $("#SC9L30336-datepicker-from").val();
            const dateTo = $("#SC9L30336-datepicker-to").val();

            //キャッシュ
            var sInfo = L30334Model.SearchInfo; //検索情報
            var sStat = L30334Model.SortInfo;   //並び替え情報
            sInfo.dateFrom = dateFrom; //開始日
            sInfo.dateTo = dateTo; //終了日
            var page = L30334Model.Setting.currentPage; //現在ページ

            //検索状態によって引数を変更
            var p = (sInfo.status)
                    ? (sInfo.rttId)
                    ? L30334Biz.getAssignClosedCustomerData(sStat, sInfo, page)
                    : L30334Biz.getSearchClosedCustomerData(sStat, sInfo, page)
                : L30334Biz.getClosedCustomerData(sStat, sInfo, page);

            //通信完了時
            p.done(function (response) {
                //検索結果表示
                if (response != "" && !L3Common.isNullOrEmpty(response)) {
                    var updateTag = null;
                    updateTag = $("#chip-customer-info-board-listbox");

                    updateTag.html(response);

                    //退店客リスト情報の総件数取得
                    L30334Const.TOTAL_COUNT = parseInt($('#pager-total-count').val(), 10) || 0;
                    
                    updateTablePage();

                    //表示対象0件時、メッセージを表示
                    $(".dispNoBodyRow").removeClass("dispNone");

                    //正常終了
                    dfd.resolve(response);
                }
                else {
                    // リスト選択色解除
                    L30334Biz.tr_default("#resultTblDetail");
                    Common.errorLog("GetData 失敗");
                    L3Common.ErrDailog("退店リスト取得に失敗しました。" + response);
                    //初期化
                    L30334Biz.clearSortStatus();        //並び替え状況
                    L30334Biz.clearSearchInfo();        //検索情報
                    L30334Biz.clearSelectVisitor();     //選択情報
                    //異常終了
                    dfd.reject(response);
                }

                //リスト押下時
                $('#resultTblDetail tbody tr.customerRow').on("click", L30334Biz.onclickList);

                //並び替え押下時
                $(".sortBtn").on("click", L30334Biz.onclickSort);

                // 履歴ボタン押下時
                $(".tableHitoryLink").on("click", function (e) {
                    e.stopPropagation();
                    L30334Biz.ClickHistory(this);
                });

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
                Common.errorLog('退店リスト取得失敗');
                L3Common.ErrDailog("退店リスト取得に失敗しました。" + response);

                // おもてなし-1121
                var errorObj = L3Common.createResponseLogObject("1121", {sInfo: sInfo, sStat: sStat}, response);
                Common.errorLog(JSON.stringify(errorObj));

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
         * @param {object} sStat - 並び替え情報
         * @param {object} sInfo   - 検索情報
         * @param {object} page   - ページ
         */
        getClosedCustomerData: function (sStat, sInfo, page) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30334Model.Setting.Action.GetClosedCustomerData, {
                sortTarget: sStat.currentSort,
                order: sStat[sStat.currentSort],
                dateFrom: sInfo.dateFrom,
                dateTo: sInfo.dateTo,
                page: page
            });
            return p;
        },

        /**
         * 退店リスト並び替え結果取得(検索状態)
         * 
         * @param {object} sStat   - 並び替え情報
         * @param {object} sInfo   - 検索情報
         */
        getSearchClosedCustomerData: function (sStat, sInfo, page) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30334Model.Setting.Action.GetSearchClosedCustomerData, {
                sortTarget: sStat.currentSort,
                order: sStat[sStat.currentSort],
                searchTarget: sInfo.target,
                word: sInfo.word,
                dateFrom: sInfo.dateFrom,
                dateTo: sInfo.dateTo,
                page: page
            });
            return p;
        },


        /**
         * 退店リスト並び替え結果取得(お客様検索ダイアログからの遷移状態)
         * 
         * @param {object} sStat   - 並び替え情報
         * @param {object} sInfo   - 検索情報
         */
        getAssignClosedCustomerData: function (sStat, sInfo, page) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30334Model.Setting.Action.GetAssignClosedCustomerData, {
                sortTarget: sStat.currentSort,
                order: sStat[sStat.currentSort],
                searchTarget: sInfo.target,
                word: sInfo.word,
                rttId: sInfo.rttId,
                chipNo: sInfo.chipNo,
                page: page
            });
            return p;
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
                            L30334Biz.GetData()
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
                } else {
                    // リスト選択色解除
                    L30334Biz.tr_default("#resultTblDetail");
                    // エラー処理
                    Common.errorLog('退店キャンセル処理API失敗');

                    L3Common.ErrDailog(Common.getDispErrorMsg(1, "退店取消", "来店通知ID：" + L30334Model.SelectVisitor.cdRtt + "\n" +
                                                                     "顧客ID：" + L30334Model.SelectVisitor.cstmerCd + "\n" +
                                                                     "処理結果：" + response));
                }
            });
            p.fail(function (response) {
                // リスト選択色解除
                L30334Biz.tr_default("#resultTblDetail");
                // エラー処理
                Common.errorLog('退店キャンセル処理API失敗');
                L3Common.ErrDailog(Common.getDispErrorMsg(1, "退店取消", "来店通知ID：" + L30334Model.SelectVisitor.cdRtt + "\n" +
                                                                 "顧客ID：" + L30334Model.SelectVisitor.cstmerCd + "\n" +
                                                                 "処理結果：" + "退店キャンセル処理の呼出失敗"));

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

            //ボタン活性化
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
        dispVisitorDetail: function (cdKaisya, cdTenpo, cdRtt, chipNo, cstmerCd) {

            // PUSH通知キュー監視停止
            gPushQueue.StopMonitor();

            // ロードパネルを出す
            L3Common.Loading();

            // 詳細画面を表示する
            SC9L00243.Show(cdRtt, chipNo, cstmerCd,
                "",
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

            //並び替え情報初期化処理
            L30334Biz.clearSortStatus();

            L30334Model.Setting.currentPage = L30334Const.FIRST_PAGE;

            //検索条件チェック
            if (word != "") {
                //テキストボックスに記述あり

                //検索情報保持
                L30334Biz.setSearchInfo(type, word);

                $.when(
                    //データ検索表示
                    L30334Biz.GetData()
                ).done(function () {
                    //検索状態をタブに保存
                    L30336.setSearch(word);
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
         * 検索取消ボタン　クリック処理
         */
        onclickSearchClear: function () {

            /* 処理中パネル表示 */
            L3Common.Loading();

            //検索情報初期化
            L30334Biz.clearSearchInfo();

            // 開始日と終了日をリセット
            const today = formatDateForCSharp(new Date());
            $("#SC9L30336-datepicker-from").val(today).datepicker("setDate", today);
            $("#SC9L30336-datepicker-to").val(today).datepicker("setDate", today);

            //並び替え情報初期化
            L30334Biz.clearSortStatus();

            //SessionStorage情報をクリア
            L3Common.clearSessionStorage();

            L30334Model.Setting.currentPage = L30334Const.FIRST_PAGE;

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
            $("#hukki").addClass('btn-box-disabled').removeClass('btn-box-left_active').addClass('btn-box-left');
            $("#shosai").addClass('btn-box-disabled').removeClass('btn-box-right_active').addClass('btn-box-right');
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

            L30334Model.Setting.currentPage = L30334Const.FIRST_PAGE;

            $.when(
                //並び替え後リスト取得
                L30334Biz.GetData()
            ).done(function () {
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            }).fail(function () {
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });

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
                word: '',
                //来店通知ID
                rttId: '',
                //チップ番号
                chipNo: '',
                //検索開始日
                dateFrom: '',
                //検索終了日
                dateTo: ''
            }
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
                 * お名前の並び順
                 * @type {string}
                 */
                name: "DESC",
                /**
                 * 担当SCの並び順
                 * @type {string}
                 */
                responsible: "DESC",
                /**
                * 車種の並び順
                * @type {string}
                */
                model: "DESC",
                /**
                * 登録NOの並び順
                * @type {string}
                */
                registrationNumber: "DESC",
                /**
                 * 来店目的の並び順
                 * @type {string}
                 */
                visitPurpose: "DESC",
                /**
                 * 退店時間の並び順
                 */
                    leave: "DESC"
            }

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
                L30334Biz.updateButtonStatus((L30334Biz.isPastData(sData.cdRtt))
                                                ? L30334Const.BUTTON_STATUS.NON_ACTIVE
                                                : L30334Const.BUTTON_STATUS.ACTIVE);
            } else {
                //選択データが検索対象でない場合は選択データを初期化
                L30334Biz.clearSelectVisitor();
            }

            return;

        },

        /**
         * SessionStorageを確認
         */
        checkSessionCoidition: function () {
            //SessionStorage情報をキャッシュ
            var sessionObj = L30334Biz.getSessionObject();

            Object.keys(sessionObj).forEach(function (key, index) {
                L30334Biz.setSessionToObject(key, sessionObj[key]);
            }, sessionObj);

            //検索できる状態か確認
            L30334Biz.isSearchStatus();
        },
        
        /**
         * SessionStorage取得
         * @return {object} SessionStorage情報オブジェクト key: value
         */
        getSessionObject: function () {
            return {
                searchType: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_TYPE),
                searchValue: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_VALUE),
                rttId: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_RTT),
                chipNo: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_CHIPNO)
            }
        },

        /**
         * SessionStorageの値を設定情報へ格納
         * 
         * @param {string} key   - 変数名
         * @param {string} value - 値
         */
        setSessionToObject: function (key, value) {
            switch (key) {
                case "searchType":
                    //検索対象
                    L30334Model.SearchInfo.target = value;
                    break;
                case "searchValue":
                    //検索条件
                    //TODO: 必要であればデコード処理を追加
                    L30334Model.SearchInfo.word = value;
                    break;
                case "rttId":
                    //来店通知ID
                    L30334Model.SearchInfo.rttId = value;
                    break;
                case "chipNo":
                    //チップNo
                    L30334Model.SearchInfo.chipNo = value;
                    break;
                default:
                    break;
            }
        },

        /**
         * 検索状態変更(検索対象・検索条件確認)
         */
        isSearchStatus: function () {
            //検索情報をキャッシュ
            var sInfo = L30334Model.SearchInfo;
            sInfo.status = (sInfo.rttId) ? true : false;
        },

        /**
         * SessionStorage検索実行時
         */
        isSessionSearch: function () {
            var sInfo = L30334Model.SearchInfo;

            //検索実行状態でない且つ、検索対象もない場合は処理を抜ける
            if (!sInfo.status && (sInfo.target == null || sInfo.target == undefined)) return;

            //検索条件を入力
            $("#L30336_SearchText").val(sInfo.word);

            //検索対象ボタンを活性させる
            L30336._changeSearchBtn(parseInt(sInfo.target));

            //SessionStorageに来店通知IDが無い場合は処理を抜ける
            if (!sInfo.rttId) return;

            //検索状態画面に変更
            L30336.setSearch(sInfo.word);

            //SessionStorageから来店通知ID・チップNOを削除
            L3Common.delSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_RTT);
            L3Common.delSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_CHIPNO);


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
                    $("#hukki").removeClass('btn-box-disabled').removeClass('btn-box-left').addClass('btn-box-left_active');
                    $("#shosai").removeClass('btn-box-disabled').removeClass('btn-box-right').addClass('btn-box-right_active');
                    break;
                case STATUS.NON_ACTIVE:
                    $("#hukki").addClass('btn-box-disabled').removeClass('btn-box-left_active').addClass('btn-box-left');
                    $("#shosai").addClass('btn-box-disabled').removeClass('btn-box-right_active').addClass('btn-box-right');
                    break;
                default:
                    break;

            }
        },

        /**
         * 履歴リンク 押下時処理
         */
        ClickHistory: function (self) {

            // ロードパネルを出す
            L3Common.Loading();

            // 来店通知IDを取得
            var rttId = $(self).parents().eq(1).attr("rttid");
            // 来店日を取得
            var dtMove = $(self).parents().eq(1).find("td.visitingtime").attr("data-dt");
            // yyyyMMdd形式に変換
            var formatDate = dtMove.split(' ')[0].replace(/\//g, '');

            // 座席使用リストを表示する
            SC9L00254PopUp.Show(rttId, formatDate, L30334Biz.detailLoadComp);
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

    // 検索コールバック関数登録
    L30336.setSearchCallBack(L30334Biz.onclickSearch);
    L30336.setSearchClearCallBack(L30334Biz.onclickSearchClear);

    //SessionStorage用定数をCommonConstに取得
    L3Common.getSessionConst();

    //SessionStorage確認
    L30334Biz.checkSessionCoidition();

    //---------------------
    //初期データ取得
    //---------------------
    $.when(
        L30334Biz.GetData()
    ).done(function () {
        /* 処理中パネル非表示 */
        L3Common.LoadComplete();
        //画面状態を変更
        L30334Biz.isSessionSearch();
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
            if ($(this).hasClass('btn-box-disabled')) {
                return;
            }
            L30334Biz.CustomerCancel();
        });

        //------------------------------
        //詳細ボタン
        //------------------------------
        $('#shosai').on("click", function () {
            if ($(this).hasClass('btn-box-disabled')) {
                return;
            }
            L30334Biz.dispVisitorDetail(L30334Model.Setting.CdKaisya, L30334Model.Setting.CdTenpo, L30334Model.SelectVisitor.cdRtt, L30334Model.SelectVisitor.chipNo, L30334Model.SelectVisitor.cstmerCd);
        });

        // ボタン非活性
        L30334Biz.updateButtonStatus(L30334Const.BUTTON_STATUS.NON_ACTIVE);
    })

});

/////////
// ページャー
/////////
function updateTablePage() {

    //退店客リスト情報の総件数/1ページ当たりの最大表示件数(100件)　を切り上げ(例：101件なら2ページ)
    let totalPages = Math.ceil(L30334Const.TOTAL_COUNT / L30334Const.ROWS_PER_PAGE);
    if (totalPages === 0) totalPages = 1;

    // ページカウンターを更新
    $('#pager-counter').text(`(${L30334Model.Setting.currentPage} / ${totalPages})`);
    // 前・次ボタンの活性／非活性制御を更新
    $('#pager-prev').toggleClass('disabled', L30334Model.Setting.currentPage === 1);
    $('#pager-next').toggleClass('disabled', L30334Model.Setting.currentPage >= totalPages);
}

//------------------------------
//前ページャー　クリック処理
//------------------------------
$(document).on('click', '#pager-prev', function () {
    if (L30334Model.Setting.currentPage > 1) {
        /* 処理中パネル表示 */
        L3Common.Loading();

        L30334Model.Setting.currentPage--;
        $.when(L30334Biz.GetData())
            .always(function () {
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });
    }
});
//------------------------------
//次ページャー　クリック処理
//------------------------------
$(document).on('click', '#pager-next', function () {
    const totalPages = Math.max(1, Math.ceil(L30334Const.TOTAL_COUNT / L30334Const.ROWS_PER_PAGE));
    if (L30334Model.Setting.currentPage < totalPages) {
        /* 処理中パネル表示 */
        L3Common.Loading();

        L30334Model.Setting.currentPage++;

        $.when(L30334Biz.GetData())
            .always(function () {
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });
    }
});