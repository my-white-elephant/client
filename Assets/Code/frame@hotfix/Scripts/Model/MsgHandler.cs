using UnityEngine;
using System;
using static Qy.CSceneManager;
using Qy.Net;

namespace Qy
{
    /*
     * 类名类名: GameProtocol
     * 简要描述: 游戏服socket消息分发函数
     * 详细描述: 处理来自server game process的CMD指令
     * 修 改 人: 王成庆
    */
    internal class MsgHandler
    {
        #region CMD主消息号 分发函数
        public void HandleCommon(Packet packet)
        {
            bool bDataSucess = true;      //结构体校验
            bool bEventSucess = true;     //事件处理

            switch ((Proto.SubCommand)packet.SubCmd)
            {
                case Proto.SubCommand.KCmdNote: //通用提示
                {
                    Proto.CmdNote cmdData = Proto.CmdNote.Parser.ParseFrom(packet.Data);
                    SurfaceMessage.Message_dt(cmdData.ErrorMessage);
                    break;
                }
                default:
                {
                    string DescribeMsg = string.Format("Cmd is not exsit {0} {1}", packet.MainCmd, packet.SubCmd);
                    Debug.LogError(DescribeMsg);
                    break;
                }
            }

            //结果处理
            ErrorLog(bDataSucess, bEventSucess, packet.MainCmd, packet.SubCmd);
        }

        public void HandleLogin(Packet packet)
        {
            bool bDataSucess = true;      //结构体校验
            bool bEventSucess = true;     //事件处理

            switch ((Proto.SubCommandLogin)packet.SubCmd)
            {
                case Proto.SubCommandLogin.KCmdLoginResult: //登录成功
                {
                    Proto.CmdLoginResult cmdData = Proto.CmdLoginResult.Parser.ParseFrom(packet.Data);
                    bEventSucess = OnCmdLoginResult(cmdData);
                    break;
                }
                /* TODO(wcq) 确实需要这个消息, 否则会导致client自动登录
                case Proto.SubCommandLogin.KCmdLoginRepeat: //重复登录
                {
                    SurfaceMessage.Message("账号在其他地方登录, 3s后返回登录界面");

                    GameApp.Instance().net.Reset();

                    //删除账号密码
                    PlayerPrefs.SetString(GlobalConst.Settings.Account, "");
                    PlayerPrefs.SetString(GlobalConst.Settings.Password, "");
                    PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 0);//不选择登录类型

                    //回到login场景
                    GameApp.Instance().SceneMgr.EnterLoginScreen();
                    break;
                }
                */
                default:
                {
                    string DescribeMsg = string.Format("Cmd is not exsit {0} {1}", packet.MainCmd, packet.SubCmd);
                    Debug.LogError(DescribeMsg);
                    break;
                }
            }

            //结果处理
            ErrorLog(bDataSucess, bEventSucess, packet.MainCmd, packet.SubCmd);
        }
        public void HandleLobby(Packet packet)
        {
            bool bDataSucess = true;      //结构体校验
            bool bEventSucess = true;     //事件处理

            switch ((Proto.SubCommandLobby)packet.SubCmd)
            {
                case Proto.SubCommandLobby.KCmdModifyUserInfo: //修改个人资料
                {
                    /*
                    //数据校验
                    int dataStruct = Marshal.SizeOf(typeof(STR_CMD_LC_SERVICE_RESUME));
                    if (packet.DataSize != dataStruct)
                    {
                        bDataSucess = false;
                        break;
                    }
                    //结构体构造
                    STR_CMD_LC_SERVICE_RESUME cmdInfo = GameConvert.ByteToStruct<STR_CMD_LC_SERVICE_RESUME>(packet.Data);

                    string DescribeMsg = string.Format("STR_CMD_LC_SERVICE_RESUME {0}", cmdInfo.dwResultCode);
                    Clog.logError(DescribeMsg);

                    bEventSucess = GameApp.Instance().LogonService.OnSend_CMD_LC_SERVICE_RESUME(cmdInfo);
                    */
                    break;
                }
                /* TODO(wcq) 可以删除这条消息
                case Proto.SubCommandLobby.KCmdRefreshUserInfo: //刷新用户信息
                {
                    var cmdinfo = tagUserInfo.Parser.ParseFrom(packet.Data);

                    GameApp.Instance().PlayerManager.mytagUserInfo = cmdinfo;

                    var ins = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_Hall) as AWindow;
                    if (ins != null)
                    {
                        ins.Open();
                    }

                    break;
                }
                */
                /*
            case SubCMDLobby.CmdQueryDjRecords://查询某一用户大局战绩返回
                {
                    var ins = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_Table_Record) as window_table_record;
                    if(ins != null)
                    {
                        StrCmdQueryDjRecords data = StrCmdQueryDjRecords.Parser.ParseFrom(packet.Data);
                        ins.DrawDJ(data);
                    }
                    
                    break;
                }
            case SubCMDLobby.CmdQueryXjRecords://查询某一战绩的小局战绩返回
                {
                    var ins = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_Table_Record) as window_table_record;
                    if(ins != null)
                    {
                        StrCmdQueryXjRecords data = StrCmdQueryXjRecords.Parser.ParseFrom(packet.Data);
                        for (int i = 0; i < data.Items.Count; i++)
                        {
                            ins.OnDrawXJ(data.Items[i]);
                        }
                    }
                   
                    break;
                }
            case SubCMDLobby.CmdQueryXjVideo: //查询录像回放
                {
                    table_video data = table_video.Parser.ParseFrom(packet.Data);

                    //进入子游戏场景
                    GameApp.Instance().SceneMgr.EnterSubSceneReplay(data.Kindid,
                        ()=>
                        {
                            var ins = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_Table_Video) as window_table_video;
                            if (ins != null)
                            {
                                ins.play(data);
                            }
                        }
                        );

                    break;
                }
                */
                default:
                {
                    string DescribeMsg = string.Format("Cmd is not exsit {0} {1}", packet.MainCmd, packet.SubCmd);
                    Debug.LogError(DescribeMsg);
                    break;
                }
            }

            //结果处理
            ErrorLog(bDataSucess, bEventSucess, packet.MainCmd, packet.SubCmd);
        }

