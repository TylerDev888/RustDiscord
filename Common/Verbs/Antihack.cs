using CommandLine.Text;
using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;

namespace Common.Verbs
{
    [Verb("antihack", HelpText = VerbDescriptions.Antihack)]
    public class Antihack
    {
        [Option("admincheat", HelpText = "Toggle admin cheat detection.")]
        public bool AdminCheat { get; set; }

        [Option("buildinsidecheck", HelpText = "Toggle inside building check.")]
        public bool BuildInsideCheck { get; set; }

        [Option("buildlosradius", HelpText = "Toggle line of sight radius for building.")]
        public bool BuildLosRadius { get; set; }

        [Option("buildlosradiussleepingbag", HelpText = "Toggle line of sight radius for building near sleeping bags.")]
        public bool BuildLosRadiusSleepingBag { get; set; }

        [Option("buildterraincheck", HelpText = "Toggle terrain check for building.")]
        public bool BuildTerrainCheck { get; set; }

        [Option("debuglevel", HelpText = "Set the debug level for anti-hack.")]
        public int DebugLevel { get; set; }

        [Option("enforcementlevel", HelpText = "Set the enforcement level for anti-hack.")]
        public int EnforcementLevel { get; set; }

        [Option("eyeclientframes", HelpText = "Set the client frames for eye detection.")]
        public int EyeClientFrames { get; set; }

        [Option("eyeforgiveness", HelpText = "Set the forgiveness for eye detection.")]
        public int EyeForgiveness { get; set; }

        [Option("eyehistoryforgiveness", HelpText = "Set the forgiveness for eye history detection.")]
        public int EyeHistoryForgiveness { get; set; }

        [Option("eyehistorypenalty", HelpText = "Set the penalty for eye history detection.")]
        public int EyeHistoryPenalty { get; set; }

        [Option("eyelosradius", HelpText = "Set the line of sight radius for eye detection.")]
        public int EyeLosRadius { get; set; }

        [Option("eyenoclipbacktracking", HelpText = "Toggle backtracking for eye noclip detection.")]
        public bool EyeNoclipBacktracking { get; set; }

        [Option("eyenoclipcutoff", HelpText = "Set the cutoff for eye noclip detection.")]
        public int EyeNoclipCutoff { get; set; }

        [Option("eyenoclipmargin", HelpText = "Set the margin for eye noclip detection.")]
        public int EyeNoclipMargin { get; set; }

        [Option("eyepenalty", HelpText = "Set the penalty for eye detection.")]
        public int EyePenalty { get; set; }

        [Option("eyeprotection", HelpText = "Toggle protection for eye detection.")]
        public bool EyeProtection { get; set; }

        [Option("eyeserverframes", HelpText = "Set the server frames for eye detection.")]
        public int EyeServerFrames { get; set; }

        [Option("eyeterraincheck", HelpText = "Toggle terrain check for eye detection.")]
        public bool EyeTerrainCheck { get; set; }

        [Option("flyhackextrusion", HelpText = "Set the extrusion for flyhack detection.")]
        public int FlyhackExtrusion { get; set; }

        [Option("flyhackforgivenesshorizontal", HelpText = "Set the horizontal forgiveness for flyhack detection.")]
        public int FlyhackForgivenessHorizontal { get; set; }

        [Option("flyhackforgivenesshorizontalinertia", HelpText = "Set the horizontal inertia forgiveness for flyhack detection.")]
        public int FlyhackForgivenessHorizontalInertia { get; set; }

        [Option("flyhackforgivenessvertical", HelpText = "Set the vertical forgiveness for flyhack detection.")]
        public int FlyhackForgivenessVertical { get; set; }

        [Option("flyhackforgivenessverticalinertia", HelpText = "Set the vertical inertia forgiveness for flyhack detection.")]
        public int FlyhackForgivenessVerticalInertia { get; set; }

        [Option("flyhackmargin", HelpText = "Set the margin for flyhack detection.")]
        public int FlyhackMargin { get; set; }

        [Option("flyhackmaxsteps", HelpText = "Set the maximum steps for flyhack detection.")]
        public int FlyhackMaxSteps { get; set; }

