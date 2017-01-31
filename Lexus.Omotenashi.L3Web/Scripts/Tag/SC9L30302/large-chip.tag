<large-chip>
    <!-- 呈茶指示お客様チップ -->
    <style>
     :scope {
         box-sizing: border-box;
         display: block;
         overflow: hidden;
     }
     .L30302-large-chip {
         animation-name: fadein;
         animation-duration: 1s;
         border-radius: 5px;
         box-sizing: border-box;
         color: white;
         display: flex;
         flex-direction: column;
         height: 242px;
         justify-content: flex-start;
         margin: 5px;
         overflow: hidden;
         padding: 5px;
         position: relative;
     }
     @keyframes fadein {
         from { opacity: 0; }
         to { opacity: 1; }
     }
     .L30302-top {
         display: flex;
         flex-direction: row;
         height: 50%;
         justify-content: flex-start;
         width: 100%;
     }
     .L30302-avatar {
         display: flex;
         flex: 0 0 auto;
         flex-direction: row;
         height: 100%;
         justify-content: center;
         margin: 0;
         position: relative;
         width: auto;
     }
     /* 顔写真 */
     .L30302-face {
         margin: 0;
         position: relative;
     }
     .L30302-face-size {
         flex: 0 0 auto;
         height: 100%;
         width: auto;
         width: 89px;
     }
     /* 呈茶指示アイコン */
     .L30302-tea-serving {
         left: 0px;
         margin: 0;
         position: absolute;
         top: 0px;
         z-index: 99;
         backface-visibility: hidden;
     }
     /* 紐づけスタッフ名 */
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
     /* 同伴者画像 */
     .L30302-companion-face {
         display: flex;
         height: 44px;
         margin: 1px 1px 1px 1px;
         width: auto;
     }
     .L30302-company-name {
         flex: 0 0 auto;
         font-size: 26px;
     }
     .L30302-blinking {
         animation: blink 1.0s ease-in-out infinite alternate;
         -moz-animation: blink 1.0s ease-in-out infinite alternate;
         -webkit-animation: blink 1.0s ease-in-out infinite alternate;
     }
     @keyframes blink{
         0% {opacity:0;}
         100% {opacity:1;}
     }
     /* 氏名 */
     .L30302-name {
         align-self: center;
         flex: 0 0 auto;
         flex-wrap: nowrap;
         height: auto;
         margin: 0 5px 0 5px;
         overflow: hidden;
         vertical-align: bottom;
         width: 100%;
     }
     .L30302-name-normal {
         font-size: 26px;
     }
     .L30302-name-large {
         font-size: 34px;
     }
     /* 情報表示内行 */
     .L30302-row {
         align-items: center;
         display: flex;
         flex-direction: row;
         height: auto;
         margin: 2px;
         padding: 0;
         width: 100%;
     }
     .L30302-icon {
         display: inline-block;
         height: 24px;
         margin: 2px;
         padding: 0;
         text-align: center;
         vertical-align: top;
         width: 24px;
     }
     .L30302-memo {
         display: inline;
         vertical-align: top;
         width:250px;
     }
     .L30302-vip {
     }
     .L30302-warning {
     }
     .L30302-memo-icon {
     }
     .L30302-memo-body {
         display: inline-block;
         width:250px;
     }
     .L30302-check {
         background: transparent;
         border-color: white;
         border-radius: 5px;
         border-style: solid;
         border-width: 4px;
         display: flex;
         float: right;
         height: 24px;
         width: 24px;
     }
     .L30302-bottom {
         display: flex;
         flex-direction: row;
         font-size: 18px;
         justify-content: space-between;
         margin: 0;
         width: 100%;
     }
    .L30302-main-info {
        display: flex;
        flex-direction: column;
        flex: 1 1 auto;
        height: 100%;
        justify-content: space-between;
        width: 100%;
    }
    .L30302-name-area {
        flex: 1 1 auto;
        overflow: hidden;
    }
    .L30302-name-area-inner {
        align-content: center; display: flex; flex-direction: row; justify-content: space-between;
    }
    .L30302-post-name {
        align-self: flex-end;
        display: flex;
        flex: 0 0 auto;
        height: auto;
        justify-content: center;
    }
    .L30302-omit-text {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        width: 100%;
        margin-top:-5px;
        padding-left:5px;
    }
    </style>

    <div class="L3-Drop-Shadow L3-Chip-Size-Large L30302-large-chip {chipColor}"
         draggable="true"
         ondragstart="{_onDragStart}" ondragenter="{_onDragEnter}" ondragover="{_onDragEnter}"
         ondragend="{_onDragEnd}" ondrop="{_onDrop}" onclick="{_onclick}">
        <!-- 上段 -->
        <div class="L30302-top">
            <div class="L30302-avatar">
                <!-- 写真 -->
                <div class="L30302-face L30302-face-size">
                    <img class="L30302-face-size" draggable="false"
                         src="{L3Common.isNullOrEmpty(visitor.facePix) ? app.pathPrefix + '/image/common/FaceNoImage.jpg' : app.faceCameraImagePrefix + visitor.facePix}"
                         onload="{onLoadImg}"/>
                </div>
                <div class="{app._isDragging ? '' : 'L30302-blinking'} L30302-tea-serving L30302-face-size"
                     show="{visitor.teaServing == 1}">
                    <img class="L30302-face-size" src="image/sc9l30302/Teicya1.png" draggable="false"/>
                </div>
                <div show="{visitor.scId != null && visitor.scId != ''}" class="L30302-staff-name">
                    <p style="margin: 5px;">{visitor.scName}</p>
                </div>
            </div>
            <div class="L30302-main-info">
                <div class="L30302-name-area">
                    <!-- 名前 -->
                    <span if="{visitor.newFlag == '1'}" class="L30302-name L30302-name-large">
                        新規お客様
                    </span>
                    <div if="{visitor.newFlag != '1'}" class="L30302-name-area-inner">
                        <div style="flex: 1 1 auto; display: flex; flex-direction: column; overflow: hidden;">
                            <div class="L30302-name L30302-omit-text {visitor.same == '1' ? 'L30302-name-large' : 'L30302-name-normal'}">
                                {visitor.kanaSei}
                            </div>
                            <div show="{visitor.same != '1'}" class="L30302-company-name L30302-omit-text">
                                {visitor.userSei}
                            </div>
                        </div>
                        <div class="L30302-post-name {visitor.same == '1' ? 'L30302-name-large' : 'L30302-name-normal'}">
                            様
                        </div>
                    </div>
                </div>
                <!-- 同伴者写真 -->
                <div class="L30302-row" style="justify-content: flex-start;  width: 100%; margin: 0;">
                    <img class="L30302-companion-face" each="{img in visitor.companionImages.slice(0, 5)}"
                         src="{L3Common.isNullOrEmpty(img) ? app.pathPrefix + 'image/no_image.png' : app.faceCameraImagePrefix + img}"
                         draggable="false"/>
                </div>
            </div>
        </div>
        <!-- 特記事項 -->
        <div class="L30302-row" show="{visitor.reportsFlag == '1'}">
            <img src="{app.pathPrefix}/image/infoIconToku.png" draggable="false"
                 class="L30302-icon L30302-warning" />
            <span class="L30302-memo">{visitor.reports}</span>
        </div>
        <!-- 注意事項 -->
        <div class="L30302-row" show="{visitor.notesFlag == '1' && visitor.notes != null}">
            <img src="{app.pathPrefix}/image/infoicon.png" draggable="false"
                 class="L30302-icon L30302-vip" />
            <span class="L30302-memo">{visitor.notes}</span>
        </div>
        <!-- メモ -->
        <div class="L30302-row" show="{visitor.memo != ''}">
            <img src="image/Memo2.png" draggable="false" class="L30302-icon" style="width: 20px; height: 21px; margin-left: 5px;" />
            <div class="L30302-memo-body">
                <span class="L30302-memo" each="{str in visitor.memo.split('\n')}">{str}<br>
                </span>
            </div>
        </div>
    </div>

    <script>
     var self = this;
     self.app = riot.mixin('App');

     /// プロパティ

     /**
      * 来店通知ID
      * @type {number}
      */
     self.id = 0;

     /**
      * 来店者情報
      * @type {Visitor}
      */
     self.visitor = {};

     /**
      * 店内エリアコード
      * @type {string}
      */
     self.areaCd = '';

     /**
      * 背景色クラス名
      */
     self.chipColor = '';

     ///

     /// 内部処理

    /**
     * 背景色
     */
    self.getChipColor = function() {
        self.visitor = self.app.getVisitorInfo(self.id, self.no);

        if (L3Common.isNullOrEmpty(self.visitor)) {
            return 'L3-Chip-Color-Normal';
        }
        else if (self.visitor.chipType == '1') {
            return 'L3-Chip-Color-Normal';
        }
        else if (self.visitor.chipType == '2') {
            return 'L3-Chip-Color-Child';
        }
        else {
            return 'L3-Chip-Color-Normal';
        }
    };

     ///

     // プロパティ設定
     self.id = opts.rttid;       // 来店通知ID
     self.no = opts.chipno;      // チップNo
     self.areaCd = opts.areacd;  // エリアコード
     self.chipColor = self.getChipColor();

     /**
      * ドラッグ開始イベントハンドラ
      */
     self._onDragStart = function(e) {
         e.preventUpdate = true;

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
             kbRchip: self.visitor.chipType
         }
         // IEだと"text/plain"を指定すると例外が発生する
         //e.dataTransfer.setData("text/plain", JSON.stringify(data));
         e.dataTransfer.setData('text', JSON.stringify(data));
         e.stopPropagation();
         //e.preventDefault();

         return true;
     }

     /**
      * ドラッグ終了イベントハンドラ
      */
     self._onDragEnd = function(e) {
         e.preventUpdate = true;

         e.currentTarget.style.opacity = '1';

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
         }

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
         };
         // 呈茶実績登録ポップアップ
         self.app.ev.trigger('TeicyaPopup', arg);
     }

    /**
     * チップ更新
     */
    self.onUpdateChip = function(arg) {
        if (self.id == arg.rttId && self.no == arg.chipNo)
            self.update();
    };
    self.app.ev.on('UpdateChip', self.onUpdateChip);
    
    self.one('mount', function() {
        self.chipColor = self.getChipColor();
    });
    
    self.on('unmount', function() {
        self.app.ev.off('UpdateChip', self.onUpdateChip);

        delete self._onDragStart;
        delete self._onDragEnter;
        delete self._onDragEnd;
        delete self._onDrop;
        delete self._onclick;
    });
    </script>
</large-chip>
