using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "DialogueAudioInfo", menuName = "ScriptableObjects/DialogueAudioInfoSO", order = 1)]

public class DialogueAudioInfoSO : ScriptableObject
{
    public string id;


    [SerializeField] public AudioClip[] dialogueTypingSoundClips;

    [Range(1, 5)]
    [SerializeField] public int frequencyLevel = 2;

    [Range(-3, 3)]
    [SerializeField] public float minPitch = 0.5f, maxPitch = 2f;

    [SerializeField] public bool stopAudioSource = true;
}
