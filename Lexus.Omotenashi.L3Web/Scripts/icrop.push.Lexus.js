/**
 * @fileOverview Push通知中継機能(ブラウザ).
 *
 * @author NSK 浅野
 * @version 1.00/GL
 */

if ((typeof icrop) == 'undefined') {
  var icrop = {};
}

/**
 * 当機能を実装するオブジェクト
 */
icrop.push = {};


/**
 * WebSocketの接続先URL
 * @return {String}
 */
icrop.push.C_WEB_SOCKET_URL = 'ws://' + PUSH_SERVER_IP + '/Push/PushService.svc';

/**
 * 接続タイプの定数
 * @return {Integer}
 */
icrop.push.C_CONNECTION_TYPE_NONE = 0;
icrop.push.C_CONNECTION_TYPE_WEB_SOCKET = 1;
icrop.push.C_CONNECTION_TYPE_URL_SCHEME = 2;


/**
 * URLスキーム名の定数(関連:icrop.push._getActionType)
 * @return {String}
 */
icrop.push.C_URL_SCHEME_ICROP = 'icrop';


/**
 * URLスキームのログインコマンド名の定数
 * @return {String}
 */
icrop.push.C_COMMAND_LOGIN = 'icrop:lgin:';


/**
 * URLスキームのログアウトコマンド名の定数
 * @return {String}
 */
icrop.push.C_COMMAND_LOGOUT = 'icrop:lgot:';


/**
 * URLスキームのxml送信用コマンド名の定数
 * @return {String}
 */
icrop.push.C_COMMAND_RAWXML = 'icrop:rawxml:';


/**
 * URLスキームのログコマンド名の定数
 * @return {String}
 */
icrop.push.C_COMMAND_LOG = 'icrop:log:';


/**
 * URLスキームに続く命令文字列の定数(関連:icrop.push._getActionType)
 * @return {String}
 */
icrop.push.C_ICROP_ACTION = 'action';
icrop.push.C_ICROP_XML = 'xml';


/**
 * 命令タイプ定数(関連:icrop.push._getActionType)
 * @return {Integer}
 */
icrop.push.C_ACTION_TYPE_ICROP_NONE = 0;
icrop.push.C_ACTION_TYPE_ICROP_ACTION = 1;
icrop.push.C_ACTION_TYPE_ICROP_XML = 2;


/**
 * URLスキームおよびそのデータのデリミタ
 * @return {String}
 */
icrop.push.C_COMMAND_DELIMITER = ':';

/**
 * URLスキームの初回実行間隔(ミリ秒)。iOSアプリで使用．
 * @return {Number}
 */
icrop.push.C_URLSCHEME_EXECUTION_INIT_INTERVAL_IN_MILLISECONDS = 1;

/**
 * URLスキームの実行間隔(ミリ秒)。iOSアプリで使用.
 * @return {Number}
 */
icrop.push.C_URLSCHEME_EXECUTION_INTERVAL_IN_MILLISECONDS = 500;

/**
 * Initializeの実行の遅延時間
 * @return {Number}
 */
icrop.push.C_INITIALIZE_DELAY_IN_MILLISECONDS = 500;

/**
 * WebSocket利用時 menuRedirectCallback のコールバック関数を呼び出す前の待ち時間
 * @return {Number}
 */
icrop.push.C_WAIT_TIME_BEFORE_MENUREDIRECTCALLBACK_IN_MILLISECONDS = 500;


/**
 * WebSocketのインスタンスを保持。PC端末アプリで使用.
 * @return {WebSocket}
 */
icrop.push._websocket = null;


/**
 * icrop.getUser関数から取得するユーザIDを保持する.
 * この値は _initializeUser 関数で設定する.
 * @return {String}
 */
icrop.push._iCropUserID = null;


/**
 * Pushサーバーにログイン要求を行ったユーザIDを保持する.
 * @return {Array}
 */
icrop.push._loginUsers = [];


/**
 * 実行待ちのコマンドを保持するキュー
 * @return {Array}
 */
icrop.push._commandQueue = [];

/**
 * URLスキーム実行キューを処理中かどうかのフラグ.
 * @return {Boolean}
 */
icrop.push._isInExecutingUrlSchemeQueue = false;

/**
 * ブラウザへコンソール出力
 */
icrop.push._log = function(aLogString) {
  if (window.console && (typeof console.log) == 'function') {
    console.log(aLogString);
  }
};

/**
 * エラーオブジェクトからエラー詳細を取得.
 * @param {Error} aError エラーオブジェクト
 * @return {String} エラー詳細
 */
icrop.push._getDetailError = function(aError) {
  return /Firefox/i.test(navigator.userAgent)
		? (aError.message + '\n' + aError.stack.replace(/(.+)/g, '\tat $1'))
		: (aError.stack || aError.message)
};

/**
 * WebSocketが再接続可能かどうか状態保持.
 * @return {WebSocket}
 */
icrop.push._isReconnectable = true;

/**
 * Push通知中継機能に接続するための初期化
 * および getUser関数より取得したユーザIDでのログインコマンド実行.
 *
 * @return {Boolean} 初期化成功時に真を返す
 */
icrop.push.Initialize = function() {
  var success = false;

  try {
    icrop.push.RemoveDisconnectionLog();
    icrop.push._initializeWebSocket();
    success = true;
    icrop.push._initializeUser();
  }
  catch (e) {
    icrop.push._log(
			'error at icrop.push.Initialize - error=' + icrop.push._getDetailError(e));
    success = false;
  }

  icrop.push._log('icrop.push.Initialize returns ' + success);
  return success;
};

