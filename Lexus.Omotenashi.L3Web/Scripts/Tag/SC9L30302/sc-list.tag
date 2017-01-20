<sc-list>
    <!-- SCエリア -->
    <style>
     :scope {
         display: flex;
         height: 754px
     }
     .L30302-sc-area {
         background-color: #b3b3b3;
         border-radius: 5px;
         box-sizing: border-box;
         height: auto;
         margin: 8px 8px 0 10px;
         position: relative;
         width: 100%;
     }
     .L30302-sc-title-area {
         background: linear-gradient(top, #012161, #2f5597, #213b69);
         background: -ms-linear-gradient(top, #012161, #2f5597, #213b69);
         background: -webkit-linear-gradient(top, #012161, #2f5597, #213b69);
         border-radius: 5px;
         box-shadow:0px 2px 6px 1px #0f0f0f;
         box-sizing: border-box;
         color: white;
         display: block;
         float: none;
         font-size: 20px;
         height: auto;
         padding: 8px;
         text-align: center;
         vertical-align: middle;
     }
     .L30302-sc-title-text {
        margin: 0;
     }
     .L30302-staffs-outer {
         height: 698px;
         overflow: hidden;
         width: 300px;
     }
     .L30302-staffs {
         box-sizing: border-box;
         display: block;
         float: none;
         height: 100%;
         padding: 10px;
         overflow-y: scroll;
         width: 320px;
     }
    </style>

    <div class="L30302-sc-area L3-Drop-Shadow" ondragenter="{_onDragEnter}" ondragover="{_onDragEnter}" ondrop="{_onDrop}">
        <!-- Loading -->
        <div class="L30302-divLoadingIcon" show="{isLoading}">
            <img class="L30302-imgLoadingIcon" src="Image/LoadingIcon.png" />
        </div>
        <!-- 本体 -->
        <div class="L30302-sc-title-area">
            <p class="L30302-sc-title-text">SC</p>
        </div>
        <div class="L30302-staffs-outer">
            <div class="L30302-staffs">
                <div each="{list}">
                    <sc-chip sc="{id}"></sc-chip>
                </div>
            </div>
        </div>
    </div>

    <script>
     var self = this;
     self.app = riot.mixin('App');
     self.list = [];
     self.isLoading = true;

     self.refresh = function() {
         self.list = [];
         for(var key in self.app.staffs) {
             self.list.push(self.app.staffs[key]);
         }
         self.list = [].concat(
             self.list.filter(function (item) {
                 return item.category == '1';
             }),
             self.list.filter(function (item) {
                 return item.category == '5';
             }),
             self.list.filter(function (item) {
                 return item.category == '2';
             }),
             self.list.filter(function (item) {
                 return item.category == '3';
             }),
             self.list.filter(function (item) {
                 return item.category == '4';
             }));
         self.update();
     }

     self.refresh();

     /**
      * ドラッグエンターイベント
      */
     self._onDragEnter = function(e) {
         e.preventUpdate = true;

         if (e.dataTransfer.effectAllowed == 'move')
             e.preventDefault();
         else
             return true;
     }

     /**
      * ドロップイベント
      */
     self._onDrop = function(e) {
         e.preventUpdate = true;

         if (e.dataTransfer.effectAllowed == 'move') {
             var text = e.dataTransfer.getData('text');
             var data = JSON.parse(text);
             self.app.ev.trigger('UnbindStaff', data);
         }
     };

     /**
      * スタッフスケジュール更新
      */
     self.app.ev.on('UpdateSchedule', function (loading) {
         self.isLoading = loading;
         self.refresh();
     });

    self.on('unmount', function() {
        self.app.ev.off('UpdateSchedule');

        delete self._onDragEnter;
        delete self._onDrop
        delete self.refresh;
        delete self.list; 
    });
    </script>
</sc-list>
