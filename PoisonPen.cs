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

public class PoisonPen : RoleData
{
    int target_address = -1;
    public static ID ID { get; } = new ID("WingPlugin", "PoisonPen");

    public PoisonPen(Random _random) : base(_random) { }

    public PoisonPen(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public PoisonPen(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

    public PoisonPen(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save)
    {
        this.target_address = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1);
    }


    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name => "Poison Pen";

    public override string english_description => $"I {Keywords.TAINT.toString()} an {TextHelper.innocentRole} that lives the furthest away from me. {TextHelper.iLieAndPretendSuspected}.";

    public override string credits => "Wingidon";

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
                    " I do not ",
                    Keywords.TAINT.toString(),
                    " my ",
                    Keywords.TARGET.toString(),
                    "."
                }))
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
            return this.target_address != -1;
        }
    }
    // Token: 0x06001920 RID: 6432 RVA: 0x000597F1 File Offset: 0x000579F1
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
    {
        return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
    }
    // Token: 0x0600191E RID: 6430 RVA: 0x000597B1 File Offset: 0x000579B1
    public override string getTruthString()
    {
        return ((this.target_address == -1) ? "" : (TextHelper.taintedOneLocalised(this.target_address) + "\n")) + base.getTruthString();
    }

    public override bool hasInfo => false;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        return "";
    }

    public override string getUniqueSaveData()
    {
        return string.Format("{0}", this.target_address);
    }

    // Token: 0x06001922 RID: 6434 RVA: 0x00059834 File Offset: 0x00057A34
    protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
    {
        if (base.tainted)
        {
            return _board;
        }
        List<RoleData> list = (from _e in _board.getRolesInPlay()
                               where _e.Value.getVisualClassification() == RoleClassifications.INNOCENT
                               select _e.Value).ToList<RoleData>();

        if (list.Count == 0) return _board;
        List<RoleData> furthestInnocents = new();
        int furthestDist = 0;
        int checkDist = 0;
        foreach (RoleData role in list)
        {
            checkDist = this.getBoardPosition().cardinalDistance(role.getBoardPosition());
            if (checkDist == furthestDist) furthestInnocents.Add(role);
            // UnityEngine.Debug.Log($"Checking #{role.getAddress()}. Distance: {checkDist}. Furthest distance: {furthestDist}");
            if (checkDist > furthestDist)
            {
                furthestDist = checkDist;
                furthestInnocents.Clear();
                furthestInnocents.Add(role);
                // Debug.Log($"Resetting Innocent list");
            }
        }
        if (furthestInnocents.Count != 0)
        {
            RoleData randomElementFromList = furthestInnocents.getRandomElementFromList(this.random);
            randomElementFromList.setTainted(true);
            this.target_address = randomElementFromList.getAddress();
        }
        return _board;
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
}

public class PoisonPenFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new PoisonPen(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new PoisonPen(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new PoisonPen(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new PoisonPen(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
