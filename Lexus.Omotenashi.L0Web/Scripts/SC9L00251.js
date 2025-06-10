'use strict';

if (!Array.prototype.findIndex) {
    Array.prototype.findIndex = function (predicate) {
        if (this === null) {
            throw new TypeError('Array.prototype.findIndex called on null or undefined');
        }
        if (typeof predicate !== 'function') {
            throw new TypeError('predicate must be a function');
        }
        var list = Object(this);
        var length = list.length >>> 0;
        var thisArg = arguments[1];
        var value;

        for (var i = 0; i < length; i++) {
            value = list[i];
            if (predicate.call(thisArg, value, i, list)) {
                return i;
            }
        }
        return -1;
    };
}

var L00251;

L00251 = {
    Action: {
        Commit: '',
        Load: '',
        GetTimeView: ''
    },
    Image: {
        del: '',
        button: '',
        box: ''
    },
    cdHanbaiten: '',
    cdKaisya: '',
    cdTenpo: '',
    backUrl: '',
    listScrollFlag: false,
    resetScrollFlag: false,

    // 作業人数設定されているもの
    peopleList: [],

    /**
     * 4桁の数字文字列にコロンを挿入する
     */
    _insertColon: function (timeStr) {
        return timeStr.substr(0, 2) + ':' + timeStr.substr(2, 2)
    },

    /**
     * 最大行番号取得
     */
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
     * @param {number} num - 行番号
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
                src: decodeURIComponent(L00251.Image.del),
                on: {
                    touchstart: function (event) {
                        var no = $(event.target).parents('.L00251-row').data('row-num')
                        $('.L00251-row[data-row-num="' + no + '"]').remove()
                        L00251.setScrollEvent()
                    }
                }
            })
        imgDiv.append(img)
        return imgDiv
    },

    /**
     * 時間範囲要素生成
     * @param {string} start - 開始時間(hhmm)
     * @param {string} end - 終了時間(hhmm)
     */
    createTimeDiv: function (start, end) {
        var startTime = $('<div>', {
            text: L00251._insertColon(start),
            'class': 'L00251-time-start',
            css: { 'background-image': 'url("' + decodeURIComponent(L00251.Image.button) + '")' }
        })
        var tilde = $('<p>', {
            text: '～',
            'class': 'L00251-time-tilde'
        })
        var endTime = $('<div>', {
            text: L00251._insertColon(end),
            'class': 'L00251-time-end',
            css: { 'background-image': 'url("' + decodeURIComponent(L00251.Image.button) + '")' }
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
     * @param {number} num - 人数
     */
    createNumberDiv: function (num) {
        var minusBtn = $('<div>', {
            text: '＜',
            'class': 'L00251-minus-btn',
            css: { 'background-image': 'url("' + decodeURIComponent(L00251.Image.box) + '")' }
        })
        var numberInput = $('<input>', {
            type: 'text',
            'class': 'L00251-number-input',
            value: num,
            maxlength: '2',
            title: '',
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
            'class': 'L00251-plus-btn',
            css: { 'background-image': 'url("' + decodeURIComponent(L00251.Image.box) + '")' }
        })
        var numberDiv = $('<div>', {
            'class': 'L00251-number',
            'data-number': L00251.peopleList[num]
        })
        numberDiv.append(minusBtn)
        numberDiv.append(div)
        numberDiv.append(plusBtn)

        return numberDiv;
    },

    /**
     * 行生成
     */
    createNewRow: function () {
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
            newEnd = ('0' + Math.min(2300, parseInt(newStart) + 100)).slice(-4)
        }
        else {
            newStart = ('0' + Math.min(2300, lastRow.find('.L00251-time').data('time-end'))).slice(-4)
            newEnd = ('0' + Math.min(2300, parseInt(newStart) + 100)).slice(-4)
        }

        var timeDiv = L00251.createTimeDiv(newStart, newEnd);
        var center = $('<div>', {
            "class": 'L00251-col-center'
        })
        center.append(timeDiv)

        // 人数設定
        var defNumber = $('.L00251-row[data-is-default="true"] .L00251-number-input').val()
        var numberDiv = L00251.createNumberDiv(defNumber);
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

    /**
     * 行生成(データ読み込み)
     */
    createRow: function (record) {
        // 削除ボタン生成
        var delBtn = L00251.createDeleteButton()
        var left = $('<div>', {
            "class": 'L00251-col-left'
        })
        left.append(delBtn)

        // 時間設定生成
        var newStart = ('0' + Math.min(2300, parseInt(record.start))).slice(-4)
        var newEnd = ('0' + Math.min(2400, parseInt(record.end))).slice(-4)

        var timeDiv = L00251.createTimeDiv(newStart, newEnd);
        var center = $('<div>', {
            "class": 'L00251-col-center'
        })
        center.append(timeDiv)

        // 人数設定
        var numberDiv = L00251.createNumberDiv(record.people);
        var right = $('<div>', {
            "class": 'L00251-col-right'
        })
        right.append(numberDiv)

        // 行生成
        var row = $('<div>', {
            "class": 'L00251-row',
            'data-row-num': L00251.getNewRowNum(record.no),
            'data-is-default': false,
            'data-update': record.update
        })

        row.append(left)
        row.append(center)
        row.append(right)

        return row
    },

    /**
     * 行単位データ取得
     */
    getRecord: function (row) {
        var elm = $(row)
        return {
            //洗車枠設定行番号
            noSetting: elm.data('row-num'),
            //基本設定フラグ
            flWDefault: elm.data('is-default') ? '1' : '0',
            //洗車枠開始時間
            tmWSpecSt: elm.find('.L00251-time').data('time-start'),
            //洗車枠終了時間
            tmWSpecEd: elm.find('.L00251-time').data('time-end'),
            //1時間あたりの作業人数
            noWPeople: elm.find('.L00251-number-input').val(),
            //更新日時
            dtkoshin: elm.data('update')
        }
    },

    /**
     * 時刻表示更新
     * @param {number} num - 行番号
     * @param {string} start - 開始時刻(yyyy/MM/dd hh:mm)
     * @param {string} end - 終了時刻(yyyy/MM/dd hh:mm)
     */
    updateTime: function (num, start, end) {
        var s = new Date(start)
        var e = new Date(end)

        var pad = function (num) {
            return ('0' + num.toString()).substr(-2)
        }
        var a = pad(s.getHours()) + pad(s.getMinutes())
        var b = pad(e.getHours()) + pad(e.getMinutes())
        L00251.updateTimeRaw(num, a, b)
    },

    /**
     * 時刻表示更新
     * @param {number} num - 行番号
     * @param {string} start - 開始時刻(hhmm)
     * @param {string} end - 終了時刻(hhmm)
     */
    updateTimeRaw: function (num, start, end) {
        var row = L00251.getRow(num)
        var timeDiv = row.find('.L00251-time')

        timeDiv.data('time-start', start)
        timeDiv.attr('data-time-start', start)
        timeDiv.data('time-end', end)
        timeDiv.attr('data-time-end', end)

        timeDiv.find('.L00251-time-start').text(L00251._insertColon(start))
        timeDiv.find('.L00251-time-end').text(L00251._insertColon(end))
    },

    /**
     * ボタンイベントハンドラ追加
     */
    setButtonEventHandler: function () {
        var plus = function (old) {
            var index = L00251.peopleList.indexOf(old.toString())
            return L00251.peopleList[Math.min(index + 1, L00251.peopleList.length - 1)]
        }
        var minus = function (old) {
            var index = L00251.peopleList.indexOf(old.toString())
            return L00251.peopleList[Math.max(index - 1, 0)]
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

        $('.L00251-plus-btn').off('touchstart')
        $('.L00251-plus-btn').on('touchstart', handler(plus))

        $('.L00251-minus-btn').off('touchstart')
        $('.L00251-minus-btn').on('touchstart', handler(minus))
    },

    /**
     * 時刻表示イベントハンドラ
     */
    timeEventHandler: function (event) {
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
                StartTime: now.getFullYear() + '/' + (now.getMonth() + 1) + '/' + now.getDay() + ' ' + L00251._insertColon(start),
                EndTime: now.getFullYear() + '/' + (now.getMonth() + 1) + '/' + now.getDay() + ' ' + L00251._insertColon(end),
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

    /**
     * 時刻表示イベントハンドラ追加
     */
    setTimeEventHandler: function () {
        $('.L00251-time-start').off()
        $('.L00251-time-end').off()

        $('.L00251-time-start').on('touchstart', L00251.timeEventHandler);
        $('.L00251-time-end').on('touchstart', L00251.timeEventHandler);
    },

    /* 処理中onパネル */
    onLoadingPanel: function () {
        $('#divLoadingIcon').show();
    },
    /* 処理中offパネル */
    offLoadingPanel: function () {
        $('#divLoadingIcon').hide();
    },

    /**
     * 登録データ取得
     */
    getData: function () {
        var list = $('.L00251-row[data-row-num]').toArray().reduce(function (acc, elm) {
            if ($(elm).data('row-num') >= 0) {
                acc.push(L00251.getRecord(elm))
            }
            return acc
        }, [])
        return list
    },

    /**
     * 時間設定重複チェック
     * @param {Object} data - 時間設定レコード配列
     */
    checkData: function (data) {
        // 作業人数が設定可能なものか確認
        if (!data.every(function (elm, index, array) {
            return L00251.peopleList.indexOf(elm.noWPeople) != -1
        })) {
            setTimeout(function () { alert('無効な作業人数が設定されています') }, 10)
            return false;
        }

        // 使用時間確認用の配列を用意
        var times = new Array(24)
        times.fill(0)

        // レコードを走査
        $.each(data, function (index, elm) {
            // 基本設定は除外
            if (elm.flWDefault == '1')
                return;

            var s = parseInt(elm.tmWSpecSt) / 100       // 開始時
            var len = parseInt(elm.tmWSpecEd) / 100 - s // 長さ

            // 設定済みの時間をカウント
            times = times.map(function (cur, index, array) {
                if (s <= index && index < s + len) {
                    return cur + 1;
                }
                else {
                    return cur;
                }
            })
        })

        // カウントした結果を判定
        if (times.every(function (cur, index, array) {
            return cur <= 1
        })) {
            // 全て１件以下の場合は重複無し
            return true;
        }
        else {
            // 重複設定抽出
            var conflicts = data.filter(function (setting) {
                // 設定対象時間範囲を切り出し
                var t = times.filter(function (time, idx) {
                    return setting.flWDefault == '0' &&
                        (parseInt(setting.tmWSpecSt) / 100 <= idx && idx < parseInt(setting.tmWSpecEd) / 100)
                })
                // 重複判定
                return t.some(function (time) {
                    return time > 1
                })
            })
            // 文字列化
            var msg = '下記のデータは重複しております\n' +
                    conflicts.map(function (elm) {
                        return L00251._insertColon(elm.tmWSpecSt.toString())
                            + ' ～ '
                            + L00251._insertColon(elm.tmWSpecEd.toString())
                    })
                    .join('\n')
            setTimeout(function () {
                alert(msg)
            }, 10)
            return false;
        }
    },

    /**
     * 登録
     */
    commit: function () {
        // 入力内容取得
        var data = L00251.getData()

        // エラーチェック後登録
        if (L00251.checkData(data)) {
            L00251.onLoadingPanel()
            $.ajax({
                url: L00251.Action.Commit,
                type: 'POST',
                data: JSON.stringify({
                    cdKaisya: L00251.cdKaisya,
                    cdTenpo: L00251.cdTenpo,
                    cdHanbaiten: L00251.cdHanbaiten,
                    data: data
                }),
                dataType: 'json',
                contentType: 'application/json'
            })
            .done(function (data, xhr, status) {
                if (data) {
                    L00251.onLoadingPanel()
                    window.location = L00251.backUrl;
                }
                else {
                    setTimeout(function () { alert("マスタの登録に失敗しました") }, 10);
                }
            })
            .always(function () {
                L00251.offLoadingPanel()
            })
        }
    },

    /**
     * 読み込み
     */
    load: function () {
        var list = $('#L00251-scroll')
        var p = $.ajax({
            url: L00251.Action.Load,
            type: 'POST',
            data: {
                cdKaisya: L00251.cdKaisya,
                cdTenpo: L00251.cdTenpo,
                cdHanbaiten: L00251.cdHanbaiten
            },
            async: true,
            success: function (data) {
                var d = $.parseJSON(data)
                $.each(d.hour, function (index, elm) {
                    if (elm.isDefault == '1') {
                        var def = $('.L00251-row[data-is-default="true"]')
                        L00251.updateTimeRaw(0, elm.start, elm.end)
                        def.data('update', elm.update)
                        def.find('.L00251-number-input').val(elm.people)
                    }
                    else {
                        L00251.createRow(elm).appendTo(list)
                    }
                })
                $.each(d.power, function (index, elm) {
                    L00251.peopleList.push(elm.people.toString())
                })
            }
        })
        return p
    },

    /**
     * スクロール位置を初期位置にする
     */
    defaultScroll: function(eventName) {
        // スクロールが上の場合
        if ($(eventName).scrollTop() <= 1) {
            $(eventName).scrollTop(1);
        }
        // スクロールの一番下の場合
        var scrollBottom = $(eventName).get(0).scrollHeight - $(eventName).get(0).offsetHeight - 1;
        if ($(eventName).scrollTop() >= scrollBottom) {
            $(eventName).scrollTop(scrollBottom);
        }
    },

    setScrollEvent: function () {

    }
}

// 初期化
$(function () {
    // スクロールを無効にする
    $(window).on('touchmove.noScroll', function (event) {
        event.preventDefault();
    })

    $(window).on('touchstart', function (event) {
        if (L00251.resetScrollFlag) {
            L00251.defaultScroll('#L00251-scroll');
            L00251.resetScrollFlag = false;
        }
    });
    // リストをタッチした時に
    $('#L00251-scroll').on('touchstart', function (event) {
        // スクロールバーが出ていたらスクロール無効を解除する
        if ($('#L00251-scroll').get(0).offsetHeight < $('#L00251-scroll').get(0).scrollHeight) {
            L00251.listScrollFlag = false;
            $(window).off('.noScroll');
            $(window).on('touchmove.noScroll', function (event) {
                if (event.originalEvent.changedTouches[0].clientY <= 0) {
                    L00251.resetScrollFlag = true;
                }
            });
        }
    });
    $('#L00251-scroll').on('scroll', function () {
        if (L00251.listScrollFlag) {
            L00251.defaultScroll('#L00251-scroll');
        }
    });
    // タッチ終了した時にスクロールを無効にする
    $(window).on('touchend', function (event) {
        L00251.listScrollFlag = true;
        // スクロールを無効にする
        $(window).off('.noScroll');
        $(window).on('touchmove.noScroll', function (event) {
            event.preventDefault();
        });
    });
    $('#L00251-scroll').on('scroll', function () {
        if (L00251.listScrollFlag) {
            L00251.defaultScroll('#L00251-scroll');
        }
    });

    // 追加ボタン
    $('#L00251-add-btn').on('touchstart', function (event) {
        var row = L00251.createNewRow()
        $('#L00251-scroll').append(row)
        L00251.setButtonEventHandler()
        L00251.setTimeEventHandler()
        L00251.setScrollEvent()
    })

    $('#L00251-regist-btn').on('touchstart', function (event) {
        L00251.commit();
        return false;
    })

    $('#L00251-cancel-btn').on('touchstart', function (event) {
        //$('.L00251-row[data-is-default=false]').remove()
        //L00251.load()
        //.done(function () {
        //    L00251.setButtonEventHandler()
        //    L00251.setTimeEventHandler()
        //})
        L00251.onLoadingPanel()
        window.location = L00251.backUrl;
        return false;
    })

    L00251.load()
    .done(function () {
        L00251.setButtonEventHandler()
        L00251.setTimeEventHandler()
    })
})
