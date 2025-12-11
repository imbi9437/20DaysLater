using UnityEngine;

namespace ScriptableObjects.Audio
{
    public enum SoundType
    {
        TitleBGM,
        LoadingBGM,
        MainBGM,
        RainBGM,
        EndingBGM,
        MeleeAttack,
        ZombieHit,
        Drink,
        Eat,
        FootStep,
        ZombieHowling,
        ZombieBite,
        Rifle,
        Sniper,
        Shotgun,
        Explosion,
        Flame
    }
    
    [CreateAssetMenu(menuName = "ScriptableObjects/SoundInfo")]
    public class SoundInfo : ScriptableObject
    {
        public SoundType soundType;
        public AudioClip clip;

        public bool loop;
        [Range(0f,1f)] public float volume;
        [Range(0f,1f)] public float spatialBlend;
    }
}
