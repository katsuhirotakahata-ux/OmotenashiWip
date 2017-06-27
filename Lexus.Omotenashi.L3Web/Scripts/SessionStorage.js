/**
 * @fileoverview SessionStorageに保存する情報を管理する
 */
SessionStorage = function () {
};

/**
 * 検索の種別を設定します。
 * @param {number} type 0:名前 1:車番
 */
SessionStorage.setSearchType = function (type) {
    var storage = sessionStorage;
    storage.setItem('LOmotenashi.Search.Type', type);
};

/**
 * 検索の種別を取得します。
 * @returns {number} 0:名前 1:車番
 */
SessionStorage.getSearchType = function () {
    var storage = sessionStorage;
    return storage.getItem('LOmotenashi.Search.Type');
};

/**
 * 検索の種別を削除します。
 */
SessionStorage.removeSearchType = function () {
    var storage = sessionStorage;
    storage.removeItem('LOmotenashi.Search.Type');
};

/**
 * 検索の入力値を設定します。
 * @param {string} value
 */
SessionStorage.setSearchValue = function (value) {
    var storage = sessionStorage;
    storage.setItem('LOmotenashi.Search.Value', value);
};

/**
 * 検索の入力値を取得します。
 * @returns {string} value
 */
SessionStorage.getSearchValue = function () {
    var storage = sessionStorage;
    return storage.getItem('LOmotenashi.Search.Value');
};

/**
 * 検索の入力値を削除します。
 */
SessionStorage.removeSearchValue = function () {
    var storage = sessionStorage;
    storage.removeItem('LOmotenashi.Search.Value');
};