        [Option("flyhackpenalty", HelpText = "Set the penalty for flyhack detection.")]
        public int FlyhackPenalty { get; set; }

        [Option("flyhackprotection", HelpText = "Toggle protection for flyhack detection.")]
        public bool FlyhackProtection { get; set; }

        [Option("flyhackreject", HelpText = "Toggle rejection for flyhack detection.")]
        public bool FlyhackReject { get; set; }

        [Option("flyhackstepsize", HelpText = "Set the step size for flyhack detection.")]
        public int FlyhackStepSize { get; set; }

        [Option("forceposition", HelpText = "Toggle force position.")]
        public bool ForcePosition { get; set; }

        [Option("maxdeltatime", HelpText = "Set the maximum delta time.")]
        public float MaxDeltaTime { get; set; }

        [Option("maxdesync", HelpText = "Set the maximum desync.")]
        public float MaxDesync { get; set; }

        [Option("maxviolation", HelpText = "Set the maximum violation.")]
        public float MaxViolation { get; set; }

        [Option("meleeclientframes", HelpText = "Set the client frames for melee detection.")]
        public int MeleeClientFrames { get; set; }

        [Option("meleeforgiveness", HelpText = "Set the forgiveness for melee detection.")]
        public int MeleeForgiveness { get; set; }

        [Option("meleelosforgiveness", HelpText = "Set the line of sight forgiveness for melee detection.")]
        public int MeleeLosForgiveness { get; set; }

        [Option("meleepenalty", HelpText = "Set the penalty for melee detection.")]
        public int MeleePenalty { get; set; }

        [Option("meleeprotection", HelpText = "Toggle protection for melee detection.")]
        public bool MeleeProtection { get; set; }

        [Option("meleeserverframes", HelpText = "Set the server frames for melee detection.")]
        public int MeleeServerFrames { get; set; }

        [Option("meleeterraincheck", HelpText = "Toggle terrain check for melee detection.")]
        public bool MeleeTerrainCheck { get; set; }

        [Option("modelstate", HelpText = "Set the model state.")]
        public int ModelState { get; set; }

        [Option("noclipbacktracking", HelpText = "Toggle backtracking for noclip detection.")]
        public bool NoclipBacktracking { get; set; }

        [Option("noclipmargin", HelpText = "Set the margin for noclip detection.")]
        public int NoclipMargin { get; set; }

        [Option("noclipmargindismount", HelpText = "Set the dismount margin for noclip detection.")]
        public int NoclipMarginDismount { get; set; }

        [Option("noclipmaxsteps", HelpText = "Set the maximum steps for noclip detection.")]
        public int NoclipMaxSteps { get; set; }

        [Option("noclippenalty", HelpText = "Set the penalty for noclip detection.")]
        public int NoclipPenalty { get; set; }

        [Option("noclipprotection", HelpText = "Toggle protection for noclip detection.")]
        public bool NoclipProtection { get; set; }

        [Option("noclipreject", HelpText = "Toggle rejection for noclip detection.")]
        public bool NoclipReject { get; set; }

        [Option("noclipstepsize", HelpText = "Set the step size for noclip detection.")]
        public int NoclipStepSize { get; set; }

        [Option("objectplacement", HelpText = "Toggle object placement detection.")]
        public bool ObjectPlacement { get; set; }

        [Option("projectileanglechange", HelpText = "Set the angle change for projectile detection.")]
        public float ProjectileAngleChange { get; set; }

        [Option("projectilebacktracking", HelpText = "Toggle backtracking for projectile detection.")]
        public bool ProjectileBacktracking { get; set; }

        [Option("projectileclientframes", HelpText = "Set the client frames for projectile detection.")]
        public int ProjectileClientFrames { get; set; }

        [Option("projectiledamagedepth", HelpText = "Set the damage depth for projectile detection.")]
        public float ProjectileDamageDepth { get; set; }

        [Option("projectiledesync", HelpText = "Set the desync for projectile detection.")]
        public float ProjectileDesync { get; set; }

