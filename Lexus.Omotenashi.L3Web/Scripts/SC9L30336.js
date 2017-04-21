var L30336Model = {
    ActionPath: '/SC9L30336/GetTab'
}

var L30336 = {
    /**
     * クリックイベントハンドラ
     * @param {EventHandler} e
     * @param {string} address - 遷移先アドレス
     */
    onClick: function (e, address) {
        if (!L3Common.isNullOrEmpty(address))
            $('#L3-divLoadingIcon').show();
            window.location = address
    },

    /**
     * タブ読み込み
     */
    load: function () {
        var tabId = L3Common.getUrlVars()['Tab']
        var p = L3Common.getPartialView(L30336Model.ActionPath,
            { selectTab: tabId })
        p.done(function (data) {
            $('.L30336-tab-holder').prop('outerHTML', data)
        })
    }
}

$(function () {
    L30336.load()
})
