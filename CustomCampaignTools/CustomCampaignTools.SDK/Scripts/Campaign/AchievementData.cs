#if MELONLOADER
using Il2CppSLZ.Marrow.Warehouse;
using CustomCampaignTools.Debug;
using Il2CppCysharp.Threading.Tasks;
#else
using SLZ.Marrow.Warehouse;
using Newtonsoft.Json;
#endif
using UnityEngine;
using System;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;
using System.Runtime.Serialization;
#endif

namespace CustomCampaignTools
{
    [Serializable]
    public class AchievementData
    {
        public enum IconType
        {
            Bytes,
            Addressable
        }
        private const IconType ICON_TYPE = IconType.Bytes; // force icon type to be bytes for now, idk how to add icons to addressables yet
        public string Key;
        public string Name;
        public string Description;
        public bool Hidden;
#if UNITY_EDITOR
        [JsonIgnore]
        public MarrowAssetT<Texture2D> Icon;
#endif
        public byte[] IconBytes { get; set; }
        public string IconGUID { get; set; }

#if MELONLOADER
        private MarrowAssetT<Texture2D> _iconAsset;
        
        public MarrowAssetT<Texture2D> IconAsset
        {
            get
            {
                if(_iconAsset == null)
                {
                    _iconAsset = new MarrowAssetT<Texture2D>(IconGUID);
                }
                return _iconAsset;
            }
        }

        public IconType Type => IconBytes.Length == 0 ? IconType.Addressable : IconType.Bytes;

        public Texture2D LoadIconBytes()
        {
            if(IconBytes.Length == 0) throw new Exception("Cannot load Icon Bytes, illegal state");

            Texture2D loadingTexture = new Texture2D(2, 2);
            
            if (!loadingTexture.LoadImage(IconBytes, false))
            {
                CampaignLogger.Error("Failed to load texture from embedded resource.");
                return null;
            }
            return loadingTexture;
        }

        public UniTask<Texture2D> LoadIconTask()
        {
            if (Type == IconType.Bytes)
            {
                return new UniTask<Texture2D>(LoadIconBytes());
            }
            else if(IconGUID != "")
            {
                return IconAsset.LoadAssetAsync();
            }
            else
            {
                CampaignLogger.Error("No valid icon data found for achievement: " + Key);
                return new UniTask<Texture2D>(null);
            }
        }
#endif

#if UNITY_EDITOR
        [OnSerializing]
        public void WriteIconData(StreamingContext context)
        {
            if(ICON_TYPE == IconType.Addressable)
            {
                IconGUID = Icon.AssetGUID;
            }
            else
            {
                string path = AssetDatabase.GUIDToAssetPath(Icon.AssetGUID);
                if (File.Exists(path))
                    IconBytes = File.ReadAllBytes(path);
            }
        }
#endif
    }
}
