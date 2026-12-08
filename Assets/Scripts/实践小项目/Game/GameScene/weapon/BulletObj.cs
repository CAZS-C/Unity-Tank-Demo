using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObj : MonoBehaviour
{
    public float moveSpeed = 10;

    //谁发射了我
    public TankBaseObj fatherObj;

    //子弹销毁时的特效
    public GameObject effObj;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(Vector3.forward *  moveSpeed * Time.deltaTime);
    }

    //与其他物体碰撞时触发
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube") ||
            other.CompareTag("Player") && fatherObj.CompareTag("Monster") ||
            other.CompareTag("Monster") && fatherObj.CompareTag("Player"))
        {

            TankBaseObj obj = other.GetComponent<TankBaseObj>();
            //判断 对象上 是否挂载了 坦克相关脚本 
            if (obj != null)
                obj.Wound(fatherObj);

            if (effObj != null)
            {
                //子弹爆炸效果
                GameObject eff = GameObject.Instantiate(effObj, this.transform.position, this.transform.rotation);

                //改音效的音量和开启状态
                AudioSource audioS = eff.GetComponent<AudioSource>();
                //设置音效大小
                audioS.volume = GameDataMgr.Instance.musicData.soundValue;
                //设置是否开启
                audioS.mute = !GameDataMgr.Instance.musicData.isOpenSound;
            }

            Destroy(this.gameObject);
        }
        
    }


    //设置拥有者
    public void SetFather(TankBaseObj obj)
    {
        fatherObj = obj;
    }
}
