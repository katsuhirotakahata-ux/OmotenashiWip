<car-chip-list>
    <style>
    :scope {
        height: 100%;
    }
    </style>

    <chip-list area="{area}" width="{width}"
        ondrop="{onDrop}" ondragenter="{onDrag}" ondragover="{onDrag}"
        ondragleave="{onDrag}">
        <yield to="title">
            {parent.areaName}
        </yield>
        <yield to="chip">
            <car-chip each="{car in parent.cars}" carid="{car.carId}" width="196px" height="auto" />
        </yield>
    </chip-list>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    self.area = opts.area;
    self.width = opts.width;
    self.areaName = self.app.areas[self.area].areaName;
    self.ev = riot.observable();    // 子要素へのイベント通知用observable
    if (opts.fix == 'true')
        self.fix = true;
    else if (opts.fix == 'false')
        self.fix = false;
    else
        self.fix = false;

    self._comp = function(a, b) {
        var aDate = new Date(1, 1, 1);
        if (!L3Common.isNullOrEmpty(a.returnDate))
            aDate = L3Common.toDateFromCSStr(a.returnDate);

        var bDate = new Date(1, 1, 1);
        if (!L3Common.isNullOrEmpty(b.returnDate))
            bDate = L3Common.toDateFromCSStr(b.returnDate);

        return bDate.getTime() - aDate.getTime();
    };
    self.cars = self.app.areas[self.area].carList.sort(self._comp);

    /**
     * ドラッグイベントハンドラ
     */
    self.onDrag = function(e) {
        e.preventUpdate = true;
        if (e.preventDefault) 
            e.preventDefault();
    };

    /**
     * ドロップ処理
     */
    self.onDrop = function(e) {
        e.preventUpdate = true;
        var str = e.dataTransfer.getData('text');
        var data = JSON.parse(str);
        if (self.area != data.fromAreaCd) {
            data.toAreaCd = self.area;
            if (self.areaKb == '03') {
                self.app.ev.trigger('Delivery', data);
            }
            else if (data.fromAreaKb == '03') {
                self.app.ev.trigger('CancelDelivery', data);
            }
            else {
                self.app.ev.trigger('SelectAction', data);
            }
        }
    };

    /**
     * リスト更新イベントハンドラ
     */
    self.onUpdateCarList = function(arg) {
        self.cars = self.app.areas[self.area].carList.sort(self._comp);
        self.update();
    };
    self.app.ev.on('UpdateCarList', self.onUpdateCarList);

    /**
     * 指定チップフォーカスイベントハンドラ
     */
    self.onFocusCar = function(arg) {
        var upd = function(vclId) {
            self.one('updated', function() {
                /*
                self.ev.trigger('FocusCarInner', arg.carId);
                */
                var elm = $(self.tags['chip-list'].root).find("car-chip[carid='" + vclId + "'] div.L30402-car-chip");
                elm.addClass('L30402-focus');

                var scrollPanel = $(self.tags['chip-list'].root).find('div.L30402-chip-list-scroll');
                var rest = scrollPanel.get(0).scrollHeight - scrollPanel.get(0).clientHeight;

                var pos = elm.get(0).offsetTop;

                var m = Math.min(pos, rest);
                scrollPanel.scrollTop(m);

                //setTimeout(function() {
                //    elm.removeClass('L30402-focus');
                //}, 4000);
            });
            self.update();
        };

        if (!self.fix && self.area != arg.parea) {
            // 表示中エリアが異なる場合は先にエリア変更を行なう
            self.area = arg.parea;
            self.areaName = self.app.areas[self.area].areaName;
            self.cars = self.app.areas[self.area].carList.sort(self._comp);

            self.one('updated', function() {
                upd(arg.carId);
            });
            self.update();
        }
        else if (self.area == arg.parea) {
            $(self.tags['chip-list'].root).find("car-chip div.L30402-car-chip").removeClass('L30402-focus');
            upd(arg.carId);
        }
        else {
            $(self.tags['chip-list'].root).find("car-chip div.L30402-car-chip").removeClass('L30402-focus');
        }
    };
    self.app.ev.on('FocusCar', self.onFocusCar);

    /**
     * 選択エリア変更イベント
     */
    self.onChangeCarList = function(arg) {
        if (self.area != arg) {
            self.area = arg;
            self.areaName = self.app.areas[self.area].areaName;
            self.areaKb = self.app.areas[self.area].areaKb;
            self.cars = self.app.areas[self.area].carList.sort(self._comp);
            self.update();
        }
    };
    if (!self.fix) {
        self.app.ev.on('ChangeCarList', self.onChangeCarList);
    }

    self.one('mount', function() {
        self.isComplete = true;
    });

    self.on('unmount', function(e) {
        self.app.ev.off('UpdateCarList', self.onUpdateCarList);
        self.app.ev.off('FocusCar', self.onFocusCar);
        if (self.fix) {
            self.app.ev.off('ChangeCarList', self.onChangeCarList);
        }

        delete self.onDrag;
        delete self.onDrop;
        delete self.onUpdateCarList;
        delete self.onChangeCarList;
        delete self.onFocusCar;

        delete self.area;
        delete self.areaName;
        delete self.cars;
        delete self._comp;
        delete self.fix;
        delete self.app;
    });
    </script>
</car-chip-list>
