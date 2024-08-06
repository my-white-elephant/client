using UnityEngine;
using BDFramework.UFlux;
using UnityEngine.UI;

namespace Qy
{
    public class subwindow_match_info : AWindow
    {
        #region 成员变量
        //显示概述
        [TransformPath("Content/btn_list/btn_basic")]
        private Button btn_basic;
        //显示规则
        [TransformPath("Content/btn_list/btn_rule")]
        private Button btn_rule;
        //显示奖励
        [TransformPath("Content/btn_list/btn_reward")]
        private Button btn_reward;

        //grid list
        [TransformPath("Content/table_list/Viewport/Content")]
        private Transform table_list;
        //显示概述
        [TransformPath("Content/table_list/Viewport/Content/table_basic")]
        private Transform table_basic;
        //显示规则
        [TransformPath("Content/table_list/Viewport/Content/table_rule")]
        private Transform table_rule;
        //显示奖励
        [TransformPath("Content/table_list/Viewport/Content/table_reward")]
        private Transform table_reward;

        #endregion

        public subwindow_match_info(Transform transform) : base(transform)
        {
            this.Transform.GetComponent<Button>().onClick.AddListener(delegate { Close(); });

            btn_basic.onClick.AddListener(delegate { OnShowAllInfo(); });
            btn_rule.onClick.AddListener(delegate { OnShowRuleInfo(); });
            btn_reward.onClick.AddListener(delegate { OnShowRewardInfo(); });
        }

        //初始化
        public void Init(Proto.MatchConfig cfg)
        {
            //概述
            table_basic.Find("lb_title").GetComponent<Text>().text = cfg.Title; //标题

            string lb_info_1 = null;                                            //比赛类型
            if (cfg.StartTime == 0)
            {
                lb_info_1 = "人满赛";
            }
            else
            {
                lb_info_1 = "定时器";
                lb_info_1 += "  每" + cfg.PeriodTime + "s创建一次";
            }
            string lb_info_2 = "最低参赛人数 " + cfg.MinPcount;                   //最低参赛人数


            string lb_info_3 = "报名费用 " + cfg.FeeCount;                       //报名费用
                                                                             //0 - 金币 1 - 砖石 2 - 门票
            if (cfg.FeeType == 0)
            {
                lb_info_3 += " 金币";
            }
            else if (cfg.FeeType == 1)
            {
                lb_info_3 += " 钻石";
            }
            else if (cfg.FeeType == 2)
            {
                lb_info_3 += " 门票";
            }
            table_basic.Find("lb_info").GetComponent<Text>().text = lb_info_1 + "\n" +
                                                                    lb_info_2 + "\n" +
                                                                    lb_info_3;


            //规则
            table_rule.Find("lb_info").GetComponent<Text>().text = cfg.Desc;    //比赛规则描述

            //奖励
            string reward = null;
            for (int i = 0; i < cfg.Reward.Count; i++)
            {
                //过滤 没有奖励的情形
                if (cfg.Reward[i].RankingStart == 0) continue;

                string rank = null;
                if (cfg.Reward[i].RankingStart == cfg.Reward[i].RandingEnd)
                {
                    rank = "第" + cfg.Reward[i].RankingStart + "名";
                }
                else
                {
                    rank = "第" + cfg.Reward[i].RankingStart + " -- " + cfg.Reward[i].RandingEnd + "名";
                }

                reward += rank + " 奖励 " + cfg.Reward[i].Desc + "\n";
            }
            table_reward.Find("lb_info").GetComponent<Text>().text = reward;


            //默认显示概述
            OnShowAllInfo();
        }

        //显示概述
        private void OnShowAllInfo()
        {
            foreach (Transform item in table_list)
            {
                item.gameObject.SetActive(false);
            }
            table_basic.gameObject.SetActive(true);
        }

        //显示规则
        private void OnShowRuleInfo()
        {
            for (int i = 0; i < table_list.childCount; i++)
            {
                table_list.GetChild(i).gameObject.SetActive(false);
            }
            table_rule.gameObject.SetActive(true);
        }

        //显示奖励
        private void OnShowRewardInfo()
        {
            for (int i = 0; i < table_list.childCount; i++)
            {
                table_list.GetChild(i).gameObject.SetActive(false);
            }
            table_reward.gameObject.SetActive(true);
        }
    }
}