using UnityEngine;
using System.Collections.Generic;                                    //泛型集合命名空间
using BDFramework.ResourceMgr;

namespace Qy
{
    public class AudioManager
    {
        #region 成员变量 byte为kindid
        private AudioSource audio_bg;                             //背景音乐
        private AudioSource audio_common;                         //音效源

        private byte m_kindid;                                    //场景标志 -- 大厅为0

        public static AudioManager _instance = null;
        #endregion

        #region 系统函数
        public AudioManager()
        {
            _instance = this;

            //添加音频播放器
            var v1 = GameObject.Find("audio_bg").GetComponent<AudioSource>();
            var v2 = GameObject.Find("audio_common").GetComponent<AudioSource>();

            if ((v1 == null) || (v2 == null))
            {
                Debug.LogError("Audio 初始化 fall");
                return;
            }

            audio_bg = v1;
            audio_common = v2;
        }

        public void Initialize(int kindid = 0)
        {
            m_kindid = (byte)kindid;

            //从数据持久化中得到音量数值
            audio_bg.volume = PlayerPrefs.GetFloat(m_kindid.ToString() + "_" + "AudioBackgroundVolumns");
            audio_bg.volume = (audio_bg.volume >= 0) ? audio_bg.volume : (float)0.5;

            audio_common.volume = PlayerPrefs.GetFloat(m_kindid.ToString() + "_" + "AudioEffectVolumns");
            audio_common.volume = (audio_common.volume >= 0) ? audio_common.volume : (float)0.5;

            PlayBackground("bgm", true);

            //TODONOW 需要卸载之前的音频资源
        }
        #endregion
        //播放背景音乐
        public void PlayBackground(string strAudioName, bool loop = false)
        {
            if (string.IsNullOrEmpty(strAudioName))
            {
                return;
            }

            AudioClip audioClip = GetAudioEffect(strAudioName, "common");
            if (audioClip == null)
            {
                Debug.Log("cant find audio : " + strAudioName);
                return;
            }

            //处理全局背景音乐音量
            audio_bg.loop = loop;
            audio_bg.clip = audioClip;
            audio_bg.Play();
        }

        //播放音效  -- sex 1男, 2女, 其他common  0隐藏性别--播放女生
        public void PlayAudioEffect(string strAudioEffctName, int sex)
        {
            PlayAudioEffect(strAudioEffctName, (byte)sex);
        }
        public void PlayAudioEffect(string strAudioEffctName, byte sex)
        {
            if (string.IsNullOrEmpty(strAudioEffctName))
            {
                return;
            }

            AudioClip audio = null;
            if (sex == 0) //隐藏性别
            {
                audio = GetAudioEffect(strAudioEffctName, "woman");
            }
            else if (sex == 1) //男
            {
                audio = GetAudioEffect(strAudioEffctName, "man");
            }
            else if (sex == 2) //女
            {
                audio = GetAudioEffect(strAudioEffctName, "woman");
            }
            else
            {
                audio = GetAudioEffect(strAudioEffctName, "common");
            }

            if (audio == null)
            {
                Debug.Log("cant find audio rs: " + strAudioEffctName);
            }
            else
            {
                audio_common.clip = audio;
                audio_common.Play();
            }
        }

        //改变背景音乐音量
        public void SetBGVolumns(float floAudioBGVolumns)
        {
            audio_bg.volume = floAudioBGVolumns;
            //数据持久化
            PlayerPrefs.SetFloat(m_kindid.ToString() + "_" + "AudioBackgroundVolumns", floAudioBGVolumns);
        }
        //改变音效音量
        public void SetEffectVolumns(float floAudioEffectVolumns)
        {
            audio_common.volume = floAudioEffectVolumns;
            //数据持久化
            PlayerPrefs.SetFloat(m_kindid.ToString() + "_" + "AudioEffectVolumns", floAudioEffectVolumns);
        }

        //获得背景音乐音量
        public float GetBGVolumns()
        {
            return audio_bg.volume;
        }
        //获得音效音量
        public float GetEffectVolumns()
        {
            return audio_common.volume;
        }

        #region 辅助函数
        //选取音效
        private AudioClip GetAudioEffect(string strAudioName, string audio_type)
        {
            List<AudioClip> AudioList = new List<AudioClip>();

            string path = m_kindid + "/Audio/" + audio_type + "/" + strAudioName;
            AudioClip clip = BResources.Load<AudioClip>(path);
            if (clip != null)
                AudioList.Add(clip);

            /* 原意是从strAudioName, strAudioName1, strAudioName2, strAudioName3, strAudioName4 中随机选择一个音效播放
             * 
             * 问题是, BResources.Load的时候, 如果有不存在的, 会报错(虽然没什么影响, 只是影响log日志). 
             * 因此暂时的注释掉
             * 后续方案:
             * 1. load之前先判断, 存在才load
             * 2. 增加音效文件
            for(int i=1; i<=4; i++)
            {
                string pathTemp = path + i;
                AudioClip clipTemp = BResources.Load<AudioClip>(pathTemp);

                if (clipTemp != null)
                    AudioList.Add(clipTemp);
            }
            */

            if (AudioList.Count < 1)
            {
                return null;
            }

            int index = Random.Range(0, AudioList.Count - 1);
            return AudioList[index];
        }
        #endregion
    }
}



