using DMF_Lib;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Random = System.Random;

namespace gvRolesMod;

public class Janitor : ModdedCasinoRoleData
{
    int chipsStolen = 0;
    public static ID ID { get; } = new ID("gvRolesMod", "Janitor");

    public Janitor(Random _random) : base(_random) { }

    public Janitor(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Janitor(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

    public Janitor(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save)
    {
        this.chipsStolen = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1);
    }


    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name => "Janitor";

    public override string english_description => $"Whenever any {Keywords.ROLE.toString()} {TextHelper.dies}, I steal 2 {TextHelper.chips_with_link} from you. {TextHelper.iLieAndPretendSuspected}.";

    public override string credits => "Wingidon";

    public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
    {
        get
        {
            return new List<ValueTuple<DescriptionType, string>>
            {
                new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, $"When I am {TextHelper.tainted}, {TextHelper.deadOrArrested}, I do not steal any {TextHelper.chips_with_link}.")
            };
        }
    }

    // public override List<KeywordInfo> keywords_used { get; } = new List<KeywordInfo>();
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
    {
        return CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
    }
    public override bool has_truth_hover_focus
    {
        get
        {
            return false;
        }
    }
    // Token: 0x0600191E RID: 6430 RVA: 0x000597B1 File Offset: 0x000579B1
    public override string getTruthString()
    {
        return ((this.chipsStolen == 0) ? "I had nothing to clean.\n" : $"You paid me {this.chipsStolen} chips.\n") + base.getTruthString();
    }

    public override bool hasInfo => false;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        return "";
    }

    public override string getUniqueSaveData()
    {
        return string.Format("{0}", this.chipsStolen);
    }


    protected override Alignments getStartingAlignment()
    {
        return Alignments.EVIL;
    }

    protected override RoleClassifications getStartingClassification()
    {
        return RoleClassifications.UNDERLING;
    }

    // Has the same generation constraints as the Priest role.
    public override RoleGenerationConstraints getGenerationConstraints()
    {
        return new RoleGenerationConstraints(
            RoleGenerationMarkers.TAINTS
        );
    }

    // Token: 0x06003F11 RID: 16145 RVA: 0x0003EC99 File Offset: 0x0003CE99
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _murdered_address, Maybe<RoleData> _killer)
    {
        if (base.dead || base.tainted || base.arrested)
        {
            return _board;
        }
        base.casino_case.spendChips(2);
        chipsStolen += 2;
        return _board;
    }
}

public class JanitorFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Janitor(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Janitor(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Janitor(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Janitor(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
