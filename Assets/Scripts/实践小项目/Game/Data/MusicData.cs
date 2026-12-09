using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 纯数据对象，不作为组件挂载到 GameObject，因此不继承 MonoBehaviour。
public class MusicData
{
    //���������Ƿ���
    public bool isOpenBK;
    //��Ч�Ƿ���
    public bool isOpenSound;
    //�������ִ�С
    public float bkValue;
    //��Ч����
    public float soundValue;

    //��һ���Ƿ��ǵ�һ�μ������ݵı�ʶ
    public bool notFirst;
}