/**
 * Push通知中継機能へのコマンド送信.
 *
 * @param {String} aCommandString 送信する命令文字列
 *   文字列以外またはコロンを含まない文字列を指定した場合は処理を実行しない
 * @example icrop.push.Execute('icrop:log:HELLO');
 */
icrop.push.Execute = function(aCommandString) {
  if ((typeof aCommandString) !== 'string') {
    icrop.push._log('icrop.push.Executeに渡された引数が文字列では無いため処理を実行しません');
    return;
  }

  if (aCommandString.indexOf(icrop.push.C_COMMAND_DELIMITER) === -1) {
    icrop.push._log('icrop.push.Executeに渡された引数に :(コロン) が含まれないため処理を実行しません');
    return;
  }

  icrop.push._manageLoginUsers(aCommandString);

  icrop.push._executeWithWebSocket(aCommandString);

  /*
    switch(icrop.push._connectionType) {
      case icrop.push.C_CONNECTION_TYPE_URL_SCHEME:
        icrop.push._executeWithUrlScheme(aCommandString);
        break;
        
      case icrop.push.C_CONNECTION_TYPE_WEB_SOCKET:
        icrop.push._executeWithWebSocket(aCommandString);
        break;
      
      case icrop.push.C_CONNECTION_TYPE_NONE:
      default:
              icrop.push._log('Connection type is none');
        break;
    } // end of switch
  */
};


/**
 * Push通知転送I/F形式のXMLをPush通知中継機能へ送信
 * 
 * @param aXmlString XMLノードではなくXML文字列
 *   ここに含まれる改行は半角スペースに変換される
 *   この文字列はXMLとして不正な場合はXMLの送信は実行されない
 */
icrop.push.SendXml = function(aXmlString) {
  if (!icrop.push._validateXml(aXmlString)) {
    icrop.push._log('icrop.push.SendXml : aXmlString is invalid. aXmlString = ' + aXmlString);
    return;
  }

  aXmlString = aXmlString.replace(/(?:\r\n|\r|\n)/g, ' ');
  /*
    switch(icrop.push._connectionType) {
      case icrop.push.C_CONNECTION_TYPE_URL_SCHEME:
        icrop.push._xmlQueue.push(aXmlString);
        icrop.push.Execute('icrop:xmlforward?paramMethod=icrop.push.GetXml');
        break;
  
      case icrop.push.C_CONNECTION_TYPE_WEB_SOCKET:
        icrop.push.Execute('icrop:xml:' + aXmlString);
        break;
  
      default:
        break;
    } // end of switch
  */
};

/**
 * URLスキームを実行キューに追加.
 *
 * URLスキームを短時間に連続実行すると最後のURLスキームしか
 * 実行されないため一定時間ごとにURLスキームを実行する.
 *
 * @param urlScheme 実行するURLスキーム
 */
/*
icrop.push._registerUrlSchemeQueue = (function(){
	// キューに登録されたコマンドを実行
	var executeUrlScheme = function() {
		if (icrop.push._commandQueue.length != 0) {
			var command = icrop.push._commandQueue.shift();
			window.location = command;
			icrop.push._log('icrop.push._registerUrlSchemeQueue send aCommandString=' + command);
			setTimeout(executeUrlScheme, icrop.push.C_URLSCHEME_EXECUTION_INTERVAL_IN_MILLISECONDS);
		}
		else {
			// キューにデータが存在しない場合は実行フラグをOFF
			icrop.push._isInExecutingUrlSchemeQueue = false;
		}
	};

	// icrop.push._registerUrlSchemeQueue の関数本体
	return function(aUrlScheme) {
		icrop.push._commandQueue.push(aUrlScheme);

		if (!icrop.push._isInExecutingUrlSchemeQueue) {
			// URLスキーム実行中でなければ処理開始
			icrop.push._isInExecutingUrlSchemeQueue = true;
			setTimeout(executeUrlScheme, icrop.push.C_URLSCHEME_EXECUTION_INIT_INTERVAL_IN_MILLISECONDS);
		}
	};
})();
*/

/**
 * icrop:lgin: または icrop:lgot: のコマンドである場合に
 * ユーザIDを _loginUsers に登録または削除する.
 */
icrop.push._manageLoginUsers = function(aCommandString) {
  var returnXml = '';
  if (!aCommandString) return returnXml;

  if (icrop.push.C_COMMAND_LOGIN === aCommandString.substring(0, icrop.push.C_COMMAND_LOGIN.length)) {
    // ログインコマンドを実行する場合
    var userID = aCommandString.substring(icrop.push.C_COMMAND_LOGIN.length, aCommandString.length);
    if (userID.length != 0) {
      var isContainsUserID = false;
      for (var i = 0, l = icrop.push._loginUsers.length; i < l; i++) {
        if (icrop.push._loginUsers[i] === userID) {
          isContainsUserID = true;
          break;
        }
      }

      if (!isContainsUserID) {
        icrop.push._loginUsers.push(userID);
      }

      // xml送信用のコマンド作成
      returnXml += 'icrop:rawxml:';
      returnXml += icrop.push._generateLoginXml();
    }
  }
  else if (icrop.push.C_COMMAND_LOGOUT === aCommandString.substring(0, icrop.push.C_COMMAND_LOGOUT.length)) {
    // ログアウトコマンドを実行する場合
    var userID = aCommandString.substring(icrop.push.C_COMMAND_LOGOUT.length, aCommandString.length);
    if (userID.length != 0) {
      for (var i = icrop.push._loginUsers.length - 1; i >= 0; i--) {
        if (userID === icrop.push._loginUsers[i]) {
          icrop.push._loginUsers.splice(i, 1);
        }
      }

      returnXml += 'icrop:rawxml:';
      returnXml += icrop.push._generateLogoutXml();
    }
  }
};


