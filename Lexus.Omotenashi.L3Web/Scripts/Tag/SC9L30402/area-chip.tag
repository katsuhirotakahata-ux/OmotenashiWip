<area-chip>
    <style>
    :scope {
        margin: 8px;
        width: 356px;
    }
    .L30402-area-chip {
        align-items: center;
        border-radius: 5px;
        background-color: rgba(0, 0, 0, 0.7);
        color: white;
        display: flex;
        flex: 0 0 auto;
        flex-direction: row;
        height: 58px;
    }

    .L30402-capacity {
        align-items: center;
        display: flex;
        justify-content: center;
        border-radius: 5px;
        flex: 0 0 auto;
        margin: 8px;
        height: 85%;
    }

    .L30402-capacity-normal {
        background-color: gray;
    }

    .L30402-capacity-warning {
        background-color: gold;
    }

    .L30402-capacity-over {
        background-color: red;
    }

    .L30402-redirect-list {
        display: flex;
        flex-direction: column;
    }
    .L30402-vborder {
        border-color: white;
        border-left-width: 1px;
        border-style: solid;
        height: 90%;
    }
    </style>

    <div class="L3-Drop-Shadow L30402-area-chip"
         ondrageneter="{onDrag}" ondragover="{onDrag}" ondragleave="{onDrag}"
         ondrop="{onDrop}"
         onclick="{onClick}">
        <div class="L30402-flex-center" style="width: 80%;">
            <span class="L30402-font-large">{areaName}</span>
        </div>
        <div class="L30402-vborder"></div>
        <div class="L30402-flex-center L30402-capacity {capacityClass}" style="width: 20%;">
            <span style="flex: 0 0 auto;">{rest}</span>
        </div>
    </div>

    <script>
        var self = this;
        self.app = riot.mixin('App');
        self.areaCd = opts.area;
        var area = self.app.areas[opts.area];
        self.areaName = area.areaName;
        self.areaKb = area.areaKb;
        self.dispCapa = area.dispCapa;

        self.refresh = function() {
            var area = self.app.areas[opts.area];
            if (self.dispCapa == '0') {
                self.rest = area.rest;

                switch(area.vacant) {
                    case '2':
                        self.capacityClass = 'L30402-capacity-normal';
                        break;
                    case '1':
                        self.capacityClass = 'L30402-capacity-warning';
                        break;
                    case '0':
                        self.capacityClass = 'L30402-capacity-over';
                        break;
                }
            }
            else {
                self.rest = '∞';
                self.capacityClass = 'L30402-capacity-normal';
            }
        };

        self.onDrag = function(e) {
            if (e.preventDefault)
                e.preventDefault();
        };

        self.onDrop = function(e) {
            var str = e.dataTransfer.getData('text');
            var data = JSON.parse(str);
            if (self.areaCd != data.fromAreaCd) {
                data.toAreaCd = self.areaCd;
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

        self.onClick = function(e) {
            self.app.ev.trigger('ClickArea', {
                parea: self.opts.area
            });
        };

        self.on('update', function() {
            self.refresh();            
        });

        self.refresh();
    </script>
</area-chip>
