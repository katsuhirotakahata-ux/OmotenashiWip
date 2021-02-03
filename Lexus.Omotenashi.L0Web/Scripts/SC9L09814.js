'use strict';

if (!Array.prototype.findIndex) {
    Array.prototype.findIndex = function (predicate) {
        if (this === null) {
            throw new TypeError('Array.prototype.findIndex called on null or undefined');
        }
        if (typeof predicate !== 'function') {
            throw new TypeError('predicate must be a function');
        }
        var list = Object(this);
        var length = list.length >>> 0;
        var thisArg = arguments[1];
        var value;

        for (var i = 0; i < length; i++) {
            value = list[i];
            if (predicate.call(thisArg, value, i, list)) {
                return i;
            }
        }
        return -1;
    };
}

var L09814;

L09814 = {
    Action: {
        GetLayout: '',
        Commit: ''
    },
    Image: {
        Tabheader: '',
    },
    cdKaisya: '',
    cdTenpo: '',
    cdFloor: '',
    cdLayout: '',
    L302M_kosin: '',
    L312M_kosin: '',
    FlgTaiten: false,
    backUrl: '',
    isFirst: true,
    MAX_LAYOUT_NUM: 30,
    MAX_TABLENAME_BYTES: 20,
    KB_DISP_CAPA_MERGE: "0",
    KB_DISP_CAPA_TABLE: "1",
    KB_DISP_CAPA_PEOPLE: "2",
    KB_DISP_CAPA_TABLE_LABEL: "分割あり",
    KB_DISP_CAPA_PEOPLE_LABEL: "分割(+席数)あり",
    TABLE_MODE_NONE: "0",
    TABLE_MODE_INDIVIDUAL: "1",
    TABLE_MODE_MERGE: "2",
    TABLENUMBER_MODE_1: "1",
    ERRMSG_GETDATA_FAILED: "マスタデータ取得に失敗しました。システム管理会社にお問い合せ下さい。",
    ERRMSG_REGISTDATA_SUCCESS: "マスタデータ登録に成功しました。",
    ERRMSG_REGISTDATA_FAILED: "マスタデータ登録に失敗しました。システム管理会社にお問い合せ下さい。",
    ERRMSG_REGISTDATA_EXCLUSIVE: "他の画面にてマスタデータが更新されました。再度やり直してください。",
    ERRMSG_CHECKDATA_RECT_FAILED: "同一エリアの選択が矩形になっていません。　エリア：",
    ERRMSG_CHECKDATA_CONTAINS: "同一エリアの選択内に他のエリアが混ざっています。　エリア：",
    ERRMSG_CHECKDATA_TABLE_NONE: "同一エリア内にテーブルが1つも置かれていません。　エリア：",
    WARNMSG_TAB_CHANGE: "データ変更がされていますが、保存せずタブ移動しても宜しいですか？",
    WARNMSG_AREA_NONE: "エリア選択が一つもされていませんが登録して宜しいですか？",
    RESULT_SUCCESS: "0",
    RESULT_EXCLUSIVE: "1",
    RESULT_FAILED: "2",

    /* 処理中onパネル */
    onLoadingPanel: function () {
        $('#divLoadingIcon').show();
    },

    /* 処理中offパネル */
    offLoadingPanel: function () {
        $('#divLoadingIcon').hide();
    },

    /**
     * タブクリックイベントハンドラ
     * @param {EventHandler} e
     * @param {Object} obj  - タブオブジェクト
     */
    onTabClick: function (selectedTab) {

        // 現在選択中のタブを選ばれた場合は無視
        if ($(selectedTab).hasClass("L09814-tab-item-active")) {
            return;
        }

        // 何かしら編集中の場合に、移動してもいいのか確認
        if (L09814.checkDataChanged(L09814.getInputData())) {
            if (!confirm(L09814.WARNMSG_TAB_CHANGE)) {
                return;
            }
        }
        
        // 選択タブの切替(選択されていたタブを非選択デザインに、今回選択されたものを選択デザインに変更)
        var oldActiveTab = $(".L09814-tab-item.L09814-tab-item-active");
        $(oldActiveTab).addClass("L09814-tab-item-normal").removeClass("L09814-tab-item-active");
        $(oldActiveTab).css("background-image", "none");
        $(selectedTab).addClass("L09814-tab-item-active").removeClass("L09814-tab-item-normal");
        $(selectedTab).css("background-image", "url(" + decodeURIComponent(L09814.Image.Tabheader) + ")");

        // ローディング表示
        L09814.onLoadingPanel();

        // 初期表示扱いに変更
        L09814.isFirst = true;
        L09814.MAX_LAYOUT_NUM = 30;

        // エリア部分の取得
        L09814.getLayoutData();

    },

    /**
     * 選択したタブのレイアウトデータ取得
     */
    getLayoutData: function () {
        // 選択中のタブからフロアコード・レイアウトコードを取得
        var nowActiveTab = $(".L09814-tab-item.L09814-tab-item-active");
        var floorCd = $(nowActiveTab).attr("data-floorCd");
        var layoutCd = $(nowActiveTab).attr("data-layoutCd");

        L09814.cdFloor = floorCd;
        L09814.cdLayout = layoutCd;

        // データ取得
        $.ajax({
            type: "POST",
            cache: false,
            url: L09814.Action.GetLayout,
            data: {
                floorCd: floorCd,
                layoutCd: layoutCd
            },
            success: function (data) {
                // レイアウト表示
                $('#L09814-layout').html(data);

                // レイアウトの全チェック
                L09814.allCheckInputAvailable();

                // 初期表示時で退店ボタン表示ありの場合はループカウントを１つ減らす
                if (L09814.FlgTaiten && L09814.isFirst) {
                    L09814.MAX_LAYOUT_NUM--;
                }

                // 初期設定変更
                L09814.isFirst = false;

                // 処理中パネルの非表示
                L09814.offLoadingPanel();
            },
            error: function (data) {
                // 何らかデータ取得に失敗した場合はエラー表示
                alert(L09814.ERRMSG_GETDATA_FAILED);
                L09814.offLoadingPanel();
            }
        });
    },

    /**
     * 全てのセルの状態チェック
     */
    allCheckInputAvailable: function () {
        $(".L09814-layout-cell").each(function (index, cellObj) {
            var areaObj = $(cellObj).find(".L09814-area");

            L09814.checkInputAvailable(areaObj);
        });
    },

    /**
     * 指定したエリアオブジェクトの選択状態によってそのセル内の入力可否の判定と変更
     * @param {Object} areaObj - エリア選択のオブジェクト
     */
    checkInputAvailable: function (areaObj){
        var dispCapa = $(areaObj).find("option:selected").attr("data-kbDispCapa");
        var cellObj = $(areaObj).parent();

        // テーブル状態とテーブル席数のプルダウンを全て非表示・活性に
        $(cellObj).find(".L09814-table-mode").css("display", "none");
        $(cellObj).find(".L09814-people").css("display", "none");
        $(cellObj).find(".L09814-table-mode").attr("disabled", false);
        $(cellObj).find(".L09814-people").attr("disabled", false);
        $(cellObj).find(".L09814-tableName").attr("disabled", false);

        // 選択したエリアのKbDispCapaによってテーブル状態とテーブル席数のプルダウンを変更
        var dispTableModeObj = null;
        var dispPeopleObj = null;

        switch (dispCapa) {
            case L09814.KB_DISP_CAPA_MERGE:   // 結合エリア選択時
                dispTableModeObj = $(cellObj).find(".L09814-table-mode-merge");
                dispPeopleObj = $(cellObj).find(".L09814-people-none");
                $(cellObj).find(".L09814-tableName").attr("disabled", true);
                $(cellObj).find(".L09814-tableName").val("");
                break;
            case L09814.KB_DISP_CAPA_TABLE:   // テーブル数エリア選択時
                // テーブル状態の選択によってテーブル席数とテーブル名の入力可否を変更
                dispTableModeObj = $(cellObj).find(".L09814-table-mode-table");
                L09814.checkTableMode(dispTableModeObj);
                // セレクトボックスのキャプションを変更
                if ($(cellObj).find(".L09814-table-mode-table option").length == 2) {
                    $(cellObj).find(".L09814-table-mode-table option[value='1']").text(L09814.KB_DISP_CAPA_TABLE_LABEL);
                }

                // テーブル席数選択を"1"固定で変更不可に
                $(cellObj).find(".L09814-people-input").val(L09814.TABLENUMBER_MODE_1);
                $(cellObj).find(".L09814-people-input").attr("disabled", true);

                break;
            case L09814.KB_DISP_CAPA_PEOPLE:   // テーブル人数エリア選択時
                // テーブル状態の選択によってテーブル席数とテーブル名の入力可否を変更
                dispTableModeObj = $(cellObj).find(".L09814-table-mode-table");
                L09814.checkTableMode(dispTableModeObj);
                // セレクトボックスのキャプションを変更
                if ($(cellObj).find(".L09814-table-mode-table option").length == 2) {
                    $(cellObj).find(".L09814-table-mode-table option[value='1']").text(L09814.KB_DISP_CAPA_PEOPLE_LABEL);
                }

                break;
            default:    // なし選択時
                dispTableModeObj = $(cellObj).find(".L09814-table-mode-none");
                dispPeopleObj = $(cellObj).find(".L09814-people-none");
                $(cellObj).find(".L09814-tableName").attr("disabled", true);
                $(cellObj).find(".L09814-tableName").val("");
                break;
        }

        if (dispTableModeObj != null) {
            $(dispTableModeObj).css("display", "block");
        }

        if (dispPeopleObj != null) {
            $(dispPeopleObj).css("display", "block");
        }

    },

    /**
     * 指定したエリアオブジェクトの選択状態によってそのセル内の入力可否の判定と変更
     * @param {Object} areaObj - エリア選択のオブジェクト
     */
    checkTableMode: function (tableModeObj) {
        var cellObj = $(tableModeObj).parent();

        // テーブル状態の選択によってテーブル席数とテーブル名の入力可否を変更
        if ($(tableModeObj).val() == L09814.TABLE_MODE_INDIVIDUAL) {
            // 個別選択時
            $(cellObj).find(".L09814-tableName").attr("disabled", false);
            $(cellObj).find(".L09814-people-input").attr("disabled", false);
            $(cellObj).find(".L09814-people-input").css("display", "block");
            $(cellObj).find(".L09814-people-none").css("display", "none");

        } else {
            // なし選択時
            $(cellObj).find(".L09814-tableName").val("");
            $(cellObj).find(".L09814-tableName").attr("disabled", true);
            $(cellObj).find(".L09814-people-input").attr("disabled", true);
            $(cellObj).find(".L09814-people-input").css("display", "none");
            $(cellObj).find(".L09814-people-none").css("display", "block");

        }
    
    },

    getMaxBytesString: function (str, maxLength) {
	    var resultLen = 0;
	    var len = 0;

	    // 文字列を配列に変換
	    var strAry = str.split("");

	    for (var i = 0; i < strAry.length; i++, resultLen++) {
	        if (str[i].match(/[ｦ-ﾟ]+/)) {
	            // 半角カタカナ(0xA6-0xDF)
	            len++;
	        } else {
	            var esc = escape(str[i]);
	            if (esc.match(/^\%u/)) {
	                // 全角
	                len += 2;
	            } else {
	                // 半角英数
	                len++;
	            }
	        }

	        if (maxLength == len) {
	            // 添字は 0 始まりのため + 1
	            resultLen += 1;
	            break;
	        } else if (maxLength < len) {
	            // 添字は 0 始まりのため + 1
	            resultLen += 1;
	            // バイト数オーバーのため 1 文字削る
	            resultLen -= 1;
	            break;
	        }
	    }

	    return str.substr(0, resultLen);
	},

    /**
     * テーブル名入力時の文字バイト数チェック
     * @param {Object} tableNameObj - テーブル名のオブジェクト
     */
    checkInputTableName: function (tableNameObj) {
        // 元の文字列からバイト数指定して文字列取得
        var str = L09814.getMaxBytesString($(tableNameObj).val(), L09814.MAX_TABLENAME_BYTES);

        // 元の文字列とバイト数チェック後の文字列が違う場合に入れ替える
        if (str != $(tableNameObj).val()) {
            $(tableNameObj).val(str);
        }
    },

    /**
     * 画面上の入力されたレイアウトデータ取得
     */
    getInputData: function () {
        var retData = [];

        for (var i = 0; i < L09814.MAX_LAYOUT_NUM; i++) {
            var layoutObj = {
                DispAreaNo: 0,
                AreaCd: "",
                AreaName: "",
                TableMode: "",
                TableName: "",
                TableNumbers: 0
            };

            layoutObj.DispAreaNo = i;

            // 番号に応じたセルオブジェクトの取得
            var cellObj = $(".L09814-layout-cell[data-dispno='" + i + "']");

            // エリア情報の取得
            var areaObj = $(cellObj).find(".L09814-area");
            var areaText = $(cellObj).find(".L09814-area option:selected").text();
            layoutObj.AreaName = areaText;

            // そのエリアのKB_DISPCAPAによって、テーブル状態・テーブル掛人数の取得元を変更
            var dispCapa = $(areaObj).find("option:selected").attr("data-kbDispCapa");
            switch (dispCapa) {
                case L09814.KB_DISP_CAPA_MERGE:   // 結合エリア選択時
                    layoutObj.AreaCd = areaObj.val();
                    layoutObj.TableMode = L09814.TABLE_MODE_MERGE;
                    break;
                case L09814.KB_DISP_CAPA_TABLE:   // テーブル数エリア選択時
                case L09814.KB_DISP_CAPA_PEOPLE:   // テーブル人数エリア選択時
                    var tableMode = $(cellObj).find(".L09814-table-mode-table").val();

                    layoutObj.AreaCd = areaObj.val();
                    layoutObj.TableMode = tableMode;

                    // 個別設定の場合のみ、テーブル名とテーブル掛人数の設定
                    if (tableMode == L09814.TABLE_MODE_INDIVIDUAL) {
                        layoutObj.TableName = $(cellObj).find(".L09814-tableName").val();
                        layoutObj.TableNumbers = $(cellObj).find(".L09814-people-input").val();
                    }
                    break;
                default:    // なし選択時
                    break;
            }


            // 配列に格納
            retData.push(layoutObj);
        }

        return retData;
    },

    /**
     * 整合性チェック
     * @param {Object} data - エリア配列
     */
    checkInputData: function (data) {
        var msg = {
            errMsg: "",
            warnMsg: ""
        };

        var areaObj = {};

        // 画面の入力データをループし、各エリアごとの左端の最上部・最下部、右端の最上部・最下部の座標を取得
        for (var i = 0; i < L09814.MAX_LAYOUT_NUM; i++) {
            var areaCd = data[i].AreaCd;
            var tableMode = Number(data[i].TableMode);

            // エリア選択されていないものは判定しない
            if (areaCd.length == 0) continue;

            var col = i % 5;
            var row = Math.floor(i / 5);

            if (areaObj[areaCd]) {
                var areaData = areaObj[areaCd];

                // エリア内の個数の増分
                areaObj[areaCd].Number++;

                // エリア内のテーブルモードを足し込む
                areaObj[areaCd].TableModeSum += tableMode;

                // 左上座標のX判定
                if (areaData.leftTop.x > col) {
                    areaObj[areaCd].leftTop.x = col;
                    areaObj[areaCd].leftTop.y = row;
                }

                // 左下座標のX判定
                if (areaData.leftBottom.x > col) {
                    areaObj[areaCd].leftBottom.x = col;
                    areaObj[areaCd].leftBottom.y = row;
                }
                // 左下座標のY判定
                if (areaData.leftBottom.y < row && areaData.leftBottom.x == col) {
                    areaObj[areaCd].leftBottom.y = row;
                }

                // 右上座標のX判定
                if (areaData.rightTop.x < col) {
                    areaObj[areaCd].rightTop.x = col;
                    areaObj[areaCd].rightTop.y = row;
                }

                // 右下座標のX判定
                if (areaData.rightBottom.x < col) {
                    areaObj[areaCd].rightBottom.x = col;
                    areaObj[areaCd].rightBottom.y = row;
                }
                // 右下座標のY判定
                if (areaData.rightBottom.y < row && areaData.rightBottom.x == col) {
                    areaObj[areaCd].rightBottom.y = row;
                }
            } else {
                // エリアごとの判定用オブジェクトの初期化
                areaObj[areaCd] = {
                    Number: 1,
                    TableModeSum: tableMode,
                    AreaName: data[i].AreaName,
                    leftTop: { x: col, y: row},
                    rightTop: { x: col, y: row },
                    leftBottom: { x: col, y: row },
                    rightBottom: { x: col, y: row },
                }
            }
        }

        // エリア選択が一つもされていない場合は、確認メッセージの設定
        if (Object.keys(areaObj).length == 0) {
            msg.warnMsg = L09814.WARNMSG_AREA_NONE;
        }

        // エリアのテーブルモードの合計が0の場合は、エリア内でテーブルが1つも置かれてない為エラー
        for (var areaCd in areaObj) {
            if (areaObj[areaCd].TableModeSum == 0) {
                msg.errMsg += L09814.ERRMSG_CHECKDATA_TABLE_NONE + areaData.AreaName + "\n";
            }
        }

        // 各エリアごとに左右の４点座標から矩形になっていて、中に違うエリアが混ざっていないか確認
        for (var areaCd in areaObj) {
            var areaData = areaObj[areaCd];

            // 以下の場合に矩形ではないためエラー
            // ①leftTop    と leftBottom  でX座標が違う
            // ②rightTop   と rightBottom でX座標が違う
            // ③leftTop    と rightTop    でY座標が違う
            // ④leftBottom と rightBottom でY座標が違う
            if (areaData.leftTop.x != areaData.leftBottom.x
             || areaData.rightTop.x != areaData.rightBottom.x
             || areaData.leftTop.y != areaData.rightTop.y
             || areaData.leftBottom.y != areaData.rightBottom.y) {
                msg.errMsg += L09814.ERRMSG_CHECKDATA_RECT_FAILED + areaData.AreaName + "\n";
            } else {

                // 矩形になっている場合は更にエリア内の個数の判定
                var rows = areaData.rightBottom.y - areaData.leftTop.y + 1;
                var cols = areaData.rightBottom.x - areaData.leftTop.x + 1;

                // 縦 * 横 = そのエリアの個数 になっていない場合は、矩形の中に他のエリアが混ざっている為エラー
                if (rows * cols != areaData.Number) {
                    msg.errMsg += L09814.ERRMSG_CHECKDATA_CONTAINS + areaData.AreaName + "\n";
                }

            }
        }

        return msg;
    },

    /**
     * データ変更されたかの確認
     */
    checkDataChanged: function (inputData) {
        var result = false;

        for (var i = 0; i < L09814.MAX_LAYOUT_NUM; i++) {
            var data = inputData[i];

            // エリア選択チェック
            if (data.AreaCd != $("#before_cdArea_" + i).val()) {
                // 初期表示時と現在のエリアコードが違ったら変更あり
                result = true;
                break;
            }

            // テーブル状態チェック
            if (data.TableMode != $("#before_tableMode_" + i).val()) {
                // 初期表示時と現在のテーブル状態が違ったら変更あり
                result = true;
                break;
            }

            // テーブル名チェック
            if (data.TableName != $("#before_tableName_" + i).val()) {
                // 初期表示時と現在のテーブル名が違ったら変更あり
                result = true;
                break;
            }

            // テーブル掛人数チェック
            if (data.TableNumbers != Number($("#before_people_" + i).val())) {
                // 初期表示時と現在のテーブル掛人数が違ったら変更あり
                result = true;
                break;
            }
        }

        return result;
    },

    /**
     * 登録
     */
    commit: function () {
        // 入力内容取得
        var inputData = L09814.getInputData();

        // 入力内容の整合性チェック
        var msg = L09814.checkInputData(inputData);

        if (msg != null && msg.errMsg.length > 0) {
            // 何かしらのエラーメッセージがあれば出力
            alert(msg.errMsg);

            L09814.offLoadingPanel();
        } else {
            // エラーメッセージがなければ注意メッセージを確認してなければ登録
            if (msg != null && msg.warnMsg.length > 0) {
                if (confirm(msg.warnMsg) == false) {
                    L09814.offLoadingPanel();

                    return;
                }
            }

            // データ登録
            $.ajax({
                type: "POST",
                cache: false,
                url: L09814.Action.Commit,
                dataType: 'json',
                contentType: 'application/json',
                data: JSON.stringify({
                    floorCd: L09814.cdFloor,
                    layoutCd: L09814.cdLayout,
                    l302m_kosin: L09814.L302M_kosin,
                    l312m_kosin: L09814.L312M_kosin,
                    regModel: inputData,
                }),
                success: function (data) {

                    // 戻り値によって表示メッセージの変更
                    if (data == L09814.RESULT_SUCCESS) {
                        // 成功時は成功メッセージ表示のみ
                        alert(L09814.ERRMSG_REGISTDATA_SUCCESS);

                        // XXX レイアウトの再取得をするため処理中パネルの非表示はしない

                        // レイアウトの再取得
                        L09814.getLayoutData();

                    } else if (data == L09814.RESULT_EXCLUSIVE) {
                        // 排他失敗時は排他失敗メッセージ表示とレイアウト再取得
                        alert(L09814.ERRMSG_REGISTDATA_EXCLUSIVE);

                        // XXX レイアウトの再取得をするため処理中パネルの非表示はしない

                        // 現在のタブのレイアウト再取得
                        L09814.getLayoutData();
                    } else {
                        // その他失敗時は失敗メッセージ表示
                        alert(L09814.ERRMSG_REGISTDATA_FAILED);
                        // 処理中パネルの非表示
                        L09814.offLoadingPanel();
                    }
                },
                error: function (data) {
                    // 何らかデータ登録に失敗した場合はエラーメッセージ表示
                    alert(L09814.ERRMSG_REGISTDATA_FAILED);

                    // 処理中パネルの非表示
                    L09814.offLoadingPanel();
                }
            });

        }

        return;
    },
}

// 初期化
$(function () {
    // 登録ボタン
    $('#L09814-regist-btn').on('click', function (event) {
        L09814.onLoadingPanel();

        L09814.commit();

        return false;
    });

    // クリアボタン
    $('#L09814-clear-btn').on('click', function (event) {
        L09814.onLoadingPanel();
        L09814.getLayoutData();

        return false;
    });

    // キャンセルボタン
    $('#L09814-cancel-btn').on('click', function (event) {
        L09814.onLoadingPanel();
        window.location = L09814.backUrl;
        return false;
    });

    // エリア切替時のイベント定義
    $(document).on("change", '.L09814-area', function () {
        L09814.checkInputAvailable($(this));
    });

    // テーブル状態切替時のイベント定義
    $(document).on("change", '.L09814-table-mode-table', function () {
        L09814.checkInputAvailable($(this).parent().find(".L09814-area"));
    });

    // テーブル名の入力時バイト数チェック
    $(document).on("change", ".L09814-tableName", function () {
        L09814.checkInputTableName($(this));
    });

    // レイアウトデータの初期表示
    L09814.onLoadingPanel();
    L09814.getLayoutData();
})
