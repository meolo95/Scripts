using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleSetting : MonoBehaviour
{
    public ParticleSystem particle;

    public void SetParticle(int input)
    {
        var emission = particle.emission;

        // 현재 Bursts 배열을 가져옴
        //ParticleSystem.Burst[] bursts = new ParticleSystem.Burst[emission.burstCount];
        //emission.GetBursts(bursts);

        ParticleSystem.Burst[] bursts = new ParticleSystem.Burst[emission.burstCount];
        emission.GetBursts(bursts);

        // Bursts 배열의 개수를 조정
        if (bursts.Length > 0)
        {
            bursts[0].count = input; // 첫 번째 burst의 count를 input으로 설정
            emission.SetBursts(bursts);
        }
    }
}