        public void HandleGame(Packet packet)
        {
            bool bDataSucess = true;      //结构体校验
            bool bEventSucess = true;     //事件处理

            switch ((Proto.SubCommandGame)packet.SubCmd)
            {
                case Proto.SubCommandGame.KCmdQueryRoomRule://房间规则 选择数据
                {
                    //结构体解析
                    Proto.FkRuleConfig cmd = Proto.FkRuleConfig.Parser.ParseFrom(packet.Data);

                    var ins = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_FKRoom) as window_room_fk;
                    if (ins != null)
                    {
                        ins.InitRoomRule(cmd);
                    }

                    break;
                }
                case Proto.SubCommandGame.KCmdQueryGoldRooms://金币场信息返回
                {
                    var a = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_GoldRoom) as window_room_gold;
                    if (a != null)
                    {
                        Proto.CmdQueryGoldRooms data = Proto.CmdQueryGoldRooms.Parser.ParseFrom(packet.Data);
                        a.Init_layout_gold_game(data);
                    }

                    break;
                }
            }

            //结果处理
            ErrorLog(bDataSucess, bEventSucess, packet.MainCmd, packet.SubCmd);
        }
        public void HandleRoom(Packet packet)
        {
            bool bDataSucess = true;      //结构体校验
            bool bEventSucess = true;     //事件处理

            //非<进入子游戏>消息 && 没有在子游戏场景中 则不处理  -- 其他消息都需要在子游戏场景中
            if ((Proto.SubCommandRoom)packet.SubCmd != Proto.SubCommandRoom.KCmdEnterSubRoom &&
                !GameApp.Instance().SceneMgr.bInSubGameScene())
            {
                return;
            }

            switch ((Proto.SubCommandRoom)packet.SubCmd)
            {
                case Proto.SubCommandRoom.KCmdEnterSubRoom: //进入子游戏
                {
                    var data = Proto.CmdEnterSubRoom.Parser.ParseFrom(packet.Data);
                    GameApp.Instance().SceneMgr.EnterSubScene(data.Kindid);
                    break;
                }
                case Proto.SubCommandRoom.KCmdPlayerTreasure://玩家财富变更
                {
                    var data = Proto.CmdPlayerTreasure.Parser.ParseFrom(packet.Data);

                    /*
                    var ins = GameApp.Instance().sub_player_manager;
                    if (ins != null)
                    {
                        ins.PlayerTreasure(data.Chairid, data.Score);
                    }
                    */
                    break;
                }
                case Proto.SubCommandRoom.KCmdAskRoomRule://房间规则
                {
                    //结构体解析
                    Proto.CmdAskRoomRule Data = Proto.CmdAskRoomRule.Parser.ParseFrom(packet.Data);

                    //则初始化player
                    GameApp.Instance().RoomManager.TableMode = Data.TableMode;
                    GameApp.Instance().RoomManager.chair_count = Data.ChairCount;

                    //子游戏初始化
                    GameApp.Instance().SceneMgr.SendSubSceneMessage(packet, _submsg.msg_type.room_info);

                    //请求用户信息
                    GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubAskPlayerInfo, null);
                    break;
                }
                case Proto.SubCommandRoom.KCmdAskUserInfo://用户状态
                {
                    Proto.UserInfo userinfo = Proto.UserInfo.Parser.ParseFrom(packet.Data);
                    HandleUserInfo(userinfo);
                    GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubAskScreen, null);
                    break;
                }
                case Proto.SubCommandRoom.KCmdAskScreen:     //请求场景信息
                {
                    GameApp.Instance().SceneMgr.SendSubSceneMessage(packet, _submsg.msg_type.scene_info);
                    break;
                }
                /*
                case Proto.SubCommandRoom.CmdRoomStatusAct: //桌子状态
                {
                    var cmd = StrCmdRoomStatusAct.Parser.ParseFrom(packet.Data);
                    GameApp.Instance().RoomManager.HandleTableStatus(cmd.Status, cmd.Tablemode);
                    break;
                }
                */
                /*
            case SubCMDRoom.CmdBdVoteDissRoom: //单人表决结果
                {
                    StrCmdBdVoteDissRoom cmd = StrCmdBdVoteDissRoom.Parser.ParseFrom(packet.Data);

                    var ins = GameApp.Instance().SceneMgr.Open(WinEnum.Win_Sub_DissmissRoom) as window_sub_dismiss_room;
                    if (ins != null)
                        ins.On_CMD_GR_FRAME_VOTE_DISMISS(cmd);

                    break;
                }
                */
                case Proto.SubCommandRoom.KCmdDismissResult: //最终解散结果
                {
                    Proto.CmdDismissResult cmd = Proto.CmdDismissResult.Parser.ParseFrom(packet.Data);
                    //解散成功
                    if (cmd.Sucess)
                    {
                        GameApp.Instance().SceneMgr.EnterHallScreen();
                    }
                    else
                    {
                        GameApp.Instance().SceneMgr.Close(WinEnum.Win_Sub_DissmissRoom);
                    }

                    break;
                }
            }

            //结果处理
            ErrorLog(bDataSucess, bEventSucess, packet.MainCmd, packet.SubCmd);
        }
        public void HandleSubGame(Packet packet)
        {
            GameApp.Instance().SceneMgr.SendSubSceneMessage(packet, _submsg.msg_type.msg);
        }

        /*
        public void HandleMatch(Packet packet)
        {
            bool bDataSucess = true;      //结构体校验
            bool bEventSucess = true;     //事件处理
            switch ((SubCMDMatch)packet.SubCmd)
            {
                case SubCMDMatch.CmdQueryMatchInfo:        //比赛场
                {
                    StrCmdQueryMatchInfo data = StrCmdQueryMatchInfo.Parser.ParseFrom(packet.Data);
                    foreach (var d in data.Matchs)
                    {
                        window_match._instance.GetSubWindow<subwindow_match_list>().On_CMD_GC_MATCH_INFO(d);
                    }
                    break;
                }
                case SubCMDMatch.CmdMatchActReady: //报名结果
                {
                    StrCmdMatchActReady data = StrCmdMatchActReady.Parser.ParseFrom(packet.Data);
                    window_match._instance.GetSubWindow<subwindow_match_list>().On_Cmd_Match_Act_Ready(data);
                    break;
                }
                case SubCMDMatch.CmdMatchActReadyCancel: //取消报名结果
                {
                    StrCmdMatchActReadyCancel data = StrCmdMatchActReadyCancel.Parser.ParseFrom(packet.Data);
                    window_match._instance.GetSubWindow<subwindow_match_list>().On_Cmd_Match_Act_Ready_Cancel(data);
                    break;
                }
                case SubCMDMatch.CmdQueryPlayerCount://定时请求玩家人数 && 比赛时间 返回
                {
                    StrCmdQueryPlayerCount data = StrCmdQueryPlayerCount.Parser.ParseFrom(packet.Data);
                    window_match._instance.GetSubWindow<subwindow_match_list>().On_Cmd_Query_Player_Count(data);
                    break;
                }
            case SubCommand.CMD_GC_MATCH_START: //比赛开始 TODONOW该消息号不再使用
                {
                    SurfaceMessage.Message_dt("比赛开始");

                    //进入子游戏场景
                    //GameApp.Instance().SceneMgr.EnterSubScene();
                    break;
                }
            case SubCommand.CMD_GC_MATCH_CANCEL: //比赛取消
                {
                    SurfaceMessage.Message_dt("比赛取消");

                    break; 
                }
            case SubCommand.CMD_GC_MATCH_RANKING_MY: //更新自身排名信息
                {
                    STR_CMD_CG_MATCH_RANKING_MY data = STR_CMD_CG_MATCH_RANKING_MY.Parser.ParseFrom(packet.Data);

                    window_sub_match.Instance().On_CMD_GC_MATCH_RANKING_MY(data);
                    break;
                }
            case SubCommand.CMD_GC_MATCH_RANKING: //请求所有人的排名信息
                {
                    STR_CMD_GC_MATCH_RANKING_LIST data = STR_CMD_GC_MATCH_RANKING_LIST.Parser.ParseFrom(packet.Data);
                    for (int i = 0; i < data.List.Count; i++)
                    {
                        window_sub_match.Instance().On_CMD_GC_MATCH_RANKING(data.List[i]);
                    }

                    break;
                }
            case SubCommand.CMD_GC_MATCH_RESULT_JINJI://晋级
                {
                    STR_CMD_GC_MATCH_RESULT_JINJI data = STR_CMD_GC_MATCH_RESULT_JINJI.Parser.ParseFrom(packet.Data);
                    window_sub_match.Instance().On_CMD_GC_MATCH_RESULT_JINJI(data);
                    break;
                }
            case SubCommand.CMD_GC_MATCH_RESULT_TAOTAI://淘汰
                {
                    STR_CMD_GC_MATCH_RESULT_TAOTAI data = STR_CMD_GC_MATCH_RESULT_TAOTAI.Parser.ParseFrom(packet.Data);

                    window_sub_match.Instance().On_CMD_GC_MATCH_RESULT_TAOTAI(data);
                    break;
                }
            case SubCommand.CMD_GC_MATCH_WAIT_COUNT://等待信息
                {
                    STR_CMD_GC_MATCH_WAIT_COUNT data = STR_CMD_GC_MATCH_WAIT_COUNT.Parser.ParseFrom(packet.Data);
                    window_sub_match.Instance().On_CMD_GC_MATCH_WAIT_COUNT(data);
                    break;
                }
            case SubCommand.CMD_GC_MATCH_APPLY_OFFLINE://报名阶段断线重连
                {
                    STR_CMD_GC_MATCH_APPLY_OFFLINE data = STR_CMD_GC_MATCH_APPLY_OFFLINE.Parser.ParseFrom(packet.Data);
                    window_sub_match.Instance().On_CMD_GC_MATCH_APPLY_OFFLINE(data);
                    break;
                }
                default:
                {
                    string DescribeMsg = string.Format("Game Cmd is not exsit {0} {1}", packet.MainCmd, packet.SubCmd);
                    Debug.LogError(DescribeMsg);
                    break;
                }

            }

            //结果处理
            ErrorLog(bDataSucess, bEventSucess, packet.MainCmd, packet.SubCmd);
        }
*/

        public void HandleRank(Packet packet)
        {
            bool bDataSucess = true;      //结构体校验
            bool bEventSucess = true;     //事件处理

            switch ((Proto.SubCommandRank)packet.SubCmd)
            {
                /*
            case SubCMDRank.CmdQueryRank: //新排行榜返回
                {
                    STR_CMD_LC_SERVICE_PURE_STANDING_LIST data = STR_CMD_LC_SERVICE_PURE_STANDING_LIST.Parser.ParseFrom(packet.Data);

                    var ins = GameApp.Instance().SceneMgr.GetIns(WinEnum.GWin_Standing) as window_standing;
                    if (ins != null)
                    {
                        for (int i = 0; i < data.Info.Count; i++)
                        {
                            ins.m_ranking_item_list.Add(data.Info[i]);
                        }
                    }
                    break;
                }
            case SubCMDRank.CmdQueryRankingsFin: //排行榜结束
                {
                    STR_CMD_LC_SERVICE_PURE_STANDING_FINISH cmdInfo = STR_CMD_LC_SERVICE_PURE_STANDING_FINISH.Parser.ParseFrom(packet.Data);

                    var ins = GameApp.Instance().SceneMgr.GetIns(WinEnum.GWin_Standing) as window_standing;
                    if (ins != null)
                        ins.OnSend_CMD_LC_SERVICE_NEW_HALL_STANDING_LIST_FINISH(cmdInfo);

                    break;
                }
                */
                default:
                {
                    string DescribeMsg = string.Format("Cmd is not exsit {0} {1}", packet.MainCmd, packet.SubCmd);
                    Debug.LogError(DescribeMsg);
                    break;
                }
            }

            //结果处理
            ErrorLog(bDataSucess, bEventSucess, packet.MainCmd, packet.SubCmd);
        }
        #endregion

        #region 辅助函数
        private void ErrorLog(bool bDataSucess, bool bEventSucess, UInt32 MainCmd, UInt32 SubCmd)
        {
            string DescribeMsg = "";

            if (!bDataSucess)
            {
                DescribeMsg = string.Format("Data Error {0} {1}", MainCmd, SubCmd);
                Debug.LogError(DescribeMsg);

            }
            if (!bEventSucess)
            {
                DescribeMsg = string.Format("Event Error {0} {1}", MainCmd, SubCmd);
                Debug.LogError(DescribeMsg);
            }
        }

        #endregion

        #region  辅助函数
        //账号登录 | 平台登录
        public bool OnCmdLoginResult(Proto.CmdLoginResult cmdData)
        {
            //结果判断
            if (cmdData.ErrorNo == 0) //登录成功
            {
                SurfaceLoading.Hide();
                GameApp.Instance().PlayerManager.mytagUserInfo = cmdData.UserInfo;

                Debug.Log(cmdData.ToString());

                //断线重连情形  
                if (cmdData.OfflineKindid != 0)
                {
                    //如果此时没在子游戏场景, 则进入子游戏场景
                    //如果已经在子游戏场景, 则走子游戏断线重连
                    if (GameApp.Instance().SceneMgr.bInSubGameScene())
                    {
                        //请求配置信息
                        GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubAskRoomRule, null);
                    }
                    else
                    {
                        GameApp.Instance().SceneMgr.EnterSubScene((int)cmdData.OfflineKindid);
                    }
                    return true;
                }

                //非断线重连情形 进入Hall场景
                GameApp.Instance().SceneMgr.EnterHallScreen();

                return true;
            }
            else//登录失败
            {
                SurfaceLoading.Hide();

                Debug.Log("账号登录 失败 err: " + cmdData.ErrorNo);

                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Login);
                SurfaceMessage.Message("登录失败...");
                return true;
            }
        }

        //用户动作
        private void HandleUserInfo(Proto.UserInfo UserInfo)
        {
            Proto.UserStatusL status_l = (Proto.UserStatusL)UserInfo.Room.UserStatusL;
            Proto.UserStatusH status_h = (Proto.UserStatusH)UserInfo.Room.UserStatusH;

            //如果是自己, 则更新window_sub_setting
            if (UserInfo.Base.Uid == GameApp.Instance().PlayerManager.FindMe().Base.Uid)
            {
                var ins_setting = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_Sub_Setting) as window_sub_setting;
                if (ins_setting != null)
                    ins_setting.Handle(status_h);
            }


            //交给RoomManger 处理玩家信息
            GameApp.Instance().RoomManager.HandleUser(UserInfo);
        }

        #endregion
    }
}