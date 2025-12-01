using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Globalization;

namespace Rubik_Tools {
    public class TimeManager : ManagerBase<TimeManager>
    {
        private const string DateKey = "DATE";
        private const string AddZero = "+0";
        private const string Gmt = "GMT";
        private const string Pattern1 = "ddd, dd MMM yyyy HH':'mm':'ss zzz";
        private const string Pattern2 = "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'";

        private readonly string[] _backupNtpServers = new string[]
        {
            "www.apple.com",
            "www.windows.com",
            "www.google.com",
        };

        private int _index;
        private DateTime _networkTime;
        public DateTime NetworkTime => _networkTime;
        private bool _isFocused = true;
        private bool _isFetchingNetworkTime;
        public bool IsNetworkConnected { get; private set; }
        private Dictionary<string, Timer> _timers;
        private Action _onTimeReachZero; //当到0点的时候
        private int _offsetHours;
        private Timer _toZeroTimer;

        public void AddOffsetHours(int hours)
        {
            _offsetHours += hours;
            PlayerPrefs.SetInt(SaveDataKey_Time.TestOffsetHours, _offsetHours);
        }

        public override void Init()
        {
            _offsetHours = PlayerPrefs.GetInt(SaveDataKey_Time.TestOffsetHours, 0);
            FetchNetworkTimeFromNetwork();
            StartCoroutine(UpdateNetworkTimeInGame());
            StartCoroutine(LoadTimers());
        }

        /// <summary>
        /// 获取当前网络时间
        /// </summary>
        /// <returns></returns>
        IEnumerator GetWebTime()
        {
            _networkTime = DateTime.Now;
            _isFetchingNetworkTime = false;
            IsNetworkConnected = false;
            yield return new WaitForEndOfFrame();
            _isFetchingNetworkTime = true;
            // 获取时间地址
            var url = _backupNtpServers[_index];

            // 获取时间
            var webRequest = new UnityWebRequest(url);

            var op = webRequest.SendWebRequest();

            float requestTimer = 0;
            while (!op.isDone)
            {
                requestTimer += Time.deltaTime;
                if (requestTimer > 2)
                {
                    requestTimer = 0;
                    ReGetNetworkTime();
                }
                else
                {
                    yield return null;
                }
            }
            // 等待请求完成

            ////网页加载完成  并且下载过程中没有错误   string.IsNullOrEmpty 判断字符串是否是null 或者是" ",如果是返回true
            ////WebRequest.error  下载过程中如果出现下载错误  会返回错误信息 如果下载没有完成那么将会阻塞到下载完成
            if (webRequest.isDone && string.IsNullOrEmpty(webRequest.error))
            {
                // 将返回值存为字典
                var resHeaders = webRequest.GetResponseHeaders();
                string value = null;
                // 获取key为"DATE" 的 Value值
                if (resHeaders != null && resHeaders.ContainsKey(DateKey))
                {
                    resHeaders.TryGetValue(DateKey, out value);
                }

                if (value == null)
                {
                   ReGetNetworkTime();
                    yield break;
                }

            //    // 取到了value，则进行转换为本地时间
                _networkTime = FormattingGmt(value);
                _isFetchingNetworkTime = false;
                IsNetworkConnected = true;

            }
            else
            {
                ReGetNetworkTime();
            //    Debug.LogError("获取服务器时间失败,1s后重试，错误信息：" + webRequest.error);
            }
        }

        private void ReGetNetworkTime()
        {
            _index++;
            _index %= 3;
            StopCoroutine(nameof(GetWebTime));
            StartCoroutine(nameof(GetWebTime));
        }

