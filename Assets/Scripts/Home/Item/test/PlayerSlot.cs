using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerSlot : Slot
{
    private Player player;

    public Player MyPlayer { get => player; private set => player = value; }


    // Start is called before the first frame update
    protected override void  Start()
    {
        base.Start();
        MyPlayer = FindObjectOfType<Player>();
    }

    public override void SetItem(Item item)
    {
        Debug.Log(MyItem);
//削除はしなくなった
        //古いアイテムを削除
        // MyPlayer.Removeitem(MyItem);

        //新しいアイテムをセット
        // MyPlayer.SetItem(item);

        base.SetItem(item);

    }


}
