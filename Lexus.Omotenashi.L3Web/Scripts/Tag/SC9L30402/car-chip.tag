<car-chip>
    <style>
    .L30402-car-chip {
        background-color: black;
        border-radius: 5px;
        color: white;
        display: flex;
        flex-direction: column;
        height: 180px;
        justify-content: space-between;
        margin: 10px;
        padding: 5px;
        width: auto;
    }

    .L30402-status {
        align-items: center;
        border-radius: 5px;
        display: flex;
        flex: 1 0 auto;
        height: 100%;
        justify-content: center;
        margin: 4px;
        width: 75%;
        overflow: hidden;
        padding: 4px;
    }

    .L30402-car-chip-status-wait {
        background-color: royalblue;
    }

    .L30402-car-chip-status-normal {
        background-color: green;
    }

    .L30402-car-chip-status-complete {
        background-color: dimgray;
    }

    .L30402-car-chip-status-warning {
        background-color: gold;
    }

    .L30402-car-chip-status-alert {
        background-color: red;
    }

    .L30402-circle {
        border-radius: 50%;
        border-color: white;
        border-width: 1px;
        border-style: solid;
        height: 32px;
        margin: 4px;
        padding: 4px;
        width: 32px;
    }

    .L30402-text-omit {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .L30402-focus {
        animation: focus 0.8s ease-in-out 4 alternate;
        -moz-animation: focus 0.8s ease-in-out 4 alternate;
        -webkit-animation: focus 0.8s ease-in-out 4 alternate;
    }

    .L30402-column {
        display: flex;
        flex: 0 0 auto;
        flex-direction: column;
        justify-content: center;
        overflow: hidden;
        width: 100%;
    }

    .L30402-row {
        flex: 0 0 auto;
        margin: 0;
    }

    .L30402-row-inner {
        display: flex;
        flex: 0 0 auto;
        margin: 0;
    }

    .L30402-font-very-large {
        font-size: 39px;
    }

    @keyframes focus {
        from { opacity: 1; }
        to { opacity: 0.2; }
    }
    </style>

    <div class="L3-Drop-Shadow L30402-car-chip"
        draggable="true" ondragstart="{onDragStart}"
        ondragenter="{onDrag}"
        ondragend="{onDragEnd}"
        ondragleave="{onDragLeave}"
        onclick="{onClick}"
        style="width: {opts.width};">
        <div class="L30402-row" style="align-items: flex-end;">
            <span class="L30402-font-small L30402-atom">{carModel}</span>
            <span class="L30402-font-small L30402-atom">{carColor}</span>
            <span class="L30402-font-large L30402-atom">{carNo}</span>
        </div>
        <!-- 名義人同一 -->
        <div if="{isSameCustomer == '1'}" class="L30402-row">
            <span class="L30402-font-large L30402-atom L30402-text-omit">{lastName}</span>
            <span class="L30402-font-large L30402-atom">様</span>
        </div>
        <!-- 名義人と使用者名を表示 -->
        <div if="{isSameCustomer == '0'}" class="L30402-column">
            <div class="L30402-row-inner">
                <span class="L30402-font-normal L30402-atom L30402-text-omit">{lastName}</span>
            </div>
            <div class="L30402-row-inner">
                <span class="L30402-font-normal L30402-atom L30402-text-omit">{userLastName}</span>
                <span class="L30402-font-normal L30402-atom">様</span>
            </div>
        </div>
        <div class="L30402-row">
            <span class="L30402-font-small L30402-atom">{date}</span>
            <span class="L30402-font-small L30402-atom">{time}</span>
        </div>
        <div class="L30402-row">
            <div class="L30402-status {getStatusColorClass(workStatusCode)}">
                <span class="L30402-font-normal L30402-text-omit">{purpose}</span>
            </div>
            <div class="L30402-flex-center L30402-circle">
                <div show="{!L3Common.isNullOrEmpty(status)}" class="L30402-font-large">{status}</div>
            </div>
        </div>
    </div>

    <script>
        var self = this;
        self.app = riot.mixin('App');
        self.carId = opts.carid;
        self.areaCd = self.parent.parent.area;
        var data = self.app.areas[self.areaCd].carList.find(function(item, index, array) {
            return item.carId == self.carId;
        });
        self.rttId = data.rttId;
        self.carModel = data.carModel;
        self.carColor = data.carColor;
        self.carNo = data.carNo;
        self.isSameCustomer = data.isSameCustomer;
        self.lastName = data.lastName;
        self.firstName = data.firstName;
        self.userFirstName = data.userFirstName
        self.userLastName = data.userLastName
        if (L3Common.isNullOrEmpty(data.returnDate)) {
            self.date = '----/--/--';
            self.time = '--:--';
        }
        else {
            var rtDate = L3Common.toDateFromCSStr(data.returnDate);
            self.date = L3Common.formatDate(rtDate, "yyyy/MM/dd");
            self.time = L3Common.formatDate(rtDate, "hh:mm");
        }
        self.purpose = data.purpose;
        self.status = data.status;
        self.workStatusCode = data.workStatusCode;

        self.getStatusColorClass = function(code) {
            switch(code) {
                case 0:
                    return 'L30402-car-chip-status-normal';
                case 1:
                    return 'L30402-car-chip-status-wait';
                case 2:
                    return 'L30402-car-chip-status-warning';
                case 3:
                    return 'L30402-car-chip-status-alert';
                case 4:
                    return 'L30402-car-chip-status-complete';
                default:
                    return 'L30402-car-chip-status-normal';
            }
        };

        self.onDragStart = function(e) {
            e.target.style.opacity = '0.4';

            e.dataTransfer.effectAllowed = 'move';
            e.dataTransfer.dropEffect = 'move';
            var data = {
                carId: self.carId,
                rttId: self.rttId,
                carModel: self.carModel,
                carColor: self.carColor,
                carNumber: self.carNo,
                lastName: self.lastName,
                firstName: self.firstName,
                fromAreaCd: self.areaCd,
                fromAreaKb: self.app.areas[self.areaCd].areaKb,
                fromAreaName: self.app.areas[self.areaCd].areaName
            }
            e.dataTransfer.setData('text', JSON.stringify(data));
        };

        self.onDrag = function(e) {
            return false;
        };
        
        self.onDragEnd = function(e) {
            e.target.style.opacity = '1.0';
        };

        self.onDragLeave = function(e) {
        };

        self.onClick = function(e) {
            self.app.ev.trigger('DetailPopup', {
                rttId: self.rttId
            });
        };

        self.onFocusCarInner =  function(vclId) {
            if (self.carId == vclId) {
                var elm = $(self.root).find('div.L30402-car-chip');
                elm.addClass('L30402-focus')
/*
                // 要素の位置
                var pos = elm.position().top;
                // 最大値
                var rest = self.root.parentElement.scrollHeight - self.root.parentElement.clientHeight;
                // スクロール先が最大値を超えないように調整
                var m = Math.min(pos, rest);
                $(self.root.parentElement).animate({scrollTop: m});
*/
                elm.get(0).scrollIntoView();
                self.update();
                setTimeout(function() {
                    elm.removeClass('L30402-focus')
                }, 4000);
            }
        };
        self.parent.parent.ev.on('FocusCarInner', self.onFocusCarInner);

        self.one('unmount', function() {
            self.app.ev.off('FocusCarInner', self.onFocusCarInner);

            delete self.onDragStart;
            delete self.onDragLeave;
            delete self.onDrag;
            delete self.onDragEnd;
            delete self.onClick;
            delete self.getStatusColorClass;

            delete self.rttId;
            delete self.carModel;
            delete self.carColor;
            delete self.carNo;
            delete self.isSameCustomer;
            delete self.lastName;
            delete self.firstName;
            delete self.userFirstName;
            delete self.userLastName;

            delete self.date;
            delete self.time;
            delete self.onFocusCarInner;
            delete self.areaCd;
            delete self.app;
        });
    </script>
</car-chip>
