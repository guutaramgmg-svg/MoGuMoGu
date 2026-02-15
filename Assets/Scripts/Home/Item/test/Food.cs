using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Items",menuName ="Items/food")]
public class Food : Item
{
    [SerializeField]
    private int hpChange;

    public int HpChange { get => hpChange; }


    public void Eat(Player player)
    {
        player.ChangeHp(hpChange);
    }
}
