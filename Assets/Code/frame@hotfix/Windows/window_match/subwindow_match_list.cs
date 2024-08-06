using UnityEngine;
using System.Collections.Generic;
using BDFramework.UFlux;
using UnityEngine.UI;
using System.Collections;

namespace Qy
{
    //比赛场列表界面
    public class subwindow_match_list : AWindow
    {
        #region 成员变量
        [TransformPath("Viewport/layout")]
        public Transform grid_match_list;   //match list grid
        [TransformPath("match_item_prefab")]
        public Transform item_match_prefab; //match item prefab

        private Dictionary<int, Proto.MatchConfig> m_match_config_list = new Dictionary<int, Proto.MatchConfig>();  //
        private int c;   //定时请求比赛信息
        private int c_timer; //定时更新时间
        #endregion

        public subwindow_match_list(Transform transform) : base(transform) { }

        public override void Init()
        {
            foreach (Transform child in grid_match_list)
            {
                GameObject.Destroy(child.gameObject);
            }

            m_match_config_list.Clear();

            //请求match信息
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KMatch, Proto.SubCommandMatch.KSubQueryMatchInfo, null);

            base.Init();
        }

        #region 本window协程
        //关闭本window的协程
        public void stop_coroutine()
        {
            IEnumeratorTool.StopCoroutine(c);
            IEnumeratorTool.StopCoroutine(c_timer);
        }
        //开启本window的协程
        public void start_coroutine()
        {
            IEnumeratorTool.StopCoroutine(c);
            c = IEnumeratorTool.StartCoroutine(On_SUB_CG_MATCH_QUERY_PLAYER());
        }
        #endregion

        #region 比赛场列表
        //请求比赛列表 返回
        public void On_CMD_GC_MATCH_INFO(Proto.MatchConfig cfg)
        {
            m_match_config_list.Add(cfg.Matchid, cfg);

            var item = Object.Instantiate(item_match_prefab.gameObject, grid_match_list);
            item.transform.Find("lb_matchid").GetComponent<Text>().text = cfg.Matchid.ToString();
            item.transform.Find("lb_kindid").GetComponent<Text>().text = cfg.Kindid.ToString();
            //item.transform.Find("lb_match_type").GetComponent<Text>().text = cfg.MatchType.ToString();
            item.transform.Find("lb_match_name").GetComponent<Text>().text = cfg.Title;

            if (cfg.StartTime == 0) //人满赛
            {
                item.transform.Find("lb_type").GetComponent<Text>().text = "人满赛";
            }
            else //定时赛
            {
                item.transform.Find("lb_type").GetComponent<Text>().text = "定时赛";
            }
            item.transform.Find("match_info").gameObject.SetActive(false); //等到拉取到服务器数据再展示

            item.transform.Find("btn_apply").GetComponent<Button>().onClick.AddListener(delegate { On_SUB_CG_MATCH_APPLY(item.transform); });
            item.transform.Find("btn_cancel_apply").GetComponent<Button>().onClick.AddListener(delegate { On_SUB_CG_MATCH_UNAPPLY(); });
            item.transform.Find("btn_info").GetComponent<Button>().onClick.AddListener(delegate { On_Match_Info(item.transform); });
            item.SetActive(true);

            //设置grid_match_list的高度 todo
            var height = (item_match_prefab as RectTransform).rect.height;
            var origin_height = (grid_match_list as RectTransform).rect.height;
            (grid_match_list as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, origin_height + height);
        }
        #endregion

