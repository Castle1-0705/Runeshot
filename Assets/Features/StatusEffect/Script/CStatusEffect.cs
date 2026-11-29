using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public enum EStatusEffectStackType
{
    None,
    Stackable,
    Refreshable,
    Extendable,
}

[System.Serializable]
public abstract class CStatusEffect
{
    #region 인스팩터
    [SerializeField] protected string _effectName;
    [SerializeField] protected EStatusEffectStackType _stackType;
    [SerializeField] protected float _duration;
    #endregion

    #region 내부변수
    protected CancellationTokenSource _cts;
    protected float _durationTimer;
    protected CStatusEffectHandler _statusEffectHandler;
    #endregion

    #region 프로퍼티
    public string EffectName => _effectName;
    public EStatusEffectStackType StackType => _stackType;
    public float Duration => _duration;
    public float DurationTimer { get { return _durationTimer; } set { _durationTimer = value; } }
    #endregion

    public virtual void ApplyEffect<T>(T target, CStatusEffectHandler statusEffectHandler)
    {
        _statusEffectHandler = statusEffectHandler;

        CancelEffect();

        CancellationToken targetToken = statusEffectHandler.GetCancellationTokenOnDestroy();
        if (target is Component component)
        {
            targetToken = component.GetCancellationTokenOnDestroy();
        }
        _cts = CancellationTokenSource.CreateLinkedTokenSource(
            statusEffectHandler.GetCancellationTokenOnDestroy(), targetToken);

        _durationTimer = _duration;

        RunEffect(target, _cts, statusEffectHandler).Forget();
    }


    private async UniTask RunEffect<T>(T target, CancellationTokenSource source, CStatusEffectHandler handler)
    {
        CancellationToken token = source.Token;
        try
        {
            await Effect(target, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        finally
        {
            if (_cts == source)
            {
                _cts = null;
                if (handler != null)
                {
                    handler.RemoveStatusEffect(this);
                }
            }
            source.Dispose();
        }
    }

    public virtual void CancelEffect()
    {
        if(_cts != null)
        {
            CancellationTokenSource source = _cts;
            _cts = null;
            source.Cancel();
        }
    }

    public virtual void RemoveEffect(CStatusEffectHandler statusEffectHandler)
    {
        CancelEffect();
        statusEffectHandler.RemoveStatusEffect(this);
    }

    public abstract UniTask Effect<T>(T target, CancellationToken ct);
}

[System.Serializable]
public class CStatusEffectHeal : CStatusEffect
{
    [SerializeField] private float _healAmount;

    public override async UniTask Effect<T>(T target, CancellationToken ct)
    {
        if(target is not IHPHandler hp)
        {
            Debug.LogError("타겟이 IHPHandler가 아닙니다.");
            return;
        }

        while (_durationTimer > 0)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            if (Time.timeScale <= 0.0f)
            {
                await UniTask.Yield(ct);
                continue;
            }

            hp.OnHeal(_healAmount).Forget();

            _durationTimer -= Time.deltaTime;

            await UniTask.Yield(ct);
        }


    }
}

[System.Serializable]
public class CStatusEffectDamage : CStatusEffect
{
    public override async UniTask Effect<T>(T target, CancellationToken ct)
    {
        if(target is not IHPHandler hp)
        {
            Debug.LogError("타겟이 IHPHandler가 아닙니다.");
            return;
        }

        while (_durationTimer > 0)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            if (Time.timeScale <= 0.0f)
            {
                await UniTask.Yield(ct);
                continue;
            }

            hp.OnHit(1f).Forget();

            _durationTimer -= Time.deltaTime;

            await UniTask.Yield(ct);
        }


    }
}

[System.Serializable]
public class CStatusEffectApplyModifier : CStatusEffect
{
    [SerializeReference, SubclassSelector] private CModifier _modifier;

    public override async UniTask Effect<T>(T target, CancellationToken ct)
    {
        if(target is not CModifierHandler modifierHandler)
        {
            Debug.LogError("타겟이 CModifierHandler가 아닙니다.");
            return;
        }

        modifierHandler.ApplyModifierWithCheck(_modifier);
        try
        {
            while (_durationTimer > 0)
            {
                if (ct.IsCancellationRequested)
                {
                    break;
                }

                _durationTimer -= Time.deltaTime;
                await UniTask.Yield(ct);
            }
        }
        finally
        {
            if (modifierHandler != null)
            {
                modifierHandler.RemoveModifier(_modifier);
            }
        }

    }
}