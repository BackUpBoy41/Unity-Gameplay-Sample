using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Data/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("velocityStats")]
    [SerializeField] private int moveXSpeed;
    [SerializeField] private int jumpForce;



    [Header("gravityStats")]
    public float GravMultiplier;

    [SerializeField] public float CurrentGrav;
    [SerializeField] private float defaultGrav;
    [SerializeField] private float upGrav;
    [SerializeField] private float downGrav;
    [SerializeField] private float jumpCutOff = 4.5f;

    [Header("attackStats")]

    [SerializeField] AnimationClip attackAnim;
    [SerializeField] private float attackSpeed;
    [SerializeField] private float slashXOffset;
    [SerializeField] private float slashYOffset;
    [SerializeField] private float slashUpXOffset;
    [SerializeField] private float slashUpYOffset;



    public int MoveXSpeed => moveXSpeed;
    public int JumpForce => jumpForce;

    public float DefaultGrav => defaultGrav;
    public float DownGrav => downGrav;

    public float UpGrav => upGrav;
    public float JumpCutOff => jumpCutOff;

    public AnimationClip AttackAnim => attackAnim;
    public float AttackSpeed => attackSpeed;
    public float SlashXOffset => slashXOffset;
    public float SlashYOffset => slashYOffset;
    public float SlashUpYOffset => slashUpYOffset;



}
