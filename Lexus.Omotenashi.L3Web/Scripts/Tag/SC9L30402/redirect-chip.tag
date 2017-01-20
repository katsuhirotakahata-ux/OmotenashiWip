<redirect-chip>
    <style>
    :scope .L30402-redirect-chip {
        border-radius: 5px;
        background-color: black;
        color: white;
        display: flex;
        flex-direction: column;
        margin: 10px;
        height: 90px;
        justify-content: center;
        width: 353px;
    }
    </style>

    <div class="L3-Drop-Shadow L30402-redirect-chip"
         onclick="{onClick}">
        <div class="L30402-row">
            <span class="L30402-atom L30402-font-normal">{carModel}</span>
            <span class="L30402-atom L30402-font-normal">{carColor}</span>
            <span class="L30402-atom L30402-font-normal">{carNo}</span>
            <span class="L30402-atom L30402-font-large">{lastName + ' ' + firstName}</span>
            <span class="L30402-atom L30402-font-normal">様</span>
            <div style="flex: 1 0 auto; text-align: right;" if="{status == '2'}">
            ☑
            </div>
        </div>
        <div class="L30402-row">
            <span class="L30402-atom L30402-font-small">引渡</span>
            <span class="L30402-atom L30402-font-small">{date}</span>
            <span class="L30402-atom L30402-font-small">{time}</span>
            <span class="L30402-atom L30402-font-small">回送</span>
            <span class="L30402-atom L30402-font-small">{orderTime}</span>
            <span class="L30402-atom L30402-font-small">回送者</span>
            <span class="L30402-atom L30402-font-small">{staffName}</span>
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

        self.onClick = function(e) {
            self.app.ev.trigger('KaisoSiji', {
                vclId: self.carId
            });
        };

        self.on('unmount', function() {
            delete self.onClick;
            delete self.date;
            delete self.time;
        });
    </script>
</redirect-chip>
