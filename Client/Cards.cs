using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;

namespace LastShift;

/// <param name="Taken">What it does besides giving its items.</param>
/// <param name="Once">Whether it is not offered again once it was picked.</param>
internal sealed record Card(string Kind, string Tint, string Name, string Text, List<Grant> Items, Action Taken = null, bool Once = false);

/// <summary>The deck. Every offer has something to stay alive with, a gun, and something that changes how the run plays.</summary>
internal static class Cards
{
    private const double LuckyChance = 0.12;
    private const string Green = "7CC47C";
    private const string Blue = "7CA8E0";
    private const string Orange = "E0A040";
    private const string Red = "E06060";

    private static readonly (int Tier, string Name, string Id)[] Armor =
    {
        (0, "PACA soft armor", "5648a7494bdc2d9d488b4583"),
        (1, "Trooper armor", "5c0e655586f774045612eeb2"),
        (2, "Korund armor", "5f5f41476bdad616ad46d631"),
        (3, "Hexgrid armor", "5fd4c474dd870108a754b241")
    };

    private static readonly (int Tier, string Name, string Id)[] Helmets =
    {
        (0, "SSh-68 helmet", "5c06c6a80db834001b735491"),
        (1, "ULACH helmet", "5b40e1525acfc4771e1c6611"),
        (2, "Altyn helmet", "5aa7e276e5b5b000171d0647")
    };

    // The usual place first.
    private static readonly EquipmentSlot[] LongSlots = { EquipmentSlot.FirstPrimaryWeapon, EquipmentSlot.SecondPrimaryWeapon, EquipmentSlot.Holster };
    private static readonly EquipmentSlot[] PistolSlots = { EquipmentSlot.Holster, EquipmentSlot.FirstPrimaryWeapon, EquipmentSlot.SecondPrimaryWeapon };
    private static readonly HashSet<string> Used = new();
    private static readonly List<string> Taken = new();
    private static readonly Random Random = new();

    /// <summary>The perks of this run, for the screen.</summary>
    public static string Collection => string.Join("\n", Taken);

    /// <summary>The gun picked last.</summary>
    public static Gun Gun { get; private set; }

    public static void Reset()
    {
        Used.Clear();
        Taken.Clear();
        Gun = null;
    }

    public static void Remember(Card card)
    {
        if (card.Once)
        {
            Used.Add(card.Name);
        }

        if (card.Items.Count == 0 && card.Kind != "SUPPLIES")
        {
            Taken.Add(card.Name);
        }
    }

    public static List<Grant> StartingGear()
    {
        return new()
        {
            Gear.Worn("5648a69d4bdc2ded0b8b457b", EquipmentSlot.TacticalVest),
            Gear.Worn("56e335e4d2720b6c058b456d", EquipmentSlot.Backpack)
        };
    }

    public static List<Card> FirstGuns()
    {
        return GunList.All.Where(gun => gun.Step == 0).OrderBy(_ => Random.Next()).Take(3).Select(gun => GunCard("FIRST GUN", Blue, gun)).ToList();
    }

    public static List<Card> Offer(int wave)
    {
        return new()
        {
            Pick(Random.Next(2) == 0 ? Supplies(wave) : Survival()),
            NextGun(wave),
            Pick(Wild())
        };
    }

    /// <summary>Also says how far the guns are, from 0 to 6.</summary>
    public static int StepAfter(int wave)
    {
        return wave switch { 0 => 0, 1 => 1, <= 3 => 2, <= 5 => 3, <= 7 => 4, <= 9 => 5, _ => 6 };
    }

    private static Card Pick(List<Card> cards)
    {
        var free = cards.Where(card => !Used.Contains(card.Name)).ToList();
        return free[Random.Next(free.Count)];
    }

    private static Card NextGun(int wave)
    {
        var step = StepAfter(wave);
        var lucky = step < 6 && Random.NextDouble() < LuckyChance;
        var guns = GunList.All.Where(gun => gun.Step == (lucky ? step + 1 : step)).ToList();
        var free = guns.Where(gun => !Used.Contains(gun.Name)).ToList();
        var gun = (free.Count > 0 ? free : guns)[Random.Next(free.Count > 0 ? free.Count : guns.Count)];
        return GunCard(lucky ? "LUCKY FIND" : "NEW GUN", lucky ? Orange : Blue, gun);
    }

