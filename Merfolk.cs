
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
public class Merfolk : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Merfolk");

    public Merfolk(Random _random) : base(_random) { }

    public Merfolk(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Merfolk(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Merfolk(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    

	// Token: 0x1700076B RID: 1899
	// (get) Token: 0x06001D1E RID: 7454 RVA: 0x00016890 File Offset: 0x00014A90
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
	}

	// Token: 0x1700076C RID: 1900
	// (get) Token: 0x06001D1F RID: 7455 RVA: 0x00028D22 File Offset: 0x00026F22
	public override string english_name
	{
		get
		{
			return "Merfolk";
		}
	}

	// Token: 0x1700076D RID: 1901
	// (get) Token: 0x06001D20 RID: 7456 RVA: 0x0007DA48 File Offset: 0x0007BC48
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"Other ",
				TextHelper.roles,
				" consider me as a ",
				RoleClassifications.TRAITOR.toString(),
				". ",
				TextHelper.iLieAndPretendSuspected
			});
		}
	}

	// Token: 0x1700076E RID: 1902
	// (get) Token: 0x06001D21 RID: 7457 RVA: 0x0007DAA4 File Offset: 0x0007BCA4
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I trick ",
					TextHelper.roles,
					" that specifically check my ",
					Keywords.CLASSIFICATION.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"Other information they might check about me such as my ",
					Keywords.ROLE.toString(),
					" name and ",
					Keywords.ADDRESS.toString(),
					" are correct."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					"When I am ",
					TextHelper.tainted,
					" I appear as an ",
					RoleClassifications.UNDERLING.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x1700076F RID: 1903
	// (get) Token: 0x06001D22 RID: 7458 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	public override string credits
	{
		get
		{
			return "Jake";
		}
	}
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(RoleGenerationMarkers.CANT_BE_ONLY_NOT_IN_PLAY, new InPlayClassificationRatioGC(RoleClassifications.TRAITOR, 1, DisguiseConstraintType.ALWAYS_IGNORE));
	}
	// Token: 0x06001D24 RID: 7460 RVA: 0x00028D36 File Offset: 0x00026F36
	public override RoleClassifications getVisualClassification()
	{
		if (!base.tainted)
		{
			return RoleClassifications.TRAITOR;
		}
		return RoleClassifications.UNDERLING;
	}


	// Token: 0x06001D26 RID: 7462 RVA: 0x0002158D File Offset: 0x0001F78D
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}
}
public class MerfolkFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Merfolk(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Merfolk(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Merfolk(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Merfolk(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
