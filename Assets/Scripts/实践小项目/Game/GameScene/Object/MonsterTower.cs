using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MonsterTower : TankBaseObj
{
    //攻击间隔
    //时间
    public float fireOffsetTime = 1;
    private float nowTime = 0;

    //发射位置
    public Transform[] shootPos;

    //子弹预设体资源
    public GameObject bulletObj;

    [Header("Scatter")]
    public int spreadCount = 1;     //每个发射点打几颗子弹（1=不散射）
    public float spreadAngle = 15f; //总散射角度（度），均匀分布在此范围内

    [Header("Recoil")]
    public Transform gunBarrel;          // 炮管 Transform
    public float recoilAmount = 5f;      // 上抬角度
    public float recoilDuration = 0.15f; // 动画时长

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //不停地累计时间 间隔时间攻击
        nowTime += Time.deltaTime;
        if(nowTime > fireOffsetTime)
        {
            Fire();
            nowTime = 0;
        }

    }

    public override void Fire()
    {
        for(int i = 0; i < shootPos.Length; i++)
        {
            //散射：每个发射点发射 spreadCount 颗子弹
            float startAngle = -(spreadAngle / 2f);
            float step = spreadCount > 1 ? spreadAngle / (spreadCount - 1) : 0;

            for (int j = 0; j < spreadCount; j++)
            {
                float yawOffset = startAngle + j * step;
                Quaternion rot = shootPos[i].rotation * Quaternion.Euler(0, yawOffset, 0);

                GameObject obj = Instantiate(bulletObj, shootPos[i].position, rot);
                BulletObj bullet = obj.GetComponent<BulletObj>();
                bullet.SetFather(this);
            }
        }

        // 炮管上抬回弹
        if (gunBarrel != null)
        {
            gunBarrel.DOPunchRotation(
                new Vector3(-recoilAmount, 0, 0),
                recoilDuration, 1, 0.5f
            );
        }
    }


}
