<sc-list>
    <!-- SCエリア -->
    <style>
    :scope {
        display: flex;
        height: 753px;
    }
    .L30302-sc-area {
        border-style: solid;
        border-width: 2px;
        border-color: rgba(255, 255, 255,0.3);
        background-image: -moz-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
        background-image: -webkit-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
        background-image: -ms-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
        border-radius: 5px;
        box-shadow:0px 2px 6px 1px #0f0f0f;
        box-sizing: border-box;
        height: auto;
        margin: 8px 8px 0 10px;
        position: relative;
        width: 100%;
    }
    .L30302-sc-title-area {
        background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
        background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
        background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
        background-image: -moz-linear-gradient( -90deg, rgb(3,66,114) 0%, rgb(4,56,95) 12%, rgb(4,45,76) 100%);
        background-image: -webkit-linear-gradient( -90deg, rgb(3,66,114) 0%, rgb(4,56,95) 12%, rgb(4,45,76) 100%);
        background-image: -ms-linear-gradient( -90deg, rgb(3,66,114) 0%, rgb(4,56,95) 12%, rgb(4,45,76) 100%);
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
        cursor:default;
        
    }
    .L30302-sc-title-text {
       margin: 0;
    }
    .L30302-staffs-outer {
        height: 682px;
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
    self.onUpdateSchedule = function (loading) {
        self.isLoading = loading;
        self.refresh();
    };
    self.app.ev.on('UpdateSchedule', self.onUpdateSchedule);

    self.on('unmount', function() {
        self.app.ev.off('UpdateSchedule', self.onUpdateSchedule);

        delete self._onDragEnter;
        delete self._onDrop
        delete self.refresh;
        delete self.list; 
    });
    </script>
</sc-list>
