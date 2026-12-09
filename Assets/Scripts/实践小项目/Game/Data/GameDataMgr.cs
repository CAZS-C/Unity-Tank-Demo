using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 纯 C# 单例：数据管理不依赖场景生命周期。
// 不继承 MonoBehaviour，避免使用 new 创建 MonoBehaviour 时 Unity 输出警告。
public class GameDataMgr
{
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance { get => instance; }

    //��Ч���ݶ���
    public MusicData musicData;

    private GameDataMgr()
    {
        //����ȥ��ʼ�� ��Ϸ����
        musicData = PlayerPrefsDataMgr.Instance.LoadData(typeof(MusicData), "Music") as MusicData;
        //�����һ�ν�����Ϸ û����Ч���� ��ô���е�����Ҫ����false Ҫ����0
        if (!musicData.notFirst)
        {
            musicData.notFirst = true;
            musicData.isOpenBK = true;
            musicData.isOpenSound = true;
            musicData.bkValue = 1;
            musicData.soundValue = 1;
            PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
        }
    }

    //�ṩһЩAPI���ⲿ �������ݵĸı�洢

    //�������߹رձ�������
    public void OpenOrCloseBKMusic(bool isOpen)
    {
        musicData.isOpenBK = isOpen;

        BKMusic.Instance.ChangeOpen(isOpen);

        //�洢�ı�������
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    //�������߹ر���Ч
    public void OpenOrCloseSound(bool isOpen)
    {
        musicData.isOpenSound = isOpen;
        //�洢�ı�������
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    //�ı䱳�����ִ�С
    public void ChangeBKValue(float value)
    {
        musicData.bkValue = value;

        BKMusic.Instance.ChangeValue(value);

        //�洢�ı�������
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    //�ı䱳�����ִ�С
    public void ChangeSoundValue(float value)
    {
        musicData.soundValue = value;
        //�洢�ı�������
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }
}
