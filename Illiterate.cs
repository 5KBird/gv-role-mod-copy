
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
public class Illiterate : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Illiterate");

    public Illiterate(Random _random) : base(_random) { }

    public Illiterate(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Illiterate(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Illiterate(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Illiterate";
		}
	}

	// Token: 0x17000EB5 RID: 3765
	// (get) Token: 0x06003E73 RID: 15987 RVA: 0x000C5AB8 File Offset: 0x000C3CB8
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.OBSCURE.toString(),
				" myself. ",
				"Every number I " + Keywords.ANNOUNCE.toString() + " is off by one. ",
				TextHelper.ipretendNotInPlay,
				"."
			});
		}
	}

	// Token: 0x17000EB6 RID: 3766
	// (get) Token: 0x06003E74 RID: 15988 RVA: 0x0003E521 File Offset: 0x0003C721
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmTaintedMyBehaviourRemains)
			};
		}
	}

	// Token: 0x06003E75 RID: 15989 RVA: 0x00025D86 File Offset: 0x00023F86
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new RoleGenerationMarkers[]
		{
			RoleGenerationMarkers.OBSCURES
		});
	}

	// Token: 0x06003E76 RID: 15990 RVA: 0x0002288F File Offset: 0x00020A8F
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x17000EB7 RID: 3767
	// (get) Token: 0x06003E77 RID: 15991 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E78 RID: 15992 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E79 RID: 15993 RVA: 0x000C5B18 File Offset: 0x000C3D18
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (this.random.Next(0, 2) == 1)
		{
			this.SetOffset(1);
		}
		else
		{
			this.SetOffset(-1);
		}
		base.obscured = true;
		return base.onRoundStartAction(_board, _payload, _suspects);
	}

	// Token: 0x06003E7A RID: 15994 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}
}
public class IlliterateFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Illiterate(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Illiterate(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Illiterate(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Illiterate(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
