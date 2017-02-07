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
         height: 50.6px;
         justify-content: flex-start;
         overflow: hidden;
         width: auto;
     }
     .L30302-sc-color-work {
         border-style: solid;
         border-width: 2px;
         border-color: rgb(51, 51, 51);
         border-radius: 3px;
         background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -moz-linear-gradient( -98.13deg, rgba(43,75,127,0.9) 0%, rgba(62,85,147,0.9) 49%, rgba(43,75,127,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(43,75,127,0.9) 0%, rgba(62,85,147,0.9) 49%, rgba(43,75,127,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(43,75,127,0.9) 0%, rgba(62,85,147,0.9) 49%, rgba(43,75,127,0.9) 100%);
     }
     .L30302-sc-color-outside {
         border-style: solid;
         border-width: 2px;
         border-color: rgb(51, 51, 51);
         border-radius: 3px;
         background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -moz-linear-gradient( -98.13deg, rgba(151,135,30,0.9) 0%, rgba(119,106,22,0.9) 49%, rgba(87,76,13,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(151,135,30,0.9) 0%, rgba(119,106,22,0.9) 49%, rgba(87,76,13,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(151,135,30,0.9) 0%, rgba(119,106,22,0.9) 49%, rgba(87,76,13,0.9) 100%);
      }
     .L30302-sc-color-holiday {
         border-style: solid;
         border-width: 2px;
         border-color: rgb(51, 51, 51);
         border-radius: 3px;
         background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -moz-linear-gradient( -98.13deg, rgba(100,100,100,0.9) 0%, rgba(75,75,75,0.9) 49%, rgba(50,50,50,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(100,100,100,0.9) 0%, rgba(75,75,75,0.9) 49%, rgba(50,50,50,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(100,100,100,0.9) 0%, rgba(75,75,75,0.9) 49%, rgba(50,50,50,0.9) 100%);
     }
     .L30302-sc-color-reaction {
         border-style: solid;
         border-width: 2px;
         border-color: rgb(51, 51, 51);
         border-radius: 3px;
         background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
         background-image: -moz-linear-gradient( -98.13deg, rgba(26,132,26,0.9) 0%, rgba(19,111,19,0.9) 49%, rgba(12,89,12,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(26,132,26,0.9) 0%, rgba(19,111,19,0.9) 49%, rgba(12,89,12,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(26,132,26,0.9) 0%, rgba(19,111,19,0.9) 49%, rgba(12,89,12,0.9) 100%);
     }
     .L30302-sc-name {
      align-items: center;
      display: flex;
      flex-direction: row;
      height: 100%;
      margin: 0 0 0 15px;
      text-align: left;
      vertical-align: middle;
      width: 35%;
     }
     .L30302-sc-status {
      align-items: center;
      border-left: rgba(255, 255, 255, 0.4) solid 1px;
      display: flex;
      flex-direction: row;
      height: 100%;
      margin: 0 5px 0 5px;
      padding-left: 10%;
      text-align: center;
      vertical-align: middle;
      width: 50%;
      text-argin:center;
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
            <p style="width:110px;">{status} <br if="{isDisplayEnd}"/>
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
