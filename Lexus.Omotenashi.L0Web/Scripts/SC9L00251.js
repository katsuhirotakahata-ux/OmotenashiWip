'use strict';

var L00251;

L00251 = {
    Action: {
        Commit: '',
        Load: ''
    },

    getMaxRowNum: function () {
        return $('.L00251-row[data-row-num]').toArray().reduce(function (acc, val) {
            return Math.max(acc, $(val).data('row-num'))
        }, 0)
    },

    /**
     * 追加行番号取得
     */
    getNewRowNum: function () {
        return L00251.getMaxRowNum() + 1
    },

    /**
     * 行取得
     */
    getRow: function (num) {
        var row = $('.L00251-row[data-row-num="' + num + '"]')
        return row
    },

    /**
     * 削除ボタン生成
     */
    createDeleteButton: function () {
        var imgDiv = $('<div>', {
            "class": 'L00251-del-div'
        })
        var img = $('<img>',
            {
                "class": 'L00251-del-btn',
                src: '/Image/SC9L00251/close_button2.png',
                on: {
                    click: function (event) {
                        var no = $(event.target).parents('.L00251-row').data('row-num')
                        $('.L00251-row[data-row-num="' + no + '"]').remove()
                    }
                }
            })
        imgDiv.append(img)
        return imgDiv
    },

    /**
     * 時間範囲要素生成
     */
    createTimeDiv: function (start, end) {
        var startTime = $('<div>', {
            text: start.substr(0, 2) + ':' + start.substr(2, 2),
            'class': 'L00251-time-start'
        })
        var tilde = $('<p>', {
            text: '～',
            'class': 'L00251-time-tilde'
        })
        var endTime = $('<div>', {
            text: end.substr(0, 2) + ':' + end.substr(2, 2),
            'class': 'L00251-time-end'
        })

        var timeDiv = $('<div>', {
            'class': 'L00251-time',
            'data-time-start': start,
            'data-time-end': end
        })
        timeDiv.append(startTime)
        timeDiv.append(tilde)
        timeDiv.append(endTime)

        return timeDiv;
    },

    /**
     * 人数設定要素生成
     */
    createNumberDiv: function (num) {
        var minusBtn = $('<div>', {
            text: '＜',
            'class': 'L00251-minus-btn'
        })
        var numberInput = $('<input>', {
            type: 'text',
            'class': 'L00251-number-input',
            value: num,
            maxlength: '2',
            title: ''
        })
        var numberLabel = $('<div>', {
            text: '人'
        })
        var div = $('<div>', {
            'class': 'L00251-row'
        })
        div.append(numberInput)
        div.append(numberLabel)
        var plusBtn = $('<div>', {
            text: '＞',
            'class': 'L00251-plus-btn'
        })
        var numberDiv = $('<div>', {
            'class': 'L00251-number',
            'data-number': num
        })
        numberDiv.append(minusBtn)
        numberDiv.append(div)
        numberDiv.append(plusBtn)

        return numberDiv;
    },

    /**
     * 行生成
     */
    createRow: function (record) {
        // 直前の行
        var lastRow = L00251.getRow(L00251.getMaxRowNum())

        // 削除ボタン生成
        var delBtn = L00251.createDeleteButton()
        var left = $('<div>', {
            "class": 'L00251-col-left'
        })
        left.append(delBtn)

        // 時間設定生成
        var newStart = '0000'
        var newEnd = '0000'
        if (lastRow.data('is-default') == true) {
            newStart = lastRow.find('.L00251-time').data('time-start').toString()
            newEnd = ('0' + Math.min(2400, parseInt(newStart) + 100)).slice(-4)
        }
        else {
            newStart = ('0' + Math.min(2300, lastRow.find('.L00251-time').data('time-end'))).slice(-4)
            newEnd = ('0' + Math.min(2400, parseInt(newStart) + 100)).slice(-4)
        }

        var timeDiv = L00251.createTimeDiv(newStart, newEnd);
        var center = $('<div>', {
            "class": 'L00251-col-center'
        })
        center.append(timeDiv)

        // 人数設定
        var lastNumber = lastRow.find('.L00251-number-input').val()
        var numberDiv = L00251.createNumberDiv(lastNumber);
        var right = $('<div>', {
            "class": 'L00251-col-right'
        })
        right.append(numberDiv)

        // 行生成
        var row = $('<div>', {
            "class": 'L00251-row',
            'data-row-num': L00251.getNewRowNum(),
            'data-is-default': false
        })

        row.append(left)
        row.append(center)
        row.append(right)

        return row
    },

    getRecord: function (row) {
        var elm = $(row)
        return {
            //洗車枠設定行番号
            noSetting: elm.data('row-num'),
            //基本設定フラグ
            flWDefault: elm.data('is-default'),
            //洗車枠開始時間
            tmStart: elm.find('.L00251-time-start').data('start'),
            //洗車枠終了時間
            tmEnd: elm.find('.L00251-time-end').data('end'),
            //1時間あたりの作業人数
            people: elm.find('.L00251-number').data('number'),
            //更新日時
            update: new Date()
        }
    },

    updateTime: function (num, start, end) {
        var row = L00251.getRow(num)
        var s = new Date(start)
        var e = new Date(end)

        var pad = function (num) {
            return ('0' + num.toString()).substr(-2)
        }

        var timeDiv = row.find('.L00251-time')
        timeDiv.data('time-start', pad(s.getHours()) + pad(s.getMinutes()))
        timeDiv.data('time-end', pad(e.getHours()) + pad(e.getMinutes()))

        timeDiv.find('.L00251-time-start').text(pad(s.getHours()) + ':' + pad(s.getMinutes()))
        timeDiv.find('.L00251-time-end').text(pad(e.getHours()) + ':' + pad(e.getMinutes()))
    },

    setButtonEventHandler: function () {
        var plus = function (old) {
            return Math.min(99, old + 1)
        }
        var minus = function (old) {
            return Math.max(1, old - 1)
        }
        var handler = function (action) {
            return function (event) {
                var row = $(event.target).parents('.L00251-row')
                var num = row.data('row-num')
                var old = parseInt(row.find('.L00251-number-input').val().trim())
                var newNum = action(old)
                row.find('.L00251-number-input').val(newNum)
            }
        }

        $('.L00251-plus-btn').off('click')
        $('.L00251-plus-btn').on('click', handler(plus))

        $('.L00251-minus-btn').off('click')
        $('.L00251-minus-btn').on('click', handler(minus))
    },

    timeEventHandler: function(event) {
        $.when(
            $.ajax({
                url: L00251.Action.GetTimeView,
                type: 'GET',
                async: true,
                success: function (data) { }
            })
        ).done(function (data) {
            $("body").append(data);

            var time = $(event.target).parents('.L00251-time')
            var num = time.parents('.L00251-row').data('row-num')
            var start = time.data('time-start').toString()
            var end = time.data('time-end').toString()
            var now = new Date()
            L00253.OpenDialog({
                Title: '洗車時間指定',
                StartTime: now.getFullYear() + '/' + (now.getMonth() + 1) + '/' + now.getDay() + ' ' + start.substr(0, 2) + ':' + start.substr(2, 2),
                EndTime: now.getFullYear() + '/' + (now.getMonth() + 1) + '/' + now.getDay() + ' ' + end.substr(0, 2) + ':' + end.substr(2, 2),
                DispDateFlag: false,
                Interval: 60
            },
            function (data) {
                L00251.updateTime(num, data.StartTime, data.EndTime)
            },
            function () {
            })
        })
    },

    setTimeEventHandler: function () {
        $('.L00251-time-start').off()
        $('.L00251-time-end').off()

        $('.L00251-time-start').on('click', L00251.timeEventHandler);
        $('.L00251-time-end').on('click', L00251.timeEventHandler);
    },

    /**
     * 登録データ取得
     */
    getData: function () {
        var list = $('.L00251-row[data-row-num!="0"]').toArray().reduce(function (acc, elm) {
            acc.push(L00251.getRecord(elm))
        }, [])
        return list
    },

    /**
     * 登録
     */
    commit: function () {
    },

    /**
     * 読み込み
     */
    load: function () {
        var p = $.ajax({
            url: L00251.Action.Load,
            type: 'GET',
            async: true,
            success: function (data) {
                var d = $.parseJSON(data)
            }
        })
    }
}

$(function () {
    $('#L00251-add-btn').on('click', function (event) {
        var row = L00251.createRow()
        $('#L00251-scroll').append(row)
        L00251.setButtonEventHandler()
        L00251.setTimeEventHandler()
    })

    $('.L00251-regist-btn').on('click', function (event) {
        L00251.commit()
    })

    $('.L00251-cancel-btn').on('click', function (event) {
    })

    L00251.setButtonEventHandler()
    L00251.setTimeEventHandler()

    L00251.load()
})
