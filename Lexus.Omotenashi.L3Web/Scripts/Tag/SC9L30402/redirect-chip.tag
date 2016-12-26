<redirect-chip>
    <style>
    .L30402-redirect-chip {
        border-radius: 5px;
        background-color: black;
        color: white;
        margin: 10px;
    }
    </style>

    <div class="L3-Drop-Shadow L30402-redirect-chip">
        <div class="L30402-row">
            <span class="L30402-atom L30402-font-normal">{carModel}</span>
            <span class="L30402-atom L30402-font-normal">{carColor}</span>
            <span class="L30402-atom L30402-font-normal">{carNo}</span>
            <span class="L30402-atom L30402-font-large">{lastName + ' ' + firstName}</span>
            <span class="L30402-atom L30402-font-normal">様</span>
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
        var data = app.cars[opts.carid];
        self.carModel = data.carModel;
        self.carColor = data.carColor;
        self.carNo = data.carNo;
        self.lastName = data.lastName;
        self.firstName = data.firstName;
        self.orderDate = data.orderDate;
        self.orderTime = data.orderTime;
        self.staffName = data.staffName;
    </script>
</redirect-chip>
