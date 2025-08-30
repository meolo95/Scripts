using UnityEngine;
using DG.Tweening;

public class ProjectileHoming : Projectile
{
    public Ease type;


    public float wobbleAmountMin = 1.0f;
    public float wobbleAmountMax = 2.0f;
    public float wobbleFrequencyMin = 2f;
    public float wobbleFrequencyMax = 4f;
    public int segmentCount = 15;

    public override void Move(Structure target, Structure caster)
    {

        Vector3 start = caster.transform.position;
        Vector3 end = target.transform.position;
        Vector3 forward = (end - start).normalized;

        Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
        Vector3 up = Vector3.Cross(right, forward).normalized;

        float wobbleAmount = Random.Range(wobbleAmountMin, wobbleAmountMax);
        float wobbleFrequency = Random.Range(wobbleFrequencyMin, wobbleFrequencyMax);
        float basePhaseX = Random.Range(0f, 1000f);
        float basePhaseY = Random.Range(0f, 1000f);

        Vector3[] path = new Vector3[segmentCount + 1];
        for (int i = 0; i <= segmentCount; i++)
        {
            float t = i / (float)segmentCount;
            Vector3 basePos = Vector3.Lerp(start, end, t);

            float wobbleX = Mathf.Sin((basePhaseX + t * wobbleFrequency + i * 0.37f) * Mathf.PI * 2f);
            float wobbleY = Mathf.Cos((basePhaseY + t * wobbleFrequency + i * 0.73f) * Mathf.PI * 2f);

            float envelope = Mathf.Sin(t * Mathf.PI);
            Vector3 offset = (right * wobbleX + up * wobbleY) * wobbleAmount * envelope;

            path[i] = basePos + offset;
        }

        float totalLength = 0f;
        for (int i = 1; i < path.Length; i++)
        {
            totalLength += Vector3.Distance(path[i - 1], path[i]);
        }

        float speed = totalLength / time;

        transform.DOPath(path, speed, PathType.Linear, PathMode.Full3D)
                 .SetSpeedBased()
                 .SetEase(type);
    }
}
