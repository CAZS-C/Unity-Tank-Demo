using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MonsterObject : TankBaseObj
{
    //1.要让坦克 创建出来之后 随机的移动
    //当前的目标点
    private Transform targetPos;
    //随机得到的点 用于去移动
    public Transform[] randomPos;

    //2.坦克要一直朝向自己的目标
    public Transform lookAtTarget;

    //3.当目标到达一个范围内攻击 并且间隔一段时间 攻击一次目标
    //开火距离  当小于这个距离时 就会开火了
    public float fireDis = 5;
    //为了避免 太快 一个 开火的时间间隔
    public float fireOffsetTime = 1;
    private float nowTime = 0;

    //开火点
    public Transform[] shootPos;
    //子弹预设体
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
        RandomPos();
    }

    // Update is called once per frame
    void Update()
    {
        //看向自己的目标点
        this.transform.LookAt(targetPos);
        //不停地朝自己的面向方向移动
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        //当距离小时 认为已经到达目的地 就随机一个点
        if (Vector3.Distance(this.transform.position, targetPos.position) < 0.05f)
        {
            RandomPos();
        }


        if (lookAtTarget != null)
        {
            tankHead.LookAt(lookAtTarget);
            //当自己和目标点的距离 小于等于 设置的开火距离时
            if (Vector3.Distance(this.transform.position, lookAtTarget.position) <= fireDis)
            {
                nowTime += Time.deltaTime;
                if (nowTime >= fireOffsetTime)
                {
                    Fire();
                    nowTime = 0;
                }
            }
        }
    }

    private void RandomPos()
    {
        if (randomPos.Length == 0)
            return;
        targetPos = randomPos[Random.Range(0, randomPos.Length)];
    }

    public override void Fire()
    {
        for (int i = 0; i < shootPos.Length; i++)
        {
            //散射：每个发射点发射 spreadCount 颗子弹
            float startAngle = -(spreadAngle / 2f);
            float step = spreadCount > 1 ? spreadAngle / (spreadCount - 1) : 0;

            for (int j = 0; j < spreadCount; j++)
            {
                float yawOffset = startAngle + j * step;
                Quaternion rot = shootPos[i].rotation * Quaternion.Euler(0, yawOffset, 0);

                GameObject obj = Instantiate(bulletObj, shootPos[i].position, rot);
                //要给子弹的 父亲 赋值之后 才能正确的计算伤害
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

    public override void Dead()
    {
        base.Dead();

    }
}
