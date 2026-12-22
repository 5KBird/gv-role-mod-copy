using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;

// Token: 0x020000E9 RID: 233
public class Ringleader : RoleData
{
	// Token: 0x17000169 RID: 361
	// (get) Token: 0x060005BB RID: 1467 RVA: 0x00003D32 File Offset: 0x00001F32
	public static ID ID { get; } = new ID("gvRolesMod", "Ringleader");

	// Token: 0x060005BC RID: 1468 RVA: 0x00003D39 File Offset: 0x00001F39
	public Ringleader(global::System.Random _random)
		: base(_random)
	{
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00003D5F File Offset: 0x00001F5F
	public Ringleader(global::System.Random _random, RoleData _true_self)
		: base(_random, _true_self)
	{
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x00003D86 File Offset: 0x00001F86
	public Ringleader(int _address, Vector2Int _board_position, global::System.Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
		: base(_address, _board_position, _random, _true_self, _special_flags)
	{
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x000123D8 File Offset: 0x000105D8
	public Ringleader(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, global::System.Random _random, Func<RoleDataSave, RoleData> _from_save)
		: base(_save, _info, _disguise, _random, _from_save)
	{
		try
		{
			string[] array = _save.unique_data.Split("k", StringSplitOptions.None);
			this.tainted_inno = array[0].fromStringCommaSeperate();
			this.targets = array[1].fromStringCommaSeperate();
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format("Problem loading role {0}! ({1}) Error: {2}", this.role, _save.unique_data, ex));
			this.tainted_inno = new List<int>();
			this.targets = new List<int>();
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00003DB2 File Offset: 0x00001FB2
	public override Roles role
	{
		get
		{
			return Ringleader.roleValue;
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00003DB9 File Offset: 0x00001FB9
	public override string english_name
	{
		get
		{
			return "Ringleader";
		}
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x060005C2 RID: 1474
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
				". I make 2 random non-",
				RoleClassifications.MEDDLER.toString(),
				" ",
				TextHelper.roles,
				" ",
				Keywords.PRETEND.toString(),
				" to be my ",
				Keywords.APPEARANCE.toString(),
				". If they are ",
				RoleClassifications.INNOCENT.toString(),
				", I ",
				Keywords.TAINT.toString(),
				" them."
			});
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x060005C3 RID: 1475
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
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
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I cannot ",
					Keywords.PRETEND.toString(),
					" to be a ",
					Keywords.SELF_CONFIRM.toString(),
					" ",
					Keywords.ROLE.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00003C33 File Offset: 0x00001E33
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00003C36 File Offset: 0x00001E36
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060005C6 RID: 1478
	public override string getTruthString()
	{
		return string.Concat(new string[]
		{
			(this.targets.Count > 0) ? ("I made " + CaseHelper.getSimpleMultiAddress(this.targets) + " pretend " + ((this.tainted_inno.Count > 0) ? ("and " + TextHelper.taintedManyLocalised(this.tainted_inno) + "\n") : "\n")) : "",
			base.getTruthString()
		});
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00003DC0 File Offset: 0x00001FC0
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.targets.Count > 0;
		}
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00003DD0 File Offset: 0x00001FD0
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.targets.Contains(_occupent.maybe_a.value.getAddress());
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00003DF7 File Offset: 0x00001FF7
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.tainted_inno.Count > 0)
		{
			return base.getRevealLineToTargets(RevealLineColour.PURPLE, _snap, this.tainted_inno);
		}
		return new List<RevealLineSettings>();
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00012634 File Offset: 0x00010834
	public override string getUniqueSaveData()
	{
		string text = "{0}k{1}";
		string text2 = this.tainted_inno.toStringCommaSeperated();
		string text3 = this.targets.toStringCommaSeperated();
		return string.Format(text, text2, text3);
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x060005CB RID: 1483 RVA: 0x00003C86 File Offset: 0x00001E86
	public override string credits
	{
		get
		{
			return "5KBird [+] Code by 5KBird";
		}
	}

	// Token: 0x060005CD RID: 1485
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return new DisguiseCharacteristics(DisguiseTarget.IN_PLAY, new List<RoleClassifications> { RoleClassifications.INNOCENT }, 
		(_r=> !_r.getGenerationConstraints().isOfMarker(RoleGenerationMarkers.SELF_CONFIRM)),new List<Roles>{
			Roles.PRIEST,
			Roles.JOURNALIST,
			Roles.CLOCK_MAKER,
			Roles.MECHANIC,
			Roles.NAVIGATOR,
			Roles.HOT_SHOT,
			Roles.WITNESS,
			TourGuide.roleValue
		}, true);
	}

	// Token: 0x060005CF RID: 1487
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.tainted || !this.disguise.is_some)
		{
			return _board;
		}
		List<RoleData> list = _board.getRolesInPlay().Values.Where<RoleData>((RoleData _e) => _e.getAddress() != base.address && _e.getTrueClassification() != RoleClassifications.MEDDLER && _e.getVisualRole().role != base.getVisualRole().role).ToList<RoleData>();
		if (base.getVisualRole().getHasAnyAbility())
		{
			list = list.Where<RoleData>((RoleData _f) => !_f.getHasAnyAbility()).ToList<RoleData>();
		}
		if (list.Count == 0)
		{
			Debug.LogError("Ringleader Transformed 0 roles (Not 2)!");
			return _board;
		}
		RoleData randomElementFromList = list.getRandomElementFromList<RoleData>(this.random);
		randomElementFromList.overrideWithNewDisguise(base.getVisualRole().role, true, true);
		randomElementFromList.getDisguise().value.onRoundStarted(_board, _payload, _suspects);
		this.targets.Add(randomElementFromList.getAddress());
		if (randomElementFromList.getVisualClassification() == RoleClassifications.INNOCENT)
		{
			this.tainted_inno.Add(randomElementFromList.getAddress());
			randomElementFromList.setTainted(true);
		}
		list.Remove(randomElementFromList);
		if (list.Count == 0)
		{
			Debug.LogError("Ringleader Transformed 1 role (Not 2)!");
			return _board;
		}
		RoleData randomElementFromList2 = list.getRandomElementFromList<RoleData>(this.random);
		randomElementFromList2.overrideWithNewDisguise(base.getVisualRole().role, true, true);
		randomElementFromList2.getDisguise().value.onRoundStarted(_board, _payload, _suspects);
		this.targets.Add(randomElementFromList2.getAddress());
		if (randomElementFromList2.getVisualClassification() == RoleClassifications.INNOCENT)
		{
			this.tainted_inno.Add(randomElementFromList2.getAddress());
			randomElementFromList2.setTainted(true);
		}
		return _board;
	}

	// Token: 0x04000172 RID: 370
	public static Roles roleValue;

	// Token: 0x04000173 RID: 371
	private int target_address = -1;

	// Token: 0x04000174 RID: 372
	private List<int> tainted_inno = new List<int>();

	// Token: 0x04000175 RID: 373
	private List<int> targets = new List<int>();
}
public class RingleaderFactory : IRoleDataFactory
{
	// Token: 0x060005D1 RID: 1489 RVA: 0x00003E76 File Offset: 0x00002076
	public RoleData CreateEmpty()
	{
		return new Ringleader(new global::System.Random());
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x00003E82 File Offset: 0x00002082
	public RoleData CreateSetRole(int address, ValueTuple<int, int> boardPos, global::System.Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
	{
		return new Ringleader(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x00012764 File Offset: 0x00010964
	public RoleData disguiseFromSave(RoleDataSave _save, global::System.Random _rand)
	{
		return new Ringleader(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x000127A0 File Offset: 0x000109A0
	public RoleData fromSave(RoleSave _save, global::System.Random _rand)
	{
		return new Ringleader(_save.data, _save.info.maybe<RoleInfoSave>(), _save.disguise, _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}
}