        [Option("projectileforgiveness", HelpText = "Set the forgiveness for projectile detection.")]
        public int ProjectileForgiveness { get; set; }

        [Option("projectileimpactspawndepth", HelpText = "Set the impact spawn depth for projectile detection.")]
        public float ProjectileImpactSpawnDepth { get; set; }

        [Option("projectilelosforgiveness", HelpText = "Set the line of sight forgiveness for projectile detection.")]
        public int ProjectileLosForgiveness { get; set; }

        [Option("projectilepenalty", HelpText = "Set the penalty for projectile detection.")]
        public int ProjectilePenalty { get; set; }

        [Option("projectileprotection", HelpText = "Toggle protection for projectile detection.")]
        public bool ProjectileProtection { get; set; }

        [Option("projectileserverframes", HelpText = "Set the server frames for projectile detection.")]
        public int ProjectileServerFrames { get; set; }

        [Option("projectileterraincheck", HelpText = "Toggle terrain check for projectile detection.")]
        public bool ProjectileTerrainCheck { get; set; }

        [Option("projectiletrajectory", HelpText = "Toggle trajectory detection for projectile.")]
        public bool ProjectileTrajectory { get; set; }

        [Option("projectilevelocitychange", HelpText = "Set the velocity change for projectile detection.")]
        public float ProjectileVelocityChange { get; set; }

        [Option("relaxationpause", HelpText = "Toggle relaxation pause.")]
        public bool RelaxationPause { get; set; }

        [Option("relaxationrate", HelpText = "Set the relaxation rate.")]
        public float RelaxationRate { get; set; }

        [Option("reporting", HelpText = "Toggle reporting.")]
        public bool Reporting { get; set; }

        [Option("speedhackforgiveness", HelpText = "Set the forgiveness for speedhack detection.")]
        public int SpeedhackForgiveness { get; set; }

        [Option("speedhackforgivenessinertia", HelpText = "Set the inertia forgiveness for speedhack detection.")]
        public int SpeedhackForgivenessInertia { get; set; }

        [Option("speedhackpenalty", HelpText = "Set the penalty for speedhack detection.")]
        public int SpeedhackPenalty { get; set; }

        [Option("speedhackprotection", HelpText = "Toggle protection for speedhack detection.")]
        public bool SpeedhackProtection { get; set; }

        [Option("speedhackreject", HelpText = "Toggle rejection for speedhack detection.")]
        public bool SpeedhackReject { get; set; }

        [Option("speedhackslopespeed", HelpText = "Set the slope speed for speedhack detection.")]
        public float SpeedhackSlopeSpeed { get; set; }

        [Option("terraincheckgeometry", HelpText = "Toggle geometry check for terrain detection.")]
        public bool TerrainCheckGeometry { get; set; }

        [Option("terrainkill", HelpText = "Toggle kill for terrain detection.")]
        public bool TerrainKill { get; set; }

        [Option("terrainpadding", HelpText = "Set the padding for terrain detection.")]
        public int TerrainPadding { get; set; }

        [Option("terrainpenalty", HelpText = "Set the penalty for terrain detection.")]
        public int TerrainPenalty { get; set; }

        [Option("terrainprotection", HelpText = "Toggle protection for terrain detection.")]
        public bool TerrainProtection { get; set; }

        [Option("terraintimeslice", HelpText = "Set the timeslice for terrain detection.")]
        public int TerrainTimeslice { get; set; }

        [Option("tickhistoryforgiveness", HelpText = "Set the forgiveness for tick history detection.")]
        public int TickHistoryForgiveness { get; set; }

        [Option("tickhistorytime", HelpText = "Set the time for tick history detection.")]
        public int TickHistoryTime { get; set; }

        [Option("userlevel", HelpText = "Set the user level.")]
        public int UserLevel { get; set; }
        [Option("TerrainTimeSlice", HelpText = "Set terrain time slice.")]
        public int TerrainTimeSlice { get; set; }

