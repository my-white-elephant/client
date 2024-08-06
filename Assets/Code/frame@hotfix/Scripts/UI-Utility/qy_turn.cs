using UnityEngine;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;

//左右翻转一个物体的正反两面, 比如卡牌的正面和背面, 
//使用:
//1. 创建物体p, p上挂载该脚本
//2. 创建子对象front, back(名字不能错)
public class qy_turn
{
    #region 成员变量
    private static Vector3 f_pos = new Vector3(0, 0, 0);
    private static Vector3 b_pos = new Vector3(0, 90, 0);
    #endregion

    #region 对外接口
    //初始化为正面
    public static void Init_front(Transform f)
    {
        var front = f.Find("front");
        var back = f.Find("back");
        if ((front == null) || (back == null)) return;

        //反面默认看不到
        front.localRotation = Quaternion.Euler(f_pos);
        back.localRotation = Quaternion.Euler(b_pos);

        front.gameObject.SetActive(true);
        back.gameObject.SetActive(false);
    }

    //初始化为背面
    public static void Init_back(Transform f)
    {
        var front = f.Find("front");
        var back = f.Find("back");
        if ((front == null) || (back == null)) return;

        //
        front.localRotation = Quaternion.Euler(b_pos);
        back.localRotation = Quaternion.Euler(f_pos);

        front.gameObject.SetActive(false);
        back.gameObject.SetActive(true);
    }
    //转向正面
    public static void turn_front(Transform f, float time = 3.0f)
    {
        var front = f.Find("front");
        var back = f.Find("back");

        if ((front == null) || (back == null)) return;

        //如果已经是了, 则什么都不做
        if (front.localRotation.eulerAngles == f_pos)
        {
            return;
        }
        IEnumeratorTool.StartCoroutine(turn_front_p(front, back, time));
    }
    private static IEnumerator turn_front_p(Transform front, Transform back, float time)
    {
        float real_time = time / 2.0f;
        //先旋转back, 再旋转front
        back.DOLocalRotate(b_pos, real_time);
        yield return new WaitForSeconds(real_time);
        back.gameObject.SetActive(false);
        front.gameObject.SetActive(true);
        front.DOLocalRotate(f_pos, real_time);
    }

    //转向反面
    public static void turn_back(Transform f, float time = 3.0f)
    {
        var front = f.Find("front");
        var back = f.Find("back");
        if ((front == null) || (back == null)) return;

        //如果已经是了, 则什么都不做
        if (back.localRotation.eulerAngles == f_pos)
        {
            return;
        }

        IEnumeratorTool.StartCoroutine(turn_back_p(front, back, time));
    }
    private static IEnumerator turn_back_p(Transform front, Transform back, float time)
    {
        float real_time = time / 2.0f;
        //先旋转front, 再旋转back
        front.DOLocalRotate(b_pos, real_time);
        yield return new WaitForSeconds(real_time);
        front.gameObject.SetActive(false);
        back.gameObject.SetActive(true);
        back.DOLocalRotate(f_pos, real_time);
    }
    #endregion
};
