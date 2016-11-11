//
function dateSubmit() {
    var date = $('.day-picker-j').val();
    var mainOption = $('[id=main] option:selected').val();
    var sabOption = $('[id=sab] option:selected').val();
    if (sabOption != '-') {
        $("#filterForm").append('<input name="date" type="hidden" value="' + date + '" />');
        $("#filterForm").append('<input name="mainFilter" type="hidden" value="' + mainOption + '" />');
        $("#filterForm").append('<input name="sabFilter" type="hidden" value="' + sabOption + '" />');
        $("#filterForm").submit();
    }
}
//
function csv() {
    var name = document.getElementById('csvName').value;
    var text = document.getElementById('csvData').value;
    var bom = new Uint8Array([0xEF, 0xBB, 0xBF]);

    //ファイル作成
    var blob = new Blob([bom, text], {
        type: 'text/csv'
    });

    //ダウンロード実行
    if (window.navigator.msSaveOrOpenBlob) {
        //IEの場合
        navigator.msSaveBlob(blob, name);
    } else {
        //IE以外(Chrome, Firefox)
        var downloadLink = $('<a></a>');
        downloadLink.attr('href', window.URL.createObjectURL(blob));
        downloadLink.attr('download', name);
        downloadLink.attr('target', '_blank');

        $('body').append(downloadLink);
        downloadLink[0].click();
        downloadLink.remove();
    }
}
//
$(function () {
    // フィルター切り替え機能
    $('#main').change(function () {
        var optionText = $('#main option:selected').val();
        if (optionText == '1') {
            $('#status').show();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
        } else if (optionText == '2') {
            $('#status').hide();
            $('#mokuteki').show();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
        } else if (optionText == '3') {
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').show();
            $('#tanto').hide();
            $('#service').hide();
        } else if (optionText == '4') {
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').show();
            $('#service').hide();
        } else if (optionText == '5') {
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').show();
        }
        $('.sabFilter').val('すべて');
        $('.schedule-chip').show();
        $('.already-chip').show();
    });
    // ステータスフィルター切り替え機能
    $('.sabFilter').change(function () {
        var optionText = $('#' + this.id + ' option:selected').val();
        if (optionText == 'すべて') {
            $('.schedule-chip').show();
            $('.already-chip').show();
        } else {
            $('.schedule-chip').hide();
            $('.already-chip').hide();
            $('.' + optionText).show();
        }
    });
    // グラフ表示
    $("#graph-open").click(function () {
                $('#graph').fadeIn('fast');
    });
    $('#graph-button').click(function () {
            $('#graph').fadeOut('fast');
        });
});

// 新規予約画面呼び出し
function openShinkiYoyaku() {
    alert('新規予約画面表示');
}

// 試乗予約画面呼び出し
function openShijouYoyaku() {
    alert('試乗予約画面表示');
}