    private static List<Card> Supplies(int wave)
    {
        const string kind = "SUPPLIES";
        var tier = Math.Min(1 + (wave - 1) / 3, 3);
        var cards = new List<Card>
        {
            new(kind, Green, "Patch up", "Full health right now, and one more tourniquet in every refill.", new(), () =>
            {
                Perks.Heal();
                Heals.AddTourniquet();
            }),
            new(kind, Green, "Pocketful of grenades", "Four F-1 grenades.",
                Enumerable.Range(0, 4).Select(_ => Gear.Stored("5710c24ad2720bc3458b45a3")).ToList())
        };
        if (Heals.CanSkipAhead)
        {
            cards.Add(new(kind, Green, "Medic's bag", "Your heals are two waves better from now on.", new(), () => Heals.SkipAhead(2)));
        }

        var armor = Armor.Last(item => item.Tier <= tier);
        cards.Add(new(kind, Green, armor.Name, "Replaces the armor you wear.", new() { Gear.Worn(armor.Id, EquipmentSlot.ArmorVest) }, null, true));
        var helmet = Helmets.Last(item => item.Tier <= tier);
        cards.Add(new(kind, Green, helmet.Name, "Replaces the helmet you wear.", new() { Gear.Worn(helmet.Id, EquipmentSlot.Headwear) }, null, true));
        return cards;
    }

    private static List<Card> Survival()
    {
        return new()
        {
            Stacking("Thick skin", "You take 20% less damage.", () => Perks.Toughen(0.8f)),
            Lasting("Second wind", "You never run out of stamina.", Perk.SecondWind),
            Lasting("Vampire", "Every kill heals you.", Perk.Vampire),
            Lasting("Regeneration", "You heal by yourself after 5 seconds without being hurt.", Perk.Regeneration),
            Lasting("Iron blood", "Bleeds and fractures go away by themselves.", Perk.IronBlood),
            Lasting("Guardian angel", "Once per wave, falling below a third of your health gives half of it back.", Perk.Guardian),
            Lasting("Hardened", "Every kill makes you 2% tougher, up to 40%.", Perk.Hardened),
            Lasting("Armorer", "Your armor is repaired after every wave.", Perk.Armorer),
            Lasting("Night nurse", "Full health after every wave.", Perk.NightNurse),
            Lasting("Bandolier", "Two more spare magazines, or twice the loose rounds, in every refill.", Perk.Bandolier),
            Lasting("Scrounger", "Enemies drop ammo and heals twice as often.", Perk.Scrounger),
            Lasting("Grenadier", "Two F-1 grenades after every wave.", Perk.Grenadier),
            Lasting("Radar", "You see every enemy through the walls.", Perk.Radar)
        };
    }

    private static List<Card> Wild()
    {
        var cards = Powers();
        cards.AddRange(Curses());
        cards.Add(new("MYSTERY", Orange, "Mystery box", "Two random perks. You find out which.", new(), OpenMysteryBox));
        return cards;
    }

