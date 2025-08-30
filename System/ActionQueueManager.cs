using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;

public class ActionQueueManager : MonoBehaviour
{
    public static ActionQueueManager Instance;

    private Queue<Func<IEnumerator>> ActionQueue = new Queue<Func<IEnumerator>>();
    private bool isProcessing;

    bool IsQueuePossible = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (ActionQueue.Count > 0 && !isProcessing)
        {
            if (IsQueuePossible)
            {
                StartCoroutine(ProcessQueueCoroutine());
            }
        }
    }

    public void Queueing(bool check)
    {
        IsQueuePossible = check;
    }

    public void EnqueueVoidAction(Action voidMethod)
    {
        if (IsQueuePossible)
        {
            ActionQueue.Enqueue(() => WrapVoidMethod(voidMethod));
        }
    }

    public void EnqueueVoidActionBoth(Action voidMethod)
    {
        ActionQueue.Enqueue(() => WrapVoidMethod(voidMethod));
    }

    public void EnqueueVoidAction(Action voidMethod, float time)
    {
        if (IsQueuePossible)
        {
            ActionQueue.Enqueue(() => WrapVoidMethod(voidMethod, time));
        }
    }
    private IEnumerator WrapVoidMethod(Action voidMethod, float time)
    {
        yield return new WaitForSeconds(time);
        voidMethod();
        yield return null;
    }
    private IEnumerator WrapVoidMethod(Action voidMethod)
    {
        voidMethod();
        yield return null;
    }

    public void EnqueueVoidActionAfter(Action voidMethod, float time)
    {
        if (IsQueuePossible)
        {
            ActionQueue.Enqueue(() => WrapVoidMethodAfter(voidMethod, time));
        }
    }
    private IEnumerator WrapVoidMethodAfter(Action voidMethod, float time)
    {
        voidMethod();
        yield return new WaitForSeconds(time);
        yield return null;
    }


    public void EnqueueVoidCallback(Action<Action> voidMethod)
    {
        if (IsQueuePossible)
        {
            ActionQueue.Enqueue(() => WrapVoidMethodWithCallback(voidMethod));
        }
    }

    public void EnqueueEmpty(float time)
    {
        if (IsQueuePossible)
        {
            ActionQueue.Enqueue(() => Wait(time));
        }
    }
    private IEnumerator Wait(float time)
    {
        yield return new WaitForSeconds(time);
        yield return null;
    }

    private IEnumerator WrapVoidMethodWithCallback(Action<Action> voidMethod)
    {
        bool isCallbackCompleted = false;

        // voidMethodWithCallback에 전달할 콜백 액션 정의
        Action callback = () =>
        {
            isCallbackCompleted = true;
        };

        // voidMethodWithCallback 실행 (콜백을 넘겨줌)
        voidMethod(callback);

        // 콜백이 완료될 때까지 대기
        while (!isCallbackCompleted)
        {
            yield return null;
        }
    }




    public void EnqueueAction(Func<IEnumerator> action)
    {
        if (IsQueuePossible)
        {
            ActionQueue.Enqueue(action);
        }
    }

    public bool IsRegisterd = false;

    public void Regist()
    {
        if (!IsRegisterd)
        {
            IsRegisterd = true;
            RegisterBattleEnd();
        }
    }

    public void RegisterBattleEnd()
    {
        if (ActionQueue.Count == 0)
        {
            // 큐가 비워졌을 때만 대기 후 전투 종료
            EnqueueVoidAction(() =>
            {
                Debug.Log("전투 종료!");
                EnemyManager.Instance.BattleEndCheck();
            }, 2f);
        }
        else
        {
            // 큐에 남은 작업이 있을 경우 대기
            Debug.Log("큐 처리 중, 종료 대기...");
            EnqueueVoidAction(RegisterBattleEnd); // 큐가 비워질 때까지 재귀적으로 호출
        }

    }


    private IEnumerator ProcessQueueCoroutine()
    {
        isProcessing = true;
        while (ActionQueue.Count > 0)
        {
            Func<IEnumerator> action = ActionQueue.Dequeue();
            if (!IsQueuePossible)
            {
                break;
            }
            yield return StartCoroutine(action());
        }
        isProcessing = false;
    }


    private bool waitSignal = false;

    // 특수 대기 액션 넣기
    public void EnqueueWaitForContinue()
    {
        if (IsQueuePossible)
        {
            ActionQueue.Enqueue(() => WaitForContinue());
        }
    }

    // 외부에서 불러서 다음 진행
    public void Continue()
    {
        waitSignal = false;
    }

    private IEnumerator WaitForContinue()
    {
        waitSignal = true;

        // 신호 올 때까지 대기
        while (waitSignal)
        {
            yield return null;
        }
    }


}
