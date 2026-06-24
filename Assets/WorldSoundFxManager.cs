using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace GS
{
    public class WorldSoundFxManager : MonoBehaviour
    {
        public static WorldSoundFxManager instance;


        [Header("Action Sounds")]
        public AudioClip rollSFX;


        private void Awake()
        {
            if(instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

        }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
        }

    }




}
