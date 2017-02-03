<common-area>
    <!-- 汎用エリア -->
    <style>
      :scope {
      box-sizing: border-box;
      display: block;
      }
      /* 汎用エリア */
      .L30302-area {
      align-items: center;
      border-radius: 5px;
      display: flex;
      flex-direction: column;
      float: none;
      height: 100%;
      margin: 5px;
      position: relative;
      width: auto;
      }
      /* タイトルバー */
      .L30302-title-area {
      background: -ms-linear-gradient(top, #000, #303030, #000);
      border-radius: 5px;
      color: white;
      flex-shrink: 0;
      float: none;
      height: 42px;
      margin: 0 auto;
      padding: 5px;
      position: relative;
      text-align: center;
      vertical-align: middle;
      width: 100%;
      z-index: 0;
      }
      .L30302-title-color-green {
          background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
          background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
          background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
          background-image: -moz-linear-gradient( -90deg, rgb(4,88,4) 0%, rgb(2,70,2) 12%, rgb(0,51,0) 100%);
          background-image: -webkit-linear-gradient( -90deg, rgb(4,88,4) 0%, rgb(2,70,2) 12%, rgb(0,51,0) 100%);
          background-image: -ms-linear-gradient( -90deg, rgb(4,88,4) 0%, rgb(2,70,2) 12%, rgb(0,51,0) 100%);
      }
      .L30302-title-color-black {
          background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
          background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
          background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
          background-image: -moz-linear-gradient( -90deg, rgb(95,95,95) 0%, rgb(63,63,63) 12%, rgb(30,30,30) 100%);
          background-image: -webkit-linear-gradient( -90deg, rgb(95,95,95) 0%, rgb(63,63,63) 12%, rgb(30,30,30) 100%);
          background-image: -ms-linear-gradient( -90deg, rgb(95,95,95) 0%, rgb(63,63,63) 12%, rgb(30,30,30) 100%);
      }
      .L30302-back-gray {
          border-style: solid;
          border-width: 2px;
          border-color: rgba(255, 255, 255, 0.3);
          background-image: -moz-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
          background-image: -webkit-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
          background-image: -ms-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
      }
      .L30302-back-black {
          border-style: solid;
          border-width: 2px;
          border-color: rgba(255, 255, 255, 0.3);
          background-image: -moz-linear-gradient( 90deg, rgba(95,95,95,0.1) 0%, rgba(152,152,152,0.1) 45%, rgba(208,208,208,0.1) 70%);
          background-image: -webkit-linear-gradient( 90deg, rgba(95,95,95,0.1) 0%, rgba(152,152,152,0.1) 45%, rgba(208,208,208,0.1) 70%);
          background-image: -ms-linear-gradient( 90deg, rgba(95,95,95,0.1) 0%, rgba(152,152,152,0.1) 45%, rgba(208,208,208,0.1) 70%);
      }
      /* カメラアイコン */
      .L30302-camera {
          <!--青のビデオアイコン-->
          border-style: solid;
          border-width: 1px;
          border-color: rgb(0, 59, 79);
          background-image: -moz-linear-gradient( 90deg, rgba(75,116,185, 0.75) 0%, rgba(0,79,162, 0.75) 11%, rgba(0,91,170, 0.75) 36%, rgba(0,104,179, 0.75) 91%);
          background-image: -webkit-linear-gradient( 90deg, rgba(75,116,185, 0.75) 0%, rgba(0,79,162, 0.75) 11%, rgba(0,91,170, 0.75) 36%, rgba(0,104,179, 0.75) 91%);
          background-image: -ms-linear-gradient( 90deg, rgba(75,116,185, 0.75) 0%, rgba(0,79,162, 0.75) 11%, rgba(0,91,170, 0.75) 36%, rgba(0,104,179, 0.75) 91%);
          box-shadow: 0px 1px 2px 0px rgba(0, 0, 0, 1),inset 0px 1px 0px 0px rgba(255, 255, 255, 0.81);
          <!--黒のビデオアイコン-->
          <!--background: #235081;-->
          border-radius: 5px;
          color: white;
          display: inline-block;
          float: left;
          font-size: 18px;
          height: 30px;
          left: 0;
          margin: 0;
          padding: 6px;
          position: relative;
          text-align: center;
          z-index: 2;
    }
    .L30302-camera-img {
        height: 100%;
        width: 100%;
    }
    /* 情報アイコン */
    .L30302-icons {
      <!--border-color: white;-->
        border-radius: 50%;
      <!--border-style: solid;
      border-width: 2px;-->
      <!--background:url("/Image/SC9L30302/RedCircle1.png");-->
      <!--color: white;
      display: inline-block;-->
      font-size: 12px;
        height: 19px;
        margin: 0 5px 0 5px;
        padding: 1px;
        top: -5px;
        right: -6px;
        position: absolute;
        vertical-align: middle;
        width: 20px;
        z-index: 2;
        background-color:#bf1512;
        cursor:default;
    }
    /* エリア名称 */
    .L30302-title {
        float: none;
        font-size: 18px;
        left: 0;
        margin: auto;
      padding:3px; 
        position: absolute;
        right: 0;
        vertical-align: middle;
        width: auto;
        height: 100%;
        z-index: 1;
        cursor:default;
    }
    /* 空き/キャパシティ */
    .L30302-count {
      border-style: solid;
      border-width: 1px;
      border-color: rgb(0, 0, 0);
      border-radius: 3px;
      background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
      background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
      background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
      background-image: -moz-linear-gradient( 90deg, rgba(128,128,128,0.5) 0%, rgba(255,255,255,0.5) 100%);
      background-image: -webkit-linear-gradient( 90deg, rgba(128,128,128,0.5) 0%, rgba(255,255,255,0.3) 100%);
      background-image: -ms-linear-gradient( 90deg, rgba(128,128,128,0.5) 0%, rgba(255,255,255,0.5) 100%);
      box-shadow: 0px 0px 1px 1px rgba(255, 255, 255, 0.6),inset 0px 2px 3px 0px rgba(0, 0, 0, 0.4);
        -ms-user-select: none;
      <!--background: #808080;-->
      <!--border-radius: 5px;-->
        color: white;
        cursor: pointer;
        display: inline-block;
        float: right;
      font-size: 18px;
        margin: 0;
      padding: 2px;
        position: relative;
        text-align: center;
        z-index: 2;
      width:50px;
      height:30px;
    }
    /* 満席 */
    .L30302-manseki {
        background: red;
        border-color: white;
        border-style: solid;
        border-width: 2px;
        padding: 2px;
    }
    /* お客様チップ表示エリア */
    .L30302-wrap {
        height: auto;
        margin: 0;
        padding: 0;
        overflow: hidden;
        width: 100%;
    }
    .L30302-chip-area {
        box-sizing: border-box;
        float: none;
        height: 100%;
        margin: 0;
        padding: 0;
        overflow: hidden;
        position: relative;
    }
    .L30302-chip-area-inner {
        height: 100%;
        margin: 0;
        overflow-y: scroll;
        padding: 0;
        position: relative;
    }
    /* お客様チップ + お客様位置チップ */
    .L30302-visitor {
        float: left;
        height: auto;
        margin: 0;
    }
    /* スクロールボタン */
    .L30302-scroll-up,
    .L30302-scroll-down
    {
        color: white;
        float: none;
        height: 16px;
        padding: 0;
        text-align: center;
        width: 100%;
    }
    /* スクロールボタンの画像 */
    .L30302-scroll-image {
        height: 20px;
        width: auto;
    }
    .L30302-scroll-image-up {
    }
    .L30302-scroll-image-down {
        -moz-transform: rotate(180deg);
        -ms-transform: rotate(180deg);
        -webkit-transform: rotate(180deg);
        transform: rotate(180deg);
    }
    </style>

    <div class="L3-Size-Max L30302-block L30302-area L3-Drop-Shadow {backColor}"
        ondrop="{_onDrop}" ondragenter="{_onDragEnter}"
        ondragover="{_onDragEnter}" ondragleave="{_onDragLeave}"
        style="max-height: {maxHeight}px;">
        <!-- Loading -->
        <div class="L30302-divLoadingIcon" show="{isLoading}">
            <img class="L30302-imgLoadingIcon" src="Image/LoadingIcon.png" />
        </div>
        <!-- タイトル -->
        <div class="L30302-block L30302-title-area L3-Drop-Shadow {titleColor}">
            <!-- カメラアイコン -->
            <div class="L30302-camera L3-Drop-Shadow" show="{area.cameraCd != ''}"
                onclick="{_onClickCamera}">
                <img class="L30302-camera-img L3-Size-Max" src="{app.pathPrefix}/image/Camera2.png" />
            </div>
            <!-- バッジ -->
            <div show="{alertCount > 0}" style="float: left; height: auto; width:48px; position: relative;">
                <img style="height: 32px; width: 32px;" src="Image/Info1.png"/>
                <div class="L3-Drop-Shadow L30302-icons">
                    <span>{alertCount}</span>
                </div>
            </div>
            <!-- エリア名称 -->
            <div class="L30302-title">{name}</div>
            <!-- 空き情報 -->
            <div show="{area.kbManseki == '1'}" class="L3-Drop-Shadow L30302-count L30302-manseki"
                onclick="{_onClickCount}">
                {seatStatus}
            </div>
            <div show="{area.kbManseki == '0' && (area.seatAvailableCategory != '0')}"
                class="L30302-count L3-Drop-Shadow" onclick="{_onClickCount}">
                <!-- 空き席数のみの表示 -->
                <span if="{area.seatAvailableCategory != '0'}">
                    {seatStatus}
                </span>
            </div>
        </div>
        <!-- 上スクロールボタン -->
        <div class="L30302-scroll-up"
            disable="{!isScrollUp}"
            onclick="{_onClickUp}"
            onmousedown="{_onMouseDownUp}"
            onmouseup="{_onMouseUpUp}"
            onmouseleave="{_onMouseLeaveUp}">
            <img class="L30302-scroll-image L30302-scroll-image-up" show="{isScrollUp}"
                src="image/UpArrow1.png" draggable="false" />
        </div>
        <!-- お客様チップ表示エリア -->
        <div class="L30302-block L30302-chip-area" style="width: {visitorWidth}px;">
            <div id="L30302-chip-scroll-{area.areaCd}" class="L30302-block L30302-chip-area-inner" style="width: {visitorWidth + 17}px;"
                 onscroll="{onScroll}">
                <div class="L30302-block L30302-visitor" each="{visitors}">
                    <div if="{teaRequire == '1' || teaServing == '0' || area.category == '02' || area.category == '03'}">
                        <chip rttId="{id}" chipno="{chipNo}" idVehicle="{idVehicle}" areaCd="{parent.areaCd}"></chip>
                    </div>
                    <div if="{teaRequire == '0' && teaServing == '1' && parent.area.category != '02' && parent.area.category != '03'}">
                        <large-chip rttId="{id}" chipno="{chipNo}" idVehicle="{idVehicle}" areaCd="{parent.areaCd}"></large-chip>
                    </div>
                </div>
            </div>
        </div>
        <!-- 下スクロール -->
        <div class="L30302-scroll-down"
            disable="{!isScrollDown}"
            onclick="{_onClickDown}"
            onmousedown="{_onMouseDownDown}"
            onmouseup="{_onMouseUpDown}"
            onmouseleave="{_onMouseLeaveDown}">
            <img class="L30302-scroll-image L30302-scroll-image-down" show="{isScrollDown}"
                src="image/UpArrow1.png" draggable="false" />
        </div>
    </div>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    
    /**
     * スクロール行
     * @constructor
     */
    var ScrollRow = function() {
        /**
         * 行に含まれる来店者情報
         * @type {Array.<Visitor>}
         */
        this.chips = [];
        /**
         * 行が占有する高さ
         * @type {number}
         */
        this.height = 1;
    };
    
    /// プロパティ
    /**
     * 表示行単位データ
     * @type {Array.<ScrollRow>}
     */
    self.rows = [];
    /**
     * 表示行数
     * @type {number}
     */
    self.rowNums = 2;
    /**
     * スクロールボタン表示フラグ
     * @type {bool}
     */
    self.isScrollUp = false;
    self.isScrollDown = false;
    /**
     * スクロール最終位置
     * @type {number}
     */
    self.lastIndex = 0;
    /**
     * 席情報
     */
    self.seatStatus = '';
    ///
    
    /**
     * 内部処理関数
     */
    
    /**
     * 表示可能行数よりも行が多い場合のみスクロールボタンを表示
     * @param {Array.<ScrollRow>} rows - 表示行単位データ
     * @param {number} rowNum - 表示行数
     * @return {bool} - スクロールボタン有効フラグ
     */
    self.getScroll = function(rows, rowNum) {
        return rowNum < rows.reduce(function (p, c) {
            return p + c.height;
        }, 0);
    }
    
    /**
     * 上スクロールボタンの表示判定
     */
    self.getScrollUp = function() {
        var cur = $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop();
        if (cur == null)
            return false;
        else 
            return cur != 0;
    };
    
    /**
     * 下スクロールボタンの表示判定
     */
    self.getScrollDown = function() {
        var elm = $('#L30302-chip-scroll-' + self.area.areaCd);
        if (elm == null || elm.get(0) == null) {
            self.visitors = self.area.visitors;
            self.rows = self.initScrollIndex(self.visitors);
            return self.getScroll(self.rows, self.rowNums);
        }
        else {
            return elm.get(0).scrollHeight != elm.get(0).clientHeight + elm.scrollTop();
        }
    };
    
    /**
     * 席情報表示内容を取得
     * @return {string}
     */
    self.getSeatStatus = function() {
        if (self.area.kbManseki == '1') {
            return  '満席';
        }
    
        switch(self.area.seatAvailableCategory) {
            case '0':
                return '';
            case '1':
            case '2':
                return parseInt(self.area.max) - parseInt(self.area.count);
        }
    }
   
    /**
     * エリア内の警告数を取得
     */
    self.countAlert = function() {
        return self.area.visitors.reduce(function(p, c, index, array) {
            // 来店,外出中は呈茶はカウントしない
            if (c.teaServing == 1 && ( self.category != '02' && self.category !='03')) {
                return p + 1;
            }
            else if (!L3Common.isNullOrEmpty(c.hkDate)) {
                var now = new Date();
                var deadline = new Date(parseInt(c.hkDate.replace('/Date(', '').replace(')/',''), 10));
    
                if (now.getTime() >= deadline.getTime() - 1000 * 60 * app.delayAlertTime) {
                    return p + 1;
                }
                else {
                    return p;
                }
            }
            else {
                return p;
            }
        }, 0);
    }
    
    /**
     * チップの縦方向占有セル数を計算
     */
    self._getHeight = function(visitor) {
        //var now = new Date();
        //var next = new Date(parseInt(visitor.nextTeicyaDate.replace('/Date(', '').replace(')/',''), 10));
        if (self.area.category == '02' || self.area.category == '03') {
            return 1;
        }
        else {
            return visitor.teaServing == '1' &&
                visitor.teaRequire == '0' ? 2 : 1;
        }
    };
    
    self._toScrollRow = function(array) {
        var obj = new ScrollRow();
        obj.chips = array;
        obj.height = self._getHeight(array[0]);
        return obj;
    };
    
    /**
     * スクロール用インデックスを初期化
     * @param {Array.<Visitor>} visitors - 来店者情報リスト
     */
    self.initScrollIndex = function(visitors) {
        var result = [];
        var row = [];
        $.each(visitors, function (elm, index, array) {
            // 挿入するチップの高さ
            var h = self._getHeight(elm);
            // 現在の行の許容量を計算
            var maxChip = 0;
            if (row[0] != null) {
                maxChip = self._getHeight(row[0]) * self.area.columnSpan;
            }
            else {
                maxChip = h * self.area.columnSpan;
            }
            // 現在の使用セル数を取得
            var cells = row.reduce(function (p, t) {
                return p + self._getHeight(t);
            }, 0);
            // 現在の行に取り出したチップを入れれるか判定
            if (cells + h > maxChip) {
                result.push(self._toScrollRow(row));
                row = [];
            }
            row.push(elm);
        });
        if (row.length > 0) {
            result.push(self._toScrollRow(row));
        }
        return result;
    };
    
    /**
     * スクロールボタンの表示フラグを更新
     */
    self.updateScroll = function() {
        var updateFlg = false;
        var newUp = self.getScrollUp();
        if (self.isScrollUp != newUp)
        {
            updateFlg = true;
            self.isScrollUp = newUp;
        }
        var newDown = self.getScrollDown();
        if (self.isScrollDown != newDown)
        {
            updateFlg = true;
            self.isScrollDown = newDown;
        }
        if (updateFlg) {
            self.update();
        }
        return updateFlg;
    };
    
    self.nextTimer = null;
    
    self._comp0 = function (a, b) {
        var aDate = L3Common.toDateFromCSStr(a.entryDate);
        var bDate = L3Common.toDateFromCSStr(b.entryDate);
        // 受付日時で並び替え
        if (aDate.getTime() > bDate.getTime()) {
            return -1;
        }
        else if (aDate.getTime() < bDate.getTime()) {
            return 1;
        }
        else {
            // メインチップを先頭に並び替え
            if (a.chipType == '1' && b.chipType == '2') {
                return -1;
            }
            else if (a.chipType == '2' && b.chipType == '1') {
                return 1;
            }
            else {
    
                // チップ番号で並び替え
                return a.chipNo - b.chipNO;
            }
        }

    };
    
    // 呈茶指示のあるものを先頭に並び替え
    self._comp = function (a, b) {
        if (a.teaServing == '1' && b.teaServing == '0') {
            return -1;
        }
        else if (a.teaServing == '0' && b.teaServing == '1') {
            return 1;
        }
        else if (a.teaServing == '1' && b.teaServing == '1') {
            var aDate = L3Common.toDateFromCSStr(a.nextTeicyaDate);
            var bDate = L3Common.toDateFromCSStr(b.nextTeicyaDate);
            if (aDate.getTime() < bDate.getTime()) {
                return -1;
            }
            else if (aDate.getTime() > bDate.getTime()) {
                return 1;
            }
            else {
                return self._comp0(a, b);
            }
        }
        else
        {
            return self._comp0(a, b);
        }
    };
    
    self._filterTeaServ = function(e, i, a) {
        return e.teaServing == '1';
    };
    
    self._filterNotTeaServ = function(e, i, a) {
        return e.teaServing == '0';
    };
    
    ///
    
    // optsからメンバー変数に値を格納
    if (L3Common.isNullOrEmpty(opts.tarea) || opts.tarea == '')
        return;
    self.areaCd = opts.tarea;
    self.category = opts.category;   // 店内エリア区分:店内エリアのコード値
    self.area = self.app.areas[self.areaCd];
    self.name = self.area.name;
    self.maxHeight = 490 * self.area.rowSpan + (self.area.rowSpan - 1) * 10;
    
    // タイトル背景色設定
    switch(self.area.category) {
        case '01':
            // 汎用エリア
            self.backColor = 'L30302-back-gray';
            self.titleColor = 'L30302-title-color-black';
            break;
        case '02':
            // 受付済
            self.backColor = 'L30302-back-black';
            self.titleColor = 'L30302-title-color-green';
            break;
        case '03':
            // 外出中
            self.backColor = 'L30302-back-gray';
            self.titleColor = 'L30302-title-color-black';
            break;
        default:
            // その他
            self.backColor = 'L30302-back-gray';
            self.titleColor = 'L30302-title-color-black';
        break;
    }
    
    // エリア内に表示する行数
    if (self.area.category != '02' &&
        self.area.category != '03') {
        self.rowNums = self.area.rowSpan * 2 + Math.max(0, (self.area.rowSpan - 2));
    }
    else {
        self.rowNums = 3;
        self.columnSpan = 1;
    }
    
    // 各チップのサイズ(%)
    self.visitorWidth = 310 * self.area.columnSpan;
    // スクロールボタン表示
    self.isScrollUp = self.getScrollUp();
    self.isScrollDown = self.getScrollDown();
    
    /**
     * イベントハンドラ
     */
    
    /**
     * スクロールイベント
     */
    self.onScroll = function(e) {
        e.preventUpdate = !self.updateScroll();
    };
    
    /**
     * ドロップイベント
     */
    self._onDrop = function(e) {
        e.preventUpdate = true;
    
        if (self.isLoading) {
            e.dataTransfer.dropEffect = 'none';
            return;
        }
    
        var data = JSON.parse(e.dataTransfer.getData('text'));
    
        if ('rttId' in data) {
            var result = null;
            for (var i = 0; i < self.visitors.length; i++) {
                // 自分自身と統合しないようにするため、チップNoは不一致のものを検索
                if (self.visitors[i].id == data.rttId &&
                    self.visitors[i].chipNo != data.chipNo) {
                    result = self.visitors[i];
                }
            }
    
            var arg = {
                id: data.rttId,
                chipNo: data.chipNo,
                chipType: data.chipType,
                prev: data.areaCd,
                next: self.areaCd,
                tsiji: (self.app.areas[data.areaCd].category == '02' || self.app.areas[data.areaCd].category == '03') &&
                       (self.app.areas[self.areaCd].category != '02' && self.app.areas[self.areaCd].category != '03')
            };
    
            if (!L3Common.isNullOrEmpty(result)) {
                // 同一来店のチップが存在する場合は合流する
                self.app.ev.trigger('CombineVisitor', arg);
            }
            else {
                self.app.ev.trigger('MoveVisitor', arg);
            }
            arg = null;
            result = null;
        }
    });

    // 来店と外出エリアはサーバーの並び替えを正とする
    if ((self.area.category != '02') && (self.area.category != '03')){
       self.visitors.sort(self._comp);
    }
    // 行単位にデータを整理(呈茶指示フラグが変更される可能性がある為毎回実行する)
    self.rows = self.initScrollIndex(self.visitors);
    // エリア内の警告数
    self.alertCount = self.countAlert();
    // 空き席情報更新
    self.seatStatus = self.getSeatStatus();
    // スクロール
    self.updateScroll();
    // 再描画
    self.update();
};

