using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public Animator Animator;
    public void Walk(bool IsWalking)
    {
        Animator.SetBool("IsWalking", IsWalking);
    }
    public void Idle(bool IsIdle)
    {
        Animator.SetBool("IsIdle", IsIdle);
    }
    public void Run(bool IsRuning)
    {
        Animator.SetBool("IsRuning", IsRuning);
    }
    public void Jump(bool IsJumping)
    {
        Animator.SetBool("IsJumping", IsJumping);
    }
}