        /// <summary>
        /// GMT(格林威治时间)时间转成本地时间
        /// </summary>
        /// <param name="gmt">字符串形式的GMT时间</param>
        /// <returns></returns>
        private DateTime FormattingGmt(string gmt)
        {
            var dt = DateTime.MinValue;
            try
            {
                var pattern = string.Empty;
                if (gmt.IndexOf(AddZero, StringComparison.Ordinal) != -1)
                {
                    gmt = gmt.Replace(Gmt, string.Empty);
                    pattern = Pattern1;
                }

                if (gmt.ToUpper().IndexOf(Gmt, StringComparison.Ordinal) != -1)
                {
                    pattern = Pattern2;
                }

                if (pattern != string.Empty)
                {
                    dt = DateTime.ParseExact(gmt, pattern, CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal);
                    dt = dt.ToLocalTime();
                }
                else
                {
                    dt = Convert.ToDateTime(gmt);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("时间转换错误..." + e.Message);
            }

            return dt;
        }

        private void InitToZeroTimer()
        {
            _toZeroTimer = GetTimer(SaveDataKey_Time.TimeToZeroKey);
            if (_toZeroTimer == null)
            {
                _toZeroTimer = CreateTimer(SaveDataKey_Time.TimeToZeroKey,
                               GetTimeSpanToZero(), true);
            }
        }

        private void CheckTimerToZero()
        {
            if (!_toZeroTimer.IsCompleted()) return;
            _toZeroTimer.Restart(GetTimeSpanToZero(), true);
            _onTimeReachZero?.Invoke();
        }

        /// <summary>
        /// 调用更新网络时间
        /// </summary>
        private void FetchNetworkTimeFromNetwork()
        {
            if (_isFetchingNetworkTime)
                return;
            StartCoroutine(nameof(GetWebTime));
            //    await FetchNetworkTimeAsync();
        }

        /// <summary>
        /// 游戏运行中，增加网络时间，避免频繁从网络取得
        /// </summary>
        /// <returns></returns>
        private IEnumerator UpdateNetworkTimeInGame()
        {
            while (!IsNetworkConnected)
            {
                yield return null;
            }

            while (true)
            {
                yield return new WaitForSeconds(1);
                _networkTime = _networkTime.AddSeconds(1);
            }
            // ReSharper disable once IteratorNeverReturns
        }


        /// <summary>
        /// 从后台切换回游戏中后，重新从网络获取时间，避免作弊
        /// </summary>
        /// <returns></returns>
        private void OnApplicationFocus(bool hasFocus)
        {
            _isFocused = hasFocus;
            if (hasFocus)
            {
                FetchNetworkTimeFromNetwork();
            }
        }

        /// <summary>
        /// 获取当前时间
        /// </summary>
        /// <returns></returns>
        public DateTime GetNetworkTime()
        {
            //同步为华盛顿时间
            return _networkTime.AddHours(_offsetHours);
        }

        /// <summary>
        ///  创建计时器
        /// </summary>
        /// <param name="key"></param>
        /// <param name="duration"></param>
        /// <param name="isCountdown"></param>
        /// <returns></returns>
        public Timer CreateTimer(string key, TimeSpan duration, bool isCountdown)
        {
            if (_timers.ContainsKey(key))
            {
                return null;
            }

            var timer = new Timer(key, duration, isCountdown);
            _timers.Add(key, timer);

            //将新创建的计时器的key保存到本地
            var timerKeys = PlayerPrefs.GetString(SaveDataKey_Time.TimerKeysKey, string.Empty);
            timerKeys += string.IsNullOrEmpty(timerKeys) ? key : StrConstants.Identifier.Comma + key;
            PlayerPrefs.SetString(SaveDataKey_Time.TimerKeysKey, timerKeys);
            PlayerPrefs.Save();

            return timer;
        }


        public void RegisterOnTimeToZero(Action action)
        {
            _onTimeReachZero += action;
        }


        public Timer GetTimer(string key)
        {
            return !_timers.ContainsKey(key) ? null : _timers[key];
        }


        public Timer GetTimerMust(string key, TimeSpan duration, bool isCountdown)
        {
            if (!_timers.ContainsKey(key))
            {
                CreateTimer(key, duration, isCountdown);
            }
            return _timers[key];
        }

        /// <summary>
        /// 从本地加载所有计时器
        /// </summary>
        private IEnumerator LoadTimers()
        {
            while (!IsNetworkConnected)
            {
                yield return null;
            }

            _timers = new Dictionary<string, Timer>();
            foreach (var key in PlayerPrefs.GetString(SaveDataKey_Time.TimerKeysKey, string.Empty)
                         .Split(StrConstants.Identifier.Comma))
            {
                if (string.IsNullOrEmpty(key)) continue;


                var timer = new Timer(key);
                _timers.Add(key, timer);
            }

            InitToZeroTimer();
            InvokeRepeating(nameof(CheckTimerToZero), 5, 5);
        }

        /// <summary>
        /// 移除计时器,并从本地移除
        /// </summary>
        /// <param name="key"></param>
        public void RemoveTimer(string key)
        {
            if (!_timers.ContainsKey(key))
            {
                Debug.LogError($"No timer found with key {key}");
                return;
            }

            _timers.Remove(key);
            PlayerPrefs.DeleteKey(key + SaveDataKey_Time.StartTimeKey);
            PlayerPrefs.DeleteKey(key + SaveDataKey_Time.TargetEndTimeKey);

            var timerKeys = string.Join(StrConstants.Identifier.Comma, _timers.Keys);
            PlayerPrefs.SetString(SaveDataKey_Time.TimerKeysKey, timerKeys);
            PlayerPrefs.Save();
        }

        // 获取距离零点的剩余时间
        public TimeSpan GetTimeSpanToZero()
        {
            var currentTime = GetNetworkTime(); // 获取当前网络时间
            var nextDayZeroTime = currentTime.Date.AddDays(1); // 获取下一天的零点时间

            var timeToZero = nextDayZeroTime - currentTime; // 计算距离零点的剩余时间

            return timeToZero;
        }
    }

