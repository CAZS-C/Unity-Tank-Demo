using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TankBaseObj: MonoBehaviour
{
    //������ ������ ���Ѫ���͵�ǰѪ��
    public int atk;
    public int def;
    public int maxHp;
    public int hp;

    //����̹�˶�����̨���
    public Transform tankHead;

    //�ƶ��ٶȺ���ת�ٶ�
    public float moveSpeed = 10f;
    public float roundSpeed = 100; //������ת�ٶ�
    public float HeadDofRoundSpeed = 100;

    //�ñ������������� ����Ԥ���壨�϶��� ����������ʱ ��̬������һ����ЧԤ����
    public GameObject deadEffect;

    //��Ϊ
    /// <summary>
    /// ����ĳ��󷽷� ���忪���߼���������д�����
    /// </summary>
    public abstract void Fire();
    
    /// <summary>
    /// �ұ����˹��� ����Լ�����
    /// </summary>
    /// <param name="other"></param>
    public virtual void Wound(TankBaseObj other)
    {
        int dmg = other.atk - this.def;
        //������С�ڷ�����ʱ
        if (dmg <= 0) return;
        //����˺�����0 ��Ѫ
        this.hp -= dmg;
        //�ж� ���Ѫ�� <=0ʱ ��ǰ��������
        if(this.hp <= 0)
        {
            this.hp = 0;
            this.Dead();
        }
    }

    /// <summary>
    /// ������Ϊ ���Լ�Ѫ��Ϊ0ʱ
    /// </summary> 
    public virtual void Dead()
    {
        // 启动溶解效果（协程结束后自动 Destroy）
        DissolveEffect dissolve = GetComponent<DissolveEffect>();
        if (dissolve != null)
        {
            dissolve.StartDissolve();
        }
        else
        {
            // 兜底：没有溶解组件时直接销毁
            Destroy(this.gameObject);
        }

        //��������ʱ ������Ч
        if(this.deadEffect != null) //��������ЧԤ����ʱ ����
        {
            // �ڳ����аѹ�������Ч�������������
            GameObject effObj = Instantiate(deadEffect, this.transform.position, this.transform.rotation);
            //���ڸ���Ч��������� ��Ч ���԰���Ч��ص�Ҳ�����ˣ���Ч������GameDateMgr�� ��
            AudioSource audioSource = effObj.GetComponent<AudioSource>();

            //������������ ���� ��Ч��С �� �Ƿ񲥷�
            audioSource.volume = GameDataMgr.Instance.musicData.soundValue; //(GameDateMgr��û��д��

            //������Ч�Ƿ񲥷�
            audioSource.mute = !GameDataMgr.Instance.musicData.isOpenSound; //������mute isOpenSoundΪfalse �ر���Ч

            //����û�й�ѡPlay On Awake��Audio Source����е�һ��������
            audioSource.Play();
        }
    }

    
}
