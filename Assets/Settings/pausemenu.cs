using UnityEngine;

public class SpaceCloneResponder : MonoBehaviour
{
    [Header("Input")]
    public KeyCode triggerKey = KeyCode.Space;

    [Header("Source (original)")]
    public Animator sourceAnimator;              // 原角色 Animator
    public Transform sourceRoot;                 // 原角色 Transform（不填就用 sourceAnimator.transform）

    [Header("Clone (second body)")]
    public GameObject clonePrefab;               // 第二个身体 Prefab（机器人/无脸体）
    public RuntimeAnimatorController cloneControllerOverride; // 可选：覆盖用的AnimatorController
    public Vector3 spawnOffset = new Vector3(1.5f, 0f, 0f);   // 生成偏移
    public bool faceSameDirection = true;

    [Header("Playback Sync")]
    [Tooltip("按下时，让克隆体从当前动画时间点开始播放，而不是从头开始")]
    public bool syncNormalizedTime = true;

    private GameObject _cloneInstance;
    private Animator _cloneAnimator;
    private bool _spawned;

    void Awake()
    {
        if (sourceAnimator == null)
            Debug.LogError("[SpaceCloneResponder] sourceAnimator 未设置");

        if (sourceRoot == null && sourceAnimator != null)
            sourceRoot = sourceAnimator.transform;
    }

    void Update()
    {
        if (Input.GetKeyDown(triggerKey))
        {
            if (!_spawned) SpawnClone();
            else FlashReinforce(); // 再按一次：瞬间“强调/重现”（可选效果）
        }

        // 每帧保持同步（最稳，但你也可以关掉这段，只做一次性同步）
        if (_spawned && _cloneAnimator != null && sourceAnimator != null)
        {
            SyncAnimatorState(sourceAnimator, _cloneAnimator);
        }
    }

    void SpawnClone()
    {
        if (clonePrefab == null || sourceRoot == null || sourceAnimator == null) return;

        Vector3 pos = sourceRoot.position + sourceRoot.TransformDirection(spawnOffset);
        Quaternion rot = faceSameDirection ? sourceRoot.rotation : Quaternion.identity;

        _cloneInstance = Instantiate(clonePrefab, pos, rot);

        _cloneAnimator = _cloneInstance.GetComponentInChildren<Animator>();
        if (_cloneAnimator == null)
        {
            Debug.LogError("[SpaceCloneResponder] clonePrefab 里找不到 Animator（需要有Animator才能播动作）");
            return;
        }

        if (cloneControllerOverride != null)
            _cloneAnimator.runtimeAnimatorController = cloneControllerOverride;

        // 按下瞬间：立刻对齐一次（让“瞬间复制”成立）
        ForceImmediateSync();

        _spawned = true;
    }

    void ForceImmediateSync()
    {
        if (sourceAnimator == null || _cloneAnimator == null) return;

        // 取当前层的 state 信息
        var state = sourceAnimator.GetCurrentAnimatorStateInfo(0);

        // 让克隆体立即进入同一个 state
        float t = syncNormalizedTime ? state.normalizedTime : 0f;
        _cloneAnimator.Play(state.fullPathHash, 0, t);

        // 关键：让 Animator 当帧立刻更新，不等下一帧
        _cloneAnimator.Update(0f);
    }

    void SyncAnimatorState(Animator src, Animator dst)
    {
        // 保持同 state + 同时间点（避免跑偏）
        var s = src.GetCurrentAnimatorStateInfo(0);
        var d = dst.GetCurrentAnimatorStateInfo(0);

        if (!d.IsName(GetStateNameFallback(src)) || d.fullPathHash != s.fullPathHash)
        {
            dst.Play(s.fullPathHash, 0, s.normalizedTime);
        }
        else
        {
            // 同 state 时，只要把时间拉齐即可
            dst.Play(s.fullPathHash, 0, s.normalizedTime);
        }
    }

    // AnimatorStateInfo 不直接给 stateName，这里做个兜底（不强依赖）
    string GetStateNameFallback(Animator a) => a.GetCurrentAnimatorClipInfo(0).Length > 0
        ? a.GetCurrentAnimatorClipInfo(0)[0].clip.name
        : "";

    void FlashReinforce()
    {
        // 再按一次：让克隆体“瞬间再对齐” = 强化复制感
        ForceImmediateSync();
    }
}
