using UnityEngine;
using BDFramework.UFlux;
using UnityEngine.UI;

namespace Qy
{
    [UI((int)WinEnum.Win_GoldRoom, "0/Windows/window_gold_room")]
    public class window_room_gold : AWindow
    {
        [TransformPath("btn_close")]
        private Button btn_return;           //返回

        [TransformPath("game_scroll/Viewport/games")]
        private Transform layout_games;      //游戏列表
        [TransformPath("level_scroll/Viewport/levels")]
        private Transform game_levels;       //金币场信息列表
        [TransformPath("level_prefab")]
        private Transform level_prefab;      //金币场预制体

        public window_room_gold(string path) : base(path)
        {

        }

        public override void Init()
        {
            //layout_game grid 点击事件
            foreach (Transform child in layout_games)
            {
                var a = child.GetComponent<Button>();
                if (a != null)
                {
                    a.onClick.AddListener(delegate
                    {
                        QueryGoldRoom(int.Parse(a.name));
                    });
                }
            }

            btn_return.onClick.AddListener(delegate
            {
                Close();
            });

            //默认点击第一个
            int kindid = int.Parse(layout_games.GetChild(0).name);
            QueryGoldRoom(kindid);
        }

        //请求金币场数据
        private void QueryGoldRoom(int kindid)
        {
            Proto.SubQueryGoldRooms sub = new Proto.SubQueryGoldRooms();
            sub.Kindid = kindid;
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KGame, Proto.SubCommandGame.KSubQueryGoldRooms, sub);
        }

        //初始化金币场信息
        public void Init_layout_gold_game(Proto.CmdQueryGoldRooms data)
        {
            //清空game_level
            foreach (Transform item in game_levels)
            {
                GameObject.Destroy(item.gameObject);
            }

            //
            for (int i = 0; i < data.Item.Count; i++)
            {
                var item = Object.Instantiate(level_prefab.gameObject, game_levels);
                item.name = data.Item[i].Level.ToString();
                item.transform.Find("title").GetComponent<Text>().text = data.Item[i].Title;
                item.transform.Find("body").GetComponent<Text>().text = data.Item[i].Body;
                item.transform.Find("tip").GetComponent<Text>().text = "最低金币: " + data.Item[i].MinGold.ToString();
                item.SetActive(true);

                int Kindid = data.Item[i].Kindid;
                int Level = data.Item[i].Level;
                item.GetComponent<Button>().onClick.AddListener(delegate
                {
                    Proto.SubJoinGoldRoom subData = new Proto.SubJoinGoldRoom();
                    subData.Kindid = Kindid;
                    subData.Level = Level;
                    GameApp.Instance().net.SendToSvr(Proto.MainCommand.KGame, Proto.SubCommandGame.KSubJoinGoldRoom, subData);
                });
            }

            //修改game_levels的宽度
            int count = data.Item.Count;
            var width = (level_prefab as RectTransform).rect.width;
            (game_levels as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, count * width);
        }
    }
}