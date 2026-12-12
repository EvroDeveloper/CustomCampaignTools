#if MELONLOADER
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Il2CppInterop.Runtime.Attributes;
using Il2CppTMPro;
using MelonLoader;
using System.Collections;
using CustomCampaignTools.Utilities;
#else
using TMPro;
#endif

using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

namespace CustomCampaignTools.SDK
{
#if MELONLOADER
    [RegisterTypeInIl2Cpp]
#else
    [AddComponentMenu("CustomCampaignTools/Achievements/Achievement Reference Holder")]
#endif
    public class AchievementReferenceHolder : MonoBehaviour
    {
#if MELONLOADER
        public AchievementReferenceHolder(IntPtr ptr) : base(ptr) { }
        
        public Il2CppReferenceField<Image> achievementIcon;
        public Il2CppReferenceField<TMP_Text> titleTMP;
        public Il2CppReferenceField<TMP_Text> descriptionTMP;
        public Il2CppReferenceField<GameObject> lockIcon;

        public Image AchievementIcon { get => achievementIcon.Get(); set => achievementIcon.Set(value); }
        public TMP_Text TitleTMP { get => titleTMP.Get(); set => titleTMP.Set(value); }
        public TMP_Text DescriptionTMP { get => descriptionTMP.Get(); set => descriptionTMP.Set(value); }
        public GameObject LockIcon { get => lockIcon.Get(); set => lockIcon.Set(value); }

        private Dictionary<AchievementData, Sprite> _cachedSprites = [];

        public void ShowAchievement(AchievementData achievement)
        {
            bool unlocked = Campaign.Session.saveData.UnlockedAchievements.Contains(achievement.Key);
            
            TitleTMP.text = achievement.Name;
            DescriptionTMP.text = unlocked ? achievement.Description : !achievement.Hidden ? achievement.Description : "???";

            if(LockIcon != null)
            {
                LockIcon.SetActive(!unlocked);
            }
            
            MelonCoroutines.Start(CoShowAchievementSprite(achievement));
            AchievementIcon.color = unlocked ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1);
        }

        private IEnumerator CoShowAchievementSprite(AchievementData achievementData)
        {
            AchievementIcon.sprite = null;

            if (!_cachedSprites.ContainsKey(achievementData))
            {
                yield return new AwaitTask<Texture2D>(achievementData.LoadIconTask(), out var result);
                Sprite resultSprite = Sprite.Create(result.Value, new Rect(0, 0, result.Value.width, result.Value.height), new Vector2(0.5f, 0.5f));
                _cachedSprites.Add(achievementData, resultSprite);
            }
            
            AchievementIcon.sprite = _cachedSprites[achievementData];
        }
#else
        [Tooltip("Image to show the achievement's Icon.")]
        public Image achievementIcon;
        
        [Tooltip("Text to show the achievement's title.")]
        public TMP_Text titleTMP;

        [Tooltip("Text to show the achievement's description.")]
        public TMP_Text descriptionTMP;

        [Tooltip("Optional icon to show when the achievement is locked.")]
        public GameObject lockIcon;
#endif
    }
}