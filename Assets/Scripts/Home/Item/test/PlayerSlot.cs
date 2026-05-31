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
        MyPlayer = FindAnyObjectByType<Player>();
    }

    public override void SetItem(Item item)
    {
        Debug.Log(MyItem);
//�폜�͂��Ȃ��Ȃ���
        //�Â��A�C�e�����폜
        // MyPlayer.Removeitem(MyItem);

        //�V�����A�C�e�����Z�b�g
        // MyPlayer.SetItem(item);

        base.SetItem(item);

    }


}
