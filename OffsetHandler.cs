using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using GRGLib.Extensions.Random;
using System.Text.RegularExpressions;
using GRGLib.Maybe;
using Save;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using BepInEx.Configuration;
using Visual;


class OffsetPatches
{
    [HarmonyPatch]
    internal class CharacterVisualPatch    
    {
    
        [HarmonyPatch(typeof(CharacterVisual),"tryWriteInfo")]
        [HarmonyPrefix]
       static bool tryWriteInfoPatch(string _info,
       ref RoleData ___role_data,ref Maybe<string> ___unobscured_text,ref string ___current_dialogue,
       ref bool ___obscured, ref TextBox ___text_box)
        {
            int offset = ___role_data.GetOffset();
            if (offset!=0)
            {
		        ___unobscured_text = _info.maybe<string>();
                if (___obscured)
                {
                    Regex regex = new Regex("[^0-9.,!*?！。！，— ？…]");
                    _info=_info.replaceTags("<", ">", (string _t, string _m) => "A", new ValueTuple<string, string>[]
                    {
                        new ValueTuple<string, string>("sprite", "")
                    });
                    _info = _info.removeCommonRichTextTags();
                    _info = regex.Replace(_info, "<size=85%>■</size>");
                }
                List<string> new_info = new List<string>();
                int num = -1;
                _info.ToList<char>().ForEach(delegate(char c)
                {
                    if ("1234567890".Contains(c))
                    {
                        if (num == -1)
                        {
                            num = int.Parse(c.ToString());
                            return;
                        }
                        num *= 10;
                        num += int.Parse(c.ToString());
                        return;
                    }
                    else
                    {
                        if (num == -1)
                        {
                            new_info.Add(c.ToString());
                            return;
                        }
                        new_info.Add(string.Format("{0}", num +	offset));
                        num = -1;
                        new_info.Add(c.ToString());
                        return;
                    }
                });
                _info = string.Concat(new_info);
                
                if (_info != ___current_dialogue)
                {
                    ___current_dialogue = _info;
                    ___text_box.writeDialogue(_info);
                }
                return false;
            }
            return true;
        }
        
    }
}
public static class OffsetHelper{
    const string flag_key = "Offset";
    public static void SetOffset(this RoleData _role, int _new)
    {
		_role.setSpecialFlagState(flag_key, new SpecialFlagData(new List<string>(), new List<int>
		{
			_new
		}));
    }
    public static int GetOffset(this RoleData _role)
    {
		Maybe<SpecialFlagData> flag_data=_role.getSpecialFlagState(flag_key);
		if (!flag_data.is_some)
		{
            return 0;
		}
        Maybe<int> first_int = flag_data.value.int_fields.firstIfSome((int _x) => true);

        if (!first_int.is_some)
        {
            return 0;
        }
        return first_int.value;
    }}