        #region 报名|取消
        //比赛场报名
        private void On_SUB_CG_MATCH_APPLY(Transform item)
        {
            Proto.SubMatchActEnter sub = new Proto.SubMatchActEnter();
            sub.Matchid = int.Parse(item.Find("lb_matchid").GetComponent<Text>().text);
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KMatch, Proto.SubCommandMatch.KCmdMatchActEnter, sub);
        }
        //比赛场取消报名
        private void On_SUB_CG_MATCH_UNAPPLY()
        {
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KMatch, Proto.SubCommandMatch.KCmdMatchActCancel, null);
        }

        //比赛场报名返回
        public void On_Cmd_Match_Act_Ready(Proto.CmdMatchActEnter data)
        {
            if (data.ErrorNo == 0)
            {
                SurfaceMessage.Message_dt("报名成功");

                foreach (Transform item in grid_match_list)
                {
                    int matchid = int.Parse(item.Find("lb_matchid").GetComponent<Text>().text);
                    if (data.Matchid == matchid)
                    {
                        item.Find("btn_apply").gameObject.SetActive(false);
                        item.Find("btn_cancel_apply").gameObject.SetActive(true);
                    }
                }
            }
            else
            {
                SurfaceMessage.Message_dt("报名失败");
            }
        }
        //比赛场取消报名返回
        public void On_Cmd_Match_Act_Ready_Cancel(Proto.CmdMatchActCancel data)
        {
            if (data.ErrorNo == 0)
            {
                SurfaceMessage.Message_dt("取消报名成功");

                foreach (Transform item in grid_match_list)
                {
                    int matchid = int.Parse(item.Find("lb_matchid").GetComponent<Text>().text);
                    if (data.Matchid == matchid)
                    {
                        item.Find("btn_apply").gameObject.SetActive(true);
                        item.Find("btn_cancel_apply").gameObject.SetActive(false);
                    }
                }
            }
            else
            {
                SurfaceMessage.Message_dt("比赛取消报名失败");
            }
        }

        //比赛场具体信息
        private void On_Match_Info(Transform item)
        {
            int matchid = int.Parse(item.Find("lb_matchid").GetComponent<Text>().text);

            window_match._instance.GetSubWindow<subwindow_match_info>().Init(m_match_config_list[matchid]);
            window_match._instance.GetSubWindow<subwindow_match_info>().Open();
        }
        #endregion

        #region 定时请求比赛信息
        //定时请求玩家人数 && 比赛时间
        private IEnumerator On_SUB_CG_MATCH_QUERY_PLAYER()
        {
            while (true)
            {
                GameApp.Instance().net.SendToSvr(Proto.MainCommand.KMatch, Proto.SubCommandMatch.KSubQueryMatchInfo, null);
                yield return new WaitForSeconds(5);
            }
        }

        //定时请求玩家人数 && 比赛倒计时 && 自身报名情况
        public void On_Cmd_Query_Player_Count(Proto.CmdQueryMatchInfo cmd)
        {
            foreach (var data in cmd.Items)
            {
                foreach (Transform item in grid_match_list)
                {
                    int matchid = int.Parse(item.Find("lb_matchid").GetComponent<Text>().text);
                    var match_cfg = m_match_config_list[matchid];

                    if (matchid == data.Matchid)
                    {
                        if (match_cfg.StartTime == 0) //人满赛
                        {
                            item.Find("match_info/lb_tcount").gameObject.SetActive(false);
                        }
                        else //定时赛
                        {
                            IEnumeratorTool.StopCoroutine(c_timer);
                            var text = item.Find("match_info/lb_tcount").GetComponent<Text>();
                            c_timer = IEnumeratorTool.StartCoroutine(ShowTimer_P(text, data.CurPlayerCount));

                            item.Find("match_info/lb_tcount").gameObject.SetActive(true);
                        }

                        item.Find("match_info/lb_pcount").GetComponent<Text>().text = "人数 " + data.CurPlayerCount + "/" + match_cfg.MinPcount;
                        item.transform.Find("match_info").gameObject.SetActive(true);
                    }

                    //自身在该比赛场中, 更新 报名|取消报名 button
                    if (matchid == cmd.Matchid)
                    {
                        item.Find("btn_apply").gameObject.SetActive(false);
                        item.Find("btn_cancel_apply").gameObject.SetActive(true);
                    }
                }
            }
        }

        ///计时器 辅助
        private IEnumerator ShowTimer_P(Text text_timer, int NowTimeCount)
        {
            while (NowTimeCount >= 0)
            {
                text_timer.text = (NowTimeCount / 60).ToString() + ":" + (NowTimeCount % 60).ToString();

                yield return new WaitForSeconds(1);
                NowTimeCount -= 1;
            }
        }
        #endregion
    }
}