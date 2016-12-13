$(function () {

    // 登録ボタン
    $('#L30403-Regist').on('click', function () {
        // 登録処理
        // ...

        // ポップアップを閉じる
        parent.closePopup();
    });

    // キャンセルボタン
    $('#L30403-Cancel').on('click', function () {
        // ポップアップを閉じる
        parent.closePopup();
    });

    // ＋、－ボタン
    $('td.L30403-Table-Btn').on('click', function () {
        // 行
        var row = $(this).closest('tr').index();
        // 列
        var col = this.cellIndex;
        // console.log('行: ' + (row+1) + ', 列: ' + (col+1));

        // 駐車不可台数の取得
        var count = parseInt($('tr').eq(row).children().eq(1).text());
        switch (col) {
            case 2:
                count += 1;
                break;
            case 3:
                // 台数が負の値にはならない
                if (count > 0) {
                    count -= 1;
                }
                break;
            default:
                break;
        }
        // 結果の反映
        $('tr').eq(row).children().eq(1).text(count);
    });
});