<car-chip>
    <style>
    :scope {
    }

    .L30402-car-chip {
        border-color: gray;
        border-width: 2px;
        border-style: solid;
        background-image: -ms-linear-gradient(top, rgba(97,97,97,1) 0%, rgba(51,51,51,1) 100%);
        background-color: rgba(0, 0, 0, 0.7);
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
        border-style: ridge;
        border-width: 4px;
        border-color: gray;
        color: black;
        align-items: center;
        border-radius: 5px;
        display: flex;
        flex: 1 0 auto;
        justify-content: center;
        width: 75%;
        overflow: hidden;
        margin: 4px;
    }

    .L30402-car-chip-status-wait {
        background-color: #77B0F2;
    }

    .L30402-car-chip-status-normal {
        background-color: #71DF57;
    }

    .L30402-car-chip-status-complete {
        background-color: #696969;
    }

    .L30402-car-chip-status-warning {
        background-color: #DCD74E;
    }

    .L30402-car-chip-status-alert {
        background-color: #F96B6B;
    }

    .L30402-delivery {
        align-items: center;
        background-image: -ms-linear-gradient(rgba(100, 100, 100, 1) 0%, rgba(0, 0, 0, 1) 100%);
        border-radius: 3px;
        border-color: gray;
        border-width: 1px;
        border-style: solid;
        display: flex;
        justify-content: center;
        margin: 4px;
    }

    .L30402-text-omit {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .L30402-focus {
        animation: focus 0.8s ease-in-out infinite alternate;
        -moz-animation: focus 0.8s ease-in-out infinite alternate;
        -webkit-animation: focus 0.8s ease-in-out infinite alternate;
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
        font-size: 28px;
    }

    .L30402-delivery-lbl {
        flex: 1 0 auto;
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
        <div class="L30402-row" style="align-items: flex-end; justify-content: space-between;">
            <span class="L30402-font-normal L30402-atom L30402-text-omit">{carModel}</span>
            <span class="L30402-font-normal L30402-atom">{carColor}</span>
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
            <span class="L30402-font-normal L30402-atom">{date}</span>
            <span class="L30402-font-normal L30402-atom">{time}</span>
        </div>
        <div class="L30402-row">
            <div class="L30402-status {getStatusColorClass(workStatusCode)}">
                <span class="L30402-font-large L30402-text-omit">{purpose}</span>
            </div>
            <div class="L30402-delivery">
                <div show="{!L3Common.isNullOrEmpty(status)}" class="L30402-delivery-lbl L30402-font-large">{status}</div>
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

        self.onUpdateChip = function(arg) {
        };
        self.app.ev.on('UpdateChip', self.onUpdateChip);

        self.one('unmount', function() {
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
