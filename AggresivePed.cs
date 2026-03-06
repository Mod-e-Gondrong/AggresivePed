using GTA;
using GTA.Native;
using System;

public class AggresivePed : Script
{
    private bool riotMode = false;

    public AggresivePed()
    {
        KeyDown += (s, e) => {
            if (e.KeyCode == System.Windows.Forms.Keys.K)
            {
                riotMode = !riotMode;
                GTA.UI.Notification.Show(riotMode ? "~g~Riot Mode ON" : "~r~Riot Mode OFF");
            }
        };

        Tick += OnTick;
    }

    private void OnTick(object sender, EventArgs e)
    {
        if (!riotMode) return;

        // Loop through all NPCs near the player
        foreach (Ped npc in World.GetNearbyPeds(Game.Player.Character, 500f))
        {
            // Don't affect the player or dead NPCs
            if (npc == Game.Player.Character || !npc.IsAlive) continue;

            if (Game.Player.Character )

            // 1. Give them a weapon if they don't have one
            if (npc.Weapons.Current.Hash == WeaponHash.Unarmed)
            {
                npc.Weapons.Give(WeaponHash.BattleAxe, 999, true, true);
            }

            // 2. Set Relationship to "Hate" (Hates everyone)
            npc.RelationshipGroup.SetRelationshipBetweenGroups(npc.RelationshipGroup, Relationship.);
            //npc.RelationshipGroup = ;

            // 3. Set Combat Attributes (Native Calls)
            // BF_CanAttackFriendly, BF_CanFightArmedPedsWhenNotArmed, etc.
            Function.Call(Hash.SET_PED_COMBAT_ATTRIBUTES, npc, 46, true); // Always Fight
            Function.Call(Hash.SET_PED_COMBAT_ABILITY, npc, 2); // Professional Ability
            
            // 4. Force them to attack the nearest enemy
            npc.Task.FightAgainstHatedTargets(100f);
        }
    }

    private void RageBaiting()
    {

    }
}