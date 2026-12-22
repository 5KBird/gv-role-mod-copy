using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;

// Token: 0x020000E5 RID: 229
public class Conformist : RoleData
{
	// Token: 0x17000161 RID: 353
	// (get) Token: 0x0600059D RID: 1437 RVA: 0x00003BBE File Offset: 0x00001DBE
	public static ID ID { get; } = new ID("gvRolesMod", "Conformist");

	// Token: 0x0600059E RID: 1438 RVA: 0x00003BC5 File Offset: 0x00001DC5
	public Conformist(global::System.Random _random)
		: base(_random)
	{
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x00003BD5 File Offset: 0x00001DD5
	public Conformist(global::System.Random _random, RoleData _true_self)
		: base(_random, _true_self)
	{
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x00003BE6 File Offset: 0x00001DE6
	public Conformist(int _address, Vector2Int _board_position, global::System.Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
		: base(_address, _board_position, _random, _true_self, _special_flags)
	{
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x00003BFC File Offset: 0x00001DFC
	public Conformist(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, global::System.Random _random, Func<RoleDataSave, RoleData> _from_save)
		: base(_save, _info, _disguise, _random, _from_save)
	{
		this.target_address = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1);
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00003C25 File Offset: 0x00001E25
	public override Roles role
	{
		get
		{
			return Conformist.roleValue;
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00003C2C File Offset: 0x00001E2C
	public override string english_name
	{
		get
		{
			return "Conformist";
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x060005A4 RID: 1444
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.LIE.toString(),
				" and ",
				Keywords.PRETEND.toString(),
				" to be an ",
				TextHelper.inPlayInnocentRole,
				". I make a random ",
				TextHelper.innocentRole,
				" ",
				Keywords.PRETEND.toString(),
				" to be my ",
				Keywords.APPEARANCE.toString(),
				"."
			});
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x060005A5 RID: 1445
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					"When I am ",
					TextHelper.tainted,
					" or not ",
					TextHelper.pretending,
					", I do not make others ",
					Keywords.PRETEND.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"If I change the ",
					Keywords.APPEARANCE.toString(),
					" of an ",
					TextHelper.investigated,
					" ",
					Keywords.ROLE.toString(),
					", they will stay ",
					TextHelper.investigated,
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I only target ",
					TextHelper.roles,
					" that don't have my ",
					Keywords.APPEARANCE.toString(),
					". If I ",
					Keywords.PRETEND.toString(),
					" to be a ",
					Keywords.ROLE.toString(),
					" with an ",
					Keywords.ABILITY.toString(),
					", then I will not make another ",
					Keywords.ABILITY.toString(),
					" ",
					Keywords.ROLE.toString(),
					" ",
					Keywords.PRETEND.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x060005A6 RID: 1446 RVA: 0x00003C33 File Offset: 0x00001E33
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x00003C36 File Offset: 0x00001E36
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x0001220C File Offset: 0x0001040C
	public override string getTruthString()
	{
		return ((this.target_address == -1) ? "" : ("I made " + string.Format("{0}{1}", TextHelper.address_prefix, this.target_address) + " pretend.\n")) + base.getTruthString();
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00003C3D File Offset: 0x00001E3D
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_address != -1;
		}
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x00003C4B File Offset: 0x00001E4B
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00012260 File Offset: 0x00010460
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		List<RevealLineSettings> list;
		if (this.target_address != -1)
		{
			list = base.getRevealLineToTarget(this.target_address, RevealLineColour.PURPLE, _snap);
		}
		else
		{
			list = new List<RevealLineSettings>();
		}
		return list;
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x00003C6F File Offset: 0x00001E6F
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.target_address);
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x060005AD RID: 1453 RVA: 0x00003C86 File Offset: 0x00001E86
	public override string credits
	{
		get
		{
			return "5KBird [+] Code by 5KBird";
		}
	}

	// Token: 0x060005AF RID: 1455 RVA: 0x00003CA3 File Offset: 0x00001EA3
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return new DisguiseCharacteristics(DisguiseTarget.IN_PLAY, new List<RoleClassifications> { RoleClassifications.INNOCENT }, new List<Roles>(), true);
	}

	// Token: 0x060005B0 RID: 1456
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.tainted || !this.disguise.is_some)
		{
			return _board;
		}
		List<RoleData> list = _board.getRolesInPlay().Values.Where<RoleData>((RoleData _e) => _e.getVisualClassification() == RoleClassifications.INNOCENT && _e.getVisualRole().role != base.getVisualRole().role).ToList<RoleData>();
		if (base.getVisualRole().getHasAnyAbility())
		{
			list = list.Where<RoleData>((RoleData _f) => !_f.getHasAnyAbility()).ToList<RoleData>();
		}
		if (list.Count == 0)
		{
			Debug.LogError(string.Format("Conformist Cannot find any Innocent that fit the requirements (Either all Innos already look my apperance or there is ability issues).", Array.Empty<object>()));
			return _board;
		}
		RoleData randomElementFromList = list.getRandomElementFromList<RoleData>(this.random);
		randomElementFromList.overrideWithNewDisguise(base.getVisualRole().role, true, true);
		randomElementFromList.getDisguise().value.onRoundStarted(_board, _payload, _suspects);
		this.target_address = randomElementFromList.getAddress();
		return _board;
	}

	// Token: 0x0400016D RID: 365
	public static Roles roleValue;

	// Token: 0x0400016E RID: 366
	private int target_address = -1;
}
// Token: 0x020000E6 RID: 230
public class ConformistFactory : IRoleDataFactory
{
	// Token: 0x060005B2 RID: 1458 RVA: 0x00003CE4 File Offset: 0x00001EE4
	public RoleData CreateEmpty()
	{
		return new Conformist(new global::System.Random());
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x00003CF0 File Offset: 0x00001EF0
	public RoleData CreateSetRole(int address, ValueTuple<int, int> boardPos, global::System.Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
	{
		return new Conformist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x00012354 File Offset: 0x00010554
	public RoleData disguiseFromSave(RoleDataSave _save, global::System.Random _rand)
	{
		return new Conformist(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x00012390 File Offset: 0x00010590
	public RoleData fromSave(RoleSave _save, global::System.Random _rand)
	{
		return new Conformist(_save.data, _save.info.maybe<RoleInfoSave>(), _save.disguise, _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}
}
