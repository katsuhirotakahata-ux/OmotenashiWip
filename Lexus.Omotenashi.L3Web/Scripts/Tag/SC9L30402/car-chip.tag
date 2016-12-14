<car-chip>
    <style>
        .L30402-car-chip {
            background-color: black;
            border-radius: 5px;
            color: white;
            margin: 10px;
            padding: 5px;
            width: 192px;
        }

        .L30402-status {
            border-radius: 5px;
            display: flex;
            flex: 1 0 auto;
            justify-content: center;
            margin: 5px;
        }

        .L30402-car-chip-status-wait {
            background-color: royalblue;
        }

        .L30402-car-chip-status-normal {
            background-color: green;
        }

        .L30402-car-chip-status-complete {
            background-color: lightgray;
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
            width: 32px;
        }
    </style>

    <div>
        <div each="{chips}" class="L30402-car-chip">
            <div class="L30402-row">
                <span class="L30402-font-normal L30402-atom">{carModel}</span>
                <span class="L30402-font-normal L30402-atom">{carColor}</span>
                <span class="L30402-font-large L30402-atom">{carNo}</span>
            </div>
            <div class="L30402-row">
                <span class="L30402-font-large L30402-atom">{name}</span>
                <span class="L30402-font-large L30402-atom">様</span>
            </div>
            <div class="L30402-row">
                <span class="L30402-font-small L30402-atom">{date}</span>
                <span class="L30402-font-small L30402-atom">{time}</span>
            </div>
            <div class="L30402-row">
                <div class="L30402-status {statusColorClass}">
                    <span class="L30402-font-normal">{purpose}</span>
                </div>
                <div class="L30402-flex-center L30402-circle">
                    <span class="L30402-font-large">{status}</span>
                </div>
            </div>
        </div>
    </div>

    <script>
        self.app = riot.mixin('App');
        self.area = opts.area;
        self.chips = app.areas[area].carList;
    </script>
</car-chip>
