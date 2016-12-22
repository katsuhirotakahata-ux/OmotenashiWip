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
         background: linear-gradient(top, #339933, #000);
         background: -ms-linear-gradient(top, #339933, #000);
         background: -webkit-linear-gradient(top, #339933, #000);
     }
     .L30302-title-color-black {
         background: linear-gradient(top, #000, #303030, #000);
         background: -ms-linear-gradient(top, #000, #303030, #000);
         background: -webkit-linear-gradient(top, #000, #303030, #000);
     }
     .L30302-back-gray {
         background: #b3b3b3;
     }
     .L30302-back-black {
         background: linear-gradient(top, #646464, #7b7b7b, #363636);
         background: -ms-linear-gradient(top, #646464, #7b7b7b, #363636);
         background: -webkit-linear-gradient(top, #646464, #7b7b7b, #363636);
     }
     /* カメラアイコン */
     .L30302-camera {
         background: #235081;
         border-radius: 5px;
         color: white;
         display: inline-block;
         float: left;
         font-size: 18px;
         height: 100%;
         left: 0;
         margin: 0;
         padding: 4px;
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
         border-color: white;
         border-radius: 50%;
         border-style: solid;
         border-width: 2px;
         background-color: red;
         color: white;
         display: inline-block;
         font-size: 8px;
         height: 14px;
         margin: 0 5px 0 5px;
         padding: 0;
         top: -5px;
         right: 0;
         position: absolute;
         vertical-align: middle;
         width: 14px;
         z-index: 2;
     }
     /* エリア名称 */
     .L30302-title {
         float: none;
         font-size: 22px;
         left: 0;
         margin: auto;
         position: absolute;
         right: 0;
         vertical-align: middle;
         width: auto;
         height: 100%;
         z-index: 1;
     }
     /* 空き/キャパシティ */
     .L30302-count {
         -ms-user-select: none;
         background: #808080;
         border-radius: 5px;
         color: white;
         display: inline-block;
         float: right;
         font-size: 18px;
         margin: 0;
         padding: 4px;
         position: relative;
         text-align: center;
         z-index: 2;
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
     .L30302-loading {
         background-image: "image/LoadingIcon.png";
         background:
     }
     /* 画面ローディング */
     .L30302-divLoadingIcon {
         display: flex;
         flex-direction: row;
         left: 0px;
         top: 0px;
         width: 100%;
         height: 100%;
         position: absolute;
         z-index: 100;
         opacity: 0.6;
         background-color: black;
         -webkit-tap-highlight-color: #000000;
         border-radius: 5px;
         justify-content: center;
         align-items: center;
     }
     
     .L30302-imgLoadingIcon {
         animation: LoadingAnimation 2s linear infinite;
         flex: 0 0 auto;
         width: 75px;
         height: 75px;
     }
    </style>

    <div class="L3-Size-Max L30302-block L30302-area L3-Drop-Shadow {backColor}"
         ondrop="{_onDrop}" ondragenter="{_onDragEnter}"
         ondragover="{_onDragEnter}" ondragleave="{_onDragLeave}"
         style="max-height: {maxHeight}px;">
        <!-- Loading -->
        <div class="L30302-divLoadingIcon" if="{isLoading}">
            <img class="L30302-imgLoadingIcon" src="Image/LoadingIcon.png">
        </div>
        <!-- タイトル -->
        <div class="L30302-block L30302-title-area L3-Drop-Shadow {titleColor}">
            <!-- カメラアイコン -->
            <div class="L30302-camera L3-Drop-Shadow" if="{area.cameraCd != ''}"
                 onclick="{_onClickCamera}">
                <img class="L30302-camera-img L3-Size-Max" src="{app.pathPrefix}/image/Camera1.png">
            </div>
            <!-- バッジ -->
            <div if="{alertCount > 0}" style="float: left; height: auto; width:48px; position: relative;">
                <img style="height: 32px; width: 32px;" src="image/sc9l30302/Info1.png"/>
                <div class="L3-Drop-Shadow L30302-icons">
                    <span>{alertCount}</span>
                </div>
            </div>
            <!-- エリア名称 -->
            <div class="L30302-title">{name}</div>
            <!-- 空き情報 -->
            <div if="{area.kbManseki == '1'}" class="L3-Drop-Shadow L30302-count L30302-manseki"
                 onclick="{_onClickCount}">
                {seatStatus}
            </div>
            <div if="{area.kbManseki == '0' && (area.seatAvailableCategory == '1' || area.seatAvailableCategory == '2')}"
                 class="L30302-count L3-Drop-Shadow" onclick="{_onClickCount}">
                <!-- 空き席数のみの表示 -->
                <span if="{area.seatAvailableCategory == '1'}">
                    {seatStatus}
                </span>
                <!-- テーブル種別毎の空き席数の表示 -->
                <div if="{area.seatAvailableCategory == '2'}"
                     style="display: flex; flex-direction: column; padding: 0; margin: 0; width: auto; justify-content: space-around; height: 24px;">
                    <span each="{line in seatStatus.split('\n').slice(0, -1)}"
                          style="font-size: {30 / seatStatus.split('\n').length}px; flex: 0 0 auto;">
                        {line}
                    </span>
                </div>
            </div>
        </div>
        <!-- 上スクロールボタン -->
        <div class="L30302-scroll-up"
             disable="{!isScroll}"
             onclick="{_onClickUp}">
            <img class="L30302-scroll-image L30302-scroll-image-up" if="{isScroll}"
                 src="image/UpArrow1.png"></img>
        </div>
        <!-- お客様チップ表示エリア -->
        <div class="L30302-block L30302-chip-area" style="width: {visitorWidth}px;">
            <div id="L30302-chip-scroll-{area.areaCd}" class="L30302-block L30302-chip-area-inner" style="width: {visitorWidth + 17}px;">
                <div class="L30302-block L30302-visitor" each="{visitors}">
                    <div if="{teaRequire == '1' || teaServing == '0' || area.category == '02'|| area.category == '03'}">
                        <chip rttId="{id}" chipno="{chipNo}" areaCd="{parent.areaCd}"></chip>
                    </div>
                    <div if="{teaRequire == '0' && teaServing == '1' && area.category != '02' && area.category != '03'}">
                        <large-chip rttId="{id}" chipno="{chipNo}" areaCd="{parent.areaCd}"></large-chip>
                    </div>
                </div>
            </div>
        </div>
        <!-- 下スクロール -->
        <div class="L30302-scroll-down"
             disable="{!isScroll}"
             onclick="{_onClickDown}">
            <img class="L30302-scroll-image L30302-scroll-image-down" if="{isScroll}"
                 src="image/UpArrow1.png"></img>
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
     self.isScroll = false;
     /**
      * スクロール最終位置
      * @type {number}
      */
     self.lastIndex = 0;
     /**
      * スクロール位置
      */
     self.scrollIndex = 0;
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
                 return self.area.max - self.area.count;
             case '2':
                 var result = '';
                 for (var key in self.area.tableSeatInfo) {
                     var ti = self.area.tableSeatInfo[key];
                     result += key + ' x ' + ti + '\n';
                 }
                 return result;
         }
     }

     /**
      * スクロール時の最終インデックスを取得
      * @param {Array.<ScrollRow>} rows - 表示行単位データ
      * @param {number} rowNum - 表示行数
      * @return {number}
      */
     self.getLastIndex = function(rows, rowNum) {
         // 高さを集計
         var sum = function(array) {
             return array.reduce(function(p, c) {
                 return p + c.height;
             }, 0);
         };

         var result = 0;
         var dup = [].concat(rows);
         dup.some(function(elm, index, array) {
             var rest = array.slice(index + 1);
             var restSum = sum(rest);
             if (rowNum >= restSum + elm.height) {
                 // 残りの要素が表示範囲内に収まる場合
                 result = index;
                 return true;
             }
             else
                 return false;
         });
         return result;
     }

     /**
      * 表示対象チップを取得
      * @param {number} start - 開始行インデックス
      * @param {Array.<ScrollRow>} col - 行単位データリスト
      * @param {number} height - 対象エリアの表示可能行数
      * @return {Array.<Visitor>}
      */
     self.getDisplayChip = function(start, col, height) {
         if (col.length == 0)
             return [];

         var c = [];
         var rowNum = 0;
         var array = col.slice(start);
         array.forEach(function(row) {
             if(rowNum + row.height > height)
                 return c;

             row.chips.forEach(function(chip) {
                 c.push(chip);
             });
             rowNum += row.height;
         });
         return c;
     }

     /**
      * エリア内の警告数を取得
      */
     self.countAlert = function() {
         return self.area.visitors.reduce(function(p, c, index, array) {
             if (c.teaServing == 1) {
                 return p + 1;
             }
             else if (!L3Common.isNullOrEmpty(c.hkDate)) {
                 var now = new Date();
                 var deadline = new Date(parseInt(c.hkDate.replace("/Date(", "").replace(")/",""), 10));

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
      * スクロール用インデックスを初期化
      * @param {Array.<Visitor>} visitors - 来店者情報リスト
      */
     self.initScrollIndex = function(visitors) {
         var getHeight = function(visitor) {
             if (self.area.category == '02' || self.area.category == '03') {
                 return 1;
             }
             else {
                 return visitor.teaServing == '1' && visitor.teaRequire == '0' ? 2 : 1;
             }
         };

         var toScrollRow = function(array) {
             var obj = new ScrollRow();
             obj.chips = array;
             obj.height = getHeight(array[0]);
             return obj;
         };

         var result = [];
         var row = [];
         visitors.forEach(function (elm, index, array) {
             // 挿入するチップの高さ
             var h = getHeight(elm);
             // 現在の行の許容量を計算
             var maxChip = 0;
             if (row[013030206] != null) {
                 maxChip = getHeight(row[0]) * self.area.columnSpan;
             }
             else {
                 maxChip = h * self.area.columnSpan;
             }
             // 現在の使用セル数を取得
             var cells = row.reduce(function (p, t) {
                 return p + getHeight(t);
             }, 0);
             // 現在の行に取り出したチップを入れれるか判定
             if (cells + h > maxChip) {
                 result.push(toScrollRow(row));
                 row = [];
             }
             row.push(elm);
         });
         if (row.length > 0) {
             result.push(toScrollRow(row));
         }
         return result;
     };

     /**
      * データ更新・再描画
      */
     self.refresh = function() {
         self.visitors = self.area.visitors;

         // 自動呈茶指示
         var now = new Date();
         self.visitors.forEach(function (visitor) {
            if (visitor.teaRequire == '0') {
                 if (!L3Common.isNullOrEmpty(visitor.nextTeicyaDate)) {
                     var nt = new Date(parseInt(visitor.nextTeicyaDate.replace("/Date(", "").replace(")/",""), 10));
                     if (nt.getTime() < now.getTime()) {
                         visitor.teaServing = '1';
                     }
                     //else {
                     //    setTimeout(function () {
                     //        visitor.teaServing = '1';
                     //    }, nt.getTime() - now.getTime());
                     //}
                 }
            }
         });

         // 呈茶指示のあるものを先頭に並び替え
         var comp = function (a, b) {
             if (a.teaServing > b.teaServing) {
                 return -1;
             }
             else if (a.teaServing < b.teaServing) {
                 return 1;
             }
             else
             {
                 if (a.entryDate > b.entryDate) {
                     return -1;
                 }
                 else if (a.entryDate < b.entryDate) {
                     return 1;
                 }
                 else {
                     return 0;
                 }
             }
         };
         self.visitors.sort(comp);
         // 行単位にデータを整理(呈茶指示フラグが変更される可能性がある為毎回実行する)
         self.rows = self.initScrollIndex(self.visitors);
         // スクロールが必要か判定
         self.isScroll = self.getScroll(self.rows, self.rowNums);
         // 最終スクロールインデックスを取得
         self.lastIndex = self.getLastIndex(self.rows, self.rowNums);
         // 表示対象データを抽出
         self.chips = self.getDisplayChip(self.scrollIndex, self.rows, self.rowNums);
         // エリア内の警告数
         self.alertCount = self.countAlert();
         // 空き席情報更新
         self.seatStatus = self.getSeatStatus();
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

     // 店内エリアのみお客様位置チップを表示
     if (self.area.category == self.category)
         self.area.isStoreArea = true;
     else
         self.area.isStoreArea = false;

     // 再描画
     self.refresh();

     /**
      * イベントハンドラ
      */

     /**
      * ドロップイベント
      */
     self._onDrop = function(eventArg) {
         if (self.isLoading) {
             eventArg.dataTransfer.dropEffect = 'none';
             return;
         }

         var data = JSON.parse(eventArg.dataTransfer.getData('text'));
         if ('rttId' in data) {
             var result = self.visitors.find(function(elm) {
                 // 自分自身と統合しないようにするため、チップNoは不一致のものを検索
                 return elm.id == data.rttId && elm.chipNo != data.chipNo;
             });

             var arg = {
                 id: data.rttId,
                 chipNo: data.chipNo,
                 chipType: data.chipType,
                 prev: data.areaCd,
                 next: self.areaCd,
                 tsiji: (self.app.areas[data.areaCd].category == '02' ||
                         self.app.areas[data.areaCd].category == '03') &&
                        (self.app.areas[self.areaCd].category != '02' &&
                         self.app.areas[self.areaCd].category != '03')
             };

             if (!L3Common.isNullOrEmpty(result)) {
                 // 同一来店のチップが存在する場合は合流する
                 self.app.ev.trigger('CombineVisitor', arg);
             }
             else {
                 self.app.ev.trigger('MoveVisitor', arg);
             }
         }
     }

     /**
      * ドラッグへの対応
      */
     self._onDragEnter = function(e) {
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
         e.preventDefault();
     }

     /**
      * 上スクロールボタンクリック
      */
     self._onClickUp = function(e) {
         self._scrollUp();
     }

     self._scrollUp = function() {
         var cur = $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop();
         $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop(cur - 20);
         /*
         self.scrollIndex--;
         if (self.scrollIndex < 0)
             self.scrollIndex = 0;
         self.refresh();
         */
     }

     /**
      * 下スクロールボタンクリック
      */
     self._onClickDown = function(e) {
         self._scrollDown();
     };

     self._scrollDown = function() {
         var cur = $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop();
         $('#L30302-chip-scroll-' + self.area.areaCd).scrollTop(cur + 20);
         /*
         self.scrollIndex++;
         if (self.scrollIndex > self.lastIndex) {
             self.scrollIndex = self.lastIndex;
         }
         self.refresh();
         */
     }

     /**
      * 空き情報領域クリック
      */
     self._onClickCount = function(e) {
         var data = {
             areaCd: self.areaCd,
             kbManseki : self.area.kbManseki == '0' ? '1' : '0'
         };
         self.app.ev.trigger('AreaDetailPopup', data);
         self.update();
     };

     /**
      * カメラアイコンクリック
      */
     self._onClickCamera = function(e) {
         var data = {
             areaCd: self.areaCd
         };
         self.app.ev.on('CameraPopup', data);
     };

     /**
      * エリア単位更新
      */
     self.app.ev.on('UpdateArea', function(updateAreaCd) {
         if (updateAreaCd == self.areaCd) {
             self.area = self.app.areas[self.areaCd];
             self.visitors = self.app.areas[self.areaCd].visitors;
             self.scrollIndex = 0;
             self.isLoading = self.app.areas[self.areaCd].isLoading;
             self.refresh();
         }
     });

     /**
      * 警告バッチ更新
      */
     self.app.ev.on('UpdateAlert', function() {
         self.alertCount = self.countAlert();
         self.update();
     });
     ///
    </script>
</common-area>
