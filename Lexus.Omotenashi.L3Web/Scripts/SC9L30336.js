var SC9L30336 = {
    /**
     * クリックイベントハンドラ
     * @param {EventHandler} e
     * @param {string} address - 遷移先アドレス
     */
    onClick: function (e, address) {
        if (!L3Common.isNullOrEmpty(address))
            window.location = address
    }
};