var L30336Model = {
    ActionPath: {
        GetTab: '',
        DeleteMemo: ''
    },
    IconPath: {
        Memo: '',
        DustBox: ''
    }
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
        var p = L3Common.getPartialView(L30336Model.ActionPath.GetTab,
            { selectTab: tabId })
        p.done(function (data) {
            $('.L30336-tab-holder').html(data)
            L30336.loadMemo($('.L30336-memo').data('memo-disp'));
        })
    },
    
    loadMemo: function (disp) {
        if (disp != null && disp == 'True') {
            $('.L30336-memo').css('display','');
        }
    },

    /* メモ削除 */
    deleteMemo: function (rttId, cstmrId, vclId) {
        L3Common.post(L30336Model.ActionPath.DeleteMemo,
            {
                rttId: rttId,
                cstmrId: cstmrId,
                vclId: vclId
            },
            function (data, textStatus, xhr) {
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
            })
    },

    toDustBox: function () {
        $('.L30336-memo').html($('<img>').attr('src', L30336Model.IconPath.DustBox))
    },

    toLabel: function () {
        $('.L30336-memo').html($('<img>').attr('src', L30336Model.IconPath.Memo))
    }
}

$(function () {
    L30336.load()

    $('.L30336-memo').draggable({
        cursor: 'move',
        helper: 'clone',
        scroll: false,
        zIndex: 20,
        distance: 30,  // ドラッグ開始と判定するまでの移動量
        start: function (event, ui) {
        },
        stop: function (event, ui) {
        }
    })

    $('.L30336-memo').droppable({
        accept: '.L30337-tag',
        tolerance: 'pointer',
        drop: function (event, ui) {
            if (ui.helper.hasClass('L30337-tag')) {
                var elm = $(ui.helper)
                var id = elm.data('id')
                var cstmr = elm.data('cstmr')
                var vcl = elm.data('vcl')
                L30336.deleteMemo(id, cstmr, vcl);
                return;
            }
        }
    })
})
