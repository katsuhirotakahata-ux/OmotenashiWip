;/**
 * 表示形式を取得する
 */
var format = $('#updateDate').attr('class');

/**
 * 1000ミリ秒ごとに現在時間を取得する
 */
SetTime();
setInterval(SetTime, 1000);

/**
 * 現在時間を取得する
 */
function SetTime() {
    $('#updateDate').text(formatDate(new Date()));
}
/**
 * 日付をフォーマットする
 * @param  {Date}   aDate     日付
 * @return {String}          フォーマット済み日付
 */
function formatDate(aDate) {
    var date = '';
    if (format == 'AM') {
        var AmPm = 'AM ';
        if ((Number(aDate.getHours()) / 12) >= 1) {
            AmPm = 'PM ';
        }
        $('#updateAmpm').text(AmPm);
        date += ('0' + (Number(aDate.getHours()) % 12)).slice(-2);
        date += ':';
        date += ('0' + aDate.getMinutes()).slice(-2);
    } else {
        $('#updateAmpm').text('');
        date += ('0' + aDate.getHours()).slice(-2);
        date += ':';
        date += ('0' + aDate.getMinutes()).slice(-2);

    }
    return date;
}

/**
* 時間表示コントロールクリック時、表示切替を行う
*/
$('#updateDate').click(function() {
    if ($('#updateDate').attr('class') == 'AM') {
        $('#updateDate').attr('class', '24');
        format = '24';
    } else {
        $('#updateDate').attr('class', 'AM');
        format = 'AM';
    }
});
