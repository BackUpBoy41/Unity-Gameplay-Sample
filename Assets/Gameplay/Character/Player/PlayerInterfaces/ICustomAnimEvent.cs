using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICustomAnimEvent 
{
    void SetSlashPosition(string AttackPosition);

    void PlaySlashAnim(string AttackPosition);
    void CirculateInSlashAnim();

    void PlaySlashUpAnim(string AttackPosition);
    void CirculateInSlashUpAnim();

    void StopSlashAnim();


}
