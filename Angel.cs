
using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using Save;
using UnityEngine;
using Random = System.Random;
using GRGLib.Serializable;
using System.Linq;
using GRGLib.Extensions.Random;

// Token: 0x0200082A RID: 2090
public class Angel : RoleData, IHaveRoleAbility, IHaveAbility
{

    public static ID ID { get; } = new ID("gvRolesMod", "Angel");

    public Angel(Random _random) : base(_random) { }

    public Angel(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Angel(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Angel(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			this.target = int.Parse(_save.unique_data);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Loading Failed! {0}! Error: {1}", this.role, arg));
			this.target = -1;
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(RoleGenerationMarkers.HAS_ABILITY, new InPlayRequireRoleGC(Apparition.roleValue, DisguiseConstraintType.ALWAYS_IGNORE, true));
	}

	// Token: 0x17000EB9 RID: 3769
	// (get) Token: 0x06003E84 RID: 16004 RVA: 0x0003E5BD File Offset: 0x0003C7BD
	public override string english_name
	{
		get
		{
			return "Angel";
		}
	}

	// Token: 0x17000EBA RID: 3770
	// (get) Token: 0x06003E85 RID: 16005 RVA: 0x000C5C70 File Offset: 0x000C3E70
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				Keywords.ABILITY.toStringCap(),
				": Pick a ",
				Keywords.DEAD.toString(),
				" ",
				Keywords.ROLE.toString(),
				". If the selected ",
				Keywords.ROLE.toString(),
				" is ",
				Alignments.GOOD.toString(),
				" I ",
				"resurect".asKeyword(Keywords.DEAD),
				" them.\nOtherwise nothing happens."
			});
		}
	}

	// Token: 0x17000EBB RID: 3771
	// (get) Token: 0x06003E86 RID: 16006 RVA: 0x000C5D04 File Offset: 0x000C3F04
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					", I ",
					"resurect".asKeyword(Keywords.DEAD),
					" ",
					TextHelper.evilRoles,
					" instead."
				}))
			};
		}
	}

	// Token: 0x06003E87 RID: 16007 RVA: 0x000C5D6C File Offset: 0x000C3F6C
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _ability_user_address, List<int> _target_addresses)
	{
		if (_ability_user_address == base.address)
		{
			this.target = _target_addresses[0];
			if (!base.has_bad_info == (_board.getRolesInPlay()[this.target].getVisualAlignment() == Alignments.GOOD))
			{
				_board.getRolesInPlay()[this.target].resurrect();
				_board.getRolesInPlay()[this.target].resetInfo();
			}
		}
		return _board;
	}

	// Token: 0x17000EBC RID: 3772
	// (get) Token: 0x06003E88 RID: 16008 RVA: 0x0003E5C4 File Offset: 0x0003C7C4
	public override bool has_hover_focus
	{
		get
		{
			return this.ability_exhausted && this.target != -1;
		}
	}

	// Token: 0x06003E89 RID: 16009 RVA: 0x0003E5DC File Offset: 0x0003C7DC
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target;
	}

	// Token: 0x17000EBD RID: 3773
	// (get) Token: 0x06003E8A RID: 16010 RVA: 0x00020A8B File Offset: 0x0001EC8B
	public override bool hasInfo
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x06003E8B RID: 16011 RVA: 0x000C5DE4 File Offset: 0x000C3FE4
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (this.target == -1 && !base.has_bad_info)
		{
			Debug.LogError("Angel Target set to -1! This is not possible!");
			return "";
		}
		if (!base.has_bad_info == (_snap.board.getRolesInPlay()[this.target].getVisualAlignment() == Alignments.EVIL))
		{
			return string.Format("#{0} didn't deserve to come back", this.target);
		}
		return string.Format("I resurrected #{0}", this.target);
	}

	// Token: 0x06003E8C RID: 16012 RVA: 0x0003E600 File Offset: 0x0003C800
	private string getInfoEnglish(string _data)
	{
		return "Justice came for #" + _data + ".";
	}

	// Token: 0x06003E8D RID: 16013 RVA: 0x0003E612 File Offset: 0x0003C812
	private string getNoInfoEnglish(string _data)
	{
		return "*I missed #" + _data + "*";
	}

	// Token: 0x17000EBE RID: 3774
	// (get) Token: 0x06003E8E RID: 16014 RVA: 0x00020A8B File Offset: 0x0001EC8B
	bool IHaveAbility.abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000EBF RID: 3775
	// (get) Token: 0x06003E8F RID: 16015 RVA: 0x0001691C File Offset: 0x00014B1C
	int IHaveAbility.numberTargets
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000EC0 RID: 3776
	// (get) Token: 0x06003E90 RID: 16016 RVA: 0x0001691C File Offset: 0x00014B1C
	bool IHaveRoleAbility.allowSelfTarget
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003E91 RID: 16017 RVA: 0x0003E624 File Offset: 0x0003C824
	bool IHaveRoleAbility.validateTarget(RoleData _roll_candidate)
	{
		return _roll_candidate.getIsDead();
	}

	// Token: 0x06003E92 RID: 16018 RVA: 0x0003E62C File Offset: 0x0003C82C
	string IHaveAbility.getAbilityPrompt()
	{
		return string.Concat(new string[]
		{
			"Select one ",
			Keywords.DEAD.toString(),
			" ",
			Keywords.ROLE.toString(),
			"."
		});
	}

	// Token: 0x06003E93 RID: 16019 RVA: 0x0003E667 File Offset: 0x0003C867
	public override string getUniqueSaveData()
	{
		return this.target.ToString();
	}

	// Token: 0x17000EC1 RID: 3777
	// (get) Token: 0x06003E94 RID: 16020 RVA: 0x0003E674 File Offset: 0x0003C874
	private string loc_fail_info_key
	{
		get
		{
			return string.Format("{0} [fail]", this.role);
		}
	}

	// Token: 0x17000EC2 RID: 3778
	// (get) Token: 0x06003E95 RID: 16021 RVA: 0x0003E68B File Offset: 0x0003C88B
	public override string credits
	{
		get
		{
			return "Ethan!";
		}
	}

	// Token: 0x04001FCB RID: 8139
	public int target = -1;
}
public class AngelFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Angel(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Angel(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Angel(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Angel(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
