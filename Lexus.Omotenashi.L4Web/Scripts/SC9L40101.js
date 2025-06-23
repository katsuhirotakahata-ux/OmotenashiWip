// 
SC9L40101 = function () {
}

/**
 * 定数：開始
 */
SC9L40101.STATUS_START = '21';
/**
 * 定数：取消
 */
SC9L40101.STATUS_CANCEL = '20';
/**
 * 定数：完了
 */
SC9L40101.STATUS_END = '22';

/**
 * コントローラーのパス
 */
SC9L40101.ControllerPath = '/SC9L40101';
/**
 * マスタメンテナンス画面のパス
 */
SC9L40101.MasterMaintenancePath = '/SC9L00251'
/**
 * 洗車待ち時間を更新する通知ID
 */
SC9L40101.UpdateWashWaitTimeTutiId = ['2150', '2320', '2340'];
/**
 * 販売店コード
 */
SC9L40101.cdHanbaiten = '';
/**
 * 会社コード
 */
SC9L40101.cdKaisya = '';
/**
 * 店舗コード
 */
SC9L40101.cdTenpo = '';
/**
 * 社員コード
 */
SC9L40101.cdSyain = '';
/**
 * 待ち人数取得用
 */
SC9L40101.waitCount = 0;
/**
 * 受信フラグ
 */
SC9L40101.isReception = false;
/**
 * タッチ位置保管用
 */
SC9L40101.touchPointY = 0;
/**
 * スクロール位置調整のフラグ
 */
SC9L40101.listScrollFlag = true;
SC9L40101.considerationScrollFlag = true;
SC9L40101.orderScrollFlag = true;
/**
 * スクロール位置の初期化フラグ
 */
SC9L40101.resetScrollFlag = false;
/**
 * 洗車待ち・完了台数
 */
SC9L40101.VehicleWashNumber = new Object();
/**
 * 洗車情報リスト
 */
SC9L40101.WashWaitVehicleList = new Array();
/**
 * 洗車拭上完了リスト  
 */
SC9L40101.FinishList = new Array();
/**
 * 一時間当たりの洗車台数
 */
SC9L40101.WashNumberPerHour = 0;
/**
 * 入庫フラグ
 */
SC9L40101.NyukoFlg = false;
/**
 * 洗車フラグ
 */
SC9L40101.WashFlg = false;
/**
 * 整備フラグ
 */
SC9L40101.ServiceFlg = false;
/**
 * 完了車両フラグ
 */
SC9L40101.FinishFlg = false;

/**
 * 入庫フラグのローカルストレージキー名
 */
SC9L40101.NyukoFlgKey = 'SC9L40101.NyukoFlg';
/**
 * 洗車フラグのローカルストレージキー名
 */
SC9L40101.WashFlgKey = 'SC9L40101.WashFlg';
/**
 * 整備フラグのローカルストレージキー名
 */
SC9L40101.ServiceFlgKey = 'SC9L40101.ServiceFlg';
/**
 * 完了車両フラグのローカルストレージキー名
 */
SC9L40101.FinishFlgKey = 'SC9L40101.FinishFlg';

/**
 * タッチイベントのイベント名
 */
SC9L40101.EVENT_TOUCH_START = 'touchstart';
SC9L40101.EVENT_TOUCH_MOVE = 'touchmove';
SC9L40101.EVENT_TOUCH_END = 'touchend';

//タッチムーブの閾値
SC9L40101.THRESHOLD_TOUCH_MOVE = 5;

//タッチスタート位置
SC9L40101.startX = 0;
SC9L40101.startY = 0;

//タップフラグ
SC9L40101.isTap = true;

/*
 * 車両リスト部分リフレッシュのリクエスト中か否かを判断するフラグ
 * true:リクエスト中
 * false:リクエストしていない
 * */
SC9L40101.isInRefreshVehicleList = false;


/*
 *アンドン部分リフレッシュのリクエスト中か否かを判断するフラグ
 *true:リクエスト中
 *false:リクエストしていない
 */
SC9L40101.isInRefreshAndon = false;

/*
 * 車両リスト部分リフレッシュのリクエストの保留フラグ
 * 多重リクエストが発生するのを防ぐために
 * 車両リスト取得中に再度車両リスト取得のリクエストが飛んできた場合にフラグをオンにし
 * 車両リスト取得後に１度のみ車両リスト取得のリクエストを行う
 * */
SC9L40101.isOnHoldRefreshVehicleList = false;

/*
 * アンドン部分リフレッシュのリクエストの保留フラグ
 * 多重リクエストが発生するのを防ぐために
 * アンドン部分情報取得中に再度アンドン部分情報取得のリクエストが飛んできた場合にフラグをオンにし
 * アンドン部分情報取得後に１度のみアンドン部分情報取得のリクエストを行う
 * */
SC9L40101.isOnHoldRefreshAndon = false;


/*
 * 洗車待ち時間リフレッシュのリクエスト中か否かを判断するフラグ
 * true:リクエスト中
 * false:リクエストしていない
  * */
SC9L40101.isInRefreshWashWaitTime = false;



/*
 * 洗車待ち時間リフレッシュのリクエストの保留フラグ
 * 多重リクエストが発生するのを防ぐために
 * 洗車待ち時間取得中に洗車待ち時間取得のリクエストが飛んできた場合にフラグをオンにし
 * 洗車待ち時間取得後に１度のみ洗車待ち時間取得のリクエストを行う
 * */
SC9L40101.isOnHoldRefreshWashWaitTime = false; 

/**
 * 洗車リスト読み込み
 */
