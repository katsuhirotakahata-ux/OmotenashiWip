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
     .L30302-sc-color-common {
         border-style: solid;
         border-width: 2px;
         border-color: rgb(51, 51, 51);
         border-radius: 3px;
     }
     .L30302-sc-color-blue {
         background-image: -moz-linear-gradient( -98.13deg, rgba(43,75,127,0.9) 0%, rgba(62,85,147,0.9) 49%, rgba(43,75,127,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(43,75,127,0.9) 0%, rgba(62,85,147,0.9) 49%, rgba(43,75,127,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(43,75,127,0.9) 0%, rgba(62,85,147,0.9) 49%, rgba(43,75,127,0.9) 100%);
     }
     .L30302-sc-color-yellow {
         background-image: -moz-linear-gradient( -98.13deg, rgba(151,135,30,0.9) 0%, rgba(119,106,22,0.9) 49%, rgba(87,76,13,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(151,135,30,0.9) 0%, rgba(119,106,22,0.9) 49%, rgba(87,76,13,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(151,135,30,0.9) 0%, rgba(119,106,22,0.9) 49%, rgba(87,76,13,0.9) 100%);
      }
     .L30302-sc-color-gray {
         background-image: -moz-linear-gradient( -98.13deg, rgba(100,100,100,0.9) 0%, rgba(75,75,75,0.9) 49%, rgba(50,50,50,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(100,100,100,0.9) 0%, rgba(75,75,75,0.9) 49%, rgba(50,50,50,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(100,100,100,0.9) 0%, rgba(75,75,75,0.9) 49%, rgba(50,50,50,0.9) 100%);
     }
     .L30302-sc-color-green {
         background-image: -moz-linear-gradient( -98.13deg, rgba(26,132,26,0.9) 0%, rgba(19,111,19,0.9) 49%, rgba(12,89,12,0.9) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(26,132,26,0.9) 0%, rgba(19,111,19,0.9) 49%, rgba(12,89,12,0.9) 100%);
         background-image: -ms-linear-gradient( -98.13deg, rgba(26,132,26,0.9) 0%, rgba(19,111,19,0.9) 49%, rgba(12,89,12,0.9) 100%);
     }
     .L30302-sc-color-purple {
         background-image: -ms-linear-gradient( -98.13deg, rgba(156,39,176,0.9) 0%, rgba(142,36,170 ,1) 49%, rgba(123,31,162 ,1) 100%);
         background-image: -moz-linear-gradient( -98.13deg, rgba(156,39,176,0.9) 0%, rgba(142,36,170 ,1) 49%, rgba(123,31,162 ,1) 100%);
         background-image: -webkit-linear-gradient( -98.13deg, rgba(156,39,176,0.9) 0%, rgba(142,36,170 ,1) 49%, rgba(123,31,162 ,1) 100%);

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

    <div class="L3-Visitor-SC L3-Drop-Shadow L30302-sc-color-common {backColor}" draggable="true"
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

    // 出勤状況に応じて表示内容と背景色を切り替える
    var a = L30302Model.Setting.Master.StaffAction.find(function(elm, idx, array) {
        return elm.code == self.category;
    });
    if (L3Common.isNullOrEmpty(a)) {
        self.backColor = 'L30302-sc-color-gray';
        self.status = 'その他';
    }
    else {
        if (!L3Common.isNullOrEmpty(self.app.staffs[self.id].end) &&
                self.app.staffs[self.id].end != '')
        {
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
            self.status = a.name;
        }
        switch(a.color) {
            case '0':
                self.backColor = 'L30302-sc-color-gray';
                break;
            case '1':
                self.backColor = 'L30302-sc-color-blue';
                break;
            case '2':
                self.backColor = 'L30302-sc-color-yellow';
                break;
            case '3':
                self.backColor = 'L30302-sc-color-green';
                break;
            case '4':
                self.backColor = 'L30302-sc-color-purple';
                break;
        }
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
