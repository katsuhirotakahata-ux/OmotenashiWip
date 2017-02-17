<redirect-chip>
    <style>
    :scope .L30402-redirect-chip {
        border-radius: 5px;
        /*background-color: rgba(0, 0, 0, 0.7);*/
        background-image: -ms-linear-gradient(top, rgba(50,50,50,1), rgba(0,0,0,1));
        color: white;
        display: flex;
        flex-direction: column;
        margin: 10px;
        height: 80px;
        justify-content: center;
        width: 353px;
    }
    :scope .L30402-alert {
        border-color: red;
        border-style: solid;
        border-width: 4px;
    }
    :scope .L30402-row {
        overflow: hidden;
        width: auto;
        height: 50%;
    }
    :scope .L30402-atom {
        flex: 1 1 auto;
        white-space: nowrap;
    }
    :scope .L30402-text-omit {
        overflow: hidden;
        text-overflow: ellipsis;
    }
    </style>

    <div class="L3-Drop-Shadow L30402-redirect-chip {optionClass}"
         onclick="{onClick}">
        <div class="L30402-row" style="align-items: center;">
            <span class="L30402-atom L30402-font-normal">{carModel}</span>
            <span class="L30402-atom L30402-font-normal">{carColor}</span>
            <span class="L30402-atom L30402-font-normal">{carNo}</span>
            <span class="L30402-atom L30402-font-large">{lastName + ' ' + firstName}</span>
            <span class="L30402-atom L30402-font-normal">様</span>
            <div style="flex: 1 0 auto; text-align: right; height: 100%;">
                <img src="Image/Check1.png" style="height: 100%; width: auto;" if="{status == '2'}"/>
            </div>
        </div>
        <div class="L30402-row">
            <span class="L30402-atom L30402-font-small">引渡</span>
            <span class="L30402-atom L30402-font-small">{date}</span>
            <span class="L30402-atom L30402-font-small">{time}</span>
            <span class="L30402-atom L30402-font-small">回送</span>
            <span class="L30402-atom L30402-font-small">{orderTime}</span>
            <span class="L30402-atom L30402-font-small">回送者</span>
            <span class="L30402-atom L30402-font-small L30402-text-omit">{staffName}</span>
        </div>
    </div>

    <script>
        var self = this;
        self.app = riot.mixin('App');
        self.carId = opts.carid;

        var data = self.app.redirects.find(function(item, index, array) {
            return item.carId == self.carId;
        });
        self.carModel = data.carModel;
        self.carColor = data.carColor;
        self.carNo = data.carNo;
        self.lastName = data.lastName;
        self.firstName = data.firstName;
        if (L3Common.isNullOrEmpty(data.returnDate)) {
            self.date = '----/--/--';
            self.time = '--:--';
        }
        else {
            var rtDate = L3Common.toDateFromCSStr(data.returnDate);
            self.date = L3Common.formatDate(rtDate, "yyyy/MM/dd");
            self.time = L3Common.formatDate(rtDate, "hh:mm");
        }
        self.orderDate = data.orderDate;
        self.orderTime = data.orderTime;
        self.staffName = data.staffName;
        self.status = data.status;

        var minutes = self.app.warningTime;
        var alertTime = L3Common.toDateFromCSStr(data.orderDateTime).getTime() +
            1000 * 60 * minutes;
        var delay = alertTime - (new Date()).getTime();
        self.alertTimer = setTimeout(function() {
            self.optionClass = 'L30402-alert';
            self.update();
        }, Math.max(0, delay));

        self.onClick = function(e) {
            self.app.ev.trigger('PopupDeliveryInfo', {
                vclId: self.carId
            });
        };

        self.on('unmount', function() {
            if (!L3Common.isNullOrEmpty(self.alertTimer)) {
                clearTimeout(self.alertTimer);
            }

            delete self.alertTimer;
            delete self.onClick;
            delete self.date;
            delete self.time;
        });
    </script>
</redirect-chip>
