using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class WeaponObj : MonoBehaviour
{
    public GameObject bullet;

    public Transform[] shootPos;

    public TankBaseObj fatherObj;

    [Header("Scatter")]
    public int spreadCount = 1;
    public float spreadAngle = 15f;

    [Header("Muzzle Flash")]
    public GameObject muzzleFlashPrefab;

    [Header("Recoil")]
    public Transform gunBarrel;          // 炮管 Transform，开火时做上抬动画
    public float recoilAmount = 5f;      // 上抬角度（度）
    public float recoilDuration = 0.15f; // 动画时长（秒）

    public void SetFather(TankBaseObj obj)
    {
        fatherObj = obj;
    }

    public void Fire()
    {
        for (int i = 0; i < shootPos.Length; i++)
        {
            float startAngle = -(spreadAngle / 2f);
            float step = spreadCount > 1 ? spreadAngle / (spreadCount - 1) : 0;

            for (int j = 0; j < spreadCount; j++)
            {
                float yawOffset = startAngle + j * step;
                Quaternion rot = shootPos[i].rotation * Quaternion.Euler(0, yawOffset, 0);

                GameObject obj = Instantiate(bullet, shootPos[i].position, rot);
                BulletObj bulletObj = obj.GetComponent<BulletObj>();
                bulletObj.SetFather(fatherObj);
            }

            if (muzzleFlashPrefab != null)
            {
                Instantiate(muzzleFlashPrefab, shootPos[i].position, shootPos[i].rotation);
            }
        }

        // 炮管上抬回弹（DOTween Punch）
        if (gunBarrel != null)
        {
            gunBarrel.DOPunchRotation(
                new Vector3(-recoilAmount, 0, 0),
                recoilDuration,
                1,
                0.5f
            );
        }
    }
}
