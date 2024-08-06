using System.Linq;
using UnityEngine;
using BDFramework.UFlux;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Qy
{
    //通用面板规则显示 -- 下拉列表形式
    [UI((int)WinEnum.Win_FKRoom, "0/Windows/window_fk_room")]
    public class window_room_fk : AWindow
    {
        #region 成员变量
        [TransformPath("btn_close")]
        private Button btn_close;   //关闭房间
        [TransformPath("btn_create_room")]
        private Button btn_create;  //创建房间

        [TransformPath("btn_mj")]
        private Button btn_mj;     //导航栏 麻将
        [TransformPath("btn_poke")]
        private Button btn_puke;   //导航栏 扑克

        [TransformPath("games/Viewport/Content/layout_mj")]
        private Transform grid_mj;      //grid mj
        [TransformPath("games/Viewport/Content/layout_puke")]
        private Transform grid_puke;    //grid puke


        [TransformPath("rules/Viewport/layout")]
        private Transform grid_room;     //房间规则 grid
                                         //预制体
        [TransformPath("prefab_rule_line")]
        private Transform prefab_rule_line;//房间规则的一行
        [TransformPath("prefab_popuplist")]
        private Transform prefab_popuplist; //下拉列表
        [TransformPath("prefab_toggle")]
        private Transform prefab_toggle; //toggle形式
        [TransformPath("prefab_toggle_group")]
        private Transform prefab_toggle_group; //toggle group形式

        private Proto.FkRuleConfig m_rule_list = new Proto.FkRuleConfig();              //房间规则
        #endregion

        public window_room_fk(string path) : base(path)
        {

        }

        public override void Init()
        {
            //游戏列表 item 点击相应
            foreach (Transform child in grid_mj)
            {
                var item_obj = child.gameObject.GetComponent<Button>();
                if (item_obj != null)
                {
                    item_obj.onClick.AddListener(delegate
                    {
                        OnClick_KindItem(item_obj.gameObject);
                    });
                }
            }

            foreach (Transform child in grid_puke)
            {
                var item_obj = child.gameObject.GetComponent<Button>();
                if (item_obj != null)
                {
                    item_obj.onClick.AddListener(delegate
                    {
                        OnClick_KindItem(item_obj.gameObject);
                    });
                }
            }

            //点击相应
            btn_close.onClick.AddListener(delegate
            {
                Close();
            });

            btn_create.onClick.AddListener(delegate
            {
                Proto.SubCreateRoom sub = GetRoomRule();
                GameApp.Instance().net.SendToSvr(Proto.MainCommand.KGame, Proto.SubCommandGame.KSubCreateRoom, sub);
            });

            btn_mj.onClick.AddListener(delegate
            {
                OnClickMj(btn_mj.gameObject);
            });

            btn_puke.onClick.AddListener(delegate
            {
                OnClickPuke(btn_mj.gameObject);
            });

            //默认点击游戏列表中第一个
            OnClickMj(btn_mj.gameObject);
        }

        #region 点击响应
        //点击kind item
        private void OnClick_KindItem(GameObject obj)
        {
            //清空房间规则
            m_rule_list.Item.Clear();
            //delete objs
            foreach (Transform child in grid_room)
            {
                GameObject.Destroy(child.gameObject);
            }

            //请求房间规则
            Proto.SubQueryRoomRule sub = new Proto.SubQueryRoomRule();
            sub.Kindid = int.Parse(obj.name);
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KGame, Proto.SubCommandGame.KSubQueryRoomRule, sub);
        }

        //点击麻将btn
        private void OnClickMj(GameObject obj)
        {
            grid_mj.gameObject.SetActive(true);
            grid_puke.gameObject.SetActive(false);

            GameObject o = grid_mj.transform.GetChild(0).gameObject;
            if (o != null)
            {
                OnClick_KindItem(o);
            }
        }

        //点击扑克btn
        private void OnClickPuke(GameObject obj)
        {
            grid_mj.gameObject.SetActive(false);
            grid_puke.gameObject.SetActive(true);

            GameObject o = grid_puke.transform.GetChild(0).gameObject;
            if (o != null)
            {
                OnClick_KindItem(o);
            }
        }
        #endregion

        #region 初始化房间规则
        //初始化房间规则
        public void InitRoomRule(Proto.FkRuleConfig rules)
        {
            // TODO(wcq) 重写这部分逻辑
            /*
            if (rules.Item.Count < 1) return;

            m_rule_list = rules;
            float all_height = 0; //prefab_rule_line的总高度

            //判断样式表 -- 只有在样式表中的物体才需要创建, 其他的不需要创建
            for (int i = 0; i < rules.Css.Count; i++)
            {
                var rule_css_ = rules.Css[i];

                //设置grid的title
                string head_name = rule_css_.HeadName;
                //如果为空, 则找到样式表下的第一个rule的headname
                if (string.IsNullOrEmpty(head_name))
                {
                    if (rule_css_.RuleIndex.Count > 0)
                    {
                        int index = rule_css_.RuleIndex[0];
                        if (rules.ItemArry.Count > index)
                        {
                            var item = rules.ItemArry[index];
                            head_name = item.HeadName;
                        }
                    }
                }
                //如果还为空, 则退出
                if (string.IsNullOrEmpty(head_name))
                {
                    Debug.LogError("InitRoomRule head_name is null. index:" + i);
                    continue;
                }


                //创建grid的chirld
                var rule_line = Object.Instantiate(prefab_rule_line, grid_room);
                rule_line.gameObject.SetActive(true);

                var rule_line_grid = rule_line.Find("layout");
                rule_line.Find("Text").GetComponent<Text>().text = head_name;

                //设置规则values
                int rule_line_rule_count = 0;
                for (int k = 0; k < rule_css_.RuleIndex.Count; k++)
                {
                    //创建该rule_index对应的预制体
                    int index = rule_css_.RuleIndex[k];
                    if (rules.ItemArry.Count <= index)
                    {
                        Debug.Log("rule not find rule_index: " + index + "; rules count: " + rules.ItemArry.Count);
                        continue;
                    }

                    var item = rules.ItemArry[index];
                    int rule_count = Create_Prefab(index, item, rule_line_grid);
                    rule_line_rule_count += rule_count;
                }

                //设置rule_line的高度
                int grid_row = (rule_line_rule_count - 1) / 4 + 1;
                var height = (rule_line as RectTransform).rect.height;
                (rule_line as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height * grid_row);

                all_height += height * grid_row;
            }

            //更改grid_room的height
            (grid_room as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, all_height);
            */
        }
        //根据不同的rule_type, 创建不同的预制体对象
        private int Create_Prefab(int index, Proto.FkRuleConfig.Types.Item rule, Transform parent)
        {
            // TODO(wcq) 重写这部分逻辑
            return 0;
            /*
            //过滤
            if (string.IsNullOrEmpty(rule.HeadName)) return 0;
            if (rule.ItemValueForC.Count == 0) return 0;

            //1. draw_dwon_list
            //2. 非关联的 toggle  
            //3. 关联的 toggle
            if (rule.Type == 1)
            {
                return Create_Prefab_PopupList(index, rule, parent);
            }
            else if (rule.Type == 2)
            {
                return Create_Prefab_SingleToggle(index, rule, parent);
            }
            else if (rule.Type == 3)
            {
                return Create_Prefab_Toggles(index, rule, parent);
            }
            else
            {
                Debug.Log("rule type is invalid: " + rule.Type);
                return 0;
            }
            */
        }
        //创建下拉列表形式的
        private int Create_Prefab_PopupList(int index, Proto.FkRuleConfig.Types.Item rule, Transform parent)
        {
            //TODO 重写
            /*
            //headname + itemValueForC
            var item_obj = Object.Instantiate(prefab_popuplist, parent);
            item_obj.gameObject.SetActive(true);
            item_obj.name = index.ToString();
            item_obj.Find("type").GetComponent<Text>().text = "1";

            //rule title
            item_obj.Find("head").GetComponent<Text>().text = rule.HeadName;

            //rule value
            var poplist = item_obj.Find("Dropdown").GetComponent<Dropdown>();
            poplist.ClearOptions();
            List<Dropdown.OptionData> listOptions = new List<Dropdown.OptionData>();
            for (int j = 0; j < rule.ItemValueForC.Count; j++)
            {
                //过滤
                if (string.IsNullOrEmpty(rule.ItemValueForC[j])) return 0;
                listOptions.Add(new Dropdown.OptionData(rule.ItemValueForC[j]));
            }
            poplist.AddOptions(listOptions);
            */

            return 1;
        }
        //创建非关联的toggle
        private int Create_Prefab_SingleToggle(int index, Proto.FkRuleConfig.Types.Item rule, Transform parent)
        {
            /*
            //非关联的toggle 忽略itemValueForC, 只使用headname
            var item_obj = Object.Instantiate(prefab_toggle, parent);
            item_obj.gameObject.SetActive(true);
            item_obj.name = index.ToString();
            item_obj.Find("type").GetComponent<Text>().text = "2";

            //rule title
            item_obj.Find("Label").GetComponent<Text>().text = rule.HeadName;
            */
            return 1;
        }
        //创建关联的toggl
        private int Create_Prefab_Toggles(int index, Proto.FkRuleConfig.Types.Item rule, Transform parent)
        {
            return 0;
            /*
            parent.GetComponent<GridLayoutGroup>().enabled = false;

            var goup_obj = Object.Instantiate(prefab_toggle_group, parent);
            goup_obj.gameObject.SetActive(true);
            goup_obj.Find("type").GetComponent<Text>().text = "3";
            goup_obj.name = index.ToString();
            //非关联的toggle 忽略headname, 只使用itemValueForC
            for (int i = 0; i < rule.ItemValueForC.Count; i++)
            {
                var item_obj = Object.Instantiate(prefab_toggle, goup_obj);
                item_obj.gameObject.SetActive(true);
                item_obj.Find("Label").GetComponent<Text>().text = rule.ItemValueForC[i];
                item_obj.GetComponent<Toggle>().group = goup_obj.GetComponent<ToggleGroup>();
                item_obj.GetComponent<Toggle>().isOn = (i == 0);
            }

            return rule.ItemValueForC.Count;
            */
        }
        #endregion


        #region 获取房间规则 values
        //获取房间规则
        public Proto.SubCreateRoom GetRoomRule()
        {
            return null;
            /*
            StrSubCreateRoom sub = new StrSubCreateRoom();
            sub.Kindid = m_rule_list.Kindid;

            foreach (Transform rule_line_item in grid_room)
            {
                var line_grid = rule_line_item.Find("layout");
                if (!line_grid.gameObject) continue;

                foreach (Transform rule_item in line_grid)
                {
                    int type = int.Parse(rule_item.Find("type").GetComponent<Text>().text);
                    if (type == 1)
                    {
                        var value = Get_PopupList_value(rule_item);
                        sub.Value.Add(value);
                    }
                    else if (type == 2)
                    {
                        var value = Get_Toggle_value(rule_item);
                        sub.Value.Add(value);
                    }
                    else if (type == 3)
                    {
                        var value = Get_Toggle_group_valu(rule_item);
                        sub.Value.Add(value);
                    }
                }
            }

            return sub;
            */
        }
        //获取populist的value
        private Proto.SubCreateRoom.Types.Rule Get_PopupList_value(Transform item)
        {
            return null;
            /*
            int index = int.Parse(item.name);

            StrSubCreateRoom.Types.choose choose = new StrSubCreateRoom.Types.choose();
            choose.RuleIndex = index;
            choose.RuleChoose = -1;

            if (m_rule_list.ItemArry.Count > index)
            {
                var value_list = m_rule_list.ItemArry.ElementAt(index).ItemValueForC;
                for (byte j = 0; j < value_list.Count; j++)
                {
                    var f = item.Find("Dropdown").GetComponent<Dropdown>();
                    var v = f.options[f.value].text;
                    if (v == value_list[j])
                    {
                        choose.RuleChoose = j;
                        return choose;
                    }
                }
            }

            return choose;
            */
        }
        //获取非关联toggle
        private Proto.SubCreateRoom.Types.Rule Get_Toggle_value(Transform item)
        {
            return null;
            /*
            StrSubCreateRoom.Types.choose choose = new StrSubCreateRoom.Types.choose();
            choose.RuleIndex = int.Parse(item.name);
            choose.RuleChoose = (item.GetComponent<Toggle>().isOn) ? 1 : 0;

            return choose;
            */
        }
        //获取管理toggle false表示该toggle没有check, true表示选中了该check
        private Proto.SubCreateRoom.Types.Rule Get_Toggle_group_valu(Transform item)
        {
            return null;
            /*
            StrSubCreateRoom.Types.choose choose = new StrSubCreateRoom.Types.choose();
            choose.RuleIndex = int.Parse(item.name);

            for (int i = 0; i < item.childCount; i++)
            {
                var s = item.GetChild(i);
                if (s.GetComponent<Toggle>() && s.GetComponent<Toggle>().isOn)
                {
                    choose.RuleChoose = i;
                }
            }

            return choose;
            */
        }
        #endregion
    }

}