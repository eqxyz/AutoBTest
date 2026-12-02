using AutoBattler.Contracts;

namespace AutoBattler.Game;

/// <summary>Проводит бой. Бойцы бьют по очереди, цель: первый живой враг. Ничего не выводит.</summary>
public sealed class BattleService : IBattleService
{
    public BattleResult Fight(IReadOnlyList<IUnit> firstSquad, IReadOnlyList<IUnit> secondSquad)
    {
        Validate(firstSquad, nameof(firstSquad));
        Validate(secondSquad, nameof(secondSquad));

        var events = new List<AttackEvent>();
        int turn = 0;
        BattleSide? winner = null;

        while (winner == null)
        {
            int rounds = Math.Max(firstSquad.Count, secondSquad.Count);
            for (int i = 0; i < rounds && winner == null; i++)
            {
                if (i < firstSquad.Count && firstSquad[i].IsAlive)
                    winner = Attack(BattleSide.First, firstSquad[i], secondSquad);

                if (winner == null && i < secondSquad.Count && secondSquad[i].IsAlive)
                    winner = Attack(BattleSide.Second, secondSquad[i], firstSquad);
            }
        }

        return new BattleResult(winner.Value, Survivors(firstSquad), Survivors(secondSquad), events);

        BattleSide? FindWinner()
        {
            if (!secondSquad.Any(u => u.IsAlive)) return BattleSide.First;
            if (!firstSquad.Any(u => u.IsAlive)) return BattleSide.Second;
            return null;
        }

        BattleSide? Attack(BattleSide side, IUnit attacker, IReadOnlyList<IUnit> enemies)
        {
            IUnit? target = enemies.FirstOrDefault(u => u.IsAlive);
            if (target == null) return side;

            var triggered = new List<string>();
            int baseDamage = attacker.Damage;

            int afterOutgoing = attacker.Ability.ModifyOutgoingDamage(attacker, target, baseDamage);
            if (afterOutgoing != baseDamage) triggered.Add(attacker.Ability.Name);

            int afterIncoming = target.Ability.ModifyIncomingDamage(target, attacker, afterOutgoing);
            if (afterIncoming != afterOutgoing) triggered.Add(target.Ability.Name);

            int dealt = target.TakeDamage(Math.Max(1, afterIncoming));
            events.Add(new AttackEvent(
                ++turn, side, attacker.ToSnapshot(), target.ToSnapshot(), dealt, AttackKind.Normal, triggered));

            BattleSide? outcome = FindWinner();
            if (outcome != null) return outcome;

            if (target.IsAlive)
            {
                outcome = ApplyStrikes(OtherSide(side), target, target.Ability.OnDamaged(target, attacker));
                if (outcome != null) return outcome;
            }

            if (attacker.IsAlive)
            {
                var aliveEnemies = enemies.Where(u => u.IsAlive).ToList();
                outcome = ApplyStrikes(side, attacker, attacker.Ability.OnAttack(attacker, target, aliveEnemies));
                if (outcome != null) return outcome;
            }

            return null;
        }

        BattleSide? ApplyStrikes(BattleSide ownerSide, IUnit owner, IReadOnlyList<AbilityStrike> strikes)
        {
            foreach (AbilityStrike strike in strikes)
            {
                if (strike.Damage <= 0 || !strike.Target.IsAlive) continue;

                int dealt = strike.Target.TakeDamage(strike.Damage);
                events.Add(new AttackEvent(
                    ++turn, ownerSide, owner.ToSnapshot(), strike.Target.ToSnapshot(), dealt,
                    AttackKind.AbilityStrike, new[] { owner.Ability.Name }));

                BattleSide? outcome = FindWinner();
                if (outcome != null) return outcome;
            }

            return null;
        }
    }

    private static BattleSide OtherSide(BattleSide side) =>
        side == BattleSide.First ? BattleSide.Second : BattleSide.First;

    private static List<UnitSnapshot> Survivors(IReadOnlyList<IUnit> squad) =>
        squad.Where(u => u.IsAlive).Select(u => u.ToSnapshot()).ToList();

    private static void Validate(IReadOnlyList<IUnit>? squad, string name)
    {
        if (squad == null) throw new ArgumentNullException(name);
        if (squad.Count == 0) throw new ArgumentException("The squad is empty.", name);
        if (squad.Any(u => !u.IsAlive)) throw new ArgumentException("The squad contains dead units.", name);
    }
}