/**
 * SMBからi-CROPのメインメニューに画面遷移する際のコールバック関数.
 * 基盤より呼び出される。
 * icrop.push ではなく icrop オブジェクトのプロパティである点に注意.
 *
 * @param {String} aScreenID 画面ID
 * @param {Function} aCallback 処理終了後に呼び出す必要のあるコールバック関数
 */
icrop.menuRedirectCallback = function(aScreenID, aCallback) {
  var queue = icrop.push._commandQueue;

  // 自動ログアウト
  var loginUsersCopy = icrop.push._loginUsers.slice(0);
  for (var i = 0, l = loginUsersCopy.length; i < l; i++) {
    var userID = loginUsersCopy[i];
    if (userID.length != 0 && userID != icrop.push._iCropUserID) {
      icrop.push.Execute(icrop.push.C_COMMAND_LOGOUT + userID);
    }
  }

  // コールバック関数の実行
  // 少し待ってからコール
  setTimeout(function() {
    aCallback();
  }, icrop.push.C_WAIT_TIME_BEFORE_MENUREDIRECTCALLBACK_IN_MILLISECONDS);
  /*
    switch(icrop.push._connectionType) {
      case icrop.push.C_CONNECTION_TYPE_URL_SCHEME:
        // iOS端末の場合はURLスキームの実行停止状態まで待つ
        var timerID = setInterval(function(){
          if (!icrop.push._isInExecutingUrlSchemeQueue) {
            clearInterval(timerID);
            aCallback();
          }
        }, 8);
        break;
  
      case icrop.push.C_CONNECTION_TYPE_WEB_SOCKET:
        // PC端末の場合は少し待ってからコール
        setTimeout(function(){
          aCallback();
        }, icrop.push.C_WAIT_TIME_BEFORE_MENUREDIRECTCALLBACK_IN_MILLISECONDS);
        break;
  
      default:
        aCallback();
        break;
    } // end of switch
  */
};


/**
 * icrop.push._xmlQueueから要素を1つ取り出す(iOS用)
 *
 * @return {String} 
 */
icrop.push.GetXml = function() {
  if (icrop.push._xmlQueue.length != 0) {
    var xml = icrop.push._xmlQueue.shift();
    return xml ? xml : null;
  }
  else {
    //icrop.push._sendLog('icrop.push._xmlQueue is empty');
    icrop.push._log('icrop.push._xmlQueue is empty');
    return null;
  }
};


/**
 * SendXml で渡されたXML文字列を保持(iOS用)
 * @return {String}
 */
icrop.push._xmlQueue = [];


/**
 * 接続の種類
 * icrop.push.C_CONNECTION_TYPE_から始まる定数値を保持する
 * @return {String}
 */
/*
icrop.push._connectionType = (function() {
    try {
		if (/like Mac OS X/i.test(navigator.userAgent)) {
			return icrop.push.C_CONNECTION_TYPE_URL_SCHEME;
		}
		else if ('WebSocket' in window) {
			return icrop.push.C_CONNECTION_TYPE_WEB_SOCKET;
		}
		else {
			icrop.push._log('icrop.push.js does not support this browser');
		}
    }
    catch(e) {
        icrop.push._log(icrop.push._getDetailError(e));
    }
    
    return icrop.push.C_CONNECTION_TYPE_NONE;
})();
*/


/**
 * ユーザ初期化処理
 * UserIDを取得してログイン命令を送信
 */
icrop.push._initializeUser = function() {
  if ((typeof icrop.getUser) !== 'function') {
    return;
  }

  var user = icrop.getUser();
  if (user && user != '') {
    icrop.push._iCropUserID = user;
    icrop.push.Execute('icrop:lgin:' + user);
  }
};


/**
 * WebSocket接続の初期化
 */
