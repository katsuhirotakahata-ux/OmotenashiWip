<area-chip>
    <style>
        .L30402-area-chip {
            align-items: center;
            border-radius: 5px;
            background-color: black;
            color: white;
            display: flex;
            flex: 0 0 auto;
            flex-direction: row;
            margin: 10px;
            height: 62px;
        }

        .L30402-capacity {
            border-radius: 5px;
            flex: 0 0 auto;
            margin: 5px;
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
    </style>

    <div class="L3-Drop-Shadow L30402-area-chip"
         ondrageneter="{onDrag}" ondragover="{onDrag}" ondragleave="{onDrag}"
         ondrop="{onDrop}">
        <div class="L30402-flex-center" style="width: 80%;">
            <span class="L30402-font-large">{areaName}</span>
        </div>
        <span>|</span>
        <div class="L30402-flex-center L30402-capacity L30402-capacity-normal" style="width: 20%;">
            <span>{rest}</span>
        </div>
    </div>

    <script>
        var self = this;
        self.app = riot.mixin('App');
        var area = app.areas[opts.area];
        self.areaName = area.areaName;
        self.rest = area.rest;

        self.onDrag = function(e) {
            if (e.preventDefault)
                e.preventDefault();
        };

        self.onDrop = function(e) {
            var str = e.dataTransfer.getData('text');
            var data = JSON.parse(str);
            console.log(data);
        };
    </script>
</area-chip>