SC9L40101.LoadVehicleList = function () {
    SC9L40101.ShowLoading();
    console.log("洗車リストデータ取得リクエスト");
    if (SC9L40101.isInRefreshVehicleList) {
        //画面リフレッシュのリクエスト中の場合、リクエストを保留にし処理を終了する
        SC9L40101.isOnHoldRefreshVehicleList = true;
        console.log("洗車リストデータ取得リクエスト保留");
        return;
    }

    //画面リフレッシュのリクエスト状態を更新(リクエスト中)
    SC9L40101.isInRefreshVehicleList = true;

    SC9L40101.isReception = false;
    $.ajax({
        type: 'POST',
        url: SC9L40101.ControllerPath + '/LoadVehicleList',
        data: {
            'cdKaisya': SC9L40101.cdKaisya,
            'cdTenpo': SC9L40101.cdTenpo,
            'cdSyain': SC9L40101.cdSyain,
            'cdHanbaiten': SC9L40101.cdHanbaiten,
        },
        success: function (data) {
            // 全データの読み込みが完了
            SC9L40101.SetVehicleList(data);

            // 完了車両フラウが立っていたら、
            if (SC9L40101.FinishFlg) {
                // 完了車両データを読み込む
                SC9L40101.GetFinishList();
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            // エラーが発生
            console.error(XMLHttpRequest);
        },
        complete: function(data){
            SC9L40101.HideLoading();
            console.log("洗車リストデータ取得リクエスト完了");
            //画面リフレッシュのリクエスト状態を更新(リクエスト完了)
            SC9L40101.isInRefreshVehicleList = false;

            if (SC9L40101.isOnHoldRefreshVehicleList) {
                //保留中のリクエストがあった場合は、画面リフレッシュのリクエストを行う
                //リクエストの保留状態を更新(保留なし)
                SC9L40101.isOnHoldRefreshVehicleList = false;
                console.log("洗車リストデータ取得リクエスト保留解除");

                //画面リフレッシュリクエスト
                SC9L40101.LoadVehicleList();
            }
        }
    });
}


/**
 * 　あんどん部分読み込み
 */
SC9L40101.LoadAndon = function () {
    SC9L40101.ShowLoadingAndon();
    console.log("アンドン部分取得リクエスト");
    if (SC9L40101.isInRefreshAndon) {
        //画面リフレッシュのリクエスト中の場合、リクエストを保留にし処理を終了する
        SC9L40101.isOnHoldRefreshAndon = true;
        console.log("アンドン部分取得リクエスト保留");
        return;
    }

    //画面リフレッシュのリクエスト状態を更新(リクエスト中)
    SC9L40101.isInRefreshAndon = true;

    SC9L40101.isReception = false;
    $.ajax({
        type: 'POST',
        url: SC9L40101.ControllerPath + '/LoadAndon',
        data: {
            'cdKaisya': SC9L40101.cdKaisya,
            'cdTenpo': SC9L40101.cdTenpo,
            'cdSyain': SC9L40101.cdSyain,
            'cdHanbaiten': SC9L40101.cdHanbaiten,
        },
        success: function (data) {
            // 全データの読み込みが完了
            SC9L40101.SetAndon(data);
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            // エラーが発生
            console.error(XMLHttpRequest);
        },
        complete: function(data){
            SC9L40101.HideLoadingAndon();
            console.log("アンドン部分取得リクエスト完了");
            //画面リフレッシュのリクエスト状態を更新(リクエスト完了)
            SC9L40101.isInRefreshAndon = false;

            if (SC9L40101.isOnHoldRefreshAndon) {
                //保留中のリクエストがあった場合は、画面リフレッシュのリクエストを行う
                //リクエストの保留状態を更新(保留なし)
                SC9L40101.isOnHoldRefreshAndon = false;
                console.log("アンドン部分取得リクエスト保留解除");

                //画面リフレッシュリクエスト
                SC9L40101.LoadAndon();
            }
        }
    });
}

    /**
     * 完了車両データ読み込み
     */
    SC9L40101.GetFinishList = function () {
        SC9L40101.ShowLoading();
        $.ajax({
            type: 'POST',
            url: SC9L40101.ControllerPath + '/GetFinishList',
            data: {
                'cdKaisya': SC9L40101.cdKaisya,
                'cdTenpo': SC9L40101.cdTenpo,
                'cdSyain': SC9L40101.cdSyain,
                'cdHanbaiten': SC9L40101.cdHanbaiten,
            },
            success: function (data) {
                // 完了車両データの読み込みが完了
                SC9L40101.FinishList = data.WashWaitVehicleList;
                SC9L40101.SetChipList(data.WashWaitVehicleList, true);
                SC9L40101.HideLoading();
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
            }
        });
    }

    /**
     * 登録
     */
    SC9L40101.Commit = function (cdVcl, rttId, cdStatus) {
        $.ajax({
            type: 'POST',
            url: SC9L40101.ControllerPath + '/Commit',
            data: {
                'cdKaisya': SC9L40101.cdKaisya,
                'cdTenpo': SC9L40101.cdTenpo,
                'cdVcl': cdVcl,
                'rttId': rttId,
                'cdStatus': cdStatus,
                'cdSyain': SC9L40101.cdSyain,
                'cdHanbaiten': SC9L40101.cdHanbaiten,
            },
            success: function (data) {
                // 更新していない場合
                if (data != 'OK') {
                    //不具合-098対応　エラーコード1101取得後の処理
                    if(data == '1101'){
                        SC9L40101.BoardLordErrorPop();
                    }
                    else
                    {
                        // エラーメッセージを表示
                        alert(data);
                    }

                }
                SC9L40101.HidePop();
                SC9L40101.LoadVehicleList();
                SC9L40101.LoadAndon();  
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                SC9L40101.HidePop();
                SC9L40101.LoadVehicleList();
                SC9L40101.LoadAndon();  
            }
        });
    }
    /**
     * 洗車待ち時間取得
     */
    SC9L40101.GetWashWaitTime = function () {
       console.log("洗車待ち時間取得リクエスト");

       if (SC9L40101.isInRefreshWashWaitTime) {
            //洗車待ち時間リフレッシュのリクエスト中の場合、リクエストを保留にし処理を終了する
            SC9L40101.isOnHoldRefreshWashWaitTime = true;
            console.log("洗車待ち時間取得リクエスト保留");

            return;
        }


        //洗車待ち時間リフレッシュのリクエスト状態を更新(リクエスト中)
        SC9L40101.isInRefreshWashWaitTime = true;


        $.ajax({
            type: 'POST',
            url: SC9L40101.ControllerPath + '/GetWashWaitTime',
            data: {
                'cdKaisya': SC9L40101.cdKaisya,
                'cdTenpo': SC9L40101.cdTenpo,
                'cdHanbaiten': SC9L40101.cdHanbaiten,
            },
            success: function (data) {
                // 洗車待ち時間セット
                SC9L40101.SetWaitTime(data);
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
            },
            complete: function(data){
    　          console.log("洗車待ち時間取得リクエスト完了");

                //洗車待ち時間リフレッシュのリクエスト状態を更新(リクエスト完了)
                SC9L40101.isInRefreshWashWaitTime = false;

                if (SC9L40101.isOnHoldRefreshWashWaitTime) {
                    //保留中のリクエストがあった場合は、洗車待ち時間取得のリクエストを行う
                    //リクエストの保留状態を更新(保留なし)
                    SC9L40101.isOnHoldRefreshWashWaitTime = false;
                   console.log("洗車待ち時間取得リクエスト保留解除");

                    //洗車待ち時間取得リクエスト
                    SC9L40101.GetWashWaitTime();
                }
            }
        });
    }
    /**
     * 作業人数取得
     */
    SC9L40101.GetWorkerNumber = function () {
        $.ajax({
            type: 'POST',
            url: SC9L40101.ControllerPath + '/GetWorkerNumber',
            data: {
                'cdKaisya': SC9L40101.cdKaisya,
                'cdTenpo': SC9L40101.cdTenpo,
                'cdHanbaiten': SC9L40101.cdHanbaiten,
            },
            success: function (data) {
                // 作業人数セット
                SC9L40101.SetWorkerNumber(data);
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
            }
        });
    }

    /**
     * 読み込んだ洗車リストをセットします
     */
    SC9L40101.SetVehicleList = function (data) {
        SC9L40101.WashWaitVehicleList = data.WashWaitVehicleList;
        SC9L40101.SetChipList(data.WashWaitVehicleList, false);
         
    }
    /**
     * 読み込んだアンドンデータをセットします
     */
    SC9L40101.SetAndon = function (data) {
        SC9L40101.VehicleWashNumber = data.VehicleWashNumber;
        SC9L40101.SetWashNumber(data.VehicleWashNumber);
        SC9L40101.SetWaitTime(data.WashWaitTime);
        SC9L40101.SetWorkerNumber(data.WorkerNumber);
        SC9L40101.WashNumberPerHour = data.WashNumberPerHour;
        SC9L40101.SetUpdateWashFrameTimer();
    }
    /**
     * アンドン画面に件数をセットします
     */
    SC9L40101.SetWashNumber = function (data, waitTime, workerNumber) {
        // 洗車待ち数
        var washNumber = data.wait.FreeNumber + data.wait.OtherNumber;
        if (washNumber >= 100) {
            $('#wash-wait-num').addClass('hundred-display');
        }
        else {
            $('#wash-wait-num').removeClass('hundred-display');
        }
        $('#wash-wait-num').text(washNumber);
        // 整備待ち数
        if (data.wait.MaintNumber >= 100) {
            $('#service-wait-num').addClass('hundred-display');
        }
        else {
            $('#service-wait-num').removeClass('hundred-display');
        }
        $('#service-wait-num').text(data.wait.MaintNumber);
        // 完了
        if (data.comp.TotalNumber >= 100) {
            $('#finish-num').addClass('hundred-display');
        }
        else {
            $('#finish-num').removeClass('hundred-display');
        }
        $('#finish-num').text(data.comp.TotalNumber);

    }
    /**
     * アンドン画面に洗車待ち時間をセットします
     */
    SC9L40101.SetWaitTime = function (waitTime) {
        // 洗車待ち時間
        $('#wait-time').text(waitTime);
    }
    /**
     * アンドン画面に作業人数をセットします
     */
    SC9L40101.SetWorkerNumber = function (workerNumber) {
        // 作業人数
        $('#worker-num').text(workerNumber);
    }
    /**
     * 作業人数を毎時0分に更新します
     */
    SC9L40101.UpdateWorkerNumber = function () {
        SC9L40101.GetWorkerNumber();
        var delay;
        var time = new Date();
        if (time.getMinutes() < 3) {
            // 時刻ズレを考慮して0～3分の間は1分間隔で更新する
            delay = 60000;
        } else {
            // 次の0分で更新する
            delay = (60 - time.getMinutes()) * 60000 - time.getSeconds() * 1000;
        }
        setTimeout(SC9L40101.UpdateWorkerNumber, delay);
    }
    /**
     * 洗車枠更新タイミングで画面を更新します
     */
    SC9L40101.UpdateWashFrame = function () {
        SC9L40101.UpdateWashFrameId = null;
        // 画面操作中かの判定
        if ($('#overlay').is(':visible')) {
            // 操作中ならフラグを立てる
            SC9L40101.isReception = true;
        } else {
            // 画面更新
            SC9L40101.LoadAndon();
            SC9L40101.LoadVehicleList();
        }
        SC9L40101.SetUpdateWashFrameTimer();
    }
    /**
     * 洗車枠更新タイミングのタイマーID
     */
    SC9L40101.UpdateWashFrameId = null;
    /**
     * 洗車枠更新タイミングのタイマーを設定します
     */
    SC9L40101.SetUpdateWashFrameTimer = function () {
        if (SC9L40101.UpdateWashFrameId) {
            // 動作中のタイマーを停止
            clearTimeout(SC9L40101.UpdateWashFrameId);
        }
        if (SC9L40101.WashNumberPerHour == 0) {
            // 1時間当たりの洗車台数が0の場合は更新しない
            return;
        }
        var time = new Date;
        var secUnit = 60 * 60 / SC9L40101.WashNumberPerHour;
        var currentSec = time.getMinutes() * 60 + time.getSeconds();
        var nextSec = (Math.floor(currentSec / secUnit) + 1) * secUnit;
        // 時刻ズレを考慮して1分後に更新する
        var delay = (nextSec - currentSec + 60) * 1000;
        SC9L40101.UpdateWashFrameId = setTimeout(SC9L40101.UpdateWashFrame, delay);
    }
    /**
     * リストにチップをセットします
     */
    SC9L40101.SetChipList = function (data, kanryo) {
        SC9L40101.waitCount = 0;
        $('#chip-list').find('div').remove();
        var a = new Array();
        var a = new Array();
        var a = new Array();
        var a = new Array();

        for (var i = 0; i < data.length; i++) {
            var item = data[i];
            if (!SC9L40101.isTargetItem(item)) {
                continue;
            }
            var chip = '';
            chip += '<div class="reservation-chip active" id="' + i + '" style="display: block;">';
            if (kanryo) {
                SC9L40101.waitCount += 1;
                chip += '<div class="chip-num">' + SC9L40101.waitCount + '</div>';
            }
            else {
                chip += '<div class="chip-num">' + SC9L40101.GetStatusName(item) + '</div>';
            }
            chip += '<div class="chip-carinfo">';
            chip += '<div class="chip-carinfo-model-box">';
            chip += '<div class="chip-carinfo-model">' + (item.model || '') + '</div>';
            chip += '<div class="chip-carinfo-color">' + (SC9L40101.FormatColor(item.color)) + '</div>';
            chip += '</div>';
            chip += '<div class="chip-carinfo-number-box">';
            chip += '<div class="chip-carinfo-number01">' + (item.riksim || '') + ' ' + (item.kbsyasyu || '') + ' ' + (item.gyotai || '') + '</div>';
            chip += '<div class="chip-carinfo-number02">' + (item.addNumber || '') + '</div>';
            chip += '</div>';
            chip += '</div>';
            chip += '<div class="chip-status">';
            chip += '<div class="chip-status-mokuteki">' + (item.mjSensya || '') + '</div>';
            chip += '<div class="chip-status-state">' + (item.mjMatigaisyutsu || '') + '</div>';
            chip += '<div class="chip-status-time">納期：<span>' + SC9L40101.FormatTime(item.Hikiwatasi) + '</span></div>';
            if (item.DdUmodori) {
                chip += '<div class="chip-status-time">戻り：<span>' + SC9L40101.GetTimeOrDate(item.DdUmodori, item.TmUmodori) + '</span></div>';
            }
            chip += '</div>';
            chip += '<div class="chip-okyakusama">';
            chip += '<div class="chip-okyakusama-name">';
            chip += '<div class="chip-meiginin-name">';
            chip += '<div class="chip-kana">' + (item.userSei || '') + ' ' + (item.userMei || '') + '</div>';
            chip += '<div><div class="chip-shimei">' + SC9L40101.FormatName(item.user) + '</div><span>様</span></div>';
            chip += '</div>';
            chip += '</div>';
            chip += '</div>';
            if (kanryo) {
                chip += '<div class="chip-schedule">';
                chip += '<div class="chip-start">着工：';
                chip += '<span>' + SC9L40101.GetTime(item.workActStartTime) + '</span>';
                chip += '<span class="chip-start-check">' + SC9L40101.GetTime(item.workStartTime) + '</span>';
                chip += '</div>';
                chip += '<div class="chip-finish">完了：';
                chip += '<span>' + SC9L40101.GetTime(item.workActEndTime) + '</span>';
                chip += '<span class="chip-finish-check">' + SC9L40101.GetTime(item.workEndTime) + '</span>';
                chip += '</div>';
                chip += '</div>';
            }
            else {
                chip += '<div class="chip-schedule">';
                chip += '<div class="chip-start ' + SC9L40101.CheckOverTime(item.workStartTime, item.workActStartTime) + '">着工：';
                chip += '<span>' + SC9L40101.GetTime(item.dispStartTime) + '</span>';
                chip += '<span class="chip-start-check">' + SC9L40101.GetTime(item.workStartTime) + '</span>';
                chip += '</div>';
                chip += '<div class="chip-finish ' + SC9L40101.CheckOverTime(item.workEndTime) + '">完了：';
                chip += '<span>' + SC9L40101.GetTime(item.dispEndTime) + '</span>';
                chip += '<span class="chip-finish-check">' + SC9L40101.GetTime(item.workEndTime) + '</span>';
                chip += '</div>';
                chip += '</div>';
            }
            chip += '</div>';
            chip = $(chip);
            // ステータス確認
            if (kanryo) {
                chip.addClass('schedule-chip');
            }
            else {
                if (item.CdStatus == '01') {
                    chip.addClass('schedule-chip');
                } else if (item.CdStatus == '10') {
                    chip.addClass('working-chip');
                }
                // 特急確認
                if (item.FgExpress == '1') {
                    chip.addClass('urgent-chip');
                }
            }
            chip.on(SC9L40101.EVENT_TOUCH_END, function () {
                //スワイプイベントの場合は処理終了
                if (!SC9L40101.isTap) return false;
                SC9L40101.SetPop(this.id);
                SC9L40101.ShowPop();

            });
            $('#chip-list').append(chip);
        }
        $('#chip-list').scrollTop(1);
    }

    /**
     * 表示するデータを判定する
     */
    SC9L40101.isTargetItem = function (item) {
        if ((SC9L40101.NyukoFlg) && (item.FgNyuko != '1')) {
            return false;
        }
        if ((SC9L40101.WashFlg) && (item.FgSeibi != '0')) {
            return false;
        }
        if ((SC9L40101.ServiceFlg) && (item.FgSeibi != '1')) {
            return false;
        }

        return true;
    }

    /**
     * ポップアップにデータをセットします
     */
    SC9L40101.SetPop = function (index) {

        var item;
        if (!SC9L40101.FinishFlg) {
            item = SC9L40101.WashWaitVehicleList[index];
        }
        else {
            item = SC9L40101.FinishList[index];
        }
        $('#popup .chip-carinfo-model').text(item.model || '');
        $('#popup .chip-carinfo-color').text(SC9L40101.FormatColor(item.color));
        $('#popup .chip-carinfo-number01').text((item.riksim || '') + ' ' + (item.kbsyasyu || '') + ' ' + (item.gyotai || ''));
        $('#popup .chip-carinfo-number02').text(item.addNumber || '');
        $('#popup .chip-status-mokuteki').text((item.mjSensya || ''));
        $('#popup .chip-status-state').text((item.mjMatigaisyutsu || ''));
        $('#popup-noki span').text(SC9L40101.FormatTime(item.Hikiwatasi));
        if (item.DdUmodori) {
            $('#popup-modori').show();
            $('#popup-modori span').text(SC9L40101.GetTimeOrDate(item.DdUmodori, item.TmUmodori));
        } else {
            $('#popup-modori').hide();
        }
        $('#popup .chip-consideration').html(SC9L40101.CommaToNewLine(item.ryui));
        $('#popup .chip-order').html(SC9L40101.CommaToNewLine(item.Sntagyme));
        if (!SC9L40101.FinishFlg) {
            if (item.CdStatus == '01') {
                // 開始ボタンの設定
                $('#popup-start').removeClass('button-gray');
                $('#popup-start').addClass('button-blue');
                $('#popup-start').text('開始');
                $('#popup-start').off(SC9L40101.EVENT_TOUCH_END);
                $('#popup-start').on(SC9L40101.EVENT_TOUCH_END, async function () {
                    //スワイプの場合は処理終了
                    if (!SC9L40101.isTap) return false;
                    await SC9L40101.Commit(item.cdVcl, item.rttId, SC9L40101.STATUS_START);
 
                });
                // 完了ボタンの設定
                $('#popup-complete').removeClass('button-blue');
                $('#popup-complete').addClass('button-gray');
                $('#popup-complete').prop('disabled', true);
                $('#popup-complete').off(SC9L40101.EVENT_TOUCH_END);
            } else if (item.CdStatus == '10') {
                // 取消ボタンの設定
                $('#popup-start').removeClass('button-gray');
                $('#popup-start').addClass('button-blue');
                $('#popup-start').text('取消');
                $('#popup-start').off(SC9L40101.EVENT_TOUCH_END);
                $('#popup-start').on(SC9L40101.EVENT_TOUCH_END, async function () {
                    //スワイプの場合は処理終了
                    if (!SC9L40101.isTap) return false;
                    await SC9L40101.Commit(item.cdVcl, item.rttId, SC9L40101.STATUS_CANCEL);  
                });
                // 完了ボタンの設定
                $('#popup-complete').removeClass('button-gray');
                $('#popup-complete').addClass('button-blue');
                $('#popup-complete').prop('disabled', false);
                $('#popup-complete').off(SC9L40101.EVENT_TOUCH_END);
                $('#popup-complete').on(SC9L40101.EVENT_TOUCH_END, async function () {
                    //スワイプの場合は処理終了
                    if (!SC9L40101.isTap) return false;
                    await  SC9L40101.Commit(item.cdVcl, item.rttId, SC9L40101.STATUS_END);
                });
            }
        }
        else {
            // 開始ボタンの設定
            $('#popup-start').text('開始');
            $('#popup-start').removeClass('button-blue');
            $('#popup-start').addClass('button-gray');
            $('#popup-start').prop('disabled', true);
            $('#popup-start').off(SC9L40101.EVENT_TOUCH_END);
            // 完了ボタンの設定
            $('#popup-complete').removeClass('button-blue');
            $('#popup-complete').addClass('button-gray');
            $('#popup-complete').prop('disabled', true);
            $('#popup-complete').off(SC9L40101.EVENT_TOUCH_END);
        }
    }

    /**
     * 不具合-098　エラーコード1101を受信した場合の処理
     */
    SC9L40101.BoardLordErrorPop = function(){
        SC9L40101.HidePop()
        var DialogDiv = document.getElementById('LordErrorDialog')
        DialogDiv.style.display = 'block'
        SC9L40101.ShowLoading();
        setTimeout(SC9L40101.closeDialog,2000)
    }

　　
　　/**
 　　* エラーダイアログを閉じる処理
 　　*/
    SC9L40101.closeDialog = function(){
        var DialogDiv = document.getElementById('LordErrorDialog')
        DialogDiv.style.display = 'none'
        SC9L40101.UpdateWashFrame();
    }  

    /**
     * ステータスコードからステータスの文字を取得します
     */
    SC9L40101.GetStatusName = function (data) {
        if (data.FgExpress == '1') {
            return '特急';
        } else if (data.CdStatus == '01') {
            SC9L40101.waitCount += 1;
            return SC9L40101.waitCount;
        } else if (data.CdStatus == '10') {
            return '作業中';
        }
    }
    /**
     * 日時から時間を取得します
     */
    SC9L40101.GetTime = function (date) {
        if (!date) {
            return '';
        }
        // サーバーから送られて来た日付をyyyy/MM/dd HH:mmに変換
        if (date.toString().match(/\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}/)) {
            date = date.replace(/-/g, '/');
            date = date.replace(/T/g, ' ');
            date = date.substr(0, 16);
        }
        var time = new Date(date.toString());
        return ('0' + time.getHours()).slice(-2) + ':' + ('0' + time.getMinutes()).slice(-2);
    }
    /**
     * 当日なら時間、当日でなければ日付を取得します
     */
    SC9L40101.GetTimeOrDate = function (dd, tm) {
        if (!dd) {
            return '';
        }
        var today = new Date();
        if (today.getFullYear() == dd.substr(0, 4) &&
          today.getMonth() + 1 == dd.substr(4, 2) &&
          today.getDate() == dd.substr(6, 2)) {
            // 当日なので HH:mm を返す
            if (tm) {
                return tm.substr(0, 2) + ':' + tm.substr(2, 2);
            } else {
                return '--:--';
            }
        } else {
            // 当日でないので MM/dd を返す
            return dd.substr(4, 2) + '/' + dd.substr(6, 2);
        }
    }
    /**
     * 予定時間以降なら赤色になるクラス名を返します
     */
    SC9L40101.CheckOverTime = function (schedule, record) {
        if (!record) {
            record = new Date();
        }
        if (SC9L40101.GetTime(schedule.toString()) <= SC9L40101.GetTime(record.toString())) {
            return 'chip-over-time';
        } else {
            return '';
        }
    }
    /**
     * カンマ区切りの文字列を改行コードを入れた文字列に変換する
     */
    SC9L40101.CommaToNewLine = function (str) {
        var array = str.split(',');
        // 1行ならそのまま返す
        if (array.length == 1) {
            return str;
        }
        var text = '';
        for (var i = 0; i < array.length; i++) {
            text += array[i] + '<br />';
        }
        return text;
    }
    /**
     * 色を括弧で囲む
     */
    SC9L40101.FormatColor = function (color) {
        if (color) {
            return '（' + color + '）';
        } else {
            return '';
        }
    }
    /**
     * お客様で終わっている時は様を削除する
     */
    SC9L40101.FormatName = function (name) {
        if (!name) {
            return '';
        }
        if (name.slice(-3) == 'お客様') {
            return name.substr(0, name.length - 1);
        } else {
            return name;
        }
    }
    /**
     * HHmm形式の日付をHH：mm形式に変える
     */
    SC9L40101.FormatTime = function (time) {
        if (!time) {
            return '';
        }
        // 4文字以内の場合、先頭を0で埋める
        if (time.length < 4) {
            time = ('0000' + time).slice(-4);
        }
        return time.substr(0, 2) + ':' + time.substr(2, 2);
    }
    /**
     * 現在時刻を設定する(上書き)
     */
    function setHeaderDateTime() {
        var time = formatDateTime(new Date());
        if ($('#header-time').text() != time) {
            $('#header-time').text(time);
            $('#header-time').change();
        }
    }
    /**
     * ローディングアイコンを表示する
     */
    SC9L40101.ShowLoading = function () {
        $('#chip-list').removeClass('scrolling-touch');
        $('#divLoadingIcon').show();
    }
    /**
     * ローディングアイコンを非表示にする
     */
    SC9L40101.HideLoading = function () {
        $('#chip-list').addClass('scrolling-touch');
        $('#divLoadingIcon').hide();
    }
    /**
     *andonローディングアイコンを表示する
     */
    SC9L40101.ShowLoadingAndon = function () {
        let target = ".class-andon-loading-icon"; 
        $(".schedule-number-box").css("pointer-events", "none");
        $(target).show();
    }
    /**
     * andonローディングアイコンを非表示にする
     */
    SC9L40101.HideLoadingAndon = function () {
        let target = ".class-andon-loading-icon";
        $(".schedule-number-box").css("pointer-events", "auto");
        $(target).hide();
    }
    /**
     * ポップアップを表示する
     */
    SC9L40101.ShowPop = function () {
        $('#chip-list').removeClass('scrolling-touch');
        $('#overlay').show();
        $('.chip-consideration').scrollTop(1);
        $('.chip-order').scrollTop(1);
        $("#popup").show();
    }
    /**
     * ポップアップを非表示にする
     */
    SC9L40101.HidePop = function () {
        $('#chip-list').addClass('scrolling-touch');
        $('#overlay').hide();
        $('#popup').hide();
    }
    /**
     * スクロール位置を初期位置にする
     */
    SC9L40101.defaultScroll = function (eventName) {
        // スクロールが上の場合
        if ($(eventName).scrollTop() <= 1) {
            $(eventName).scrollTop(1);
        }
        // スクロールの一番下の場合
        var scrollBottom = $(eventName).get(0).scrollHeight - $(eventName).get(0).offsetHeight - 1;
        if ($(eventName).scrollTop() >= scrollBottom) {
            $(eventName).scrollTop(scrollBottom);
        }
    }

    /**
     * 入庫ボタンを更新する
     */
    SC9L40101.changeNyukoFlag = function (flag) {
        if (flag) {
            $('#nyuko-num-box').addClass('button-on');
        }
        else {
            $('#nyuko-num-box').removeClass('button-on');
        }
        SC9L40101.NyukoFlg = flag;

        // ローカルストレージに入庫フラグを保存
        localStorage.setItem(SC9L40101.NyukoFlgKey, (SC9L40101.NyukoFlg ? '1' : ''));
    }

    /**
     * 洗車待ちボタンを更新する
     */
    SC9L40101.changeWashFlag = function (flag) {
        if (flag) {
            $('#wash-num-box').addClass('button-on');
        }
        else {
            $('#wash-num-box').removeClass('button-on');
        }
        SC9L40101.WashFlg = flag;

        // ローカルストレージに洗車待ちフラグを保存
        localStorage.setItem(SC9L40101.WashFlgKey, (SC9L40101.WashFlg ? '1' : ''));
    }

    /**
     * 整備待ちボタンを更新する
     */
    SC9L40101.changeServiceFlag = function (flag) {
        if (flag) {
            $('#service-num-box').addClass('button-on');
        }
        else {
            $('#service-num-box').removeClass('button-on');
        }
        SC9L40101.ServiceFlg = flag;

        // ローカルストレージに整備待ちフラグを保存
        localStorage.setItem(SC9L40101.ServiceFlgKey, (SC9L40101.ServiceFlg ? '1' : ''));
    }

    /**
     * 完了車両ボタンを更新する
     */
    SC9L40101.changeFinishFlag = function (flag) {
        if (flag) {
            $('#finish-num-box').addClass('button-on');
        }
        else {
            $('#finish-num-box').removeClass('button-on');
        }
        SC9L40101.FinishFlg = flag;

        // ローカルストレージに完了車両フラグを保存
        localStorage.setItem(SC9L40101.FinishFlgKey, (SC9L40101.FinishFlg ? '1' : ''));
    }

    // jQuery
    $(function () {

        //タッチイベントのサポート判定
        var supportTouch = 'ontouchend' in document;
        //タッチスタート、タッチムーブの監視は、タッチパネルのみ
        SC9L40101.EVENT_TOUCH_START = 'touchstart';
        SC9L40101.EVENT_TOUCH_MOVE = 'touchmove';
        SC9L40101.EVENT_TOUCH_END = supportTouch ? 'touchend' : 'mouseup';

        //タップ判定処理
        $(window).on(SC9L40101.EVENT_TOUCH_START, function (e) {
            //画面タッチ時にタップフラグをオン
            SC9L40101.isTap = true;

            //タッチスタート位置を保持
            SC9L40101.startX = e.originalEvent.touches[0].pageX;
            SC9L40101.startY = e.originalEvent.touches[0].pageY;

        });

        //タップ判定処理
        $(window).on(SC9L40101.EVENT_TOUCH_MOVE, function (e) {
            //現在のタップ位置を取得
            var currentPageX = e.originalEvent.touches[0].pageX;
            var currentPageY = e.originalEvent.touches[0].pageY;

            if (Math.abs(SC9L40101.startX - currentPageX) > SC9L40101.THRESHOLD_TOUCH_MOVE ||
                Math.abs(SC9L40101.startY - currentPageY) > SC9L40101.THRESHOLD_TOUCH_MOVE) {
                //タッチムーブイベントが発生した場合、スワイプなのでタップフラグオフ
                SC9L40101.isTap = false;
            }


        });

        // 画面表示時の処理
        $(document).ready(function () {

            SC9L40101.NyukoFlg = (localStorage.getItem(SC9L40101.NyukoFlgKey) == '1');
            SC9L40101.changeNyukoFlag(SC9L40101.NyukoFlg);
            SC9L40101.WashFlg = (localStorage.getItem(SC9L40101.WashFlgKey) == '1');
            SC9L40101.changeWashFlag(SC9L40101.WashFlg);
            SC9L40101.ServiceFlg = (localStorage.getItem(SC9L40101.ServiceFlgKey) == '1');
            SC9L40101.changeServiceFlag(SC9L40101.ServiceFlg);
            SC9L40101.FinishFlg = (localStorage.getItem(SC9L40101.FinishFlgKey) == '1');
            SC9L40101.changeFinishFlag(SC9L40101.FinishFlg);

            // スクロールを無効にする
            $(window).on('touchmove.noScroll', function (event) {
                event.preventDefault();
            });
            $(window).on(SC9L40101.EVENT_TOUCH_START, function (event) {
                if (SC9L40101.resetScrollFlag) {
                    SC9L40101.defaultScroll('#chip-list');
                    SC9L40101.defaultScroll('.chip-consideration');
                    SC9L40101.defaultScroll('.chip-order');
                    SC9L40101.resetScrollFlag = false;
                }
            });
            // リストをタッチした時に
            $('#chip-list').on(SC9L40101.EVENT_TOUCH_START, function (event) {
                // スクロールバーが出ていたらスクロール無効を解除する
                if ($(this).get(0).offsetHeight < $(this).get(0).scrollHeight) {
                    SC9L40101.listScrollFlag = false;
                    $(window).off('.noScroll');
                    $(window).on('touchmove.noScroll', function (event) {
                        if (event.originalEvent.changedTouches[0].clientY <= 0) {
                            SC9L40101.resetScrollFlag = true;
                        }
                    });
                }
            });
            // 留意事項をタッチした時に
            $('.chip-consideration').on(SC9L40101.EVENT_TOUCH_START, function (event) {
                // スクロールバーが出ていたらスクロール無効を解除する
                if ($(this).get(0).offsetHeight < $(this).get(0).scrollHeight) {
                    SC9L40101.considerationScrollFlag = false;
                    $(window).off('.noScroll');
                    $(window).on('touchmove.noScroll', function (event) {
                        if (event.originalEvent.changedTouches[0].clientY <= 0) {
                            SC9L40101.resetScrollFlag = true;
                        }
                    });
                }
            });
            // ご用命をタッチした時に
            $('.chip-order').on(SC9L40101.EVENT_TOUCH_START, function (event) {
                // スクロールバーが出ていたらスクロール無効を解除する
                if ($(this).get(0).offsetHeight < $(this).get(0).scrollHeight) {
                    SC9L40101.orderScrollFlag = false;
                    $(window).off('.noScroll');
                    $(window).on('touchmove.noScroll', function (event) {
                        if (event.originalEvent.changedTouches[0].clientY <= 0) {
                            SC9L40101.resetScrollFlag = true;
                        }
                    });
                }
            });
            // タッチ終了した時にスクロールを無効にする
            $(window).on(SC9L40101.EVENT_TOUCH_END, function (event) {
            SC9L40101.listScrollFlag = true;
            SC9L40101.considerationScrollFlag = true;
            SC9L40101.orderScrollFlag = true;
            // スクロールを無効にする
            $(window).off('.noScroll');
            $(window).on('touchmove.noScroll', function (event) {
                event.preventDefault();
            });
        });
        $(window).on('touchcancel', function (event) {
            $(window).on('touchmove.noScroll', function (event) {
                event.preventDefault();
            });
            SC9L40101.resetScrollFlag = true;
        });
        $('#chip-list').on('scroll', function () {
            if (SC9L40101.listScrollFlag) {
                SC9L40101.defaultScroll('#chip-list');
            }
        });
        $('.chip-consideration').on('scroll', function () {
            if (SC9L40101.considerationScrollFlag) {
                SC9L40101.defaultScroll('.chip-consideration');
            }
        });
        $('.chip-order').on('scroll', function () {
            if (SC9L40101.orderScrollFlag) {
                SC9L40101.defaultScroll('.chip-order');
            }
        });
                // データ取得
                SC9L40101.LoadVehicleList();
                SC9L40101.LoadAndon();
    });
    // ロゴ
    $('#titleArea').on(SC9L40101.EVENT_TOUCH_END, function () {
        // 再読み込み
        location.reload();
    });
    // 入庫
    $('#nyuko-num-box').on(SC9L40101.EVENT_TOUCH_END, function () {
        SC9L40101.changeNyukoFlag(!SC9L40101.NyukoFlg);
        if (SC9L40101.NyukoFlg) {
            SC9L40101.changeFinishFlag(false);
        }
        SC9L40101.SetChipList(SC9L40101.WashWaitVehicleList, false);
    });
    // 洗車待ち
    $('#wash-num-box').on(SC9L40101.EVENT_TOUCH_END, function () {
        SC9L40101.changeWashFlag(!SC9L40101.WashFlg);
        if (SC9L40101.WashFlg) {
            SC9L40101.changeServiceFlag(false);
            SC9L40101.changeFinishFlag(false);
        }
        SC9L40101.SetChipList(SC9L40101.WashWaitVehicleList, false);
    });
    // 整備待ち
    $('#service-num-box').on(SC9L40101.EVENT_TOUCH_END, function () {
        SC9L40101.changeServiceFlag(!SC9L40101.ServiceFlg);
        if (SC9L40101.ServiceFlg) {
            SC9L40101.changeWashFlag(false);
            SC9L40101.changeFinishFlag(false);
        }
        SC9L40101.SetChipList(SC9L40101.WashWaitVehicleList, false);
    });
    // 完了台数
    $('#finish-num-box').on(SC9L40101.EVENT_TOUCH_END, function () {
        SC9L40101.changeFinishFlag(!SC9L40101.FinishFlg);
        if (SC9L40101.FinishFlg) {
            SC9L40101.changeNyukoFlag(false);
            SC9L40101.changeWashFlag(false);
            SC9L40101.changeServiceFlag(false);

            SC9L40101.GetFinishList();
        }
        else {
            SC9L40101.SetChipList(SC9L40101.WashWaitVehicleList, false);
        }
    });

    // 作業人数
    $('#worker-num-box').on(SC9L40101.EVENT_TOUCH_END, function () {
        // マスタメンテナンス画面へ遷移
        location.href = SC9L40101.MasterMaintenancePath + '?cdKaisya=' + SC9L40101.cdKaisya + '&cdTenpo=' + SC9L40101.cdTenpo + '&cdHanbaiten=' + SC9L40101.cdHanbaiten + '&backUrl=' + encodeURIComponent(location.href);
    });
    // 作業人数定期更新
    SC9L40101.UpdateWorkerNumber();
    // ポップアップの黒背景
    $('#overlay').on(SC9L40101.EVENT_TOUCH_END, function () {
        if (SC9L40101.isReception) {
            SC9L40101.LoadVehicleList();
            SC9L40101.LoadAndon();
        }
        SC9L40101.HidePop();
    });
    // ポップアップの×ボタン
    $('#btn-pop-close').on(SC9L40101.EVENT_TOUCH_END, function () {
        if (SC9L40101.isReception) {
            SC9L40101.LoadVehicleList();
            SC9L40101.LoadAndon();
        }
        SC9L40101.HidePop();
    });
    // 予定時間以降になったら赤くする処理
    $('#header-time').change(function () {
        // 開始時間が現在の時間以降になったら赤くする
        $('.chip-start-check').each(function (index, element) {
            if (!SC9L40101.FinishFlg) {
                if ($(this).text() <= SC9L40101.GetTime(new Date()) &&
                  $(this).parent().parent().parent().hasClass('schedule-chip')) {
                    $(this).parent().addClass('chip-over-time');
                }
            }
        });
        // 完了時間が現在の時間以降になったら赤くする
        $('.chip-finish-check').each(function (index, element) {
            if (!SC9L40101.FinishFlg) {
                if ($(this).text() <= SC9L40101.GetTime(new Date())) {
                    $(this).parent().addClass('chip-over-time');
                }
            }
        });
    });
});

/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
// Push受信
function ReceiveXML(aXmlDocument) {
    var xml = null;
    try {
        // jQueryオブジェクトに変換
        xml = $.parseXML(aXmlDocument);

        var tutiId = "";
        if ($(xml) != null && $(xml).length > 0) {
            tutiId = $(xml).find("TutiID").text();
        }

        // 通知IDによって処理を振り分ける
        if (SC9L40101.UpdateWashWaitTimeTutiId.indexOf(tutiId) >= 0) {
            // 洗車待ち時間のみ更新
            SC9L40101.GetWashWaitTime();
        } else if (tutiId != "") {
            // 画面操作中かの判定
            if ($('#overlay').is(':visible')) {
                // 操作中ならフラグを立てる
                SC9L40101.isReception = true;
            } else {
                    SC9L40101.LoadVehicleList();
                    SC9L40101.LoadAndon();   
            }
        }
    }
    catch (e) {
        // パースできない場合は終了
        return;
    }
}