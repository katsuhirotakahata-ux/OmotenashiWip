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
    var text = 'CSV形式で来店実績のデータを出力します';
    var name = 'YYYYMMDD_来店実績.csv'

    var blob = new Blob([text], { type: 'text/plain' }); // バイナリデータを作ります。

    // IEか他ブラウザかの判定
    if (window.navigator.msSaveBlob) {
        // IEなら独自関数を使います。
        window.navigator.msSaveBlob(blob, name);
    } else {
        // それ以外はaタグを利用してイベントを発火させます
        var a = document.createElement("a");
        a.href = URL.createObjectURL(blob);
        a.target = '_blank';
        a.download = name;
        a.click();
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
});