///

// optsからメンバー変数に値を格納
if (L3Common.isNullOrEmpty(opts.tarea) || opts.tarea == '')
    return;
self.areaCd = opts.tarea;
self.category = opts.category;   // 店内エリア区分:店内エリアのコード値
self.area = self.app.areas[self.areaCd];
self.name = self.area.name;
self.maxHeight = 490 * self.area.rowSpan + (self.area.rowSpan - 1) * 10;
self.isLoading = self.area.isLoading;

// タイトル背景色設定
switch(self.area.category) {
    case '01':
        // 汎用エリア
        self.backColor = 'L30302-back-gray';
        self.titleColor = 'L30302-title-color-black';
        break;
    case '02':
        // 受付済
        self.backColor = 'L30302-back-black';
        self.titleColor = 'L30302-title-color-green';
        break;
    case '03':
        // 外出中
        self.backColor = 'L30302-back-gray';
        self.titleColor = 'L30302-title-color-black';
        break;
    default:
        // その他
        self.backColor = 'L30302-back-gray';
        self.titleColor = 'L30302-title-color-black';
    break;
}

// エリア内に表示する行数
if (self.area.category != '02' &&
    self.area.category != '03') {
    self.rowNums = self.area.rowSpan * 2 + Math.max(0, (self.area.rowSpan - 2));
}
else {
    self.rowNums = 3;
    self.columnSpan = 1;
}