icrop.push._initializeWebSocket = function() {
  // WebSocket を使用してPC基盤へセッション確立
  var webSocket = new WebSocket(icrop.push.C_WEB_SOCKET_URL);

  // WebSocketID
  var webSocketId = '';

  // 接続判定用
  var webSocketOpen = true;

  // PINGを投げるタイミングを設定する(ミリ秒)
  var pingTimer = 10000;

  // PINGのログ出力用メッセージ
  var pingMessage = ' message : PING';

  // PONGをチェックするタイミングを設定する(ミリ秒)
  var pongTimer = 5000;

  // PONGのログ出力用メッセージ
  var pongMessage = ' message : PONG';

  // PONGのチェック後にPINGを投げるタイミング
  var pingInterval = pingTimer - pongTimer;

  // PONGを受け取っているかの判定用
  var pongFlag = false;

  // PONGを受け取れないメッセージ
  var timeoutMessage = ' message : PONG TIME OUT';

  webSocket.onmessage = function(aEvent) {
    // PONG受信
    if (aEvent.data == 'PONG') {
      pongFlag = true;
      icrop.push._log(icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService OnMessage. ' + webSocketId + pongMessage);
      return;
    }

    // WebSocketID通知応答
    var start = aEvent.data.indexOf('<WebSocketID>');
    if (start != -1) {
      icrop.push.WebSocketIdResult(aEvent);
      return;
    }

    // ログインコマンド受信応答
    var loginResult = aEvent.data.indexOf('<FunctionID>LoginResult</FunctionID>');
    if (loginResult != -1) {
      icrop.push.LoginResult(aEvent);
      return;
    }

    // 受信確認応答
    var ack = aEvent.data.indexOf('<MessageID>');
    if (ack != -1) {
      icrop.push.SendAck(aEvent);
    }

    // 既存の処理
    try {
      if ((typeof ReceiveXML) === 'function') {
        ReceiveXML(aEvent.data);
        executed = true;
      } else {
        icrop.push._log('ReceiveXMLは関数ではありません');
      }
    } catch (e) {
      icrop.push._log('error at icrop.push._onmessageCallback aEvent.data='
        + aEvent.data + ' - error=' + icrop.push._getDetailError(e));
    }
  };

  webSocket.onopen = function(aEvent) {
    icrop.push._log(icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService OnOpended. ');
    icrop.push._log('called WebSocket#onopen');

    // 登録されているユーザを全て通知しなおす。
    for (var i = 0, l = icrop.push._loginUsers.length; i < l; i++) {
      var command = icrop.push._generateLoginXml(icrop.push._loginUsers[i]);
      icrop.push._websocket.send(command);
      icrop.push._log('icrop.push._executeWithWebSoket send aCommandString=' + command);
    }
    // キューに溜まっているコマンドを全て実行しキューを空にする
    while (icrop.push._commandQueue.length != 0) {
      var command = icrop.push._commandQueue.shift();
      icrop.push._websocket.send(command);
      icrop.push._log('icrop.push._executeWithWebSoket send aCommandString=' + command);
    }
    // 接続成功時、前回の接続情報があれば切断する
    if (icrop.push.lastWebsocket) {
      icrop.push.lastWebsocket.close();
      icrop.push.lastWebsocket = null;
    }
  };

  webSocket.onclose = function(aEvent) {
    var DisconnectionLog = icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService OnClosed. ' + webSocketId;
    icrop.push._log(DisconnectionLog);
    icrop.push._log('called WebSocket#onclose');
    if (webSocketOpen) {
      webSocketOpen = false;
      // ログを保存
      icrop.push.SetLocalStorage(icrop.push.DISCONNECTION_LOG_KEY, DisconnectionLog);
      // 再接続
      icrop.push._initializeWebSocket();
    }
  };

  webSocket.onerror = function(aEvent) {
    icrop.push._log(icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService OnError. ' + webSocketId);
    icrop.push._log('called WebSocket#onerror');
    icrop.push._log(aEvent);
  };

  // WebSocketID通知応答
  icrop.push.WebSocketIdResult = function (aEvent) {
    webSocketId = icrop.push.GetTagValue(aEvent.data, 'WebSocketID');
    var ipAddress = icrop.push.GetTagValue(aEvent.data, 'IpAddress');
    icrop.push.CreateDevicdID(webSocketId, ipAddress);
    webSocketId = '[WebSocketID:' + webSocketId;
    if (ipAddress) {
      webSocketId = webSocketId + ',IpAddress:' + ipAddress;
    }
    webSocketId = webSocketId + ']';
    var sendMessage = '[DeviceID:' + icrop.push.GetDeviceID() + '], ' + webSocketId + ', [UserID:' + icrop.getUser() + ']';
    icrop.push._log(sendMessage);
    pongFlag = true;
  };

  // ログインコマンド受信応答
  icrop.push.LoginResult = function (aEvent) {
    var to = icrop.push.GetTagValue(aEvent.data, 'TransferOptions');
    var t1String = icrop.push.GetTagValue(to, 'T1');
    var t2String = icrop.push.GetTagValue(to, 'T2');
    var t3String = icrop.push.GetTagValue(to, 'T3');
    var t1 = icrop.push.ToDate(t1String);
    var t2 = icrop.push.ToDate(t2String);
    var t3 = icrop.push.ToDate(t3String);
    var t4 = icrop.push.UtcDateTime();
    var offset = ((t1.getTime() - t2.getTime()) + (t4.getTime() - t3.getTime())) / 2;
    var roundtrip = t4.getTime() - t1.getTime();
    var dest = icrop.push.GetTagValue(aEvent.data, 'Destination');
    var user = icrop.push.GetTagValue(dest, 'UserID');
    var command = icrop.push._generateOffsetXml(user, t1, t2, t3, t4, offset, roundtrip);
    icrop.push._websocket.send(command);
    icrop.push._log('icrop.push._executeWithWebSoket send aCommandString=' + command);
    icrop.push._log(icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService OnMessage. ' + webSocketId +
      ' Offset:' + (offset * 0.001).toFixed(3) + ', Roundtrip:' + (roundtrip * 0.001).toFixed(3));
  };

  // 受信確認応答
  icrop.push.SendAck = function (aEvent) {
    var to = icrop.push.GetTagValue(aEvent.data, 'TransferOptions');
    var messageId = icrop.push.GetTagValue(to, 'MessageID');
    if (messageId) {
      var dest = icrop.push.GetTagValue(aEvent.data, 'Destination');
      var user = icrop.push.GetTagValue(dest, 'UserID');
      var command = icrop.push._generateAckXml(user, messageId);
      icrop.push._websocket.send(command);
      icrop.push._log(icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService OnMessage. ' + webSocketId + ' ACK MessageID:' + messageId);
    }
  };

  // pingを送信する
  icrop.push.SendPing = function() {
    if (webSocketOpen) {
      icrop.push._websocket.send('PING [TIME:' + icrop.push.FormatDate(icrop.push.UtcDateTime()) + ']');
      icrop.push._log(icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService Send. ' + webSocketId + pingMessage);
      setTimeout(icrop.push.CheckPong, pongTimer);
    }
  }

  // pongを受け取ったかを確認する
  icrop.push.CheckPong = function() {
    if (webSocketOpen) {
      if (pongFlag) {
        pongFlag = false;
        setTimeout(icrop.push.SendPing, pingInterval);
      } else {
        webSocketOpen = false;
        var DisconnectionLog = '';
        if (webSocketId) {
          DisconnectionLog = icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService Timeout. ' + webSocketId + timeoutMessage;
          // ログを保存
          icrop.push.SetLocalStorage(icrop.push.DISCONNECTION_LOG_KEY, DisconnectionLog);
          // 前回の接続情報を保存
          icrop.push.lastWebsocket = icrop.push._websocket;
        } else {
          DisconnectionLog = icrop.push.FormatDate(icrop.push.UtcDateTime()) + ',' + 'WebSocketService Timeout. message : Connection failure';
          // OnOpenイベント無効化
          icrop.push._websocket.onopen = null;
        }
        // ログ出力
        icrop.push._log(DisconnectionLog);
        // OnMessageイベント無効化
        icrop.push._websocket.onmessage = null;
        // 再接続
        icrop.push._initializeWebSocket();
      }
    }
  }

  icrop.push._websocket = webSocket;
  setTimeout(icrop.push.CheckPong, pongTimer);
};


/**
 * コマンド文字列に指定された命令の種類を取得する
 *
 * @param {String} aSchemeName 
 *   例えばコマンドが icrop:action:DUMMY の場合は icrop の部分を指定する.
 * @param {String} aActionName 
 *   例えばコマンドが icrop:action:DUMMY の場合は action の部分を指定する.
 * @return {String} icrop.push.C_ACTION_TYPE_から始まる定数を返す.
 *   存在しない場合は icrop.push.C_ACTION_TYPE_ICROP_NONE を返す.
 */
icrop.push._getActionType = function(aSchemeName, aActionName) {
  var type = icrop.push.C_ACTION_TYPE_ICROP_NONE;

  if (aSchemeName === icrop.push.C_URL_SCHEME_ICROP) {
    switch (aActionName) {
      case icrop.push.C_ICROP_ACTION:
        type = icrop.push.C_ACTION_TYPE_ICROP_ACTION;
        break;

      case icrop.push.C_ICROP_XML:
        type = icrop.push.C_ACTION_TYPE_ICROP_XML;
        break;

      default:
        break;
    }
  }

  return type;
};


/**
 * icrop.push._initializeWebSocket実行時に
 * WebSocket#onmessage にセットする関数
 *
 * @param {Object} aEvent WebSocketで受信したデータ
 * aEvent.dataに icrop:action:alert('HELLO') や icrop:xml:[XML文字列] などの命令が含まれる
 */
icrop.push._onmessageCallback = function(aEvent) {
  try {
    if ((typeof ReceiveXML) === 'function') {
      ReceiveXML(aEvent.data);
      executed = true;
    } else {
      //icrop.push._sendLog('ReceiveXML is not function');
      icrop.push._log('ReceiveXMLは関数ではありません');
    }
    /*
        var receivedCommand = aEvent.data;
        var commands = receivedCommand.split(icrop.push.C_COMMAND_DELIMITER);
        var actionType = icrop.push._getActionType(commands[0], commands[1]);
        var commandParameter = commands.slice(2).join(icrop.push.C_COMMAND_DELIMITER);
    
        var executed = false;
        switch (actionType) {
          case icrop.push.C_ACTION_TYPE_ICROP_ACTION:
            eval(commandParameter);
            executed = true;
            break;
          
          case icrop.push.C_ACTION_TYPE_ICROP_XML:
            if ((typeof ReceiveXML) === 'function') {
                ReceiveXML(commandParameter);
              executed = true;
            } else {
              icrop.push._sendLog('ReceiveXML is not function');
              icrop.push._log('ReceiveXMLは関数ではありません');
            }
            break;
          
          case icrop.push.C_ACTION_TYPE_ICROP_NONE:
            break;
            
          default:
            break;
        } // end of switch
    
        if (!executed) {
          icrop.push._sendLog('command error at icrop.push._onmessageCallback aEvent.data=' + aEvent.data); 
        }
    */
  }
  catch (e) {
    icrop.push._log('error at icrop.push._onmessageCallback aEvent.data='
			+ aEvent.data + ' - error=' + icrop.push._getDetailError(e));
  }
};


/**
 * push通知の送信をURLスキームにより実行する(iOS)
 * icrop.push.Executeから呼び出す
 *
 * @param {String} aCommandString
 */
/*
icrop.push._executeWithUrlScheme = function(aCommandString) {
	try {
		icrop.push._registerUrlSchemeQueue(aCommandString);
	}
	catch (e) {
		icrop.push._sendLog('error at icrop.push._executeWithUrlScheme aCommandString='
			+ aCommandString + ' - error=' + icrop.push._getDetailError(e));
	}
};
*/

/**
 * push通知の送信をWebSocketに経由で実行する(iOS以外)
 * icrop.push.Executeから呼び出す
 *
 * @param {String} aCommandString 
 */
icrop.push._executeWithWebSocket = function(aCommandString) {
  try {
    var commandString = '';
    if (icrop.push.C_COMMAND_RAWXML === aCommandString.substring(0, icrop.push.C_COMMAND_RAWXML.length)) {
      // ログインコマンドを実行する場合
      commandString = aCommandString.substring(icrop.push.C_COMMAND_RAWXML.length, aCommandString.length);
      if (commandString.length != 0) {

        if (icrop.push._websocket &&
		            icrop.push._websocket.readyState == 1) {
          icrop.push._websocket.send(commandString);
          icrop.push._log('icrop.push._executeWithWebSoket send aCommandString=' + commandString);
        }
        else if (icrop.push._websocket == null ||
		                 icrop.push._websocket.readyState != 1) {
          icrop.push._commandQueue.push(commandString);
          icrop.push._log('icrop.push._executeWithWebSoket wait to send aCommandString=' + commandString);
        }
      }
    }
    else if (icrop.push.C_COMMAND_LOG === aCommandString.substring(0, icrop.push.C_COMMAND_LOG.length)) {
      // ログコマンドは受け付けられないのでローカルに出す。
      logString = aCommandString.substring(icrop.push.C_COMMAND_LOG.length, aCommandString.length);
      icrop.push._log(logString);
    }

  }
  catch (e) {
    icrop.push._log('error at icrop.push._executeWithWebSocket aCommandString='
			+ aCommandString + ' - error=' + icrop.push._getDetailError(e));
  }
};


/**
 * XML文字列を解析して正しいXMLであれば真を返す
 *
 * @param {String} aXmlString 文字列以外を渡すと偽を返す
 * @return {Boolean}
 */
icrop.push._validateXml = function(aXmlString) {
  if (!aXmlString || (typeof aXmlString) !== 'string') {
    return false;
  }

  var xml;
  try {
    if (window.DOMParser) {
      xml = (new DOMParser).parseFromString(aXmlString, 'text/xml');
    }
    else {
      xml = new ActiveXObject('Microsoft.XMLDOM');
      xml.async = 'false';
      xml.loadXML(aXmlString);
    }
  }
  catch (e) {
    return false;
  }

  if (!xml || !xml.documentElement || xml.getElementsByTagName('parsererror').length) {
    return false;
  }

  return true;
};


/**
 * ログコマンドをPush通知中継機能へ送信
 *
 * @param {String} 
 */
/*
icrop.push._sendLog = function(aLogString) {
	icrop.push.Execute('icrop:log:' + aLogString);
};
*/

/**
 * ログイン用XMLを生成
 * @param {String} ユーザID
 */
icrop.push._generateLoginXml = function(aUserId) {
  var t1String = icrop.push.FormatDate(icrop.push.UtcDateTime(), 'YYYY/MM/DD hh:mm:ss.SSS');
  var returnXml = '';
  returnXml += '<?xml version="1.0" encoding="utf-8" ?>';
  returnXml += '<CommonCommunication>';
  returnXml += '  <Head>';
  returnXml += '    <Origin>';
  returnXml += '      <UserID>' + aUserId + '</UserID>';
  returnXml += '      <ApplicationID>iCROP</ApplicationID>';
  returnXml += '    </Origin>';
  returnXml += '    <Destination>';
  returnXml += '      <UserID>#PushService#</UserID>';
  returnXml += '      <ApplicationID>Push</ApplicationID>';
  returnXml += '    </Destination>';
  returnXml += '    <TransferOptions>';
  returnXml += '      <DeviceID>' + icrop.push.GetDeviceID() + '</DeviceID>';
  returnXml += '      <Disconnection>' + (icrop.push.GetDisconnectionLog() || '初回接続') + '</Disconnection>';
  returnXml += '      <T1>' + t1String + '</T1>';
  returnXml += '      <APNsText />';
  returnXml += '      <APNsPayload />';
  returnXml += '      <IsTransmit />';
  returnXml += '      <Root>server</Root>';
  returnXml += '    </TransferOptions>';
  returnXml += '  </Head>';
  returnXml += '  <Detail>';
  returnXml += '    <Push>';
  returnXml += '      <FunctionID>Login</FunctionID>';
  returnXml += '      <DeviceID>' + icrop.push.GetDeviceID() + '</DeviceID>';
  returnXml += '    </Push>';
  returnXml += '  </Detail>';
  returnXml += '</CommonCommunication>';
  return returnXml;
};

/**
 * ログアウト用XMLを生成
 * @param {String} ユーザID
 */
icrop.push._generateLogoutXml = function(aUserId) {
  var returnXml = '';
  returnXml += '<?xml version="1.0" encoding="utf-8" ?>';
  returnXml += '<CommonCommunication>';
  returnXml += '  <Head>';
  returnXml += '    <Origin>';
  returnXml += '      <UserID>' + aUserId + '</UserID>';
  returnXml += '      <ApplicationID>iCROP</ApplicationID>';
  returnXml += '    </Origin>';
  returnXml += '    <Destination>';
  returnXml += '      <UserID>#PushService#</UserID>';
  returnXml += '      <ApplicationID>Push</ApplicationID>';
  returnXml += '    </Destination>';
  returnXml += '    <TransferOptions>';
  returnXml += '      <APNsText />';
  returnXml += '      <APNsPayload />';
  returnXml += '      <IsTransmit />';
  returnXml += '      <Root>server</Root>';
  returnXml += '    </TransferOptions>';
  returnXml += '  </Head>';
  returnXml += '  <Detail>';
  returnXml += '    <Push>';
  returnXml += '      <FunctionID>Logout</FunctionID>';
  returnXml += '    </Push>';
  returnXml += '  </Detail>';
  returnXml += '</CommonCommunication>';
  return returnXml;
};

/**
 * 時刻ズレ通知用XMLを生成
 * @param {String} aUserId - ユーザID
 * @param {Object} t1 - クライアントのログインコマンドの送信日時
 * @param {Object} t2 - サーバのログインコマンドの受信日時
 * @param {Object} t3 - サーバのログインコマンド受信応答の送信日時
 * @param {Object} t4 - クライアントのログインコマンド受信応答の受信日時
 * @param {Number} offset - 時刻ズレ（ミリ秒）
 * @param {Number} roundtrip - 通信往復時間（ミリ秒）
 */
icrop.push._generateOffsetXml = function(aUserId, t1, t2, t3, t4, offset, roundtrip) {
  var t1String = icrop.push.FormatDate(t1, 'YYYY/MM/DD hh:mm:ss.SSS');
  var t2String = icrop.push.FormatDate(t2, 'YYYY/MM/DD hh:mm:ss.SSS');
  var t3String = icrop.push.FormatDate(t3, 'YYYY/MM/DD hh:mm:ss.SSS');
  var t4String = icrop.push.FormatDate(t4, 'YYYY/MM/DD hh:mm:ss.SSS');
  var offsetString = (offset * 0.001).toFixed(3);
  var roundtripString = (roundtrip * 0.001).toFixed(3);
  var returnXml = '';
  returnXml += '<?xml version="1.0" encoding="utf-8" ?>';
  returnXml += '<CommonCommunication>';
  returnXml += '  <Head>';
  returnXml += '    <Origin>';
  returnXml += '      <UserID>' + aUserId + '</UserID>';
  returnXml += '      <ApplicationID>iCROP</ApplicationID>';
  returnXml += '    </Origin>';
  returnXml += '    <Destination>';
  returnXml += '      <UserID>#PushService#</UserID>';
  returnXml += '      <ApplicationID>Push</ApplicationID>';
  returnXml += '    </Destination>';
  returnXml += '    <TransferOptions>';
  returnXml += '      <T1>' + t1String + '</T1>';
  returnXml += '      <T2>' + t2String + '</T2>';
  returnXml += '      <T3>' + t3String + '</T3>';
  returnXml += '      <T4>' + t4String + '</T4>';
  returnXml += '      <APNsText />';
  returnXml += '      <APNsPayload />';
  returnXml += '      <IsTransmit />';
  returnXml += '      <Root>server</Root>';
  returnXml += '    </TransferOptions>';
  returnXml += '  </Head>';
  returnXml += '  <Detail>';
  returnXml += '    <Push>';
  returnXml += '      <FunctionID>Offset</FunctionID>';
  returnXml += '      <Offset>' + offsetString + '</Offset>';
  returnXml += '      <Roundtrip>' + roundtripString + '</Roundtrip>';
  returnXml += '    </Push>';
  returnXml += '  </Detail>';
  returnXml += '</CommonCommunication>';
  return returnXml;
};

/**
 * 受信確認応答用XMLを生成
 * @param {String} aUserId - ユーザID
 * @param {String} messageId - メッセージID
 */
icrop.push._generateAckXml = function (aUserId, messageId) {
  var returnXml = '';
  returnXml += '<?xml version="1.0" encoding="utf-8" ?>';
  returnXml += '<CommonCommunication>';
  returnXml += '  <Head>';
  returnXml += '    <Origin>';
  returnXml += '      <UserID>' + aUserId + '</UserID>';
  returnXml += '      <ApplicationID>iCROP</ApplicationID>';
  returnXml += '    </Origin>';
  returnXml += '    <Destination>';
  returnXml += '      <UserID>#PushService#</UserID>';
  returnXml += '      <ApplicationID>Push</ApplicationID>';
  returnXml += '    </Destination>';
  returnXml += '    <TransferOptions>';
  returnXml += '      <APNsText />';
  returnXml += '      <APNsPayload />';
  returnXml += '      <IsTransmit />';
  returnXml += '      <Root>server</Root>';
  returnXml += '    </TransferOptions>';
  returnXml += '  </Head>';
  returnXml += '  <Detail>';
  returnXml += '    <Push>';
  returnXml += '      <FunctionID>Ack</FunctionID>';
  returnXml += '      <MessageID>' + messageId + '</MessageID>';
  returnXml += '    </Push>';
  returnXml += '  </Detail>';
  returnXml += '</CommonCommunication>';
  return returnXml;
};

//
// Initializeの実行イベント追加
//
(function() {
  var delayedInitialize = function() {
    setTimeout(icrop.push.Initialize, icrop.push.C_INITIALIZE_DELAY_IN_MILLISECONDS);
  };

  if (window.addEventListener) {
    window.addEventListener('load', delayedInitialize, false);
  }
  else { // for IE
    window.attachEvent('onload', delayedInitialize);
  }

  var unloadWebsocket = function() {
    icrop.push._isReconnectable = false;

    if (icrop.push._websocket &&
            icrop.push._websocket.readyState != 2) {
      icrop.push._websocket.close();
      icrop.push._log('onunload icrop.push._websocket close');
    }

  };

  if (window.addEventListener) {
    window.addEventListener('unload', unloadWebsocket, false);
  }
  else { // for IE
    window.attachEvent('onunload', unloadWebsocket);
  }
})();

/**
 * LocalStorage に保持する端末IDのキー名
 */
icrop.push.DEVICD_ID_KEY = 'WebSocketDeviceId';

/**
 * LocalStorage に保持する接続切断ログのキー名
 */
icrop.push.DISCONNECTION_LOG_KEY = 'WebSocketDisconnectionLog';

/**
 * 前回の接続情報
 */
icrop.push.lastWebsocket;

/**
 * XMLのタグ値を取得する
 * @param {String} xml - XML文字列
 * @param {String} tagName - タグ名
 * @return {String} 値
 */
icrop.push.GetTagValue = function(xml, tagName) {
  var startTag = '<' + tagName + '>';
  var endTag = '</' + tagName + '>';
  var start = xml.indexOf(startTag);
  if (start != -1) {
    var end = xml.indexOf(endTag);
    if (end != -1) {
      return xml.substring(start + startTag.length, end);
    }
  }
  return null;
};

/**
 * 端末IDを取得する
 */
icrop.push.GetDeviceID = function() {
  return JSON.parse(window.localStorage.getItem(icrop.push.DEVICD_ID_KEY));
};

/**
 * 端末IDを生成する
 */
icrop.push.CreateDevicdID = function(webSocketId, ipAddress) {
  var did = icrop.push.GetDeviceID();
  if (did) {
    // 既に生成されている場合は再生成しない
    return;
  }
  did = icrop.push.FormatDate(new Date(), 'YYYYMMDDhhmmss') + '_' + webSocketId;
  if (ipAddress) {
    did += '_' + ipAddress;
  }
  try {
    icrop.push.SetLocalStorage(icrop.push.DEVICD_ID_KEY, did);
  } catch (e) {
    console.error(e);
  }
};

/**
 * 接続切断ログを取得する
 */
icrop.push.GetDisconnectionLog = function() {
  return JSON.parse(window.localStorage.getItem(icrop.push.DISCONNECTION_LOG_KEY));
};

/**
 * 接続切断ログを削除する
 */
icrop.push.RemoveDisconnectionLog = function() {
  window.localStorage.removeItem(icrop.push.DISCONNECTION_LOG_KEY);
};

/**
 * UTC日時の取得
 *
 * @return {Object}  utc日時
 */
icrop.push.UtcDateTime = function() {
  var objDate = new Date();
  var nowDate = objDate.getTime();

  // UTC時刻に変換
  return new Date(nowDate + objDate.getTimezoneOffset() * 60 * 1000);

}

/**
 * 日付をフォーマットする
 * @param  {Date}   date   - 日付
 * @param  {String} format - フォーマット
 * @return {String}          フォーマット済み日付
 */
icrop.push.FormatDate = function(date, format) {
  if (!format) {
    format = 'YYYY/MM/DD hh:mm:ss SSS';
  }
  format = format.replace(/YYYY/g, date.getFullYear());
  format = format.replace(/MM/g, ('0' + (date.getMonth() + 1)).slice(-2));
  format = format.replace(/DD/g, ('0' + date.getDate()).slice(-2));
  format = format.replace(/hh/g, ('0' + date.getHours()).slice(-2));
  format = format.replace(/mm/g, ('0' + date.getMinutes()).slice(-2));
  format = format.replace(/ss/g, ('0' + date.getSeconds()).slice(-2));
  if (format.match(/S/g)) {
    var milliSeconds = ('00' + date.getMilliseconds()).slice(-3);
    var length = format.match(/S/g).length;
    for (var i = 0; i < length; i++) format = format.replace(/S/, milliSeconds.substring(i, i + 1));
  }
  return format;
};

/**
 * YYYY/MM/DD hh:mm:ss.SSS 形式の文字列を日時にする
 * @param {String} dateString - 日時の文字列
 * @return {Object} 日時
 */
icrop.push.ToDate = function(dateString) {
  var date = new Date(
    Number(dateString.substr(0, 4)),
    Number(dateString.substr(5, 2)) - 1,
    Number(dateString.substr(8, 2)),
    Number(dateString.substr(11, 2)),
    Number(dateString.substr(14, 2)),
    Number(dateString.substr(17, 2)),
    Number(dateString.substr(20, 3)));
  return date;
};

/**
 * ローカルストレージに保存する
 */
icrop.push.SetLocalStorage = function(key, data) {
  // データ容量のチェック
  var storageItem = JSON.stringify(data);
  if (storageItem.length > 2097152) {
    // 容量オーバー
    throw new Error('data size must be under 4MB.' + icrop.push.GetCallStackString());
  } else {
    try {
      window.localStorage.setItem(key, storageItem);
    } catch (e) {
      icrop.push._log('LocalSetErr:' + key + '|' + storageItem.length);
      icrop.push._log('e=' + icrop.push.GetDetailError(e));

      throw new Error('Local storage quota exceeded.' + icrop.push.GetCallStackString());
    }
  }
}

/**
 * エラーオブジェクトからスタックトレースなどを含むエラー詳細を取得.
 * @param {Error} error エラーオブジェクト
 * @return {String} エラー詳細
 */
icrop.push.GetDetailError = function(error) {
  var ua = navigator.userAgent;
  return (/like Mac OS X/i).test(ua) ? error.name + ':' + error.message + '\n\tat ' + error.stack.replace(/(\n)/g, '\n\tat $1')
  : (/Firefox/i).test(ua) ? (error.message + '\n' + error.stack.replace(/(.+)/g, '\tat $1'))
  : (error.stack || error.message + ' at ' + error.sourceURL + ':' + error.line);
}

icrop.push.GetCallStackString = function() {
  var stackTrace;
  try { throw new Error(); } catch (e) { stackTrace = e.stack; }

  var removeRegex = /^Error[^\r\n]*[\r\n]*[^\r\n]*/;
  if (stackTrace && removeRegex.test(stackTrace)) {
    return stackTrace.replace(removeRegex, '');
  }
  else {
    return '';
  }
}