using BDFramework.UFlux;
using UnityEngine.UI;

namespace Qy
{
    [UI((int)WinEnum.Win_Hall, "0/Windows/window_hall")]
    public class window_hall : AWindow
    {
        #region 成员变量
        //玩家信息
        [TransformPath("top/player/head/head")]
        private Image play_head_obj;
        [TransformPath("top/player/id")]
        private Text play_id_obj;
        [TransformPath("top/player/name")]
        private Text play_name_obj;
        [TransformPath("top/gold/Text")]
        private Text play_gold_obj;
        [TransformPath("top/fk/Text")]
        private Text play_fk_obj;

        [TransformPath("top/btn_setting")]
        private Button btn_setting; //设置
        [TransformPath("right/btn_kefu")]
        private Button btn_feedback; //客服
        [TransformPath("right/btn_activity")]
        private Button btn_activity; //活动

        [TransformPath("center_left")]
        private Button btn_chat_bg;  //聊天

        [TransformPath("center_right/btn_gold")]
        private Button btn_goldgame; //金币场
        [TransformPath("center_right/btn_fk")]
        private Button btn_fkyue; //房卡约局
        [TransformPath("center_right/btn_match")]
        private Button btn_match; //比赛场

        [TransformPath("bottom/layout/btn_standing")]
        private Button btn_standing; //排行榜
        [TransformPath("bottom/layout/btn_shop")]
        private Button btn_shop; //商城
        [TransformPath("bottom/layout/btn_share")]
        private Button btn_share; //分享游戏
        [TransformPath("bottom/layout/btn_bag")]
        private Button btn_bag; //背包
        [TransformPath("bottom/layout/btn_club")]
        private Button btn_club; //工会

        [TransformPath("bottom/layout/btn_join_room")]
        private Button joinroom; //加入房间

        #endregion

        public static window_hall _instance;
        public window_hall(string path) : base(path)
        {
            _instance = this;
        }

        public override void Destroy()
        {
            _instance = null;
            base.Destroy();
        }

        public override void Init()
        {
            base.Init();

            btn_setting.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Hall_Setting);
            });
            btn_feedback.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_FeedBack);
            });
            btn_activity.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Activity);
            });

            btn_chat_bg.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Chat);
            });

            btn_goldgame.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_GoldRoom);
            });
            btn_fkyue.onClick.AddListener(delegate
            {
                GameApp.Instance().RoomManager.TableMode = (int)Proto.TableMode.KFkTable;
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_FKRoom);
            });
            btn_match.onClick.AddListener(delegate
            {
                GameApp.Instance().RoomManager.TableMode = Proto.TableMode.KMatchTable;
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Match);
            });

            btn_standing.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Standing);
            });
            btn_shop.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Shop);
            });
            btn_share.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Share);
            });
            btn_bag.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Bag);
            });
            btn_club.onClick.AddListener(delegate
            {
            //GameApp.Instance().SceneMgr.Open(GWinEnum.GWin_Club);
            GameApp.Instance().SceneMgr.Open(WinEnum.Win_Table_Record);
            });

            joinroom.onClick.AddListener(delegate
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_JoinRoom);
            });

            /* 特效的处理
            IEnumeratorTool.StopCoroutine(c1);
            c1 = IEnumeratorTool.StartCoroutine(update_sp1());

            IEnumeratorTool.StopCoroutine(c2);
            c2 = IEnumeratorTool.StartCoroutine(update_sp2());
            */
        }

        private static bool bfirst = true; //是否第一次启动
        public void Open()
        {
            //ui上的玩家信息 显示
            string url = GameApp.Instance().PlayerManager.FindMe().Base.Headurl;
            IEnumeratorTool.StartCoroutine(Utility.LoadWebImage.LoadImage(url, play_head_obj));
            play_id_obj.text = GameApp.Instance().PlayerManager.FindMe().Base.Uid.ToString();
            play_name_obj.text = GameApp.Instance().PlayerManager.FindMe().Base.Nickname;
            play_gold_obj.text = Utility.NumToString.Get(GameApp.Instance().PlayerManager.FindMe().Treasure.Gold);
            play_fk_obj.text = Utility.NumToString.Get(GameApp.Instance().PlayerManager.FindMe().Treasure.Fk);

            //第一次启动时候, 加载防沉迷, 活动等信息
            if (bfirst)
            {
                bfirst = false;
            }

            base.Open();
        }

        /*
        //特效1 [好友约局, 金币约局, 金币大厅]
        private IEnumerator update_sp1()
        {
            int CurrentSprite = 1;

            while (true)
            {
                yield return new WaitForSeconds(0.06f);

                if (CurrentSprite < 55)
                {
                    btn_goldgame.transform.Find("sp").GetComponent<UISprite>().spriteName = "0 (" + CurrentSprite.ToString() + ")";
                }
                else
                {
                    btn_goldgame.transform.Find("sp").GetComponent<UISprite>().spriteName = "0 (1)";
                }

                if ( ( CurrentSprite > 55) && (CurrentSprite < 110))
                {
                    btn_goldyue.transform.Find("sp").GetComponent<UISprite>().spriteName = "0 (" + (CurrentSprite-55).ToString() + ")";
                }
                else
                {
                    btn_goldyue.transform.Find("sp").GetComponent<UISprite>().spriteName = "0 (1)";
                }

                if ((CurrentSprite > 110) && (CurrentSprite < 165))
                {
                    btn_fkyue.transform.Find("sp").GetComponent<UISprite>().spriteName = "0 (" + (CurrentSprite-110).ToString() + ")";
                }
                else
                {
                    btn_fkyue.transform.Find("sp").GetComponent<UISprite>().spriteName = "0 (1)";
                }

                if (CurrentSprite < 165)
                {
                    CurrentSprite++;
                }
                else
                {
                    CurrentSprite = 1;
                }
            }
        }

        //特效2 [比赛场]
        private IEnumerator update_sp2()
        {
            int CurrentSprite = 1;
            while (true)
            {
                yield return new WaitForSeconds(0.05f);

                if (CurrentSprite < 43)
                {
                    CurrentSprite++;
                }
                else
                {
                    CurrentSprite = 1;
                }
                btn_match.transform.Find("sp").GetComponent<UISprite>().spriteName = "(" + CurrentSprite.ToString() + ")";
            }
        }

        */
    }
}