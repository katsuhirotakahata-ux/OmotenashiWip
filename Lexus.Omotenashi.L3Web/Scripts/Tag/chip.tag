<chip>
    <!-- お客様チップ -->
    <style>
     :scope {
         box-sizing: border-box;
         display: block;
         overflow: hidden;
         backface-visibility: hidden;
     }
     .L30302-avatar {
         display: flex;
         flex: 0 0 auto;
         height: 100%;
         margin:0;
         padding: 0;
         position: relative;
         width: auto;
     }
     .L30302-right {
         display: flex;
         flex-direction: column;
         flex-grow: 1;
         justify-content: space-between;
         margin:0;
         padding: 0;
         width: 100%;
     }
     /* 顔写真 */
     .L30302-face {
         height: 100%;
         margin: 0;
         position: relative;
     }
     /* 同伴者顔写真 */
     .L30302-companion-face {
         display: block;
         height: 24px;
         margin: 1px;
         padding: 0;
     }
     /* 呈茶指示アイコン */
     .L30302-tea-serving {
         left: 0px;
         margin: 0;
         position: absolute;
         top: 0px;
     }
     .L30302-face-size {
         flex: 0 1 auto;
         height: 100%;
         width: auto;
         overflow: hidden;
         width: 89px;
     }
     .L30302-staff-name {
         background: rgba(0, 64, 128, 0.5);
         bottom: 0;
         color: white;
         height: auto;
         position: absolute;
         right: 0;
         text-align: center;
         width: 100%;
         z-index: 98;
     }
     .L30302-blinking {
         animation: blink-chip 1.0s ease-in-out infinite alternate;
         -moz-animation: blink-chip 1.0s ease-in-out infinite alternate;
        -webkit-animation: blink-chip 1.0s ease-in-out infinite alternate;
     }
     /* 点滅アニメーションをリセット */
     .reset {
         animation: none;
     }
     @keyframes blink-chip {
         from { opacity: 1; }
         to { opacity: 0.3; }
     }
     /* 情報 */
     .L30302-info {
         box-sizing: border-box;
         display: flex;
         flex-direction: column;
         flex: 0 1 auto;
         float: none;
         font-size: 14px;
         height: 100%;
         justify-content: space-around;
         overflow: hidden;
         position: relative;
         width: 100%;
     }
     /* ステータス表示 */
     .L30302-status {
         align-items: center;
         border-radius: 2px;
         display: flex;
         flex-direction: row;
         float:left;
         justify-content: center;
         margin: 0 5px 0 5px;
         overflow: hidden;
         padding: 4px;
         width: 85%;
     }
     /* ステータス表示ラベル */
     .L30302-status-label {
         flex: 0 0 100%;
         margin: 0;
         text-align: center;
         vertical-align: middle;
     }
     /* ステータス正常 */
     .L30302-status-normal {
         background: -ms-linear-gradient(right, #3a5a24, #548135, #3a5a24);
         background: -webkit-linear-gradient(right, #3a5a24, #548135, #3a5a24);
         background: linear-gradient(right, #3a5a24, #548135, #3a5a24);
      box-shadow: 0px 1px 2px 0px rgba(0, 0, 0, 0.35),inset 0px 1px 0px 0px rgba(255, 255, 255, 0.06);
     }
     /* ステータス遅延 */
     .L30302-status-delay {
         background: -ms-linear-gradient(right, #c20000, #fe0000, #c20000);
         background: -webkit-linear-gradient(right, #c20000, #fe0000, #c20000);
         background: linear-gradient(right, #c20000, #fe0000, #c20000);
         box-shadow: 0px 1px 2px 0px rgba(0, 0, 0, 0.35),inset 0px 1px 0px 0px rgba(255, 255, 255, 0.06);
     }
     /* ステータス警告 */
     .L30302-status-warning {
         background: -ms-linear-gradient(right, #876600, #c29405, #876600);
         background: -webkit-linear-gradient(right, #876600, #c29405, #876600);
         background: linear-gradient(right, #876600, #c29405, #876600);
         box-shadow: 0px 1px 2px 0px rgba(0, 0, 0, 0.35),inset 0px 1px 0px 0px rgba(255, 255, 255, 0.06);
     }
     /* ステータス待ち */
     .L30302-status-wait {
         background: -ms-linear-gradient(right, #2c4c84, #4d79c7, #2c4c84);
         background: -webkit-linear-gradient(right, #2c4c84, #4d79c7, #2c4c84);
         background: linear-gradient(right, #2c4c84, #4d79c7, #2c4c84);
         box-shadow: 0px 1px 2px 0px rgba(0, 0, 0, 0.35),inset 0px 1px 0px 0px rgba(255, 255, 255, 0.06);
     }
     /* ステータス完了 */
     .L30302-status-complete {
         background: -ms-linear-gradient(right, #808080, #a0a0a0, #808080);
         background: -webkit-linear-gradient(right, #808080, #a0a0a0, #808080);
         background: linear-gradient(right, #808080, #a0a0a0, #808080);
         box-shadow: 0px 1px 2px 0px rgba(0, 0, 0, 0.35),inset 0px 1px 0px 0px rgba(255, 255, 255, 0.06);
     }
     /* 情報表示内行 */
     .L30302-row {
         align-items: center;
         display: flex;
         flex: 1 1 auto;
         flex-direction: row;
         height: auto;
         justify-content: space-between;
         margin: 1px;
         padding: 0;
     }
     .L30302-name-display-normal {
         font-size: 14px;
         padding: 0;
         /*height: 33%;*/
         padding-left:2px;
     }
     .L30302-name-display-small {
         font-size: 12px;
         padding: 0;
         /*height: 25%;*/
     }
     .L30302-info-icon-area {
         align-content: center;
         display: flex;
         height: 100%;
         width: 30%;
     }
     .L30302-info-icon {
         align-items: center;
         display: flex;
         height: 100%;
         justify-content: center;
         margin: 0;
         padding: 0;
         width: 25%;
     }
     .L30302-info-icon-img {
         display: flex;
         margin: 0;
         padding: 0;
         width: 100%;
     }
    .L30302-info-name {
        align-items: center;
        display: flex;
        flex: 1 1 100%;
        flex-direction: row;
        justify-content: space-between;
        overflow: hidden;
        width: 100%;
    }
    .L30302-info-name-str {
        display: flex;
        flex: 1 1 100%;
        flex-direction: column;
        overflow: hidden;
        width: 100%;
    }
    .L30302-info-name-post {
        flex: 0 0 auto;
        align-self: flex-end;
        justify-content: center;
    }
    .L30302-omit-text {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        width: 100%;
        padding-left:2px;
    }
    </style>

    <div class="L3-Drop-Shadow L3-Visitor L3-Chip-Size-Normal {chipColor} {visitor.isAlert ? 'L30302-blinking' : ''}"
         draggable="true"
         ondragstart="{_onDragStart}"
         ondragenter="{_onDragEnter}" ondragover="{_onDragEnter}"
         ondragend="{_onDragEnd}" ondrop="{_onDrop}" onclick="{_onclick}">
        <!-- 左 -->
        <div class="L30302-avatar">
            <!-- 写真 -->
            <div class="L30302-face L30302-face-size">
                    <img src="{L3Common.isNullOrEmpty(visitor.facePix) ? app.pathPrefix + '/image/common/FaceNoImage.jpg' : app.faceCameraImagePrefix + visitor.facePix}"
                        style="width: 100%; height: 100%;" draggable="false" />
            </div>
            <div show="{visitor.scId != ''}" class="L30302-staff-name">
                <p style="margin: 5px;">{visitor.scName}</p>
            </div>
        </div>
        <!-- 右 -->
        <div class="L30302-right">
            <!-- 上段 -->
            <div style="display: flex; width: 100%; height: auto; flex-direction: row; justify-content: space-between;">
                <!-- 同伴者写真 -->
                <div style="display: flex; flex-direction: column;">
                    <img class="L30302-companion-face" each="{img in visitor.companionImages.slice(0, 2)}"
                         src="{L3Common.isNullOrEmpty(img) ? app.pathPrefix + '/image/no_image.png' : app.faceCameraImagePrefix + img}"
                         draggable="false"/>
                </div>
                <!-- 顧客情報 -->
                <div class="L30302-info">
                    <div class="L30302-row">
                        <div class="L30302-info-name" if="{visitor.newFlag != '1'}">
                            <div class="L30302-info-name-str">
                                <!-- 氏名 -->
                                <div class="L30302-omit-text {rowFontSize}">
                                    {visitor.kanaSei} {visitor.kanaMei}
                                </div>
                                <!-- 使用者名 -->
                                <div class="L30302-omit-text {rowFontSize}" if="{visitor.same != '1'}">
                                    {visitor.userSei} {visitor.userMei}
                                </div>
                            </div>
                            <div class="L30302-info-name-post"> 様</div>
                        </div>
                        <div if="{visitor.newFlag == '1'}" class="L30302-row {rowFontSize}"
                             style="width: 100%;">
                            新規お客様
                        </div>
                    </div>
                    <div class="L30302-row {rowFontSize}">
                        <span class="L30302-omit-text" style="overflow: hidden; width: 30%; text-align: left;">
                            {visitor.vehicle}
                        </span>
                        <span style="overflow: hidden; width: 22%; text-align: center;">
                            {visitor.number}
                        </span>
                        <span style="overflow: hidden; width: 48%; text-align: right;">
                            <div if="{showTable}">
                                テーブル：{visitor.tableNo}
                            </div>
                        </span>
                    </div>
                    <div class="L30302-row {rowFontSize}">
                        <span>IN) {inTime}</span>
                        <span>{areaKb != '03' ? 'OUT' : 'BACK'}) {outTime}</span>
                    </div>
                </div>
            </div>
            <!-- 下段 -->
            <div style="display: flex; flex-direction: row; align-content: center; width: 100%; height: 24px;">
                <!-- ステータス -->
                <div class="L3-Drop-Shadow L30302-status {statusColor}"
                      onclick="{_onStatusClick}">
                    <p class="L30302-status-label L30302-omit-text">{visitor.purpose}</p>
                </div>
                <!-- 情報アイコンエリア -->
                <div class="L30302-info-icon-area"
                      style="display: flex; width: 70%;">
                    <!-- 特記事項 -->
                    <div class="L30302-info-icon">
                        <img if="{visitor.reportsFlag == '1'}" src="{app.pathPrefix}/image/infoIconToku.png"
                        class="L30302-info-icon-img" draggable="false"/>
                    </div>
                    <!-- 通常警戒 -->
                    <div class="L30302-info-icon">
                        <img if="{visitor.notesFlag == '1'}" src="{app.pathPrefix}/image/infoicon.png"
                        class="L30302-info-icon-img" draggable="false"/>
                    </div>
                    <!-- TODO有無 -->
                    <div class="L30302-info-icon">
                        <img if="{visitor.todo != '0'}" src="{app.pathPrefix}/image/infoIconTodo.png"
                        class="L30302-info-icon-img" draggable="false"/>
                    </div>
                    <!-- 誕生日 -->
                    <div class="L30302-info-icon">
                        <img if="{visitor.birthdayFlag == '1'}" src="{app.pathPrefix}/image/infoIconBirthday.png"
                        class="L30302-info-icon-img" draggable="false"/>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
    var self = this;
    self.app = riot.mixin('App');

    /// 内部処理

    /**
     * ステータスコードに対応するステータス背景色を取得
     * @param {string} pCode - 来店目的コード
     * @param {string} sCode - 作業状況コード
     */
    self.getStatusColor = function(pCode, sCode) {
        self.updateAlertStatus();
        
    　　// 退店済
        //if (!L3Common.isNullOrEmpty(self.visitor.isTaiten) && self.visitor.isTaiten) {
        //  return 'L30302-status-complete';
        //}
        
        // 受付未完了は待ちとする
        if ( self.visitor.uketukeStatus != '30'){
             return 'L30302-status-wait';
        }
        
        // サービス、商談、洗車以外は通常とする 未登録
        if ( self.visitor.purposeCode != '10' && 
             self.visitor.purposeCode != '20' && 
             self.visitor.purposeCode != '30' ){
             return 'L30302-status-wait';
        }

        if (sCode == '32') {
            // 拭上完了
            return 'L30302-status-complete';
        }
        else if (pCode == '10' && sCode == '12') {
            // 整備完了
            return 'L30302-status-complete';
        }
        else if (self.visitor.isIncomplete) {
            // 遅延
            return 'L30302-status-delay';
        }
        else if (self.visitor.isDelayWarning) {
            // 警告
            return 'L30302-status-warning';
        }
        else {
            if (pCode == '10') {
                switch(sCode) {
                    case '10':  // 整備待ち
                        return 'L30302-status-wait';
                    case '11':  // 整備中
                    case '20':  // 洗車待ち
                    case '21':  // 洗車中
                    case '22':  // 洗車完了
                    case '30':  // 拭上待ち
                    case '31':  // 拭上中
                        return 'L30302-status-normal';
                    case '12':  // 整備完了
                    case '32':  // 拭上完了
                        return 'L30302-status-complete';
                    default:
                        return 'L30302-status-wait';
                }
            }
            else if (pCode == '20') {
                switch(sCode) {
                    case '20':  // 洗車待ち
                        return 'L30302-status-wait';
                    case '21':  // 洗車中
                    case '22':  // 洗車完了
                    case '30':  // 拭上待ち
                    case '31':  // 拭上中
                        return 'L30302-status-normal';
                    case '32':  // 拭上完了
                        return 'L30302-status-complete';
                    default:
                        return 'L30302-status-wait';
                }
            }
            else if (pCode == '40') {
                switch(sCode) {
                    case '10':  // 整備待ち
                        return 'L30302-status-wait';
                    case '21':  // 洗車中
                    case '22':  // 洗車完了
                    case '30':  // 拭上待ち
                    case '31':  // 拭上中
                        return 'L30302-status-normal';
                    case '32':  // 拭上完了
                        return 'L30302-status-complete';
                    default:
                        return 'L30302-status-wait';
                }
            }
            else if (pCode == '21') {
                switch(sCode) {
                    case '20':  // 洗車待ち
                    case '21':  // 洗車中
                    case '22':  // 洗車完了
                    case '30':  // 拭上待ち
                        return 'L30302-status-wait';
                    case '31':  // 拭上中
                        return 'L30302-status-normal';
                    case '32':  // 拭上完了
                        return 'L30302-status-complete';
                    default:
                        return 'L30302-status-wait';
                }
            }
            else {
                return 'L30302-status-wait';
            }
        }
    };

    /**
     * TODO警告状態更新
     */
    self.updateAlertStatus = function() {
        var now = new Date();

        // 警告判定
        if (L3Common.isNullOrEmpty(self.visitor.outsideDate)) {
            // 作業完了予定時間が空の場合は通常表示
            self.visitor.isDelayWarning = false;
            self.visitor.isIncomplete = false;
        }
        else {
            var deadline = L3Common.toDateFromCSStr(self.visitor.outsideDate);

            if (now.getTime() >= deadline.getTime()) {
                // 遅延
                self.visitor.isDelayWarning = false;
                self.visitor.isIncomplete = true;
            }
            else if (now.getTime() >= deadline.getTime() - 1000 * 60 * app.delayAlertTime) {
                // 警告
                self.visitor.isDelayWarning = true;
                self.visitor.isIncomplete = false;
            }
            else {
                // 正常
                self.visitor.isDelayWarning = false;
                self.visitor.isIncomplete = false;
            }
        }

        // 明滅判定
        if (L3Common.isNullOrEmpty(self.visitor.hkDate)) {
            self.visitor.isAlert = false;
        }
        else {
            var deadline = L3Common.toDateFromCSStr(self.visitor.hkDate);
            if (now.getTime() >= deadline.getTime() && self.visitor.isConfirmComplete != '1') {
                self.visitor.isAlert = true;
            }
            else {
                self.visitor.isAlert = false;
            }
        }
    };

    /**
     * OUTの表示時間を変換する
     */
    self.cnvOutDispTime = function(tDate){
        var cnvDate = L3Common.toDateFromCSStr(tDate);
        var dispTime = parseInt(L3Common.formatDate(cnvDate, 'yyyyMMdd'));
        var today = parseInt(L3Common.formatDate(new Date(), 'yyyyMMdd'));

        cnvData = null;
        if (dispTime != today ){
            dispTime = null;
            today = null;
            return L3Common.formatDate(cnvDate, 'MM/dd');
        } else {
            dispTime = null;
            today = null;
            return L3Common.formatDate(cnvDate, 'hh:mm');
        }
    };
    /**
     * 更新
     */
    self.refresh = function() {
        self.showTable = self.app.areas[self.areaCd].seatAvailableCategory != '0';
        self.visitor = self.app.getVisitorInfo(self.id, self.no);
        self.isLoading = self.visitor.isLoading;

        // 受付時間
        self.inTime = L3Common.formatDate(
                L3Common.toDateFromCSStr(self.visitor.entryDate), 'hh:mm');

        // 退店予定時間
        self.outTime = '--:--';
        // 外出エリアは戻り時間
        if (self.areaKb == '03') {
            if (!L3Common.isNullOrEmpty(self.visitor.outsideDate) && self.visitor.uketukeStatus == '30' && self.visitor.kbOutsideDate == '2') {
                self.outTime = self.cnvOutDispTime(self.visitor.outsideDate);
            }
        }
        else {
            // 外出エリア以外は引渡し時間
            if (self.visitor.uketukeStatus == '30') {
                if (!L3Common.isNullOrEmpty(self.visitor.outsideDate) && self.visitor.kbOutsideDate == '1'){
                    self.outTime = self.cnvOutDispTime(self.visitor.outsideDate);
                }
                else if(!L3Common.isNullOrEmpty(self.visitor.hkDate)){
                    self.outTime = self.cnvOutDispTime(self.visitor.hkDate);
                }
            }
            else if(!L3Common.isNullOrEmpty(self.visitor.hkDate)){
                self.outTime = self.cnvOutDispTime(self.visitor.hkDate);
            }
        }

        if (self.visitor.same == '1' || self.visitor.newFlag == '1') {
            self.rowFontSize = 'L30302-name-display-normal'
        }
        else {
            self.rowFontSize = 'L30302-name-display-small'
        }

        // 作業ステータス設定
        if (!L3Common.isNullOrEmpty(self.visitor.statusCode) &&
            !L3Common.isNullOrEmpty(self.visitor.purposeCode)) {
            if (self.visitor.purposeCode == '30') {
                // 来店目的が商談の場合
                if (self.visitor.isTaiten) {
                    self.statusColor = 'L30302-status-complete';
                }
                else if (self.app.areas[self.areaCd].category == '04') {
                    self.statusColor = 'L30302-status-normal';
                }
                else {
                    self.statusColor = 'L30302-status-wait';
                }
            }
            else {
                self.statusColor = self.getStatusColor(self.visitor.purposeCode, self.visitor.statusCode);
            }
        }
        else {
            self.statusColor = 'L30302-status-wait';
        }

        self.update();
    };

    ///

    /// プロパティ

    /**
     * 来店通知ID
     * @type {number}
     */
    self.id = 0;
    /**
     * チップNo
     * @type {number}
     */
    self.no = 1;
    /**
     * 店内エリアコード
     * @type {string}
     */
    self.areaCd = '';
    /**
     * ステータス背景色クラス名
     * @type {string}
     */
    self.statusColor = '';
    /**
     * 来店者情報
     * @type {Visitor}
     */
    self.visitor = {};
    /**
     * ステータス背景色変更タイマーID
     * @type {number}
     */
    self.statusColorTimer = undefined;
    /**
     * 自動呈茶指示タイマーID
     * @type {number}
     */
    self.teaServingTimer = undefined;
    /**
     * チップ背景色クラス名
     * @type {string}
     */
    self.chipColor = '';
    /**
     * 受付時間表示
     * @type {string}
     */
    self.inTime = '';
    /**
     * 引き渡し予定時間表示
     * @type {string}
     */
    self.outTime = '';

    ///

    // プロパティ設定
    self.id = opts.rttid;       // 来店通知ID
    self.no = opts.chipno;      // チップNo
    self.areaCd = opts.areacd;  // エリアコード
    self.areaKb = self.app.areas[opts.areacd].category; // エリア区分
    self.area = self.app.areas[opts.areacd];
    self.visitor = self.app.getVisitorInfo(self.id, self.no);
    // チップ背景色
    if (self.visitor.chipType == '1') {
        self.chipColor = 'L3-Chip-Color-Normal';
    }
    else if (self.visitor.chipType == '2') {
        self.chipColor = 'L3-Chip-Color-Child';
    }
    else {
        self.chipColor = 'L3-Chip-Color-Normal';
    }
    // 受付時間
    if (!L3Common.isNullOrEmpty(self.visitor.entryDate)) {
        self.inTime = L3Common.formatDate(
                L3Common.toDateFromCSStr(self.visitor.entryDate), 'hh:mm');
    }
    else {
        self.inTime = '--:--';
    }
    // 退店予定時間
    self.outTime = '--:--';
    // 外出エリアは戻り時間
    if (self.areaKb == '03') {
        if (!L3Common.isNullOrEmpty(self.visitor.outsideDate) && self.visitor.uketukeStatus == '30' && self.visitor.kbOutsideDate == '2') {
           self.outTime = self.cnvOutDispTime(self.visitor.outsideDate);
        }
    }
    else {
        // 外出エリア以外は引渡し時間
        if (self.visitor.uketukeStatus == '30') {
            if (!L3Common.isNullOrEmpty(self.visitor.outsideDate) && self.visitor.kbOutsideDate == '1'){
                self.outTime = self.cnvOutDispTime(self.visitor.outsideDate);
            }else if(!L3Common.isNullOrEmpty(self.visitor.hkDate)){
                self.outTime = self.cnvOutDispTime(self.visitor.hkDate);
            }
        } else if(!L3Common.isNullOrEmpty(self.visitor.hkDate)){
            self.outTime = self.cnvOutDispTime(self.visitor.hkDate);
        }
    }

    // チップ背景色
    if (self.visitor.chipType == '1') {
        self.chipColor = 'L3-Chip-Color-Normal';
    }
    else if (self.visitor.chipType == '2') {
        self.chipColor = 'L3-Chip-Color-Child';
    }

    /// イベントハンドラ

    /**
     * ドラッグ開始イベントハンドラ
     */
    self._onDragStart = function(e) {
        //e.preventUpdate = true;

        if (self.visitor.isAlert) {
            e.currentTarget.classList.add('reset');
        }
        e.currentTarget.style.opacity = '0.5';

        self.app.setDragging(true);
        // 有効とする操作を指定
        e.dataTransfer.effectAllowed = 'move'
        var data = {
            type: 'visitor',
            areaCd: self.areaCd,
            rttId: self.id,
            chipNo: self.visitor.chipNo,
            chipType: self.visitor.chipType,
            cstmr: self.visitor.cstmrId,
            idVehicle: self.visitor.idVehicle,
            nousya: false,
            kbRchip: self.visitor.chipType,
            tableNo: self.visitor.tableNo
        }
        // IEだと"text/plain"を指定すると例外が発生する
        //e.dataTransfer.setData("text/plain", JSON.stringify(data));
        e.dataTransfer.setData('text', JSON.stringify(data));
        e.stopPropagation();
        //e.preventDefault();
        data = null;

        return true;
    }

    /**
     * ドラッグ終了イベントハンドラ
     */
    self._onDragEnd = function(e) {
        //e.preventUpdate = true;

        e.currentTarget.style.opacity = '1';
        if (self.visitor.isAlert) {
            e.currentTarget.classList.remove('reset');
        }

        self.app.setDragging(false);
    }

    /**
     * ドラッグエンターイベントハンドラ
     */
    self._onDragEnter = function(e) {
        e.preventUpdate = true;

        if (e.dataTransfer.effectAllowed == 'link') {
            e.stopPropagation();
            e.preventDefault();
        }
        else if (e.dataTransfer.effectAllowed == 'move') {
            return false;
        }
        else {
            return true;
        }
    }

    /**
     * ドロップイベントハンドラ
     */
    self._onDrop = function(e) {
        e.preventUpdate = true;

        // データ取得
        var text = e.dataTransfer.getData('text');
        // テキスト形式のデータをパース
        var data = JSON.parse(text);

        // SCチップからのドロップを判定
        if ('scId' in data) {
            var arg = {
                rttId: self.id,
                scId: data.scId,
                scName: data.scName
            };
            self.app.ev.trigger('BindStaff', arg);
            arg = null;
        }
        text = null;
        data = null;

        // イベント処理を終了し親の要素に処理を渡さない
        return false;
    };

    /**
     * クリックイベントハンドラ
     */
    self._onclick = function(e) {
        e.preventUpdate = true;

        var arg = {
            rttId: self.id,
            chipNo: self.no
        }
        // お客様詳細ポップアップ
        self.app.ev.trigger('PopupVisitorDetail', arg);
        arg = null;
    }

    /**
     * ステータス表示クリックイベントハンドラ
     */
    self._onStatusClick = function(e) {
        e.preventUpdate = true;

        var todo = '0';
        if (self.visitor.isIncomplete) {
           todo = '1';
        }
        self.app.ev.trigger('SetTodoStatus',
        {
            rttId: self.id,
            category: todo
        });
        e.preventDefault();
        e.stopPropagation();
        return false;
    }

    /**
     * 更新イベント
     */
    self.on('update', function() {
        self.showTable = self.app.areas[self.areaCd].seatAvailableCategory != '0';
        self.visitor = self.app.getVisitorInfo(self.id, self.no);

        // フォントサイズ
        if (self.visitor.same == '1' || self.visitor.newFlag == '1') {
           self.rowFontSize = 'L30302-name-display-normal'
        }
        else {
           self.rowFontSize = 'L30302-name-display-small'
        }

        // 作業ステータス設定
        if (!L3Common.isNullOrEmpty(self.visitor.purposeCode)) {
            self.statusColor = self.getStatusColor(self.visitor.purposeCode);
            if (self.statusColorTimer != undefined || self.statusColorTimer != null) {
                window.clearInterval(self.statusColorTimer);
            }
            self.statusColorTimer = window.setInterval(function() {
                var newStatus = self.getStatusColor(self.visitor.purposeCode);
                if (newStatus != self.statusColor) {
                    self.statusColor = newStatus;
                    self.update();
                }
                newStatus = null;
            }, 1000);
        }
        else {
            self.statusColor = 'L30302-status-complete';
        }
    });

    /**
     * チップ更新
     */
    self.onUpdateChip = function(arg) {
        if (self.id == arg.rttId && self.no == arg.chipNo) {
            self.refresh();
        }
    };
    self.app.ev.on('UpdateChip', self.onUpdateChip);

    self.on('unmount', function() {
        self.app.ev.off('UpdateChip', self.onUpdateChip);

        self.id = null;
        self.no = null;
        self.areaCd = null;
        self.statusColor = null;
        self.visitor = null;
        self.teaServingTimer = null;
        self.chipColor = null;
        self.inTime = null;
        self.outTime = null;

        delete self.getStatusColor;
        delete self.updateAlertStatus;

        delete self._onDragStart;
        delete self._onDragEnter
        delete self._onDragEnd
        delete self._onDrop;
        delete self._onclick;
        delete self._onStatusClick;
    });

    ///

    self.updateAlertStatus();
    if (!L3Common.isNullOrEmpty(self.visitor.purposeCode)) {
        self.statusColor = self.getStatusColor(self.visitor.purposeCode);
    }
    else {
        self.statusColor = 'L30302-status-complete';
    }
    </script>
</chip>