// 各チップのサイズ(%)
self.visitorWidth = 310 * self.area.columnSpan;
// スクロールボタン表示
self.isScrollUp = self.getScrollUp();
self.isScrollDown = self.getScrollDown();

// 再描画
self.refresh();

/**
 * イベントハンドラ
 */

self.onScroll = function(e) {
    self.updateScroll();
};

self.on('updated', function(e) {
    self.updateScroll();
});

/**
 * ドロップイベント
 */
self._onDrop = function(eventArg) {
    eventArg.preventUpdate = true;

    if (self.isLoading) {
        eventArg.dataTransfer.dropEffect = 'none';
        return;
    }
}
    
    /**
     * ドラッグへの対応
     */
    self._onDragEnter = function(e) {
        e.preventUpdate = true;
    
        if (e.dataTransfer.effectAllowed == 'move') {
            e.dataTransfer.dropEffect = 'move';
            e.preventDefault();
            return false;
        }
        else if (e.dataTransfer.effectAllowed == 'link') {
            e.dataTransfer.dropEffect = 'none';
            return false;
        }
        else {
            return true;
        }
    }
    
    /**
     * ドラッグ領域から外れた
     */
    self._onDragLeave = function(e) {
        e.preventUpdate = true;
        e.preventDefault();
    }
    
    self.scrollUpTimer = null;
    /**
    * 上スクロールボタンクリック
    */
    self._onClickUp = function(e) {
        e.preventUpdate = true;
        self._scrollUp();
    };
    self._onMouseDownUp = function(e) {
        e.preventUpdate = true;
        self.scrollUpTimer = setInterval(function() {
            self._scrollUp();
        }, 250);
    }
    self._onMouseUpUp = function(e) {
        e.preventUpdate = true;
        clearInterval(self.scrollUpTimer);
    };
    self._onMouseLeaveUp = function(e) {
        e.preventUpdate = true;
        clearInterval(self.scrollUpTimer);
    };
    
    self._scrollUp = function() {
        var cur = $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop();
        $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop(cur - 60);
    }
    
    self.scrollDownTimer = null;
    /**
     * 下スクロールボタンクリック
     */
    self._onClickDown = function(e) {
        e.preventUpdate = true;
        self._scrollDown();
    };
    self._onMouseDownDown = function(e) {
        e.preventUpdate = true;
        self.scrollDownTimer = setInterval(function() {
            self._scrollDown();
        }, 250);
    };
    self._onMouseUpDown = function(e) {
        e.preventUpdate = true;
        clearInterval(self.scrollDownTimer);
    };
    self._onMouseLeaveDown = function(e) {
        e.preventUpdate = true;
        clearInterval(self.scrollDownTimer);
    };
    
    self._scrollDown = function() {
        var cur = $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop();
        $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop(cur + 60);
    }
    
    /**
     * 空き情報領域クリック
     */
    self._onClickCount = function(e) {
        e.preventUpdate = true;
    
        var data = {
            areaCd: self.areaCd,
            kbManseki : self.area.kbManseki == '0' ? '1' : '0'
        };
        self.app.ev.trigger('AreaDetailPopup', data);
        self.update();
        var data = null;
    };
    
    /**
     * カメラアイコンクリック
     */
    self._onClickCamera = function(e) {
        e.preventUpdate = true;
    
        var data = {
            areaCd: self.areaCd
        };
        self.app.ev.on('CameraPopup', data);
        var data = null;
    };
    
    /**
     * エリア単位更新
     */
    self.onUpdateArea = function(updateAreaCd) {
        if (updateAreaCd == self.areaCd) {
            self.area = self.app.areas[self.areaCd];
            self.update();
            $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop(0);
            self.update();
        }
    };
    self.app.ev.on('UpdateArea', self.onUpdateArea);

    /**
     * 初期化時イベント
     */
    self.on('mount', function() {
        self.isLoading = self.area.isLoading;
        // 来店客情報更新
        self.visitors = self.area.visitors.sort(self._comp);
        self.updateScroll();
    });
    
    /**
     * 更新時イベント
     */
    self.on('update', function() {
        if (L3Common.isNullOrEmpty(self.isLoading)) {
            self.isLoading = false;
        } else {
            self.isLoading = self.area.isLoading;
        }
    
        self.visitors = self.area.visitors;
        // 自動呈茶指示
        var now = new Date();
        self.visitors.forEach(function (visitor) {
            if (visitor.teaRequire == '0') {
                if (!L3Common.isNullOrEmpty(visitor.nextTeicyaDate)) {
                    var nt = L3Common.toDateFromCSStr(visitor.nextTeicyaDate);
                    if (nt.getTime() < now.getTime()) {
                        visitor.teaServing = '1';
                    }
                    else if (self.nextTimer == null) {
                        self.nextTimer = setTimeout(function () {
                            if (visitor.teaServing != '1') {
                                visitor.teaServing = '1';
                                self.nextTimer = null;
                                self.update();
                            }
                        }, nt.getTime() - now.getTime());
                    }
                }
            }
        });
    
        // 来店客情報更新
        self.visitors = self.visitors.sort(self._comp);
        // エリア内の警告数
        self.alertCount = self.countAlert();
        // 行単位にデータを整理(呈茶指示フラグが変更される可能性がある為毎回実行する)
        //self.rows = self.initScrollIndex(self.visitors);
        // 空き席情報更新
        self.seatStatus = self.getSeatStatus();
        // スクロール
        self.updateScroll();
    });
    
    /**
     * 警告バッチ更新
     */
    self.onUpdateAlert = function() {
        self.alertCount = self.countAlert();
        self.update();
    };
    self.app.ev.on('UpdateAlert', self.onUpdateAlert);
    
    self.on('unmount', function () {
        delete self._onDragEnter;
        delete self._onDragLeave;
        delete self._onClickDown;
        delete self._onClickCamera;
        delete self._onClickCount;
        delete self._scrollUp;
        delete self._scrollDown;
    
        
        self.off('updated');
        self.app.ev.off('UpdateArea', self.onUpdateArea);
        self.app.ev.off('UpdateAlert', self.onUpdateAlert);
    
        delete self.visitorWidth;
        delete self.isScrollUp;
        delete self.isScrollDown;
        delete self.maxHeight;
        delete self.nextTimer;
        delete self.scrollUpTimer; 
        delete self.scrollDownTimer; 
    });
    ///
    </script>
</common-area>
