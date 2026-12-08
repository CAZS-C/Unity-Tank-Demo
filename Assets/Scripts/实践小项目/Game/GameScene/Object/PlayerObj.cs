using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObj : TankBaseObj
{
    // 当前武器（在Inspector中关联到子物体Weapon_RailGun）
    public WeaponObj weaponNowWeapon;

    void Start()
    {
        // 注册默认血量上限，用于血条宽度动态计算
        GamePanel.Instance.Init(this.maxHp);

        // 锁定并隐藏鼠标，允许无限旋转相机
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDestroy()
    {
        // 切场景或销毁时恢复鼠标（避免编辑器中鼠标卡死）
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // ========== 1. 坦克式移动 ==========
        // A/D → 履带转向（车身原地旋转）
        float horizontal = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * horizontal * roundSpeed * Time.deltaTime);

        // W/S → 前后移动（相对坦克自身朝向）
        float vertical = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * vertical * moveSpeed * Time.deltaTime);

        // ========== 2. 炮塔跟随相机朝向 ==========
        // 炮塔指向相机前方在水平面的投影方向
        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0;
        if (camForward.magnitude > 0.01f)
        {
            camForward.Normalize();
            Quaternion targetTurretRot = Quaternion.LookRotation(camForward);
            tankHead.rotation = Quaternion.RotateTowards(
                tankHead.rotation, targetTurretRot, HeadDofRoundSpeed * Time.deltaTime
            );
        }

        // ========== 3. 开火 ==========
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    public override void Fire()
    {
        if (weaponNowWeapon != null)
        {
            weaponNowWeapon.Fire();
        }
    }

    public override void Dead()
    {
        // 解锁并显示鼠标，让玩家能点击死亡面板按钮
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 显示失败面板，暂停游戏
        Time.timeScale = 0;
        LosePanel.Instance.ShowMe();
    }

    public override void Wound(TankBaseObj other)
    {
        base.Wound(other);
        // 更新血条
        GamePanel.Instance.UpdateHP(this.maxHp, this.hp);
    }
}
