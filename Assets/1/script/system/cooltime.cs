using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public static class Cooltime
{
    private static Dictionary<string, bool> coolingDownStates = new Dictionary<string, bool>();
    private static Dictionary<string, MonoBehaviour> coroutineHandlers = new Dictionary<string, MonoBehaviour>();
    private static Dictionary<string, float> startTimes = new Dictionary<string, float>();
    private static Dictionary<string, float> durations = new Dictionary<string, float>();

    /// <summary>
    /// クールタイムを開始する。MonoBehaviourを渡してコルーチンを処理する。
    /// </summary>
    /// <param name="handler">コルーチンを処理するMonoBehaviour</param>
    /// <param name="skillId">スキルの一意な識別子</param>
    /// <param name="duration">クールタイムの期間（秒）</param>
    /// <param name="onCooltimeStart">クールタイム開始時に実行するアクション</param>
    /// <returns>クールタイムが開始されたかどうか</returns>
    public static bool StartCooltime(MonoBehaviour handler, string skillId, float duration, System.Action onCooltimeStart = null)
    {
        if (!coolingDownStates.ContainsKey(skillId))
        {
            coolingDownStates[skillId] = false;
        }

        if (coolingDownStates[skillId])
        {
            return false;
        }

        coroutineHandlers[skillId] = handler;
        coolingDownStates[skillId] = true;
        startTimes[skillId] = Time.time;
        durations[skillId] = duration;
        onCooltimeStart?.Invoke();
        handler.StartCoroutine(CooltimeCoroutine(skillId, duration));
        return true;
    }

    /// <summary>
    /// クールタイム中かどうかを確認する。
    /// </summary>
    /// <param name="skillId">スキルの一意な識別子</param>
    /// <returns>クールタイム中かどうか</returns>
    public static bool IsCoolingDown(string skillId)
    {
        return coolingDownStates.ContainsKey(skillId) && coolingDownStates[skillId];
    }

    /// <summary>
    /// クールタイムの残り時間を取得する。
    /// </summary>
    /// <param name="skillId">スキルの一意な識別子</param>
    /// <returns>クールタイムの残り時間（秒）。クールタイム中でない場合は0を返す。</returns>
    public static float GetRemainingTime(string skillId)
    {
        if (!coolingDownStates.ContainsKey(skillId) || !coolingDownStates[skillId])
        {
            return 0f;
        }

        float elapsedTime = Time.time - startTimes[skillId];
        float remainingTime = durations[skillId] - elapsedTime;
        return Mathf.Max(0f, remainingTime);
    }

    private static IEnumerator CooltimeCoroutine(string skillId, float duration)
    {
        yield return new WaitForSeconds(duration);
        coolingDownStates[skillId] = false;
        coroutineHandlers.Remove(skillId);
        startTimes.Remove(skillId);
        durations.Remove(skillId);
    }
}