    private static List<Card> Powers()
    {
        var cards = new List<Card>
        {
            Stacking("Hollow points", "Your shots do 25% more damage.", () => Perks.Damage *= 1.25f),
            Stacking("Tungsten core", "Your bullets go through armor 40% better.", () => Perks.Penetration *= 1.4f),
            Once("Steady hands", "70% less recoil.", () => Perks.Recoil *= 0.3f),
            Lasting("Explosive rounds", "Every 5th bullet blows up on whoever you hit.", Perk.Explosive),
            Lasting("Growing magazine", "The magazine in your gun refills itself, even while you shoot.", Perk.GrowingMagazine),
            Lasting("Berserker", "The more hurt you are, the harder you hit, up to double.", Perk.Berserker),
            Lasting("Not a scratch", "40% more damage while your health is above 90%.", Perk.Untouched),
            Lasting("Last words", "The last three rounds in the gun do double damage.", Perk.LastRounds),
            Lasting("First strike", "The first shot after 3 quiet seconds does 150% more damage.", Perk.FirstStrike),
            Lasting("Adrenaline", "Every kill gives 15% more damage for 8 seconds, up to 75%.", Perk.Adrenaline),
            Lasting("Low profile", "35% more damage while you crouch or lie down.", Perk.LowProfile),
            Lasting("Rooted", "30% more damage while you stand still.", Perk.Rooted),
            Lasting("Run and gun", "45% more damage while you move.", Perk.RunAndGun),
            Lasting("Lucky shot", "One shot in eight does four times the damage.", Perk.LuckyShot),
            Lasting("One at a time", "50% more damage with single shots.", Perk.Precision),
            Lasting("Hot start", "Double damage in the first 20 seconds of a wave.", Perk.HotStart),
            Lasting("Closing time", "Double damage once two or fewer enemies are left.", Perk.ClosingTime),
            Lasting("Close quarters", "60% more damage while an enemy is within 8 metres.", Perk.CloseQuarters),
            Lasting("Marksman", "70% more damage while nobody is within 30 metres.", Perk.Marksman),
            Lasting("Snowball", "8% more damage for every wave you cleared.", Perk.Snowball),
            Lasting("Scavenger", "Every kill puts 10 rounds in your magazine.", Perk.Scavenger),
            Lasting("Headhunter", "A headshot kill fills your magazine and heals you.", Perk.Headhunter),
            Lasting("Shockwave", "Whoever dies hurts the enemies within 8 metres.", Perk.Shockwave),
            Lasting("Executioner", "Enemies below a quarter of their health drop dead.", Perk.Executioner)
        };
        if (Perks.AutoSearFits())
        {
            cards.Add(Lasting("Auto sear", "Your semi-auto rifles and SMGs can fire full auto.", Perk.AutoSear));
        }

        return cards;
    }

    private static List<Card> Curses()
    {
        const string kind = "CURSE";
        return new()
        {
            new(kind, Red, "Glass cannon", "Double damage, but you take 50% more as well.", new(), () =>
            {
                Perks.Damage *= 2;
                Perks.Toughen(1.5f);
            }, true),
            new(kind, Red, "Juggernaut", "You take 40% less damage, but do 20% less.", new(), () =>
            {
                Perks.Damage *= 0.8f;
                Perks.Toughen(0.6f);
            }, true),
            new(kind, Red, "Heavy hitter", "60% more damage, but your gun kicks twice as hard.", new(), () =>
            {
                Perks.Damage *= 1.6f;
                Perks.Recoil *= 2;
            }, true),
            new(kind, Red, "Overtime", "Two more enemies in every wave, and 50% more points.", new(), () =>
            {
                Perks.Add(Perk.Overtime);
                Scoring.Multiply(1.5);
            }, true),
            new(kind, Red, "High stakes", "Double points, but you take 40% more damage.", new(), () =>
            {
                Perks.Toughen(1.4f);
                Scoring.Multiply(2);
            }, true)
        };
    }

    private static void OpenMysteryBox()
    {
        for (var i = 0; i < 2; i++)
        {
            var card = Pick(Powers().Concat(Survival()).ToList());
            card.Taken();
            Remember(card);
            Scoring.Say($"Mystery box: {card.Name}");
            LastShiftPlugin.LogSource.LogInfo($"Mystery box: {card.Name}.");
        }
    }

    private static Card Lasting(string name, string text, Perk perk)
    {
        return new("PERK", Orange, name, text, new(), () => Perks.Add(perk), true);
    }

    private static Card Once(string name, string text, Action taken)
    {
        return new("PERK", Orange, name, text, new(), taken, true);
    }

    private static Card Stacking(string name, string text, Action taken)
    {
        return new("PERK", Orange, name, text, new(), taken);
    }

    private static Card GunCard(string kind, string tint, Gun gun)
    {
        var slots = gun.Pistol ? PistolSlots : LongSlots;
        var items = Gear.Armed(gun, slots);
        var text = $"{Gear.Describe(items[0].Item.Cast<Weapon>(), gun)}{(kind == "FIRST GUN" ? "" : "\n<color=#9A9A9A>Replaces your gun</color>")}";
        return new(kind, tint, gun.Name, text, items, () => Gun = gun, true);
    }
}
