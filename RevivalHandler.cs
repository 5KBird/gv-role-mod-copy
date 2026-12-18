using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using Save;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using BepInEx.Configuration;
using Visual;
using UnityEngine.UI;
using System.Reflection;



class RevivalPatches
{
    [HarmonyPatch]
    internal class CharacterDeathAnimationControllerPatch
    {
    
        [HarmonyPatch(typeof(CharacterDeathAnimationController),"destroySelf")]
        [HarmonyPrefix]
       static bool destroySelfPatch(CharacterDeathAnimationController __instance,Image ___bullet_hole,Image ___blood_splatter_main)
        {

            __instance.StopAllCoroutines();
            try
            {
                UnityEngine.Object.Destroy(___bullet_hole.gameObject);
                UnityEngine.Object.Destroy(___blood_splatter_main.gameObject);
            }
            catch (Exception arg)
            {
                Debug.Log($"Already alive! (Error : {arg})");
            }
            UnityEngine.Object.Destroy(__instance.gameObject);
            return false;
        }
        
    }
    [HarmonyPatch]
    internal class CharacterVisualPatch
    {
        [HarmonyPatch(typeof(CharacterVisual),"renew")]
        [HarmonyPrefix]
       static bool renewPatch(CharacterVisual __instance, RoleData _data, bool ___hidden, 
       ref bool ___dead, RoleData ___role_data, Maybe<CharacterDeathAnimationController> ___death_controller)
        {

            if ((_data.getIsHidden()==___hidden)&&(!___role_data.getIsDead())&&___dead)
            {
                ___dead=false;
                if (___death_controller.is_some)
                {
                    ___death_controller.value.revive();
                }
            }
            return true;
        }
        
    }
}
public static class RevivalHelper{
    public static void revive(this CharacterDeathAnimationController controller)
    {
        var bullet_holeField = typeof(CharacterDeathAnimationController).GetField("bullet_hole", BindingFlags.Instance | BindingFlags.NonPublic);

        if (bullet_holeField is null){
            Debug.LogError("CharacterDeathAnimationController.bullet_hole field not found (via reflection).");} 

        Image bullet_hole = (Image)bullet_holeField.GetValue(controller);
        
        var blood_splatter_mainField = typeof(CharacterDeathAnimationController).GetField("blood_splatter_main", BindingFlags.Instance | BindingFlags.NonPublic);

        if (blood_splatter_mainField is null){
            Debug.LogError("CharacterDeathAnimationController.blood_splatter_main field not found (via reflection).");} 

        Image blood_splatter_main = (Image)blood_splatter_mainField.GetValue(controller);

        
        UnityEngine.Object.Destroy(bullet_hole.gameObject);
        UnityEngine.Object.Destroy(blood_splatter_main.gameObject);
        
    }
}