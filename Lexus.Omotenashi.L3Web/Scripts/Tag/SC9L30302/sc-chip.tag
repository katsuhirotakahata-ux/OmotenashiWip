<sc-chip>
    <!-- SC社員チップ -->
    <style>
     scope {
         display: block;
     }
     .L3-Visitor-SC {
         align-content: center;
         align-items: center;
         display: flex;
         flex-direction: row;
         height: 48px;
         justify-content: flex-start;
         margin: 10px 0 10px 0;
         overflow: hidden;
         width: auto;
     }
     .L30302-sc-color-work {
         background: linear-gradient(top, #022263, #2F5597, #022263);
         background: -ms-linear-gradient(top, #022263, #2F5597, #022263);
         background: -webkit-linear-gradient(top, #022263, #2F5597, #022263);
     }
     .L30302-sc-color-outside {
         background: linear-gradient(top, #826200, #bc8e00, #826200);
         background: -ms-linear-gradient(top, #826200, #bc8e00, #826200);
         background: -webkit-linear-gradient(top, #826200, #bc8e00, #826200);
     }
     .L30302-sc-color-holiday {
         background: linear-gradient(top, #5b5b5b, #7f7f7f, #5b5b5b);
         background: -ms-linear-gradient(top, #5b5b5b, #7f7f7f, #5b5b5b);
         background: -webkit-linear-gradient(top, #5b5b5b, #7f7f7f, #5b5b5b);
     }
     .L30302-sc-color-reaction {
         background: linear-gradient(top, #3a5a24, #548135, #3a5a24);
         background: -ms-linear-gradient(top, #3a5a24, #548135, #3a5a24);
         background: -webkit-linear-gradient(top, #3a5a24, #548135, #3a5a24);
     }
     .L30302-sc-name {
         align-items: center;
         display: flex;
         flex-direction: row;
         height: 100%;
         margin: 0 0 0 5px;
         text-align: left;
         vertical-align: middle;
         width: 25%;
     }
     .L30302-sc-status {
         align-items: center;
         border-left: white solid 1px;
         display: flex;
         flex-direction: row;
         height: 100%;
         margin: 0 5px 0 5px;
         padding-left: 5px;
         text-align: left;
         vertical-align: middle;
         width: 65%;
     }
    </style>

    <div class="L3-Visitor-SC L3-Drop-Shadow {backColor}" draggable="true"
         onclick="{_onClick}"
         ondragstart="{_onDragStart}"
         ondragenter="{_onDragEnter}"
         ondragend="{_onDragEnd}"
         ondragover="{_onDragEnter}">
        <div class="L30302-sc-name"><p>{name}</p></div>
        <div class="L30302-sc-status">
            <p>{status} <br if="{isDisplayEnd}"/>
                <span if="{isDisplayEnd}">{end}戻</span>
            </p>
        </div>
    </div>

    <script>
     var self = this;
     self.app = riot.mixin('App');

     self.id = opts.sc;
     self.name = self.app.staffs[self.id].name;
     self.category = self.app.staffs[self.id].category;
     self.detail = self.app.staffs[self.id].detail;
     self.isDisplayEnd = false;
     switch(self.category) {
         case '1':
             self.backColor = 'L30302-sc-color-work';
             self.status = '出勤中';
             break;
         case '2':
             self.backColor = 'L30302-sc-color-outside';
             if (!L3Common.isNullOrEmpty(self.app.staffs[self.id].end) &&
                 self.app.staffs[self.id].end != '') {
                self.isDisplayEnd = true;
                self.end = self.app.staffs[self.id].end;
             }
             else {
                self.isDisplayEnd = false;
             }
             if (self.detail != '') {
                 self.status = self.detail;
             }
             else {
                 self.status = '外出中';
             }
             break;
         case '3':
             self.backColor = 'L30302-sc-color-holiday';
             self.status = '退勤';
             break;
         case '4':
             self.backColor = 'L30302-sc-color-holiday';
             self.status = '休暇';
             break;
         case '5':
             self.backColor = 'L30302-sc-color-reaction';
             self.status = '応対中';
             break;
         default:
             self.backColor = 'L30302-sc-color-work';
             self.status = 'その他';
             break;
     }

     /**
      * ドラッグ開始イベント
      */
     self._onDragStart = function(e) {
         e.preventUpdate = true;

         self.app.setDragging(true);
         e.dataTransfer.effectAllowed = 'link';
         var data = {
             type: 'sc',
             scId: self.id,
             scName: self.name
         }
         e.dataTransfer.setData('text', JSON.stringify(data));
         return true;
     };

     /**
      * ドラッグ終了イベント
      */
     self._onDragEnd = function(e) {
         e.preventUpdate = true;

         self.app.setDragging(false);
     };

     /**
      * ドラッグエンターイベントハンドラ
      */
     self._onDragEnter = function(e) {
         e.preventUpdate = true;

         if (e.dataTransfer.effectAllowed == 'move')
             e.preventDefault();
         else
             return true;
     };

     /**
      * クリックイベントハンドラ
      */
     self._onClick = function(e) {
         e.preventUpdate = true;

         var data = {
             scId: self.id,
             name: self.name
         };
         self.app.ev.trigger('StaffPopup', data);
     };

     self.on('unmount', function() {
        delete self._onDragStart;
        delete self._onDragEnter;
        delete self._onDragEnd;
        delete self._onClick;
        delete self.backColor;
        delete self.status;
     });

     self.update();
    </script>
</sc-chip>
