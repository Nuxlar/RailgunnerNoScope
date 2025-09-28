using BepInEx;
using EntityStates.Railgunner.Scope;
using RoR2;
using RoR2.ContentManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace RailgunnerNoScope
{
  [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
  public class Main : BaseUnityPlugin
  {
    public const string PluginGUID = PluginAuthor + "." + PluginName;
    public const string PluginAuthor = "Nuxlar";
    public const string PluginName = "RailgunnerNoScope";
    public const string PluginVersion = "1.0.0";

    internal static Main Instance { get; private set; }
    public static string PluginDirectory { get; private set; }

    public static GameObject hudOverlay;

    public void Awake()
    {
      Instance = this;

      Log.Init(Logger);
      LoadAssets();

      //  On.EntityStates.Railgunner.Weapon.BaseFireSnipe.OnEnter += SwapToShot;
      On.EntityStates.Railgunner.Scope.BaseWindUp.OnEnter += SwapToShot;
    }

    private void SwapToShot(On.EntityStates.Railgunner.Scope.BaseWindUp.orig_OnEnter orig, BaseWindUp self)
    {
      if (self is WindUpScopeHeavy)
      {
        self.outer.SetState(new EntityStates.Railgunner.Weapon.FireSnipeHeavy());
      }
      else if (self is WindUpScopeLight)
      {
        self.outer.SetState(new EntityStates.Railgunner.Weapon.FireSnipeLight());
      }
    }

    private static void LoadAssets()
    {
      AssetReferenceT<GameObject> overlayRef = new AssetReferenceT<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Railgunner.RailgunnerScopeHeavyOverlay_prefab);
      AssetAsyncReferenceManager<GameObject>.LoadAsset(overlayRef).Completed += (x) => hudOverlay = x.Result.transform.GetChild(0).gameObject;

      AssetReferenceT<GameObject> runnerRef = new AssetReferenceT<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Railgunner.RailgunnerBody_prefab);
      AssetAsyncReferenceManager<GameObject>.LoadAsset(runnerRef).Completed += (x) =>
      {
        GameObject runnerPrefab = x.Result;
        runnerPrefab.AddComponent<WeakspotController>();
        SkillLocator skillLocator = runnerPrefab.GetComponent<SkillLocator>();
        GenericSkill primary = skillLocator.primary;
        skillLocator.primary = skillLocator.secondary;
        skillLocator.secondary = primary;
      };
    }
  }
}