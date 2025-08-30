using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BasicProjectile : MonoBehaviour
{
    Move move;
    public BasicProjectile(Structure target, Structure caster)
    {
        move = new Move(transform);
        move.BasicMove(new Trs(target.transform.position, Vector3.one, Quaternion.identity), 1f);
    }

    public void Move(Structure target, Structure caster)
    {
        move = new Move(transform);
        move.BasicMove(new Trs(target.transform.position, Vector3.one, Quaternion.identity), 0.2f);
        StartCoroutine(Wait());
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.2f);
        ObjectPool.Instance.Push(gameObject, "Card");
    }
}