        public static async Task<int> Run(Antihack antihack, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (antihack.AdminCheat)
            {
                await client.SendMessage("Toggle admin cheat detection.");
                browser.SendConsoleMessage($"antihack.admincheat \"{antihack.AdminCheat}\"");
            }

            else if (antihack.BuildInsideCheck)
            {
                await client.SendMessage("Toggle build inside check.");
                browser.SendConsoleMessage($"antihack.buildinsidecheck \"{antihack.BuildInsideCheck}\"");
            }

            else if (antihack.BuildLosRadius)
            {
                await client.SendMessage("Toggle build line of sight radius check.");
                browser.SendConsoleMessage($"antihack.buildlosradius \"{antihack.BuildLosRadius}\"");
            }

            else if (antihack.BuildLosRadiusSleepingBag)
            {
                await client.SendMessage("Toggle build line of sight radius check for sleeping bag.");
                browser.SendConsoleMessage($"antihack.buildlosradiussleepingbag \"{antihack.BuildLosRadiusSleepingBag}\"");
            }

            else if (antihack.BuildTerrainCheck)
            {
                await client.SendMessage("Toggle build terrain check.");
                browser.SendConsoleMessage($"antihack.buildterraincheck \"{antihack.BuildTerrainCheck}\"");
            }

            else if (antihack.DebugLevel > 0)
            {
                await client.SendMessage("Set debug level.");
                browser.SendConsoleMessage($"antihack.debuglevel \"{antihack.DebugLevel}\"");
            }

            else if (antihack.EnforcementLevel > 0)
            {
                await client.SendMessage("Set enforcement level.");
                browser.SendConsoleMessage($"antihack.enforcementlevel \"{antihack.EnforcementLevel}\"");
            }

            else if (antihack.EyeClientFrames > 0)
            {
                await client.SendMessage("Set eye client frames.");
                browser.SendConsoleMessage($"antihack.eye_clientframes \"{antihack.EyeClientFrames}\"");
            }

            else if (antihack.EyeForgiveness > 0)
            {
                await client.SendMessage("Set eye forgiveness.");
                browser.SendConsoleMessage($"antihack.eye_forgiveness \"{antihack.EyeForgiveness}\"");
            }
            else if (antihack.EyeHistoryForgiveness > 0)
            {
                await client.SendMessage("Set eye history forgiveness.");
                browser.SendConsoleMessage($"antihack.eye_history_forgiveness \"{antihack.EyeHistoryForgiveness}\"");
            }

            else if (antihack.EyeHistoryPenalty > 0)
            {
                await client.SendMessage("Set eye history penalty.");
                browser.SendConsoleMessage($"antihack.eye_history_penalty \"{antihack.EyeHistoryPenalty}\"");
            }

            else if (antihack.EyeLosRadius > 0)
            {
                await client.SendMessage("Set eye line of sight radius.");
                browser.SendConsoleMessage($"antihack.eye_losradius \"{antihack.EyeLosRadius}\"");
            }

            else if (antihack.EyeNoclipBacktracking)
            {
                await client.SendMessage("Toggle eye noclip backtracking.");
                browser.SendConsoleMessage($"antihack.eye_noclip_backtracking \"{antihack.EyeNoclipBacktracking}\"");
            }

            else if (antihack.EyeNoclipCutoff > 0)
            {
                await client.SendMessage("Set eye noclip cutoff.");
                browser.SendConsoleMessage($"antihack.eye_noclip_cutoff \"{antihack.EyeNoclipCutoff}\"");
            }

            else if (antihack.EyeNoclipMargin > 0)
            {
                await client.SendMessage("Set eye noclip margin.");
                browser.SendConsoleMessage($"antihack.eye_noclip_margin \"{antihack.EyeNoclipMargin}\"");
            }

            else if (antihack.EyePenalty > 0)
            {
                await client.SendMessage("Set eye penalty.");
                browser.SendConsoleMessage($"antihack.eye_penalty \"{antihack.EyePenalty}\"");
            }

            else if (antihack.EyeProtection)
            {
                await client.SendMessage("Set eye protection.");
                browser.SendConsoleMessage($"antihack.eye_protection \"{antihack.EyeProtection}\"");
            }

            else if (antihack.EyeServerFrames > 0)
            {
                await client.SendMessage("Set eye server frames.");
                browser.SendConsoleMessage($"antihack.eye_serverframes \"{antihack.EyeServerFrames}\"");
            }

            else if (antihack.EyeTerrainCheck)
            {
                await client.SendMessage("Toggle eye terrain check.");
                browser.SendConsoleMessage($"antihack.eye_terraincheck \"{antihack.EyeTerrainCheck}\"");
            }

            else if (antihack.FlyhackExtrusion > 0)
            {
                await client.SendMessage("Toggle flyhack extrusion.");
                browser.SendConsoleMessage($"antihack.flyhack_extrusion \"{antihack.FlyhackExtrusion}\"");
            }

            else if (antihack.FlyhackForgivenessHorizontal > 0)
            {
                await client.SendMessage("Set flyhack forgiveness horizontal.");
                browser.SendConsoleMessage($"antihack.flyhack_forgiveness_horizontal \"{antihack.FlyhackForgivenessHorizontal}\"");
            }

            else if (antihack.FlyhackForgivenessHorizontalInertia > 0)
            {
                await client.SendMessage("Set flyhack forgiveness horizontal inertia.");
                browser.SendConsoleMessage($"antihack.flyhack_forgiveness_horizontal_inertia \"{antihack.FlyhackForgivenessHorizontalInertia}\"");
            }

            else if (antihack.FlyhackForgivenessVertical > 0)
            {
                await client.SendMessage("Set flyhack forgiveness vertical.");
                browser.SendConsoleMessage($"antihack.flyhack_forgiveness_vertical \"{antihack.FlyhackForgivenessVertical}\"");
            }

            else if (antihack.FlyhackForgivenessVerticalInertia > 0)
            {
                await client.SendMessage("Set flyhack forgiveness vertical inertia.");
                browser.SendConsoleMessage($"antihack.flyhack_forgiveness_vertical_inertia \"{antihack.FlyhackForgivenessVerticalInertia}\"");
            }

            else if (antihack.FlyhackMargin > 0)
            {
                await client.SendMessage("Set flyhack margin.");
                browser.SendConsoleMessage($"antihack.flyhack_margin \"{antihack.FlyhackMargin}\"");
            }

            else if (antihack.FlyhackMaxSteps > 0)
            {
                await client.SendMessage("Set flyhack max steps.");
                browser.SendConsoleMessage($"antihack.flyhack_maxsteps \"{antihack.FlyhackMaxSteps}\"");
            }

            else if (antihack.FlyhackPenalty > 0)
            {
                await client.SendMessage("Set flyhack penalty.");
                browser.SendConsoleMessage($"antihack.flyhack_penalty \"{antihack.FlyhackPenalty}\"");
            }

            else if (antihack.FlyhackProtection)
            {
                await client.SendMessage("Set flyhack protection.");
                browser.SendConsoleMessage($"antihack.flyhack_protection \"{antihack.FlyhackProtection}\"");
            }

            else if (antihack.FlyhackReject)
            {
                await client.SendMessage("Toggle flyhack reject.");
                browser.SendConsoleMessage($"antihack.flyhack_reject \"{antihack.FlyhackReject}\"");
            }

            else if (antihack.FlyhackStepSize > 0)
            {
                await client.SendMessage("Set flyhack step size.");
                browser.SendConsoleMessage($"antihack.flyhack_stepsize \"{antihack.FlyhackStepSize}\"");
            }

            else if (antihack.ForcePosition)
            {
                await client.SendMessage("Toggle force position.");
                browser.SendConsoleMessage($"antihack.forceposition \"{antihack.ForcePosition}\"");
            }
            else if (antihack.MaxDeltaTime > 0)
            {
                await client.SendMessage("Set max delta time.");
                browser.SendConsoleMessage($"antihack.maxdeltatime \"{antihack.MaxDeltaTime}\"");
            }

            else if (antihack.MaxDesync > 0)
            {
                await client.SendMessage("Set max desync.");
                browser.SendConsoleMessage($"antihack.maxdesync \"{antihack.MaxDesync}\"");
            }

            else if (antihack.MaxViolation > 0)
            {
                await client.SendMessage("Set max violation.");
                browser.SendConsoleMessage($"antihack.maxviolation \"{antihack.MaxViolation}\"");
            }

            else if (antihack.MeleeClientFrames > 0)
            {
                await client.SendMessage("Set melee client frames.");
                browser.SendConsoleMessage($"antihack.melee_clientframes \"{antihack.MeleeClientFrames}\"");
            }

            else if (antihack.MeleeForgiveness > 0)
            {
                await client.SendMessage("Set melee forgiveness.");
                browser.SendConsoleMessage($"antihack.melee_forgiveness \"{antihack.MeleeForgiveness}\"");
            }

            else if (antihack.MeleeLosForgiveness > 0)
            {
                await client.SendMessage("Set melee line of sight forgiveness.");
                browser.SendConsoleMessage($"antihack.melee_losforgiveness \"{antihack.MeleeLosForgiveness}\"");
            }

            else if (antihack.MeleePenalty > 0)
            {
                await client.SendMessage("Set melee penalty.");
                browser.SendConsoleMessage($"antihack.melee_penalty \"{antihack.MeleePenalty}\"");
            }

            else if (antihack.MeleeProtection)
            {
                await client.SendMessage("Toggle melee protection.");
                browser.SendConsoleMessage($"antihack.melee_protection \"{antihack.MeleeProtection}\"");
            }

            else if (antihack.MeleeServerFrames > 0)
            {
                await client.SendMessage("Set melee server frames.");
                browser.SendConsoleMessage($"antihack.melee_serverframes \"{antihack.MeleeServerFrames}\"");
            }

            else if (antihack.MeleeTerrainCheck)
            {
                await client.SendMessage("Toggle melee terrain check.");
                browser.SendConsoleMessage($"antihack.melee_terraincheck \"{antihack.MeleeTerrainCheck}\"");
            }
            else if (antihack.ModelState > 0)
            {
                await client.SendMessage("Toggle model state check.");
                browser.SendConsoleMessage($"antihack.modelstate \"{antihack.ModelState}\"");
            }

            else if (antihack.NoclipBacktracking)
            {
                await client.SendMessage("Toggle noclip backtracking.");
                browser.SendConsoleMessage($"antihack.noclip_backtracking \"{antihack.NoclipBacktracking}\"");
            }

            else if (antihack.NoclipMargin > 0)
            {
                await client.SendMessage("Set noclip margin.");
                browser.SendConsoleMessage($"antihack.noclip_margin \"{antihack.NoclipMargin}\"");
            }

            else if (antihack.NoclipMarginDismount > 0)
            {
                await client.SendMessage("Set noclip margin dismount.");
                browser.SendConsoleMessage($"antihack.noclip_margin_dismount \"{antihack.NoclipMarginDismount}\"");
            }

            else if (antihack.NoclipMaxSteps > 0)
            {
                await client.SendMessage("Set noclip max steps.");
                browser.SendConsoleMessage($"antihack.noclip_maxsteps \"{antihack.NoclipMaxSteps}\"");
            }

            else if (antihack.NoclipPenalty > 0)
            {
                await client.SendMessage("Set noclip penalty.");
                browser.SendConsoleMessage($"antihack.noclip_penalty \"{antihack.NoclipPenalty}\"");
            }

            else if (antihack.NoclipProtection)
            {
                await client.SendMessage("Toggle noclip protection.");
                browser.SendConsoleMessage($"antihack.noclip_protection \"{antihack.NoclipProtection}\"");
            }

            else if (antihack.NoclipReject)
            {
                await client.SendMessage("Toggle noclip reject.");
                browser.SendConsoleMessage($"antihack.noclip_reject \"{antihack.NoclipReject}\"");
            }

            else if (antihack.NoclipStepSize > 0)
            {
                await client.SendMessage("Set noclip step size.");
                browser.SendConsoleMessage($"antihack.noclip_stepsize \"{antihack.NoclipStepSize}\"");
            }

            else if (antihack.ObjectPlacement)
            {
                await client.SendMessage("Toggle object placement check.");
                browser.SendConsoleMessage($"antihack.objectplacement \"{antihack.ObjectPlacement}\"");
            }

            else if (antihack.ProjectileAngleChange > 0)
            {
                await client.SendMessage("Set projectile angle change.");
                browser.SendConsoleMessage($"antihack.projectile_anglechange \"{antihack.ProjectileAngleChange}\"");
            }
            else if (antihack.ProjectileBacktracking)
            {
                await client.SendMessage("Toggle projectile backtracking.");
                browser.SendConsoleMessage($"antihack.projectile_backtracking \"{antihack.ProjectileBacktracking}\"");
            }

            else if (antihack.ProjectileClientFrames > 0)
            {
                await client.SendMessage("Set projectile client frames.");
                browser.SendConsoleMessage($"antihack.projectile_clientframes \"{antihack.ProjectileClientFrames}\"");
            }

            else if (antihack.ProjectileDamageDepth > 0)
            {
                await client.SendMessage("Set projectile damage depth.");
                browser.SendConsoleMessage($"antihack.projectile_damagedepth \"{antihack.ProjectileDamageDepth}\"");
            }

            else if (antihack.ProjectileDesync > 0)
            {
                await client.SendMessage("Set projectile desync.");
                browser.SendConsoleMessage($"antihack.projectile_desync \"{antihack.ProjectileDesync}\"");
            }

            else if (antihack.ProjectileForgiveness > 0)
            {
                await client.SendMessage("Set projectile forgiveness.");
                browser.SendConsoleMessage($"antihack.projectile_forgiveness \"{antihack.ProjectileForgiveness}\"");
            }

            else if (antihack.ProjectileImpactSpawnDepth > 0)
            {
                await client.SendMessage("Set projectile impact spawn depth.");
                browser.SendConsoleMessage($"antihack.projectile_impactspawndepth \"{antihack.ProjectileImpactSpawnDepth}\"");
            }

            else if (antihack.ProjectileLosForgiveness > 0)
            {
                await client.SendMessage("Set projectile line of sight forgiveness.");
                browser.SendConsoleMessage($"antihack.projectile_losforgiveness \"{antihack.ProjectileLosForgiveness}\"");
            }

            else if (antihack.ProjectilePenalty > 0)
            {
                await client.SendMessage("Set projectile penalty.");
                browser.SendConsoleMessage($"antihack.projectile_penalty \"{antihack.ProjectilePenalty}\"");
            }

            else if (antihack.ProjectileProtection)
            {
                await client.SendMessage("Toggle projectile protection.");
                browser.SendConsoleMessage($"antihack.projectile_protection \"{antihack.ProjectileProtection}\"");
            }

            else if (antihack.ProjectileServerFrames > 0)
            {
                await client.SendMessage("Set projectile server frames.");
                browser.SendConsoleMessage($"antihack.projectile_serverframes \"{antihack.ProjectileServerFrames}\"");
            }

            else if (antihack.ProjectileTerrainCheck)
            {
                await client.SendMessage("Toggle projectile terrain check.");
                browser.SendConsoleMessage($"antihack.projectile_terraincheck \"{antihack.ProjectileTerrainCheck}\"");
            }

            else if (antihack.ProjectileTrajectory)
            {
                await client.SendMessage("Toggle projectile trajectory check.");
                browser.SendConsoleMessage($"antihack.projectile_trajectory \"{antihack.ProjectileTrajectory}\"");
            }

            else if (antihack.ProjectileVelocityChange > 0)
            {
                await client.SendMessage("Set projectile velocity change.");
                browser.SendConsoleMessage($"antihack.projectile_velocitychange \"{antihack.ProjectileVelocityChange}\"");
            }

            else if (antihack.RelaxationPause)
            {
                await client.SendMessage("Toggle relaxation pause.");
                browser.SendConsoleMessage($"antihack.relaxationpause \"{antihack.RelaxationPause}\"");
            }

            else if (antihack.RelaxationRate > 0)
            {
                await client.SendMessage("Set relaxation rate.");
                browser.SendConsoleMessage($"antihack.relaxationrate \"{antihack.RelaxationRate}\"");
            }

            else if (antihack.Reporting)
            {
                await client.SendMessage("Toggle reporting.");
                browser.SendConsoleMessage($"antihack.reporting \"{antihack.Reporting}\"");
            }

            else if (antihack.SpeedhackForgiveness > 0)
            {
                await client.SendMessage("Set speedhack forgiveness.");
                browser.SendConsoleMessage($"antihack.speedhack_forgiveness \"{antihack.SpeedhackForgiveness}\"");
            }
            else if (antihack.SpeedhackForgivenessInertia > 0)
            {
                await client.SendMessage("Set speedhack forgiveness inertia.");
                browser.SendConsoleMessage($"antihack.speedhack_forgiveness_inertia \"{antihack.SpeedhackForgivenessInertia}\"");
            }

            else if (antihack.SpeedhackPenalty > 0)
            {
                await client.SendMessage("Set speedhack penalty.");
                browser.SendConsoleMessage($"antihack.speedhack_penalty \"{antihack.SpeedhackPenalty}\"");
            }

            else if (antihack.SpeedhackProtection)
            {
                await client.SendMessage("Set speedhack protection.");
                browser.SendConsoleMessage($"antihack.speedhack_protection \"{antihack.SpeedhackProtection}\"");
            }

            else if (antihack.SpeedhackReject)
            {
                await client.SendMessage("Toggle speedhack reject.");
                browser.SendConsoleMessage($"antihack.speedhack_reject \"{antihack.SpeedhackReject}\"");
            }

            else if (antihack.SpeedhackSlopeSpeed > 0)
            {
                await client.SendMessage("Set speedhack slope speed.");
                browser.SendConsoleMessage($"antihack.speedhack_slopespeed \"{antihack.SpeedhackSlopeSpeed}\"");
            }

            else if (antihack.TerrainCheckGeometry)
            {
                await client.SendMessage("Toggle terrain check geometry.");
                browser.SendConsoleMessage($"antihack.terrain_check_geometry \"{antihack.TerrainCheckGeometry}\"");
            }

            else if (antihack.TerrainKill)
            {
                await client.SendMessage("Toggle terrain kill.");
                browser.SendConsoleMessage($"antihack.terrain_kill \"{antihack.TerrainKill}\"");
            }

            else if (antihack.TerrainPadding > 0)
            {
                await client.SendMessage("Set terrain padding.");
                browser.SendConsoleMessage($"antihack.terrain_padding \"{antihack.TerrainPadding}\"");
            }

            else if (antihack.TerrainPenalty > 0)
            {
                await client.SendMessage("Set terrain penalty.");
                browser.SendConsoleMessage($"antihack.terrain_penalty \"{antihack.TerrainPenalty}\"");
            }

            else if (antihack.TerrainProtection)
            {
                await client.SendMessage("Toggle terrain protection.");
                browser.SendConsoleMessage($"antihack.terrain_protection \"{antihack.TerrainProtection}\"");
            }

            else if (antihack.TerrainTimeSlice > 0)
            {
                await client.SendMessage("Set terrain time slice.");
                browser.SendConsoleMessage($"antihack.terrain_timeslice \"{antihack.TerrainTimeSlice}\"");
            }

            else if (antihack.TickHistoryForgiveness > 0)
            {
                await client.SendMessage("Set tick history forgiveness.");
                browser.SendConsoleMessage($"antihack.tickhistoryforgiveness \"{antihack.TickHistoryForgiveness}\"");
            }

            else if (antihack.TickHistoryTime > 0)
            {
                await client.SendMessage("Set tick history time.");
                browser.SendConsoleMessage($"antihack.tickhistorytime \"{antihack.TickHistoryTime}\"");
            }

            else if (antihack.UserLevel > 0)
            {
                await client.SendMessage("Toggle user level.");
                browser.SendConsoleMessage($"antihack.userlevel \"{antihack.UserLevel}\"");
            }

            return 0;
        }
    }
}
