/**
 * @fileoverview 詳細共通ヘッダーで利用するJavaScript
 */
OC9L00229 = function () {
}

OC9L00229.birthdayList = {};

/**
 * 一週間を示すミリ秒
 * @const {number}
 */
OC9L00229.ONE_WEEK_MILLISECONDS = 1000 * 60 * 60 * 24 * 7;

/**
 * 誕生日マークの表示を更新する
 * @param {string} date - 判定する日付(YYYYMMDD)
 */
OC9L00229.updateBirthdayMark = function (date) {

    if (OC9L00229.isBirthdayWithinOneWeek(date)) {
        $('#birthdayIcon').css('display', '');
    } else {
        $('#birthdayIcon').css('display', 'none');
    }
};

/**
 * 一週間以内に誕生日があるか判定する
 * @param {string} date - 判定する日付(YYYYMMDD)
 * @return {boolean} 一週間以内に誕生日がある場合は true
 */
OC9L00229.isBirthdayWithinOneWeek = function (date) {
    var re = false;
    for (var i = 0; i < OC9L00229.birthdayList.length; i++) {
        if (OC9L00229.isWithinOneWeek(date, OC9L00229.birthdayList[i])) {
            re = true;
            break;
        }
    }
    return re;
};

/**
 * 一週間以内か判定する
 * @param {string} date - 判定する日付(YYYYMMDD)
 * @param {string} birthday - 誕生日(YYYYMMDD)
 * @return {boolean} 一週間以内の場合は true
 */
OC9L00229.isWithinOneWeek = function (date, birthday) {
    // 判定する日付
    var nd = new Date(date.substr(0, 4), parseInt(date.substr(4, 2), 10) - 1, date.substr(6, 2));
    // 誕生日（年は判定する日付の年）
    var bd = new Date(date.substr(0, 4), parseInt(birthday.substr(4, 2), 10) - 1, birthday.substr(6, 2));
    if (nd.getMonth() == 0 && bd.getMonth() == 11) {
        bd.setFullYear(bd.getFullYear() - 1);
    }
    if (bd - nd < -OC9L00229.ONE_WEEK_MILLISECONDS) {
        bd.setFullYear(bd.getFullYear() + 1);
    }
    if (bd - nd <= OC9L00229.ONE_WEEK_MILLISECONDS) {
        return true;
    }
    return false;
};
/**
 * 値をセットする（Razorの構文エラー回避用）
 * @param {Object} value - 値
 * @return {Object} 値
 */
OC9L00229.setValue = function (value) {
    return value;
}