/**
 * @fileoverview SessionStorageに保存する情報を管理する
 */
SessionStorage = function () {
};

/**
 * SessionStorageで利用するKeyを定義
 */
SessionStorage.CONST = {
    SEARCH_TYPE: "LOmotenashi.Search.Type",
    SEARCH_VALUE: "LOmotenashi.Search.Value",
    SEARCH_RTT: "LOmotenashi.Search.Rttid",
    SEARCH_CHIPNO: "LOmotenashi.Search.Chipno"
};

/**
 * 検索の種別を設定します。
 * @param {number} type 0:名前 1:車番
 */
SessionStorage.setSearchType = function (type) {
    var storage = sessionStorage;
    storage.setItem(SessionStorage.CONST.SEARCH_TYPE, type);
};

/**
 * 検索の種別を取得します。
 * @returns {number} 0:名前 1:車番
 */
SessionStorage.getSearchType = function () {
    var storage = sessionStorage;
    return storage.getItem(SessionStorage.CONST.SEARCH_TYPE);
};

/**
 * 検索の種別を削除します。
 */
SessionStorage.removeSearchType = function () {
    var storage = sessionStorage;
    storage.removeItem(SessionStorage.CONST.SEARCH_TYPE);
};

/**
 * 検索の入力値を設定します。
 * @param {string} value
 */
SessionStorage.setSearchValue = function (value) {
    var storage = sessionStorage;
    storage.setItem(SessionStorage.CONST.SEARCH_VALUE, value);
};

/**
 * 検索の入力値を取得します。
 * @returns {string} value
 */
SessionStorage.getSearchValue = function () {
    var storage = sessionStorage;
    return storage.getItem(SessionStorage.CONST.SEARCH_VALUE);
};

/**
 * 検索の入力値を削除します。
 */
SessionStorage.removeSearchValue = function () {
    var storage = sessionStorage;
    storage.removeItem(SessionStorage.CONST.SEARCH_VALUE);
};

/**
 * 検索対象の来店通知IDを設定します。
 * @param {string} rttId
 */
SessionStorage.setSearchRtt = function (rttId) {
    var storage = sessionStorage;
    storage.setItem(SessionStorage.CONST.SEARCH_RTT, rttId);
};

/**
 * 検索対象の来店通知IDを取得します。
 * @returns {string} rttId
 */
SessionStorage.getSearchRtt = function () {
    var storage = sessionStorage;
    return storage.getItem(SessionStorage.CONST.SEARCH_RTT);
};

/**
 * 検索対象の来店通知IDを削除します。
 */
SessionStorage.removeSearchRtt = function () {
    var storage = sessionStorage;
    storage.removeItem(SessionStorage.CONST.SEARCH_RTT);
};

/**
 * 検索対象のチップNoを設定します。
 * @param {string} chipNo
 */
SessionStorage.setSearchChipNo = function (chipNo) {
    var storage = sessionStorage;
    storage.setItem(SessionStorage.CONST.SEARCH_CHIPNO, chipNo);
};

/**
 * 検索対象のチップNoを取得します。
 * @returns {string} chipNo
 */
SessionStorage.getSearchChipNo = function () {
    var storage = sessionStorage;
    return storage.getItem(SessionStorage.CONST.SEARCH_CHIPNO);
};

/**
 * 検索対象のチップNoを削除します。
 */
SessionStorage.removeSearchChipNo = function () {
    var storage = sessionStorage;
    storage.removeItem(SessionStorage.CONST.SEARCH_CHIPNO);
};

/**
 * SessionStorageの中身を初期化します。
 */
SessionStorage.clearSession = function () {
    sessionStorage.clear();
};