//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 野田
// 作成日：2017/04/17
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/04/17       NTPS 野田        新規作成
//

/**
 *グローバル変数
 */

// 画面処理
var L30341;
// 画面内定数
var L30341Const;
// ビジネスロジック
var L30341Biz;
// 画面データモデル
var L30341Model;

var app = {
};


(function () {

    L30341 = {
        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup(L30341Const.POPUP);
            gPushQueue.StartMonitor();
        },

        // プッシュ通知受信処理
        pushRecv: function (pushData) {

            pushData.forEach(function (elm) {

                log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);

                switch (elm.id) {
                    case 4030:  // 人エリア移動
                        var rtt = elm.para.rttCd;
                        if (L3Common.isNullOrEmpty(elm.para.movePrevTenpoFloor) == true ||
                            L3Common.isNullOrEmpty(elm.para.moveNextTenpoFloor) == true) {
                            return;
                        }

                        var orgTFloor = elm.para.movePrevTenpoFloor;
                        var dstTFloor = elm.para.moveNextTenpoFloor;

                        if (orgTFloor == L30341Model.Setting.CdOutTenpoFloor ||
                            dstTFloor == L30341Model.Setting.CdOutTenpoFloor) {
                            $.when(
                                // リスト再取得
                                L30341Biz.GetData()
                            ).done(function () {
                                //セレクトボックス生成処理
                                L30341Biz.CreateLocationSelect();

                                // 選択済み確認処理
                                if (L30341Biz.isSelectVisitor(rtt)) {
                                    // 選択解除処理
                                    L30341Biz.delSelectVisitor(rtt);
                                }

                                //ボタン活性・非活性切り替え
                                L30341Biz.changeButtons();
                            }).fail(function () {

                            });
                        }

                        L30336.load()
                        break;

                    case 4120:  // 退店通知
                        var rtt = elm.para.rttCd;
                        if (L3Common.isNullOrEmpty(rtt) == true) {
                            return;
                        }

                        if (elm.para.operationKbn == "0") {
                            // 退店登録
                            if (elm.para.chipKb == "1") {
                                $.when(
                                    // リスト再取得
                                    L30341Biz.GetData()
                                ).done(function () {
                                    //セレクトボックス生成処理
                                    L30341Biz.CreateLocationSelect();

                                    // 選択済み確認処理
                                    if (L30341Biz.isSelectVisitor(rtt)) {
                                        // 選択解除処理
                                        L30341Biz.delSelectVisitor(rtt);
                                    }

                                    //ボタン活性・非活性切り替え
                                    L30341Biz.changeButtons();
                                }).fail(function () {

                                });
                            }
                        }

                        L30336.load()
                        break;

                    case 2030:  // 受付完了
                        var rtt = elm.para.rttCd;
                        if (L3Common.isNullOrEmpty(rtt) == true) {
                            return;
                        }
                        var tFloor = elm.para.tFloorCd;
                        if (tFloor == L30341Model.Setting.CdOutTenpoFloor) {
                            $.when(
                                // リスト再取得
                                L30341Biz.GetData()
                            ).done(function () {
                                //セレクトボックス生成処理
                                L30341Biz.CreateLocationSelect();
                            }).fail(function () {

                            });
                        }

                        L30336.load()
                        break;

                    case 2040:  // 目的編集通知
                    case 4040:  // 作業状況通知

                    case 4140:  // 顔/目的紐づけ通知
                    case 4200:  // 来店通知の削除操作
                    case 4220:  // 非通知設定の解除操作
                    case 4240:  // 受付詳細情報変更通知

                    case 4350:  // 外出リスト変更通知
                    case 4360:  // メモ変更通知
                    case 4370:  // 戻時間変更通知

                    case 3350:  // 洗車待ち
                    case 3340:  // 洗車中
                    case 3360:  // 洗車完了

                    case 3450:  // 拭上待ち
                    case 3440:  // 拭上中
                    case 3460:  // 拭上完了
                        $.when(
                            // リスト再取得
                            L30341Biz.GetData()
                        ).done(function () {
                            //セレクトボックス生成処理
                            L30341Biz.CreateLocationSelect();
                        }).fail(function () {

                        });
                        break;
                }
            })
        },
    },

    /////////
    // 定数
    /////////

    L30341Const = {
        /**
         * 機能ID
         */
        FUNC_ID: 'SC9L30341',

        /**
         * 画面名
         */
        POPUP: 'SC9L30341',

        /**
         * 更新対象区分
         */
        UPDATE_KEY:   0,      //鍵区分
        UPDATE_PAERA: 1,      //駐車エリア
        
        ERROR_TYPE: {
            SESSION_TIMEOUT: 'parsererror',                 // ajax通信時のtextStatusの値でエラー判別する際に使用
        },
    },

    /////////
    // 画面データモデル
    /////////
    L30341Model = {

        /**
         * 設定
        */
        Setting: {
            /**
             * Action URL
             */
            Action: {
                NofityNo: "",
                Detail: "",
                GetFreeWash: "",
                CancelWash: "",
                RegistOutSide: "",
                SetMoveVisitor: "",
                GetOutTenpo: "",
                GetPAreaMaster: "",
                UpdateReturnDate: "",
                UpdateVehicleData: "",
            },

            /**
             * 販売店コード
             */
            HanbaitenCd: '',
            /**
             * 会社コード
             */
            CdKaisya: '',
            /**
             * 店舗コード
             */
            CdTenpo: '',
            /**
             * 外出エリアコード
             */
            CdOutTenpoArea: '',
            /**
             * 外出フロアコード
             */
            CdOutTenpoFloor: '',
            /**
             * リフレッシュ間隔(分)
             */
            AutoRefreshInerval: '10',
            /**
             * リフレッシュタイマー(本体)
             */
            _autoRefreshTimer: null,
            /**
             * 洗車管理有無区分: セルフ洗車
             */
            selfWash: ''

        },

        /**
         * エラーメッセージ
         */
        ErrMsg: [],

        /** PUSH通知No情報
         * @type {string, string}
         */
        NofityNo: {},

        /**
         * 外出者情報
         * 
         */
        SelectVisitors: [],

        /** 外出者情報(個人)
        * @classdesc 外出者情報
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
            chipNo: '',
            /**
             * 顧客ID
             * @type {number}
             */
            cstmerCd: ''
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
             * @type {string}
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
            chipNo: ''

        },

        /** ロケマスタ情報
         * 
         */
        Location: {},

        /** 外出戻時間
         * @type {string, string}
         */
        ReturnDate: '',
        ReturnTime: '',

        /** 更新処理中フラグ
         * @type {string, string}
         */
        ProcessingFlg: ''

    },


    /////////
    // ビジネスロジック
    /////////

    L30341Biz = {

        //--------------------------------
        //初期データ取得
        //--------------------------------
        GetData: function () {

            var dfd = $.Deferred();

            //キャッシュ
            var sInfo = L30341Model.SearchInfo; //検索情報

            //検索状態によって引数を変更
            var p = (sInfo.status)
                    ? (sInfo.rttId) 
                    ? L30341Biz.getAssignVisitorData(sInfo)
                    : L30341Biz.getSearchVisitorData(sInfo)
                    : L30341Biz.getVisitorData();

            // 通信時のURL
            var url = (sInfo.status)
                    ? (sInfo.rttId)
                    ? L30341Model.Setting.Action.GetAssignVisitorData
                    : L30341Model.Setting.Action.GetSearchVisitorData
                    : L30341Model.Setting.Action.GetVisitorData;

            //通信完了時
            p.done(function (response) {
                //検索結果表示
                if (response != "" && !L3Common.isNullOrEmpty(response)) {

                    //スクロール量を保存
                    var listScroll = $(".scrollBody").scrollTop();

                    var updateTag = null;
                    updateTag = $("#chip-customer-info-board-listbox");

                    updateTag.html(response);

                    //表示対象0件時、メッセージを表示
                    $(".dispNoBodyRow").removeClass("dispNone");

                    //スクロール量を反映
                    $(".scrollBody").scrollTop(listScroll);

                    //正常終了
                    dfd.resolve(response);
                }
                else {
                    // リスト選択色解除
                    L30341Biz.tr_default("#resultTblDetail");
                    Common.errorLog("GetData 失敗");
                    L3Common.ErrDailog("外出リスト取得に失敗しました。" + response);
                    //初期化
                    L30341Biz.clearSearchInfo();        //検索情報
                    L30341Biz.ClearSelectData();     //選択情報
                    //異常終了
                    dfd.reject(response);
                }

                // 戻時間タップ時
                $('.disptimes .returntime').on("click", function (e) {
                    L30341Biz.OnClickReturn(this);
                    L30341Biz.isVisitorSelected(this);
                    e.stopPropagation();
                });

                //カギタップ時
                $(".keypass input[type='checkBox']").on("click", function (e) {
                    L30341Biz.OnChangeKey(this);
                    L30341Biz.isVisitorSelected(this);
                    e.stopPropagation();
                });

                //備考欄をクリック
                $(".noteText").on("click", function (e) {
                    L30341Biz.isVisitorSelected(this);
                    e.stopPropagation();

                    L30341Biz.ClickNote(this);

                });

                // 履歴ボタン押下時
                $(".tableHitoryLink").on("click", function (e) {
                    e.stopPropagation();

                    L30341Biz.ClickHistory(this);
                });

                //備考を入力後
                $(".noteInput").blur(L30341Biz.InputNote);

                // 外出客リストクリック時
                $('#resultTblDetail tbody tr.customerRow').on("click", L30341Biz.onclickList);

                //検索対象外選択データ除外
                L30341Biz.filterSelectRows();

                //選択データチェック
                L30341Biz.CheckSelectedRows();

                //ボタン活性・非活性切り替え
                L30341Biz.changeButtons();

            });
            //通信失敗時
            p.fail(function (response, textStatus, errorThrown) {
                // リスト選択色解除
                L30341Biz.tr_default("#resultTblDetail");
                // エラー処理
                var detailLog = "";
                detailLog += "外出客リスト取得失敗";
                detailLog += ",XMLHttpRequest.status=" + response.status;
                detailLog += ",XMLHttpRequest.statusText=" + response.statusText;
                detailLog += ",XMLHttpRequest.readyState=" + response.readyState;
                detailLog += ",textStatus=" + textStatus;
                detailLog += ",errorThrown=" + errorThrown;
                detailLog += ",url=" + url;
                detailLog += ",param=[";
                detailLog += "status=" + sInfo.status;
                detailLog += ",target=" + sInfo.target;
                detailLog += ",word=" + sInfo.word;
                detailLog += ",rttId=" + sInfo.rttId;
                detailLog += ",chipNo=" + sInfo.chipNo;
                detailLog += "]";

                Common.errorLog(detailLog);

                L3Common.ErrDailog("外出リスト取得に失敗しました。" + response);
                //初期化
                L30341Biz.clearSearchInfo();        //検索情報
                L30341Biz.ClearSelectData();        //選択情報

                //異常終了
                dfd.reject(response);
            });

            return dfd.promise();

        },

        /**
         * 外出リスト結果取得
         * 
         */
        getVisitorData: function () {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30341Model.Setting.Action.GetVisitorData, {
            });
            return p;
        },

        /**
         * 外出リスト結果取得(検索状態)
         * 
         * @param {object} sInfo   - 検索情報
         */
        getSearchVisitorData: function (sInfo) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30341Model.Setting.Action.GetSearchVisitorData, {
                target: sInfo.target,
                word: sInfo.word
            });
            return p;
        },

        /**
         * 外出リスト結果取得(お客様検索ダイアログからの遷移状態)
         * 
         * @param {object} sInfo   - 検索情報
         */
        getAssignVisitorData: function (sInfo) {
            //非同期通信で対象顧客を検索
            var p = L3Common.getPartialView(L30341Model.Setting.Action.GetAssignVisitorData, {
                target: sInfo.target,
                word: sInfo.word,
                rttId: sInfo.rttId,
                chipNo: sInfo.chipNo

            });
            return p;
        },

        //--------------------------------
        // ロケーション取得
        //--------------------------------
        GetPAreaMaster: function () {

            var dfd = $.Deferred();

            L3Common.post(L30341Model.Setting.Action.GetPAreaMaster,
                {
                },
                function (response) {

                    if (response != "" && !L3Common.isNullOrEmpty(response)) {

                        // フロアを更新
                        L30341Model.Location = response;

                        dfd.resolve(response);

                    }
                    else {
                        Common.infoLog("GetPAreaMaster 取得失敗");
                        dfd.reject();
                    }

                });

            return dfd.promise();
        },

        //--------------------------------
        // 外出の店内エリアコード、フロアコードを取得
        //--------------------------------
        GetOutTenpoCd: function () {

            L3Common.post(L30341Model.Setting.Action.GetOutTenpo,
                {
                },
                function (response) {

                    // 外出エリアの店内エリアコードとフロアコードを取得
                    if (response != "" && !L3Common.isNullOrEmpty(response)) {
                        if (!L3Common.isNullOrEmpty(response.CdTArea)) {
                            L30341Model.Setting.CdOutTenpoArea = response.CdTArea;
                        }
                        if (!L3Common.isNullOrEmpty(response.CdTFloor)) {
                            L30341Model.Setting.CdOutTenpoFloor = response.CdTFloor;
                        }
                    }
                    else {
                        Common.errorLog("GetOutTenpoCd 失敗");
                    }
                })
        },

        //--------------------------------
        // 自動リフレッシュ
        //--------------------------------
        toggleAutoRefresh: function () {
            if (L30341Model._autoRefreshTimer == null) {
                setInterval(function () {
                    $.when(
                        // リスト再取得
                        L30341Biz.GetData()
                    ).done(function () {
                        //セレクトボックス生成処理
                        L30341Biz.CreateLocationSelect();
                    }).fail(function () {

                    });
                    L30336.load();
                }, L30341Model.Setting.AutoRefreshInerval * 60 * 1000);
            }
            else {
                clearInterval(L30341Model._autoRefreshTimer);
                L30341Model._autoRefreshTimer = null;
            }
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
                L30341Biz.setSearchInfo(type, word);

                $.when(
                    //データ検索表示
                    L30341Biz.GetData()
                ).done(function () {
                    //検索状態をタブに保存
                    L30336.setSearch(word);
                }).fail(function () {
                    //検索状態解除をタブに保存
                    L30336.setSearchClear();
                }).always(function () {
                    L30341Biz.CreateLocationSelect();
                    /* 処理中パネル非表示 */
                    L3Common.LoadComplete();
                });

            } else {
                //テキストボックスに記述なし
                $.when(
                    //データ全件表示
                    L30341Biz.GetData()
                ).done(function () {
                }).fail(function () {
                    //検索状態解除をタブに保存
                    L30336.setSearchClear();
                }).always(function () {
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
            L30341Biz.clearSearchInfo();

            //SessionStorage情報をクリア
            L3Common.clearSessionStorage();

            $.when(
                //データ全件表示
                L30341Biz.GetData()
            ).done(function () {
                //検索状態解除をタブに保存
                L30336.setSearchClear()
            }).fail(function () {
                //検索状態解除をタブに保存
                L30336.setSearchClear();
            }).always(function () {
                L30341Biz.CreateLocationSelect();
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });

        },

        //------------------------------
        //外出リスト　クリック処理
        //------------------------------
        onclickList: function (e) {

            L30341Biz.tr_default("#resultTblDetail");
            //L30341Biz.tr_click($(this));

            //クリックされた親要素の来店通知IDをキャッシュ
            var rtt = $(this).closest("tr").attr("rttid");

            // 選択済み確認処理
            if (L30341Biz.isSelectVisitor(rtt)) {
                // 選択解除処理
                L30341Biz.delSelectVisitor(rtt);
            } else {
                // 選択追加処理
                L30341Biz.addSelectVisitor(this);
            }

            //選択色付与
            for (var i = 0; i < L30341Model.SelectVisitors.length; i++) {
                L30341Biz.tr_click($("tr[rttid='" + L30341Model.SelectVisitors[i].cdRtt + "']"));
            }
            
            //ボタン活性・非活性切り替え
            L30341Biz.changeButtons();
        },

        //------------------------------
        // 選択済み確認処理
        //------------------------------
        isSelectVisitor: function (rtt) {
            //戻り値
            var ret = false;

            for (var i = 0; i < L30341Model.SelectVisitors.length; i++) {
                if (L30341Model.SelectVisitors[i].cdRtt == rtt) { ret = true; }
            }

            return ret;
        },

        //------------------------------
        // 選択済みオブジェクトから削除
        //------------------------------
        delSelectVisitor: function (rtt) {
            //選択データをキャッシュ
            var selectVisitors = L30341Model.SelectVisitors;

            for (var i = 0; i < selectVisitors.length; i++) {
                if (selectVisitors[i].cdRtt == rtt) {
                    selectVisitors.splice(i, 1);
                    return;
                }
            }

        },

        //------------------------------
        // 選択済みオブジェクトに加える
        //------------------------------
        addSelectVisitor: function (self) {
            var visitor = {};
            visitor.cdRtt = $(self).attr("rttid");
            visitor.chipNo = $(self).attr("chipNo");
            visitor.cstmerCd = $(self).attr("cstmerCd");

            L30341Model.SelectVisitors.push(visitor);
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
            L30341Biz.detailReStart();
        },

        //------------------------------
        // 詳細画面のキャンセルボタンが押された時の処理
        //------------------------------
        detailCancel: function () {
            L30341Biz.detailReStart();
        },

        //------------------------------
        // 詳細画面の復帰処理
        //------------------------------
        detailReStart: function () {

            $.when(
                // リスト再取得
                L30341Biz.GetData()
            ).done(function () {
                //セレクトボックス生成処理
                L30341Biz.CreateLocationSelect();
            }).fail(function () {

            });

            // ボタン非活性(画像切替)
            L30341Biz.changeButtons();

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
            呈茶実績動作モード（1:参照、2:編集）：modeC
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
                "2", "2", "2", "2", "2", "2",
                L30341Biz.detailLoadComp,
                L30341Biz.detailRegist,
                L30341Biz.detailCancel);
        },


        /**
         * 無料洗車情報取得
         */
        getFreeWash: function (selectData) {
            var p = L3Common.post(L30341Model.Setting.Action.GetFreeWash,
                {
                    tList: selectData
                })
            return p
        },

        /**
         * 洗車キャンセル
         */
        cancelWash: function (washNo) {
            var p = L3Common.post(L30341Model.Setting.Action.CancelWash,
                {
                    washNo: washNo
                })
            return p
        },

        /**
         * 退店登録
         */
        registOutside: function (selectData) {
            return L3Common.post(L30341Model.Setting.Action.RegistOutSide,
                {
                    tList: selectData
                })
        },

        /**
         * 店内エリア移動
         */
        SetMoveVisitor: function (id, no, orgFloor, orgTArea) {

            return L3Common.post(L30341Model.Setting.Action.SetMoveVisitor,
                {
                    rttid: id,
                    chipNo: no,
                    orgTFloor: orgFloor,
                    orgTArea: orgTArea
                })
        },

        /**
         * 外出戻時間更新
         */
        UpdateReturnDate: function (cdRtt, returnDate, returnTime) {
            var p = L3Common.post(L30341Model.Setting.Action.UpdateReturnDate,
                {
                    rttId: cdRtt,
                    returnDate: returnDate,
                    returnTime: returnTime,
                })
            return p
        },

        /**
         * カギ、駐車エリアコード更新
         * @param {string} cdRtt      - 来店通知ID 
         * @param {string} vclCd      - 車両ID
         * @param {number} updateClm  - 更新対象(0: 鍵区分, 1:駐車エリア)
         * @param {string} param      - 更新値
         * 
         */
        UpdateVehicleData: function (cdRtt, vclCd, updateClm, param) {

            var p = L3Common.post(L30341Model.Setting.Action.UpdateVehicleData,
                {
                    rttId: cdRtt,
                    vclCd: vclCd,
                    updateClm: updateClm,
                    param: param
                });

            return p;
        },

        //------------------------------
        //戻時間　クリック処理
        //------------------------------
        OnClickReturn: function (self) {

            // 外出戻時間
            var p = L30341Biz.openReturnTimeInputDlg($(self).attr("data-dd"),
                                                     $(self).attr("data-tm"));

            p.done(function () {
                if (ProcessingFlg == false) {
                    // 更新処理が行われていない時
                    // 戻時間更新処理
                    ProcessingFlg = true;

                    var d = L30341Biz.UpdateReturnDate($(self).closest("tr").attr("rttid"), L30341Model.ReturnDate, L30341Model.ReturnTime);

                    d.done(function (ret) {
                        $.when(
                            // リスト再取得
                            L30341Biz.GetData()
                        ).done(function () {
                            //セレクトボックス生成処理
                            L30341Biz.CreateLocationSelect();
                        }).fail(function () {

                        });
                    });
                    d.fail(function (response) {

                        // エラー処理
                        Common.errorLog('外出戻時間更新処理失敗');
                        L3Common.ErrDailog(Common.getDispErrorMsg(2, "戻時間", "来店通知：" + $(self).closest("tr").attr("rttid") + "\n" +
                                                                       "年月日：" + L30341Model.ReturnDate + "\n" + 
                                                                       "時間：" + L30341Model.ReturnTime + "\n"));
                    });

                    // 成功・失敗時に
                    ProcessingFlg = false;
                }
                else {
                    // 更新処理が行われている時
                    L3Common.ErrDailog("更新処理中です。");

                    // 成功・失敗時に
                    ProcessingFlg = false;
                }
            })
        },

        //------------------------------
        //カギ　変更時
        //------------------------------
        OnChangeKey: function (self) {

            /* 処理中パネル表示 */
            L3Common.Loading();

            if (ProcessingFlg == false) {
                // 更新処理が行われていない時


                // 更新処理フラグ
                ProcessingFlg = true;

                // 鍵区分(00: 無、01: 預かり)
                var kbKey;

                if ($(self).prop("checked")) {
                    // チェックがされた時
                    kbKey = "01";
                }
                else {
                    // チェックが外れた時
                    kbKey = "00";
                }

                // 来店通知ID取得
                var rttId = $(self).closest("tr").attr("rttid");
                // 車両ID取得
                var vclCd = $(self).closest("tr").attr("vclCd");

                var d = L30341Biz.UpdateVehicleData(rttId, vclCd, L30341Const.UPDATE_KEY, kbKey);

                d.done(function (ret) {
                    if (ret != 0) {
                        // エラー処理
                        Common.errorLog('鍵区分変更処理失敗');
                        L3Common.ErrDailog(Common.getDispErrorMsg(2, "鍵区分", "来店通知ID：" + $(self).closest("tr").attr("rttid") + "\n" +
                                                                       "車両ID：" + $(self).closest("tr").attr("vclCd") + "\n" +
                                                                       "処理結果：" + ret));

                        // 成功・失敗時に
                        ProcessingFlg = false;

                    }

                    $.when(
                        // リスト再取得
                        L30341Biz.GetData()
                    ).done(function () {
                        //セレクトボックス生成処理
                        L30341Biz.CreateLocationSelect();
                    }).fail(function () {
                    }).always(function () {
                        // 成功・失敗時に
                        ProcessingFlg = false;
                    });

                    // 処理中パネル非表示 
                    L3Common.LoadComplete();
                });
                d.fail(function (response) {

                    // 成功・失敗時に
                    ProcessingFlg = false;
                
                    // エラー処理
                    Common.errorLog('鍵区分変更処理失敗');
                    L3Common.ErrDailog(Common.getDispErrorMsg(2, "鍵区分", "来店通知ID：" + $(self).closest("tr").attr("rttid") + "\n" +
                                                                   "車両ID：" + $(self).closest("tr").attr("vclCd") + "\n" +
                                                                   "処理結果：" + "カギ区分更新処理失敗"));
                    // 処理中パネル非表示 
                    L3Common.LoadComplete();
                });
            }
            else {
                // 更新処理が行われている時
                L3Common.ErrDailog("更新処理中です。");

                // 処理中パネル非表示 
                L3Common.LoadComplete();
            }
        },

        //------------------------------
        //ロケ 変更時
        //------------------------------
        OnChangeLocation: function (self) {

            /* 処理中パネル表示 */
            L3Common.Loading();

            if (ProcessingFlg == false) {
                // 更新処理が行われていない時

                // 戻時間更新処理
                ProcessingFlg = true;

                //変更後エリアコードを取得
                var pAreaCd = $(self).val();

                // 来店通知ID取得
                var rttId = $(self).closest("tr").attr("rttid");

                // 車両ID取得
                var vclCd = $(self).closest("tr").attr("vclCd");

                var d = L30341Biz.UpdateVehicleData(rttId, vclCd, L30341Const.UPDATE_PAERA, pAreaCd)
                d.done(function (ret) {
                    if (ret != 0) {
                        // エラー処理
                        Common.errorLog('駐車エリア移動処理API失敗');
                        L3Common.ErrDailog(Common.getDispErrorMsg(2, "駐車エリア", "来店通知ID：" + $(self).closest("tr").attr("rttid") + "\n" +
                                                                       "車両ID：" + $(self).closest("tr").attr("vclCd") + "\n" +
                                                                       "処理結果：" + ret));
                        // 成功・失敗時に
                        ProcessingFlg = false;

                    }

                    $.when(
                        // リスト再取得
                        L30341Biz.GetData()
                    ).done(function () {
                        //セレクトボックス生成処理
                        L30341Biz.CreateLocationSelect();

                        // 成功・失敗時に
                        ProcessingFlg = false;

                    }).fail(function () {
                        // 成功・失敗時に
                        ProcessingFlg = false;

                    });

                    // 処理中パネル非表示 
                    L3Common.LoadComplete();

                });
                d.fail(function (response) {

                    // エラー処理
                    Common.errorLog('駐車エリア移動処理API失敗');
                    L3Common.ErrDailog(Common.getDispErrorMsg(2, "駐車エリア", "来店通知ID：" + $(self).closest("tr").attr("rttid") + "\n" +
                                                                      "車両ID：" + $(self).closest("tr").attr("vclCd") + "\n" +
                                                                      "処理結果：" + "駐車エリア更新処理失敗"));

                    // 成功・失敗時に
                    ProcessingFlg = false;

                    // 処理中パネル非表示 
                    L3Common.LoadComplete();
                });
            }
            else {
                // 更新処理が行われている時
                L3Common.ErrDailog("更新処理中です。");

                // 処理中パネル非表示 
                L3Common.LoadComplete();
            }
        },

        //------------------------------
        //備考 変更時
        //------------------------------
        OnChangeBiko: function (e) {

            if (ProcessingFlg == false) {
                // 更新処理が行われていない時

                // 戻時間更新処理
                ProcessingFlg = true;

                // 成功・失敗時に
                ProcessingFlg = false;
            }
            else {
                // 更新処理が行われている時
                L3Common.ErrDailog("更新処理中です。");
            }
        },

        //------------------------------
        // 操作行未選択時選択処理
        //------------------------------
        isVisitorSelected: function (self) {
            var $parentRow = $(self).closest("tr");
            var rttid = $(self).closest("tr").attr("rttid");
            if (!L30341Biz.isSelectVisitor(rttid)) {
                L30341Biz.addSelectVisitor($parentRow);
                for (var i = 0; i < L30341Model.SelectVisitors.length; i++) {
                    L30341Biz.tr_click($("tr[rttid='" + L30341Model.SelectVisitors[i].cdRtt + "']"));
                }
                L30341Biz.changeButtons();
            }
        },

        /**
         * 外出戻り顧客 店内移動処理
         */
        SetReturnVisitor: function () {

            // ボタン非活性(画像切替)
            $("#kyuukei").addClass('btn-box-disable').removeClass('btn-box-left_active').addClass('btn-box-left');
            $("#taiten").addClass('btn-box-disable').removeClass('btn-box-center_active').addClass('btn-box-center');
            $("#shosai").addClass('btn-box-disable').removeClass('btn-box-right_active').addClass('btn-box-right');


            /* 処理中パネル表示 */
            L3Common.Loading();

            //選択客のデータをキャッシュ
            var selectVisitor = L30341Model.SelectVisitors[0];

            // おもてなし-1127 対応
            var paramObj = {
                rttid: selectVisitor.cdRtt,
                chipNo: selectVisitor.chipNo,
                orgTFloor: L30341Model.Setting.CdOutTenpoFloor,
                orgTArea: L30341Model.Setting.CdOutTenpoArea
            };

            var d = L30341Biz.SetMoveVisitor(selectVisitor.cdRtt,
                                             selectVisitor.chipNo,
                                             L30341Model.Setting.CdOutTenpoFloor,
                                             L30341Model.Setting.CdOutTenpoArea)
            d.done(function (ret) {
                if (ret != "0") {
                    // エラー処理
                    Common.errorLog('外出戻処理API失敗');

                    // おもてなし-1127 対応
                    var errorObj = L3Common.createResponseLogObject("1127", paramObj, ret);
                    Common.errorLog(JSON.stringify(errorObj));

                    L3Common.ErrDailog(Common.getDispErrorMsg(2, "店内エリア", "来店通知ID：" + selectVisitor.cdRtt + "\n" +
                                                                      "フロアコード：" + L30341Model.Setting.CdOutTenpoFloor + "\n" +
                                                                      "エリアコード：" + L30341Model.Setting.CdOutTenpoArea + "\n" +
                                                                      "処理結果：" + ret));

                }

                // 処理中パネル非表示 
                L3Common.LoadComplete();

                // リスト選択色解除
                L30341Biz.tr_default("#resultTblDetail");
            });
            d.fail(function (response) {

                // エラー処理
                Common.errorLog('外出戻処理API失敗');
                L3Common.ErrDailog(Common.getDispErrorMsg(2, "店内エリア", "来店通知ID：" + selectVisitor.cdRtt + "\n" +
                                                                  "フロアコード：" + L30341Model.Setting.CdOutTenpoFloor + "\n" +
                                                                  "エリアコード：" + L30341Model.Setting.CdOutTenpoArea + "\n" +
                                                                  "処理結果：" + "店内移動処理の呼出失敗"));
 
                // おもてなし-1127 対応
                var errorObj = L3Common.createResponseLogObject("1127", paramObj, response);
                Common.errorLog(JSON.stringify(errorObj));

                // 処理中パネル非表示 
                L3Common.LoadComplete();

                // リスト選択色解除
                L30341Biz.tr_default("#resultTblDetail");
            });

            //選択顧客データクリア
            L30341Biz.ClearSelectData();
        },

        /**
         * 外出戻り時間入力
         */
        openReturnTimeInputDlg: function (defaltDispDate, defaltDispTime) {
            var p = new $.Deferred()
            var dlg = SC9L30339.openUnSelectTimeDialog(
                '戻り時間入力',
                defaltDispDate,
                defaltDispTime,
                'キャンセル',
                '決定',
                function () {
                    p.reject()
                },
                function () {
                    // 設定結果を取得する
                    var ret = SC9L30339.getUnSelectDateTimeValue();

                    // yyyy/MM/dd⇒yyyyMMdd HH:mm⇒HHmm　変換
                    L30341Model.ReturnDate = ret.dt.replace(/\u002f/g, "");
                    L30341Model.ReturnTime = ret.tm == "--:--" ? null : ret.tm.replace(/:/g, "");
                    p.resolve()
                },
                'drumroll',
                15,
                0,
                0)
            return p
        },

        /**
         * 選択データをサーバ通信用に変換
         * 
         */
        SetData: function (setData, mstData){
        
            for (var i = 0; i < mstData.length; i++) {

                var currentData = mstData[i];

                var dt = {
                    /**
                     * 来店通知ID
                     */
                    CdRtt: currentData.cdRtt,
                    /**
                     * チップNO
                     */
                    NoRchip: currentData.chipNo,
                    /**
                     * 顧客ID
                     */
                    CdCstmr: currentData.cstmerCd
                }

                setData.push(dt);
            }
        },

        /**
         * 来店通知IDの配列をサーバ通信用配列に変換
         *
         */
        Convert: function (setData, mstData) {

            for (var i = 0; i < mstData.length; i++) {

                var dt = {
                    /**
                     * 来店通知ID
                     */
                    CdRtt: mstData[i],
                }

                setData.push(dt);
            }
        },

        //------------------------------
        //退店処理
        //------------------------------
        CustomerCancel: function () {

            /* 処理中パネル表示 */
            L3Common.Loading();

            //
            var selectVisitors = L30341Model.SelectVisitors;
            var selectData = [];

            // 画面用データからサーバー用データへ変換
            L30341Biz.SetData(selectData, selectVisitors);

            //洗車枠確認処理
            L30341Biz.CheckFreeWash(selectData);

        },

        /**
         * 洗車枠確認処理
         * @param {array} selectData - 選択顧客情報配列
         */
        CheckFreeWash: function (selectData) {

            var d = L30341Biz.getFreeWash(selectData);

            d.done(function (ret) {
                if (ret == -2)
                {
                    /* 異常終了 */
                    // エラー処理
                    Common.errorLog('洗車枠取得API失敗');
                    L3Common.ErrDailog(L30341Model.ErrMsg[5]);

                    // 処理中パネル非表示
                    L3Common.LoadComplete();

                } else if (ret.length == 0 || L30341Model.WashManage == '0') {
                    /* 退店登録処理 */
                    L30341Biz.RegistCustomerOutside(selectData);

                } else { /* 退店登録処理 */

                    // 処理中パネル非表示 
                    L3Common.LoadComplete();
                    //確認ダイアログ表示
                    L3Common.openDialog('洗車キャンセル確認', '未完了の洗車予約が存在します。<br>予約をキャンセルしますか？',
                        function () {
                            //はい押下時
                            //退店登録処理
                            L30341Biz.RegistCancelWash(ret, selectData);
                        },
                        function () {
                            //キャンセル押下時
                            return;
                        },
                        true
                    );
                }
            }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 退店登録エラー処理の呼び出し
                L30341Biz.registOutsideAJaxErr(XMLHttpRequest, textStatus, errorThrown, L30341Model.Setting.Action.GetFreeWash, selectData);
            });
        },

        /**
         * 洗車枠キャンセル処理
         */
        RegistCancelWash: function (ret, selectData) {

            /* 処理中パネル表示 */
            L3Common.Loading();

            var cancelData = [];

            // 画面用データからサーバー用データへ変換
            L30341Biz.Convert(cancelData, ret);

            var param = {tList: cancelData};
            var cancel = L3Common.post(L30341Model.Setting.Action.CancelWash, param);
            cancel.done(function (ret) {
                if (ret != "0") {
                    // エラー処理
                    Common.errorLog('退店処理API失敗');

                    // おもてなし-1116 対応
                    var errorObj = L3Common.createResponseLogObject("1116(1)", param, ret);
                    Common.errorLog(JSON.stringify(errorObj));

                    L3Common.ErrDailog(Common.getDispErrorMsg(3, "洗車枠", "処理結果：" + ret));

                    // 処理中パネル非表示 
                    L3Common.LoadComplete();
                } else {
                    //退店処理
                    L30341Biz.RegistCustomerOutside(selectData);
                }
            }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 退店登録エラー処理の呼び出し
                L30341Biz.registOutsideAJaxErr(XMLHttpRequest, textStatus, errorThrown, L30341Model.Setting.Action.CancelWash, param);
            });
        },

        /**
         * 退店登録処理
         */
        RegistCustomerOutside: function (selectData) {
            var q = L30341Biz.registOutside(selectData);

            q.done(function (ret) {
                if (ret == "-1") {
                    // エラー処理
                    Common.errorLog('退店処理API失敗');

                    // おもてなし-1116 対応
                    var errorObj = L3Common.createResponseLogObject("1116(3)", {tList: selectData}, ret);
                    Common.errorLog(JSON.stringify(errorObj));

                    L3Common.ErrDailog(Common.getDispErrorMsg(2, "退店登録", "処理結果：" + ret));

                } else if (ret == "-2") {

                    // エラー処理
                    Common.infoLog('受付未完了');
                    L3Common.ErrDailog(L30341Model.ErrMsg[6]);

                } else {

                    //選択顧客データクリア
                    L30341Biz.ClearSelectData();
                    L30341Biz.CheckSelectedRows();
                    L30341Biz.changeButtons();
                }

                // 処理中パネル非表示 
                L3Common.LoadComplete();
            });

            q.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 退店登録エラー処理の呼び出し
                L30341Biz.registOutsideAJaxErr(XMLHttpRequest, textStatus, errorThrown, L30341Model.Setting.Action.RegistOutSide, selectData);
            });
        },

        //------------------------------
        //備考欄クリック時処理
        //------------------------------
        ClickNote: function (self) {

            /* 処理中パネル表示 */
            L3Common.Loading();

            // ロードパネルを出す
            L3Common.Loading();

            // 詳細画面を表示する
            SC9L00248.Show($(self).closest("tr").attr("rttid"),
                           $(self).closest("tr").attr("cstmerCd"),
                           $(self).closest("tr").attr("vclCd"),
                           L30341Biz.detailLoadComp,
                           L30341Biz.detailRegist,
                           L30341Biz.detailCancel);
        },

        //------------------------------
        //備考入力後処理
        //------------------------------
        InputNote: function () {
            $(this).addClass("dispNone");
            var $dispArea = $(this).prev(".noteText");
            $dispArea.removeClass("dispNone").html($(this).html().replace(/\r?\n/g, '<br>'));


            //ajax書き込み
            L30341Biz.OnChangeBiko(this);

        },

        /**
         * ロケセレクトボックス生成
         * 
         */
        CreateLocationSelect: function () {
            //オブジェクトをキャッシュ
            var masterLoc = L30341Model.Location;          //ロケーションマスタ
            var $selectLoc = $("tr td.locationinfo select#location");      　//ロケセレクトボックス

            $selectLoc.empty();

            //セレクトボックス要素の作成
            var selectBoxStr = [];
            selectBoxStr.push("<option value=''></option>");
            for (var i = 0; i < masterLoc.length; i++) {
                selectBoxStr.push("<option value='" + masterLoc[i].CdPArea + "'>");
                selectBoxStr.push(masterLoc[i].MjPArea);
                selectBoxStr.push("</option>");
            }
            $selectLoc.append(selectBoxStr.join(" "));

            $.each($selectLoc, function (i, val) {
                var $parent = $(val).parent();
                $(val).children("option[value='" + $parent.attr("data-area") + "']").attr("selected", "selected");
            });

            //ロケタップ時処理
            $('.locationinfo select').on("click", function (e) {
                L30341Biz.isVisitorSelected(this);
                e.stopPropagation();
            });

            // ロケ変更時処理
            $(".locationinfo select").change(function () { L30341Biz.OnChangeLocation(this); });
        },

        //------------------------------
        // ボタン活性・非活性切り替え処理
        //------------------------------
        changeButtons: function () {

            //選択数によってボタンの活性・非活性を切り替え
            switch (L30341Model.SelectVisitors.length) {
                case 0:
                    $("#kyuukei").addClass('btn-box-disable').removeClass('btn-box-left_active').addClass('btn-box-left');
                    $("#taiten").addClass('btn-box-disable').removeClass('btn-box-center_active').addClass('btn-box-center');
                    $("#shosai").addClass('btn-box-disable').removeClass('btn-box-right_active').addClass('btn-box-right');
                    break;

                case 1:
                    if (L30341Biz.isPastData(L30341Model.SelectVisitors[0].cdRtt)) {
                        //選択データが過去日のものだった場合
                        $("#kyuukei").addClass('btn-box-disable').removeClass('btn-box-left_active').addClass('btn-box-left');
                        $("#taiten").removeClass('btn-box-disable').removeClass('btn-box-center').addClass('btn-box-center_active');
                        $("#shosai").addClass('btn-box-disable').removeClass('btn-box-right_active').addClass('btn-box-right');
                    } else {
                        //選択データが当日ののものだった場合
                        $("#kyuukei").removeClass('btn-box-disable').removeClass('btn-box-left').addClass('btn-box-left_active');
                        $("#taiten").removeClass('btn-box-disable').removeClass('btn-box-center').addClass('btn-box-center_active');
                        $("#shosai").removeClass('btn-box-disable').removeClass('btn-box-right').addClass('btn-box-right_active');
                    }
                    break;

                default:
                    $("#kyuukei").addClass('btn-box-disable').removeClass('btn-box-left_active').addClass('btn-box-left');
                    $("#taiten").removeClass('btn-box-disable').removeClass('btn-box-center').addClass('btn-box-center_active');
                    $("#shosai").addClass('btn-box-disable').removeClass('btn-box-right_active').addClass('btn-box-right');
                    break;

            }
        },

        /**
         * 過去日データ確認
         * @param {number}   rttId - 来店通知ID
         * @return {boolean} 過去日: true , 本日: false
         */
        isPastData: function (rttId) {
            //検知日時取得
            var tDateStr = $("[rttid='" + rttId + "']").find(".kentitime").data("dt");
            //現在日付取得
            var nDate    = new Date();
            var year     = nDate.getFullYear();
            var month    = nDate.getMonth();
            var day      = nDate.getDate();
            return (new Date(Date.parse(tDateStr)) < new Date(year, month, day)) ? true : false;
        },

        /**
         * 選択済み項目確認処理
         * 
         */
        CheckSelectedRows: function () {
            //選択済み客のリストをキャッシュ
            var selectVisitors = L30341Model.SelectVisitors;
            // リスト選択色解除
            L30341Biz.tr_default("#resultTblDetail");
            for (var i = 0; i < selectVisitors.length; i++) {
                var currentData = selectVisitors[i];
                if (currentData.cdRtt) {
                    L30341Biz.tr_click($("tr[rttid='" + currentData.cdRtt + "']"));
                }
            }
        },

        /**
         * 検索時　リスト内に存在しない選択データ除外処理
         */
        filterSelectRows: function () {
            //選択データをキャッシュ
            var selectVisitors = L30341Model.SelectVisitors;
            
            var updateVisitors = [];

            for (var i = 0; i < selectVisitors.length; i++) {
                var rtt = selectVisitors[i].cdRtt;
                if ($("[rttid='" + rtt + "']").length) updateVisitors.push(selectVisitors[i]);
            }

            L30341Model.SelectVisitors = updateVisitors;

        },

        /**
         * 選択顧客データ初期化
         */
        ClearSelectData: function () {
            L30341Model.SelectVisitors = [];
        },

        /**
         * 検索情報保持
         * @param {number} type - 検索対象(1: 名前,2: 車番)
         * @param {string} word - 検索文字列
         */
        setSearchInfo: function (type, word) {

            //検索情報
            L30341Model.SearchInfo = {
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
            L30341Model.SearchInfo = {
                //検索状況
                status: false,
                //検索対象
                target: '',
                //検索文字列
                word: '',
                //来店通知ID
                rttId: '',
                //チップ番号
                chipNo: ''
            }
        },

        /**
         * SessionStorage情報を確認
         */
        checkSessionCoidition: function () {
            //SessionStorage情報をキャッシュ
            var sessionObj = L30341Biz.getSessionObject();

            Object.keys(sessionObj).forEach(function (key, index) {
                L30341Biz.setSessionToObject(key, sessionObj[key]);
            }, sessionObj);

            //検索できる状態か確認
            L30341Biz.isSearchStatus();
        },
        
        /**
         * SessionStorage情報取得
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
         * Session情報の値を設定情報へ格納
         * 
         * @param {string} key   - 変数名
         * @param {string} value - 値
         */
        setSessionToObject: function (key, value) {
            switch (key) {
                case "searchType":
                    //検索対象
                    L30341Model.SearchInfo.target = value;
                    break;
                case "searchValue":
                    //検索条件
                    //TODO: 必要であればデコード処理を追加
                    L30341Model.SearchInfo.word = value;
                    break;
                case "rttId":
                    //来店通知ID
                    L30341Model.SearchInfo.rttId = value;
                    break;
                case "chipNo":
                    //チップNo
                    L30341Model.SearchInfo.chipNo = value;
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
            var sInfo = L30341Model.SearchInfo;
            sInfo.status = (sInfo.rttId) ? true : false;
        },

        /**
         * SessionStorage検索実行時
         */
        isSessionSearch: function () {
            var sInfo = L30341Model.SearchInfo;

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
         * 退店処理中のaJaxエラー時の処理
         */
        registOutsideAJaxErr: function (XMLHttpRequest, textStatus, errorThrown, url, param) {
            // エラー処理
            var dialogMsg = "";
            var logLevel = 0;

            if (textStatus == L30341Const.ERROR_TYPE.SESSION_TIMEOUT) {
                // セッションタイムアウト
                dialogMsg = L30341Model.ErrMsg[7];
                logLevel = L3Const2.MESSAGE.INFO;
            } else {
                dialogMsg = L30341Model.ErrMsg[1];
                logLevel = L3Const2.MESSAGE.ERR;
            }

            L30341Biz.aJaxErr(dialogMsg, "退店処理API失敗", XMLHttpRequest, textStatus, errorThrown, url, param, logLevel);
        },

        /**
         * aJaxエラー時の処理
         */
        aJaxErr: function (dialogMsg, logMsg, XMLHttpRequest, textStatus, errorThrown, url, param, logLevel) {
            L3Common.ErrDailog(dialogMsg);
            L3Common.LoadComplete();

            // ログ出力する文字列を生成
            var detailLog = logMsg;
            detailLog += "," + L3Common.getAjaxErrorMessageDetail(XMLHttpRequest, textStatus, errorThrown, url, JSON.stringify(param));

            // 調査用にコンソール出力
            console.error(detailLog);

            // サーバーにlog送信
            switch (logLevel) {
                case L3Const2.MESSAGE.INFO:
                    Common.infoLog(detailLog);
                    break;
                default:
                    Common.errorLog(detailLog);
                    break;
            }
        },

        /**
         * 履歴リンク 押下時処理
         */
        ClickHistory: function (self) {

            /* 処理中パネル表示 */
            L3Common.Loading();

            // 来店通知IDを取得
            var rttId = $(self).parents().eq(2).attr("rttid");

            // 来店日を取得
            var dtMove = $(self).parents().eq(2).find("span.kentitime").attr("data-dt");
            // yyyyMMdd形式に変換
            var formatDate = dtMove.split(' ')[0].replace(/\//g, '');

            // 座席使用リストを表示する
            SC9L00254PopUp.Show(rttId, formatDate, L30341Biz.detailLoadComp);
        },
    }
})();


// ログ出力初期化
var log = new L3Log(L30341Const.FUNC_ID, L30341Model.Setting.PushUser);


$(function () {

    /* 処理中パネル表示 */
    L3Common.Loading();

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30341Const.FUNC_ID + '@' + L30341Model.Setting.HanbaitenCd + L30341Model.Setting.CdKaisya + L30341Model.Setting.CdTenpo;
        };
    }
    gPushQueue.pushIntervalTimer = 10;

    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        L30341.pushRecv(pushData);
    });

    // PUSH通知番号の取得
    L3Common.get(L30341Model.Setting.Action.NofityNo + '?' + (new Date().getTime()),
        function (data) {
            L30341Model.NofityNo = data;

            // 監視対象IDを設定
            var pushIds = [];   // IDリスト
            for (var id in L30341Model.NofityNo) {
                pushIds.push(Number(id));
            }
            // PUSH通知キュー監視へターゲットとなる通知IDをセット
            gPushQueue.SetPushAbleId(pushIds);
            // PUSH通知キュー監視開始
            gPushQueue.StartMonitor();

        });

    // 検索コールバック関数登録
    L30336.setSearchCallBack(L30341Biz.onclickSearch);
    L30336.setSearchClearCallBack(L30341Biz.onclickSearchClear);

    //SessionStorage用定数をCommonConstに取得
    L3Common.getSessionConst();

    //SessionStorage確認
    L30341Biz.checkSessionCoidition();

    /*画像なしの場合*/
    $('.customerPictureDetail').error(function () {
        $(this).attr({
            src: 'Image/Common/FaceNoImage.jpg',
            alt: 'no image'
        });
    });

    $.when(
        //---------------------
        //ロケーション取得
        //---------------------
        L30341Biz.GetPAreaMaster(),
        //---------------------
        //初期データ取得
        //---------------------
        L30341Biz.GetData()
    ).done(function (data1, data2) {
        //---------------------------------
        //セレクトボックスオブジェクト生成
        //---------------------------------
        L30341Biz.CreateLocationSelect();
        //画面状態を変更
        L30341Biz.isSessionSearch();
    }).fail(function () {
    }).always(function () {
        /* 処理中パネル非表示 */
        L3Common.LoadComplete();
        /*画像なしの場合*/
        $('.customerPictureDetail').error(function () {
            $(this).attr({
                src: 'Image/Common/FaceNoImage.jpg',
                alt: 'no image'
            });
        });
    });

    //---------------------
    //店内エリアコード、フロアコード取得
    //---------------------
    L30341Biz.GetOutTenpoCd();

    ///////////////////
    /// 初期化
    ///////////////////
    $(document).ready(function (e) {

        // 処理中フラグ初期化
        ProcessingFlg = false;

        //------------------------------
        //休憩ボタン
        //------------------------------
        $('#kyuukei').on("click", function () {
            if ($(this).hasClass('btn-box-disable')) {
                return;
            }
            L30341Biz.SetReturnVisitor();
        });

        //------------------------------
        //退店ボタン
        //------------------------------
        $('#taiten').on("click", function () {
            if ($(this).hasClass('btn-box-disable')) {
                return;
            }
            L30341Biz.CustomerCancel();
        });

        //------------------------------
        //詳細ボタン
        //------------------------------
        $('#shosai').on("click", function () {
            if ($(this).hasClass('btn-box-disable')) {
                return;
            }
            L30341Biz.dispVisitorDetail(L30341Model.Setting.CdKaisya,
                                            L30341Model.Setting.CdTenpo,
                                            L30341Model.SelectVisitors[0].cdRtt,
                L30341Model.SelectVisitors[0].chipNo, L30341Model.SelectVisitors[0].cstmerCd);
        });

        // ボタン非活性
        $("#kyuukei").addClass('btn-box-disable').removeClass('btn-box-left_active').addClass('btn-box-left');
        $("#taiten").addClass('btn-box-disable').removeClass('btn-box-center_active').addClass('btn-box-center');
        $("#shosai").addClass('btn-box-disable').removeClass('btn-box-right_active').addClass('btn-box-right');
    });

    //自動リフレッシュ処理
    L30341Biz.toggleAutoRefresh();
});