    public class Timer
    {
        public string Key { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime TargetEndTime { get; private set; }


        /// <summary>
        /// 传入key，持续时间，是倒计时还是正计时
        /// </summary>
        /// <param name="key"></param>
        /// <param name="duration">持续时间 TimeSpan.FromMinutes(5) ：5分钟</param>
        /// <param name="isCountdown">是否倒计时</param>
        public Timer(string key, TimeSpan duration, bool isCountdown)
        {
            Key = key;
            Restart(duration, isCountdown);
        }

        public Timer(string key)
        {
            Key = key;
            var startTime = PlayerPrefs.GetString(Key + SaveDataKey_Time.StartTimeKey);
            var targetEndTime = PlayerPrefs.GetString(Key + SaveDataKey_Time.TargetEndTimeKey);

            StartTime = DateTime.TryParse(startTime, out var start) ? start : TimeManager.Instance.GetNetworkTime();
            TargetEndTime = DateTime.TryParse(targetEndTime, out var end) ? end : StartTime + TimeSpan.FromDays(1);
        }

        /// <summary>
        /// 重置计时器
        /// </summary>
        /// <param name="duration"></param>
        /// <param name="isCountdown"></param>
        public void Restart(TimeSpan duration, bool isCountdown)
        {
            StartTime = TimeManager.Instance.GetNetworkTime();
            TargetEndTime = isCountdown ? StartTime + duration : DateTime.MaxValue;
            PlayerPrefs.SetString(Key + SaveDataKey_Time.StartTimeKey,
                StartTime.ToString(CultureInfo.InvariantCulture));
            PlayerPrefs.SetString(Key + SaveDataKey_Time.TargetEndTimeKey,
                TargetEndTime.ToString(CultureInfo.InvariantCulture));

            PlayerPrefs.Save();
        }

        /// <summary>
        /// 获取正计时时间
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetElapsedTime()
        {
            return TimeManager.Instance.GetNetworkTime() - StartTime;
        }

        /// <summary>
        /// 获取倒计时时间
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetRemainingTime()
        {
            return TargetEndTime - TimeManager.Instance.GetNetworkTime();
        }

        /// <summary>
        /// 获取正计时时间的格式化显示字符串
        /// </summary>
        /// <returns></returns>
        public string GetFormattedElapsedTime(int unit = 3)
        {
            TimeSpan elapsedTime = GetElapsedTime();

            if (elapsedTime > TargetEndTime - StartTime)
            {
                elapsedTime = TargetEndTime - StartTime;
            }

            return unit switch
            {
                1 => $"{elapsedTime.Seconds:00}",
                2 => $"{elapsedTime.Minutes:00}:{elapsedTime.Seconds:00}",
                _ => $"{elapsedTime.Hours:00}:{elapsedTime.Minutes:00}:{elapsedTime.Seconds:00}"
            };
        }

        /// <summary>
        /// 获取倒计时时间的格式化显示字符串
        /// </summary>
        /// <returns></returns>
        public string GetFormattedRemainingTime(int unit = 3)
        {
            var remainingTime = GetRemainingTime();

            if (remainingTime < TimeSpan.Zero)
            {
                remainingTime = TimeSpan.Zero;
            }

            var hours = remainingTime.Days * 24 + remainingTime.Hours;

            return unit switch
            {
                1 => $"{remainingTime.Seconds:00}",
                2 => $"{remainingTime.Minutes:00}:{remainingTime.Seconds:00}",
                _ => $"{hours:00}:{remainingTime.Minutes:00}:{remainingTime.Seconds:00}"
            };
        }

        /// <summary>
        /// 判断计时是否完成
        /// </summary>
        /// <returns></returns>
        public bool IsCompleted()
        {
            return TimeManager.Instance.GetNetworkTime() >= TargetEndTime;
        }
    }

}
