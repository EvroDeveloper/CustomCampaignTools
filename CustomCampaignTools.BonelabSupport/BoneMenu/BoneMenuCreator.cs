using BoneLib.BoneMenu;
using UnityEngine;

namespace CustomCampaignTools.BonelabSupport
{
    public static class BoneMenuCreator
    {
        public static Page campaignCategory;

        public static void CreateBoneMenu()
        {
            campaignCategory = Page.Root.CreatePage("Campaigns", Color.yellow);
        }
    }
}
